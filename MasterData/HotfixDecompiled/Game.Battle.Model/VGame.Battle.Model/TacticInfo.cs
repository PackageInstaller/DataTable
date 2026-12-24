namespace VGame.Battle.Model
{
	public struct TacticInfo(cfg.passive.EAgainstTag type, int idx)
	{
		public cfg.passive.EAgainstTag type = type;

		public int idx = idx;

		public static bool operator ==(TacticInfo lhs, TacticInfo rhs)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return lhs.idx == rhs.idx;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((lhs.type != rhs.type) ? 1 : 2);
			}
		}

		public static bool operator !=(TacticInfo lhs, TacticInfo rhs)
		{
			return ((lhs) == (rhs) ? 1 : 0) == 0;
		}
	}
}
