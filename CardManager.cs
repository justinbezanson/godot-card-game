using Godot;
using System;

public partial class CardManager : Node2D
{
	private Node2D _cardBeingDragged;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_cardBeingDragged != null)
		{
			var mousePosition = GetGlobalMousePosition();
			_cardBeingDragged.Position = mousePosition;
		}
	}
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			if (@event.IsPressed())
			{
				var card = RaycastCheckForCard();
				if(card != null)
					_cardBeingDragged = card;
				else
					_cardBeingDragged = null;
			}
			else
			{
				_cardBeingDragged = null;
			}
		}
	}
	
	private Node2D RaycastCheckForCard()
	{
		var spaceState = GetWorld2D().DirectSpaceState;
		var parameters = new PhysicsPointQueryParameters2D();
		parameters.Position = GetGlobalMousePosition();
		parameters.CollideWithAreas = true;
		parameters.CollisionMask = 1;
		var result = spaceState.IntersectPoint(parameters);

		if (result.Count > 0)
		{
			var collider = (Node)result[0]["collider"];
			return (Node2D)collider.GetParent();
		}

		return null;
	}
}
