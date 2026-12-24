namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class BTDecorator : BTNode
	{
		public sealed override int maxOutConnections => 1;

		public sealed override Alignment2x2 commentsAlignment => (Alignment2x2)2;

		protected Connection decoratedConnection
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Node)(this)).outConnections.Count <= 0)
						{
							return null;
						}
						break;
					case 1:
						return ((Node)(this)).outConnections[0];
					}
					num = 1;
				}
			}
		}

		protected Node decoratedNode
		{
			get
			{
				int num = 0;
				Connection connection = default;
				while (true)
				{
					switch (num)
					{
					default:
						connection = ((BTDecorator)(this)).decoratedConnection;
						if (connection == null)
						{
							return null;
						}
						break;
					case 1:
						return ((Connection)(connection)).targetNode;
					}
					num = 1;
				}
			}
		}
	}
}
