using Godot;
using System;

public partial class AudioManagement : AudioStreamPlayer2D
{
	public static AudioManagement Instance;

	public override void _Ready()
	{
		Instance = this;
	}


	public void PlayStream(AudioStream audio)
	{
		Stream = audio;
		Play();
	}
	
	public void PlayString(String audio)
	{
		Stream = GD.Load<AudioStream>(audio);
		Play();
	}
	
	public void StopStream()
	{
		Stop();
	}
}
