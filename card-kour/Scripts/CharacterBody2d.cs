using Godot;
using System;

public partial class Player_Movement : CharacterBody2D
{
        [Export] public float Speed = 300.0f;
        [Export] public float JumpVelocity = -0.0f;
         float jumpCount = 2;
        [Export] public float gravity = 980; 
        [Export] public float DashVelocity = 1000;
	    public override void _PhysicsProcess(double delta)
	    {
            CheckHorizontalInput(delta);
            CheckVerticalInput(delta);
        }

    void CheckHorizontalInput(double delta)
    {
        Vector2 velocity = Velocity;

        float HorizontalMovement = Input.GetAxis("move_left", "move_right");
        if (HorizontalMovement != 0)
        {
            velocity.X = HorizontalMovement * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    void CheckVerticalInput(double delta)
    {
        Vector2 velocity = Velocity;

        // Add the gravity.
        if (!IsOnFloor())
            velocity.Y += gravity * (float)delta;
        // Handle Jump.
        if (Input.IsActionJustPressed("jump") && jumpCount < 1)
        {
            jumpCount = 1;
            velocity.Y = JumpVelocity;
        }
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        { 
            jumpCount = 0;
            velocity.Y = JumpVelocity;
        }

        Velocity = velocity;
        MoveAndSlide();
    }

   
}   