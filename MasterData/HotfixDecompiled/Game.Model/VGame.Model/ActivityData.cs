namespace VGame.Model
{
	public class ActivityData
	{
		public int ActId;

		public EActShowType Type;

		public CActConfig Cfg;

		public ActivitySkin Skin;

		public EActivityStatus Status;

		public EActivityTag Tag;

		public int ClaimableCount;

		public EActDisappearMode DisappearMode;

		public bool ServerCompleted;

		public bool IsCompleted;

		public bool IsVisibleInCenter = (byte)(1) != 0;

		public int RedDotCount;

		public bool IsServerVisible = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool IsOperable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public ZoneActClientDetailInfo Detail;

		public bool IsPermanent
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CActConfig)(Cfg)).TimeType == (1);
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((Cfg != null) ? 0 : 2);
				}
			}
		}
	}
}
