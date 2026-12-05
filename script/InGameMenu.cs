using Godot;
using System;

public partial class InGameMenu : Control
{
	[Export]public Control menu;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		ProcessMode = ProcessModeEnum.Always;
		menu.Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_cancel"))
		{
			GetTree().Paused = !GetTree().Paused;
			menu.Visible = !menu.Visible;
			if (menu.Visible)
			{
				Input.MouseMode = Input.MouseModeEnum.Visible;
			}
			else
			{
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}	
		}
	}
	public void _on_back_to_game_pressed()
	{
		GetTree().Paused = !GetTree().Paused;
		menu.Visible = !menu.Visible;
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}
	public void _on_main_menu_pressed()
	{
		GetTree().Paused = !GetTree().Paused;
		GetTree().ChangeSceneToFile("res://scenes/menu/mainMenu.tscn");
	}
	public void _on_restart_level_pressed()
	{
		GetTree().Paused = false;
		menu.Visible = false;
		Input.MouseMode = Input.MouseModeEnum.Captured;
		GetTree().ChangeSceneToFile(LevelSelect.listeLevels[LevelSelect.currentLevel].Item2);
	}
}
