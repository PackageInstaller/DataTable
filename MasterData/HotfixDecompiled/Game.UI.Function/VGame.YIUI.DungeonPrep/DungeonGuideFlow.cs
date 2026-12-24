namespace VGame.YIUI.DungeonPrep
{
	public abstract class DungeonGuideFlow
	{
		protected bool HasCache { get; private set; }

		public virtual bool CanSwitchTab => (byte)(1) != 0;

		public virtual bool IsApplicable(bool isStory, bool isMatchCommission)
		{
			return (isStory ? 1 : 0) switch
			{
				1 => (byte)(0) != 0, 
				_ => (isMatchCommission ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
			};
		}

		public void OnEnter(bool hasCache)
		{
			((DungeonGuideFlow)(this)).HasCache = ((hasCache ? ((byte)1) : ((byte)0))) != 0;
		}

		public virtual Item_PrgTabBase.ETabSeq? GetOpenTab()
		{
			return null;
		}

		public virtual bool IsTabHidden(Item_PrgTabBase.ETabSeq seq)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public virtual void OnTabShown(Item_PrgTabBase.ETabSeq seq)
		{
		}

		public virtual void OnSummaryOpened()
		{
		}

		public virtual void OnSummaryShown()
		{
		}
	}
}
