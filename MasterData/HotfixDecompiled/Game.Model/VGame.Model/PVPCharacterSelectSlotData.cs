namespace VGame.Model
{
	public class PVPCharacterSelectSlotData
	{
		public int IpId;

		public int VtypeId;

		public int StyleId;

		public List<int> InitialCardIds;

		public bool IsFilled
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return VtypeId > 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((IpId <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
				}
			}
		}

		public void Clear()
		{
			int num = 0;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					list.Clear();
					return;
				}
				IpId = ExprUtility.Multiply((-1691519837), (0));
				VtypeId = ExprUtility.Multiply((-1691519837), (0));
				StyleId = ExprUtility.Multiply((-1691519837), (0));
				List<int> initialCardIds = InitialCardIds;
				if (initialCardIds == null)
				{
					list = initialCardIds;
					num = 2;
				}
				else
				{
					list = initialCardIds;
					num = 1;
				}
			}
		}
	}
}
