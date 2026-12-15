using Godot;
using System;

public partial class InGameMenu : Control
{
	[Export]public Control menu;
	[Export]public Button backToGame;
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		ProcessMode = ProcessModeEnum.Always;
		menu.Visible = false;
	}
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_cancel") || Deathbox.dead)
		{	
			//active back to game
			GetTree().Paused = !GetTree().Paused;
			if (Deathbox.dead){
				GetTree().Paused = true;
				//Deathbox.dead = false;
				if (OptionsMenu.autoRestart)
				{
					GetTree().Paused = false;
					menu.Visible = false;
					Input.MouseMode = Input.MouseModeEnum.Captured;
					GetTree().ChangeSceneToFile(LevelSelect.listeLevels[LevelSelect.currentLevel].Item2);
				}
				else
				{
					backToGame.Disabled = true;
					menu.Visible = true;
				}
			}
			else
			{	
				backToGame.Disabled = false;
				menu.Visible = !menu.Visible;
			}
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
