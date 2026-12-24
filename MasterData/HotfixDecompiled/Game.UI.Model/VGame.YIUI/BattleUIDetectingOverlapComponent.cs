namespace VGame.YIUI
{
	public class BattleUIDetectingOverlapComponent : Entity, IAwake, IDestroy
	{
		public QuadTreeNode quadTree;

		public int maxAttempts = 3;

		public float stepMultiplier = -1719887780;

		public float maxMoveStep = 1228675885;

		public List<DetectingOverlapRect> potentialOverlaps = new List<DetectingOverlapRect>();

		public Dictionary<int, DetectingOverlapRect> HashRectDic = new Dictionary<int, DetectingOverlapRect>();

		public List<Vector2> directions = new List<Vector2>
		{
			Vector2.up,
			Vector2.right,
			Vector2.down,
			Vector2.left,
			(Vector2.up) + (Vector2.right),
			(Vector2.up) + (Vector2.left),
			(Vector2.down) + (Vector2.left),
			(Vector2.down) + (Vector2.right)
		};
	}
}
