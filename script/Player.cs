using Godot;
using System;

public partial class Player : CharacterBody3D
{
	public Camera3D camera;
	public static float mouseSensitivity = 0.25f;
	public float JumpVelocity = 6.5f;
	public static float Speed = 6f;
	[Export] public float maxSpeed = 10f;
	public float fov = 85f;
	public float maxFov = 110f;

	public override void _Ready()
	{
		camera = GetNode<Camera3D>("Camera3D");
		Input.MouseMode = Input.MouseModeEnum.Captured;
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

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		//jump and gravity
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		else if (Input.IsActionJustPressed("jump"))
		{
			velocity.Y = JumpVelocity;
		}

		//movement
		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

		//acceleration and deceleration
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
			Speed = Mathf.MoveToward(Speed, maxSpeed, (float)delta * 5f);
		}
		else
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(velocity.Z, 0, Speed);
			Speed = Mathf.MoveToward(Speed, 6f, 20f * (float)delta);
		}
		Velocity = velocity;
		MoveAndSlide();
		fovEffect((float)delta);
	}

	//fov effect
	private void fovEffect(float delta)
	{
		Vector2 horizontalVelocity = new Vector2(Velocity.X, Velocity.Z);
		float currentSpeed = horizontalVelocity.Length();
		float speedFactor = Mathf.Clamp(
			Mathf.Remap(currentSpeed, 0f, maxSpeed, 0.0f, 1.0f)
			,0.0f, 1.0f
		);
		float accelerationExpo = Mathf.Pow(speedFactor, 1.5f);
		float  targetFov = Mathf.Lerp(fov, maxFov, accelerationExpo);
		camera.Fov = Mathf.Lerp(camera.Fov, targetFov, 1.0f - Mathf.Exp(-12f * delta));
	}
}
