using Godot;
using System;
using System.Reflection;

public partial class Deathbox : Node3D
{
	public static bool dead;
	public override void _Ready()
	{
		dead = false;
	}
	public void _on_body_entered(Node3D body)
	{
		if (body.IsInGroup("Player"))
		{
			dead = true;
		}
	}
}
