namespace VGame.Battle.Model
{
	[OutsideBattleWorld]
	public class DetailBoard : Entity, IAwake, IDestroy, IUniAgent
	{
		public int boardID;

		public int boardSkillID;

		public Vector2_Int size;

		public List<RowData> Data = new List<RowData>();

		public List<DetailChess> ChessData = new List<DetailChess>();

		public List<DetailChess> BacukUpCharacter = new List<DetailChess>();

		public Dictionary<DetailChess, List<DetailChess>> ChessLinkDic = new Dictionary<DetailChess, List<DetailChess>>();

		public Dictionary<DetailChess, List<DetailChess>> ChessAroundDic = new Dictionary<DetailChess, List<DetailChess>>();

		public Dictionary<DetailChess, List<DetailChess>> ChessSlashDic = new Dictionary<DetailChess, List<DetailChess>>();

		public List<Vector2_Int> ReleaseList = new List<Vector2_Int>();

		public BuffComponent buffComp;

		public BattleBuildConf curData;

		public TeamExtraBuildData extraBuildData;

		protected override string ViewName
		{
			get
			{
				int num = 1;
				object obj3 = default;
				int num7 = default;
				long num6 = default;
				string empty = default;
				object obj = default;
				int num2 = default;
				long num3 = default;
				object obj2 = default;
				while (true)
				{
					object obj4;
					int num9;
					long num8;
					string text;
					switch (num)
					{
					default:
						num = ((curData == null) ? 3 : 4);
						break;
					case 5:
						obj4 = obj3;
						num9 = num7;
						num8 = num6;
						text = empty;
						goto IL_00c5;
					case 3:
						return ZString.Format((string)("DetailBoard({0}-{1})"), (boardSkillID), (((Entity)(this)).Id));
					case 2:
						obj4 = obj3;
						num9 = num7;
						num8 = num6;
						text = "";
						goto IL_00c5;
					case 4:
					{
						empty = string.Empty;
						int num4 = boardSkillID;
						long num5 = ((Entity)(this)).Id;
						if (!string.IsNullOrEmpty(empty))
						{
							num6 = num5;
							num7 = num4;
							obj3 = "DetailBoard({0}-{1}){2}";
							num = 5;
						}
						else
						{
							num6 = num5;
							num7 = num4;
							obj3 = "DetailBoard({0}-{1}){2}";
							num = 2;
						}
						break;
					}
					case 0:
						{
							return ZString.Format((string)(obj), (num2), (num3), (string)(obj2));
						}
						IL_00c5:
						obj2 = text;
						num3 = num8;
						num2 = num9;
						obj = obj4;
						num = 0;
						break;
					}
				}
			}
		}

		public bool Pause { get; }

		public bool EditorPause
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				DetailBoard detailBoard = default;
				while (true)
				{
					DetailBoard detailBoard2;
					int num3;
					switch (num)
					{
					default:
						detailBoard2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							detailBoard = detailBoard2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						detailBoard2 = detailBoard;
						num3 = TraceRt.WI((num2), (527122857));
						goto IL_0050;
					case 1:
						{
							detailBoard.<EditorPause>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						detailBoard = detailBoard2;
						num = 1;
						break;
					}
				}
			}
		}
	}
}
