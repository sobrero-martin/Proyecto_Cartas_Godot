using Godot;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public partial class LoginScreen : Control
{

	private HttpRequest httpRequest;
	private LineEdit emailInput;
	private LineEdit passwordInput;
	private Label statusLabel;
	
	private string currentAction = "";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		httpRequest = GetNode<HttpRequest>("HTTPRequest");
		emailInput = GetNode<LineEdit>("VBoxContainer/UsernameField");
		passwordInput = GetNode<LineEdit>("VBoxContainer/PasswordField");
		statusLabel = GetNode<Label>("statusLabel");
		
		httpRequest.RequestCompleted += OnRequestCompleted;
	}

	private void LoginButtonPressed()
	{
		var email = emailInput.Text;
		var password = passwordInput.Text;
		
		var body = JsonSerializer.Serialize(new
		{
			Email = email,
			Password = password
		});
		
		string[] headers = { "Content-Type: application/json" };
		
		string url = "https://localhost:7192/api/Usuario/login";
		
		currentAction = "login";
		
		var err = httpRequest.Request(url, headers, HttpClient.Method.Post, body);
		
		if (err != Error.Ok)
		{
			statusLabel.Text = $"Error sending request: {err}";
		}
		else
		{
			statusLabel.Text = "Logging in...";
		}

	}
	
	async private void OnRequestCompleted(long result, long responseCode, string[] headers, byte[] body)
	{
		string responseText = Encoding.UTF8.GetString(body);

		if (responseCode == 200)
		{
			if (currentAction == "login")
			{
				statusLabel.Text = $"✅ Login succesful! User Id: {responseText}";
				await ToSignal(GetTree().CreateTimer(3.0f), SceneTreeTimer.SignalName.Timeout);
				GetViewport().GuiReleaseFocus();
				GetParent().AddChild(GD.Load<PackedScene>("res://src/main_ui.tscn").Instantiate<Control>());
				QueueFree();
			}
			else if (currentAction == "register")
			{
				statusLabel.Text = $"✅ {responseText}";
			}
		}
		else
		{
			statusLabel.Text = $"❌ Error {responseText}";
		}

		currentAction = ""; // reseteamos
	}
	
	
	private void RegisterButtonPressed()
	{
	  var email = emailInput.Text;
	  var password = passwordInput.Text;
	  
	  var body = JsonSerializer.Serialize(new
		{
			Email = email,
			Password = password
		});
		
		string[] headers = { "Content-Type: application/json" };

		string url = "https://localhost:7192/api/Usuario/register";
		
		currentAction = "register";
		
		var err = httpRequest.Request(url, headers, HttpClient.Method.Post, body);
		
		if (err != Error.Ok)
		{
			statusLabel.Text = $"Error sending request: {err}";
		}
		else
		{
			statusLabel.Text = "Registering...";
		}
	}
	

	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
