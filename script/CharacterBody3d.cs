using Godot;
using System;

public partial class CharacterBody3d : CharacterBody3D
{
	// mouvement
	public float Speed = 5.0f;
	public float JumpVelocity = 4.5f;
	// camera
	[Export] public float mouseSensitivity = 0.25f;
	public Camera3D camera;
	private float fov = 60f;
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		camera = GetNode<Camera3D>("Camera3D");
	}
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion)
		{
			RotateY(Mathf.DegToRad(-mouseMotion.Relative.X * mouseSensitivity));
			camera.RotateX(Mathf.DegToRad(-mouseMotion.Relative.Y * mouseSensitivity));
		}
		if (Input.IsActionJustPressed("ui_cancel"))
		{
			if (Input.IsActionJustPressed("ui_cancel"))
			{
				Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
				? Input.MouseModeEnum.Visible
				: Input.MouseModeEnum.Captured;
			}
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
		if (Input.IsActionPressed("run"))
		{
			Speed = 10.0f;
		}
		else
		{
			Speed = 5.0f;
		}
		float targetFov = Input.IsActionPressed("run") ? 80f : 60f;
		camera.Fov = Mathf.Lerp(camera.Fov, targetFov, (float)delta * 8f);
		// Handle Jump.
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
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}
		Velocity = velocity;
		MoveAndSlide();
	}
}