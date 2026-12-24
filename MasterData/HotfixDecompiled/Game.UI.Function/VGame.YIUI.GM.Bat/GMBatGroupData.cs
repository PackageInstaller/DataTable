namespace VGame.YIUI.GM.Bat
{
	[Serializable]
	public class GMBatGroupData
	{
		public int Id;

		public string Name;

		public List<string> Cmds = new List<string>();

		public GMBatGroupData Clone()
		{
			int num = 3;
			GMBatGroupData gMBatGroupData4 = default;
			GMBatGroupData gMBatGroupData6 = default;
			GMBatGroupData gMBatGroupData = default;
			GMBatGroupData gMBatGroupData2 = default;
			List<string> cmds = default;
			while (true)
			{
				GMBatGroupData gMBatGroupData3;
				GMBatGroupData gMBatGroupData5;
				List<string> list;
				switch (num)
				{
				case 1:
					gMBatGroupData3 = gMBatGroupData4;
					gMBatGroupData5 = gMBatGroupData6;
					list = new List<string>();
					goto IL_007a;
				case 2:
					gMBatGroupData3 = gMBatGroupData4;
					gMBatGroupData5 = gMBatGroupData6;
					list = new List<string>(Cmds);
					goto IL_007a;
				case 0:
					{
						GMBatGroupData result = gMBatGroupData;
						gMBatGroupData2.Cmds = cmds;
						return result;
					}
					IL_007a:
					cmds = list;
					gMBatGroupData2 = gMBatGroupData5;
					gMBatGroupData = gMBatGroupData3;
					num = 0;
					continue;
				}
				GMBatGroupData gMBatGroupData7 = new GMBatGroupData
				{
					Id = Id,
					Name = Name
				};
				if (Cmds != null)
				{
					gMBatGroupData6 = gMBatGroupData7;
					gMBatGroupData4 = gMBatGroupData7;
					num = 2;
				}
				else
				{
					gMBatGroupData6 = gMBatGroupData7;
					gMBatGroupData4 = gMBatGroupData7;
					num = 1;
				}
			}
		}
	}
}
