using Godot;
using System;

public partial class MainMenu : Control
{
	public void _on_choose_lvl_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/menu/levelSelect.tscn");
	}
	public void _on_options_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/menu/optionsMenu.tscn");
	}
	public void _on_quit_pressed()
	{
		GetTree().Quit();
	}
}
