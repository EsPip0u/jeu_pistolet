using Godot;
using System;
using System.Collections.Generic;

public partial class LevelSelect : Control
{
	static public Dictionary<int, (string, string)> listeLevels { get; set; } = new()
	{
		{1, ("niveau 1", "res://scenes/level/lvl1.tscn") },
		{2, ("niveau 2", "res://scenes/level/lvl2.tscn") },
		{3, ("niveau 3", "res://scenes/level/lvl3.tscn") },
		{4, ("niveau 4", "res://scenes/level/lvl4.tscn") },
		{5, ("niveau 5", "res://scenes/level/lvl5.tscn") },
		{6, ("niveau 6", "res://scenes/level/lvl6.tscn") }
	};
	static public int currentLevel = 1;
	[Export] private Label levelName;
	public override void _Ready()
	{
		updateUI();
	}
	public void updateUI()
	{
		levelName.Text = $"{listeLevels[currentLevel].Item1}";
	}
	public void _on_back_pressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/menu/mainMenu.tscn");
	}
	public void _on_play_pressed(){
		GetTree().ChangeSceneToFile(listeLevels[currentLevel].Item2);
	}
	public void _on_right_pressed(){
		if(currentLevel >= listeLevels.Count){
			currentLevel = 1;
		}
		else{
			currentLevel++;
		}
		updateUI();
	}
	public void _on_left_pressed(){
		if(currentLevel <= 1){
			currentLevel = listeLevels.Count;
		}
		else{
			currentLevel--;
		}
		updateUI();
	}
}
