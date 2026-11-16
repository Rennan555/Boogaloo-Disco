using Godot;
using System;

public partial class ScenesManager : Node
{
	public static ScenesManager Instance;

	public override void _Ready()
	{
		Instance = this;
	}


	public void ChangeScene(PackedScene scene, AudioStream stream = null)
	{
		ManageAudio(stream);
		
		GetTree().ChangeSceneToPacked(scene);
	}

	public void ChangeScene(string scene, AudioStream stream = null)
	{
		ManageAudio(stream);
		
		PackedScene packed = ResourceLoader.Load<PackedScene>(scene);
		GetTree().ChangeSceneToPacked(packed);
	}

	private void ManageAudio(AudioStream stream = null)
	{
		if (stream != null)
		{
			AudioManagement.Instance.PlayStream(stream);
		}
		else
		{
			AudioManagement.Instance.StopStream();
		}
	}
}
