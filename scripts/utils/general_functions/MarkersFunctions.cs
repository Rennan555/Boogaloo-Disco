using Godot;

public partial class MarkersFunctions : Node2D
{
    public static MarkersFunctions Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
            Instance = null;
    }

    public Godot.Collections.Array<Godot.Collections.Dictionary> GetNodesAtMarker(Marker2D marker)
    {
        if (marker == null)
        {
            GD.PrintErr("Marker not found!");
            return new Godot.Collections.Array<Godot.Collections.Dictionary>();
        }

        var space = GetWorld2D().DirectSpaceState;

        var query = new PhysicsPointQueryParameters2D
        {
            Position = marker.GlobalPosition,
            CollideWithAreas = true,
            CollideWithBodies = true
        };

        return space.IntersectPoint(query);
    }
}