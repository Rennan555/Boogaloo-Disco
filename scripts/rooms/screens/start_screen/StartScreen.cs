using Godot;
using System;

public partial class StartScreen : Control
{
	[Export]
	public AudioStream BackgroundAudio;
	
	private const string StartScenePath = "res://scenes/rooms/disco/disco.tscn";
	
	public override void _Ready()
	{
		AudioManagement.Instance.PlayStream(BackgroundAudio);
	}
	
	public void StartGame()
	{
		
		ScenesManager.Instance.ChangeScene(StartScenePath);
	}
}
