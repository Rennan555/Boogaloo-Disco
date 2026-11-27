using Godot;
using System;

public partial class Player : Character
{
	[Signal]
	public delegate void ActionPressedEventHandler();
	
	private Node2D _grabbedItem;
	private Marker2D _dropMarker;
	private Vector2 _direction = Vector2.Zero;
	
	public override void _Ready()
	{
		_grabbedItem = GetNode<Node2D>("GrabbedItemNode");
		_dropMarker = GetNode<Marker2D>("ItemDropMarker");
	}
	
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("Action") && HasItem())
		{
			DropItem();
		}
		
		ActionPress();
	}
	
	public override void _PhysicsProcess(double delta)
	{
		_direction = Input.GetVector("Left", "Right", "Up", "Down");
		Velocity = _direction * Speed;
		
		MoveAndSlide();
	}
	
	private void ActionPress()
	{
		if (Input.IsActionJustPressed("Action"))
		{
			EmitSignal(SignalName.ActionPressed);
		}
	}
	
	public void AddGrabbedItem(Item item)
	{
		_grabbedItem.Visible = true;
		item.Position = Vector2.Zero;
		
		_grabbedItem.AddChild(item);
	}

	public void DropItem()
	{
		Vector2 location = _dropMarker.Position;
		Item item = GetItem();

		if (item is Trash trash)
		{
			Godot.Collections.Array<Godot.Collections.Dictionary> results = MarkersFunctions.Instance.GetNodesAtMarker(_dropMarker);
			bool trashFound = false;

			foreach (var result in results)
			{
				Node node = result["collider"].AsGodotObject() as Node;

				GD.Print(node.IsInGroup("TrashBin"));
				if (node != null && node.IsInGroup("TrashBin"))
				{
					trashFound = true;
				}
			}

			if (trashFound)
			{
				trash.TrashUp();
			}
		}

		item.Position = location;
		item.Reparent(GetTree().Root);
	}

	public bool HasItem()
	{
		return _grabbedItem.GetChildCount() != 0;
	}

	public Item GetItem()
	{
		if (!HasItem())
		{
			return null;
		}

		Node item = _grabbedItem.GetChildren()[0];

		if (item is not Item)
		{
			return null;
		}

		return (Item)_grabbedItem.GetChildren()[0];
	}
}
