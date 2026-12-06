namespace Pathfinding;

public struct Connection
{
	public GraphNode node;

	public uint cost;

	public override int GetHashCode()
	{
		return node.GetHashCode() ^ (int)cost;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		Connection connection = (Connection)obj;
		if (connection.node == node)
		{
			return connection.cost == cost;
		}
		return false;
	}
}
