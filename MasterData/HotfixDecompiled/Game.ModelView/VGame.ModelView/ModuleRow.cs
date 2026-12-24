namespace VGame.ModelView
{
	[Serializable]
	public class ModuleRow
	{
		public string moduleName;

		public ActorType actorType;

		[HideInInspector]
		public List<IntervalCell> cells = new List<IntervalCell>();

		public IntervalCell GetCell(int rangeID)
		{
			return ((IEnumerable<IntervalCell>)(cells)).FirstOrDefault((Func<IntervalCell, bool>)((Func<IntervalCell, bool>)((IntervalCell c) => c.rangeID == rangeID)));
		}

		public bool IsEnabled(int rangeID)
		{
			int num = 2;
			IntervalCell intervalCell = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return intervalCell.enabled;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				intervalCell = ((ModuleRow)(this)).GetCell((rangeID));
				num = ((intervalCell != null) ? 1 : 0);
			}
		}
	}
}
