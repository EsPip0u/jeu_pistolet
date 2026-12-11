using Godot;
using System;

public partial class Player : CharacterBody3D
{
	// mouvement
	public float Speed = 9f;
	public float maxSpeed = 13f;
	public float JumpVelocity = 6.5f;
	// camera
	[Export] public float mouseSensitivity = 0.25f;
	public Camera3D camera;
	public override void _Ready()
	{
		camera = GetNode<Camera3D>("Camera3D");
	}
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion)
		{
			RotateY(Mathf.DegToRad(-mouseMotion.Relative.X * mouseSensitivity));
			camera.RotateX(Mathf.DegToRad(-mouseMotion.Relative.Y * mouseSensitivity));
			Vector3 rot = camera.Rotation;
			rot.X = Mathf.Clamp(rot.X, Mathf.DegToRad(-89), Mathf.DegToRad(89));
			camera.Rotation = rot;
		}
	}
	// mouvement
	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;
		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}
		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
			camera.Fov = Mathf.Lerp(camera.Fov, 80, (float)delta * 0.5f);
			Speed = Mathf.MoveToward(Speed, maxSpeed, 0.1f);
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
			camera.Fov = Mathf.Lerp(camera.Fov, 60, (float)delta * 10f);
			Speed = Mathf.MoveToward(Speed, 9f, 0.1f);
		}
		Velocity = velocity;
		MoveAndSlide();
	}
}
