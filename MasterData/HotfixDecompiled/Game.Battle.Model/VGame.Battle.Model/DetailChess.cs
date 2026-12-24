namespace VGame.Battle.Model
{
	public class DetailChess : Entity, IAwake<ChessBoardData>, IDestroy, IUniAgent
	{
		public Vector2_Int pos;

		public ChessSaveInfo ChessInfo;

		public bool bBuff;

		public List<int> buffCheckedList = new List<int>();

		public int star;

		public ulong appliedPlacementEffects;

		public Vector2_Int size;

		public int idx;

		public FP NumMultiple = (FP)(1);

		public BattleBuildConf curBattleConf;

		public BattleCharacterConf curCharacterData;

		public int ChessID => ChessInfo.id;

		public int Level => ChessInfo.level;

		public ChessSaveInfo Info => ChessInfo;

		public bool BBuff => bBuff;

		public cfg.Board.ECellType type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				DetailChess detailChess = default;
				int num2 = default;
				while (true)
				{
					DetailChess detailChess2;
					int num3;
					switch (num)
					{
					case 1:
						detailChess2 = detailChess;
						num3 = TraceRt.WI((num2), (47058744));
						goto IL_004a;
					default:
						detailChess2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							detailChess = detailChess2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 2:
						{
							detailChess.<type>k__BackingField = (cfg.Board.ECellType)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						detailChess = detailChess2;
						num = 2;
						break;
					}
				}
			}
		}

		protected override string ViewName
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_0038;
				IL_0038:
				num = 4;
				goto IL_000b;
				IL_000b:
				object obj3 = default;
				cfg.Board.CChess cChess2 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj4;
					object obj5;
					switch (num)
					{
					case 2:
						obj4 = obj3;
						obj5 = null;
						goto IL_00bc;
					case 3:
						obj4 = obj3;
						obj5 = ((cfg.Board.CChess)(cChess2)).Name;
						goto IL_00bc;
					case 4:
					{
						cfg.Board.CChess cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(this)).ChessID));
						if (cChess == null)
						{
							cChess2 = cChess;
							obj3 = "DetailChess-";
							num = 2;
						}
						else
						{
							cChess2 = cChess;
							obj3 = "DetailChess-";
							num = 3;
						}
						continue;
					}
					case 1:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)("("), (((DetailChess)(this)).ChessID), (string)("-"), (((Entity)(this)).Id), (string)(")"));
						}
						IL_00bc:
						obj2 = obj5;
						obj = obj4;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((12448167));
				goto IL_0038;
			}
		}

		public bool Pause { get; }

		public bool EditorPause
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				DetailChess detailChess = default;
				while (true)
				{
					DetailChess detailChess2;
					int num3;
					switch (num)
					{
					default:
						detailChess2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							detailChess = detailChess2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 2:
						detailChess2 = detailChess;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-831059921), (-609669100))));
						goto IL_0059;
					case 0:
						{
							detailChess.<EditorPause>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						detailChess = detailChess2;
						num = 0;
						break;
					}
				}
			}
		}

		public int logic
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				DetailChess detailChess = default;
				int num2 = default;
				while (true)
				{
					DetailChess detailChess2;
					int num3;
					switch (num)
					{
					case 0:
						detailChess2 = detailChess;
						num3 = TraceRt.WI((num2), (131687036));
						goto IL_0050;
					default:
						detailChess2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							detailChess = detailChess2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							detailChess.<logic>k__BackingField = num2;
							return;
						}
						IL_0050:
						num2 = num3;
						detailChess = detailChess2;
						num = 2;
						break;
					}
				}
			}
		}

		public int willpower
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				DetailChess detailChess = default;
				while (true)
				{
					DetailChess detailChess2;
					int num3;
					switch (num)
					{
					default:
						detailChess2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							detailChess = detailChess2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						detailChess2 = detailChess;
						num3 = TraceRt.WI((num2), (174641612));
						goto IL_004a;
					case 1:
						{
							detailChess.<willpower>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						detailChess = detailChess2;
						num = 1;
						break;
					}
				}
			}
		}

		public int perception
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				DetailChess detailChess = default;
				int num2 = default;
				while (true)
				{
					DetailChess detailChess2;
					int num3;
					switch (num)
					{
					case 1:
						detailChess2 = detailChess;
						num3 = TraceRt.WI((num2), (417690451));
						goto IL_004a;
					default:
						detailChess2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							detailChess = detailChess2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 0:
						{
							detailChess.<perception>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						detailChess = detailChess2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
