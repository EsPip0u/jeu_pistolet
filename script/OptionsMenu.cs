using Godot;
using System;

public partial class OptionsMenu : Control
{
	public static bool autoRestart;
	public void _on_back_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/menu/mainMenu.tscn");
	}
	public void _on_global_volume_value_changed(float value)
	{
		value = Mathf.LinearToDb(value);
		AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("Master"), value);
	}
	public void _on_music_value_changed(float value)
	{
		value = Mathf.LinearToDb(value);
		AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("music"), value);
	}
	public void _on_sound_effect_value_changed(float value)
	{
		value = Mathf.LinearToDb(value);
		AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex("sound effect"), value);
	}
	public void _on_fullscreen_toggled(bool on)
	{
		if (on)
		{
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
		}
		else
		{
			DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
		}
	}
	public void _on_sensitivity_value_changed(float value)
	{
		Player.mouseSensitivity = value;
	}
	public void _on_auto_restart_toggled(bool on)
	{
		autoRestart = on;
	}
}
