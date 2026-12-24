namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationScript : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EScriptType __Type;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private int __Name;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private int __Desc;

		[fsSerializeAs("Visiable")]
		[LubanName("Visiable")]
		private int __Visiable;

		[fsSerializeAs("Order")]
		[LubanName("Order")]
		private int __Order;

		[fsSerializeAs("Duration")]
		[LubanName("Duration")]
		private int __Duration;

		[fsSerializeAs("Board")]
		[LubanName("Board")]
		private List<int> __Board;

		[fsSerializeAs("UnlockBoard")]
		[LubanName("UnlockBoard")]
		private List<int> __UnlockBoard;

		[fsSerializeAs("AllowChessCard")]
		[LubanName("AllowChessCard")]
		private List<int> __AllowChessCard;

		[fsSerializeAs("CostItemID")]
		[LubanName("CostItemID")]
		private int __CostItemID;

		[fsSerializeAs("PowerCost")]
		[LubanName("PowerCost")]
		private int __PowerCost;

		[fsSerializeAs("FlavorStoryText")]
		[LubanName("FlavorStoryText")]
		private int __FlavorStoryText;

		[fsSerializeAs("ScriptUnlockTaskList")]
		[LubanName("ScriptUnlockTaskList")]
		private List<ScriptUnlockTask> __ScriptUnlockTaskList;

		[fsSerializeAs("ScriptUnlockTaskID")]
		[LubanName("ScriptUnlockTaskID")]
		private int __ScriptUnlockTaskID;

		[fsSerializeAs("AchievementList")]
		[LubanName("AchievementList")]
		private List<int> __AchievementList;

		[fsSerializeAs("ScriptResultList")]
		[LubanName("ScriptResultList")]
		private List<ScriptResultCfg> __ScriptResultList;

		[fsSerializeAs("ScriptSettleWinImageList")]
		[LubanName("ScriptSettleWinImageList")]
		private List<StoryScriptSettleWinCfg> __ScriptSettleWinImageList;

		[fsSerializeAs("ScriptSettleLoseImage")]
		[LubanName("ScriptSettleLoseImage")]
		private string __ScriptSettleLoseImage;

		[fsSerializeAs("ScriptCardPic")]
		[LubanName("ScriptCardPic")]
		private string __ScriptCardPic;

		[fsSerializeAs("TeamPresetID")]
		[LubanName("TeamPresetID")]
		private int __TeamPresetID;

		[fsSerializeAs("GrandSlamDanceSameLeaderCnt")]
		[LubanName("GrandSlamDanceSameLeaderCnt")]
		private int __GrandSlamDanceSameLeaderCnt;

		[fsSerializeAs("GrandSlamDanceSameTeamCnt")]
		[LubanName("GrandSlamDanceSameTeamCnt")]
		private int __GrandSlamDanceSameTeamCnt;

		[fsSerializeAs("MemoryCardScriptID")]
		[LubanName("MemoryCardScriptID")]
		private List<int> __MemoryCardScriptID;

		[fsSerializeAs("MaxMemoryCardNum")]
		[LubanName("MaxMemoryCardNum")]
		private int __MaxMemoryCardNum;

		[fsSerializeAs("ScriptCommissionUnlockTaskList")]
		[LubanName("ScriptCommissionUnlockTaskList")]
		private List<ScriptUnlockTask> __ScriptCommissionUnlockTaskList;

		[fsSerializeAs("SelectInstanceBg")]
		[LubanName("SelectInstanceBg")]
		private string __SelectInstanceBg;

		[fsSerializeAs("CalendarBg")]
		[LubanName("CalendarBg")]
		private string __CalendarBg;

		[fsSerializeAs("PreviewBoard")]
		[LubanName("PreviewBoard")]
		private List<int> __PreviewBoard;

		public const int __ID__ = 373478006;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public EScriptType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public int Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public int Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public int Visiable
		{
			get
			{
				return __Visiable;
			}
			set
			{
				__Visiable = value;
			}
		}

		public int Order
		{
			get
			{
				return __Order;
			}
			set
			{
				__Order = value;
			}
		}

		public int Duration
		{
			get
			{
				return __Duration;
			}
			set
			{
				__Duration = value;
			}
		}

		public List<int> Board
		{
			get
			{
				return __Board;
			}
			set
			{
				__Board = value;
			}
		}

		public List<int> UnlockBoard
		{
			get
			{
				return __UnlockBoard;
			}
			set
			{
				__UnlockBoard = value;
			}
		}

		public List<int> AllowChessCard
		{
			get
			{
				return __AllowChessCard;
			}
			set
			{
				__AllowChessCard = value;
			}
		}

		public int CostItemID
		{
			get
			{
				return __CostItemID;
			}
			set
			{
				__CostItemID = value;
			}
		}

		public int PowerCost
		{
			get
			{
				return __PowerCost;
			}
			set
			{
				__PowerCost = value;
			}
		}

		public int FlavorStoryText
		{
			get
			{
				return __FlavorStoryText;
			}
			set
			{
				__FlavorStoryText = value;
			}
		}

		public List<ScriptUnlockTask> ScriptUnlockTaskList
		{
			get
			{
				return __ScriptUnlockTaskList;
			}
			set
			{
				__ScriptUnlockTaskList = value;
			}
		}

		public int ScriptUnlockTaskID
		{
			get
			{
				return __ScriptUnlockTaskID;
			}
			set
			{
				__ScriptUnlockTaskID = value;
			}
		}

		public List<int> AchievementList
		{
			get
			{
				return __AchievementList;
			}
			set
			{
				__AchievementList = value;
			}
		}

		public List<cfg.Achievement.CAchievement> AchievementList_Ref { get; private set; }

		public List<ScriptResultCfg> ScriptResultList
		{
			get
			{
				return __ScriptResultList;
			}
			set
			{
				__ScriptResultList = value;
			}
		}

		public List<StoryScriptSettleWinCfg> ScriptSettleWinImageList
		{
			get
			{
				return __ScriptSettleWinImageList;
			}
			set
			{
				__ScriptSettleWinImageList = value;
			}
		}

		public string ScriptSettleLoseImage
		{
			get
			{
				return __ScriptSettleLoseImage;
			}
			set
			{
				__ScriptSettleLoseImage = value;
			}
		}

		public string ScriptCardPic
		{
			get
			{
				return __ScriptCardPic;
			}
			set
			{
				__ScriptCardPic = value;
			}
		}

		public int TeamPresetID
		{
			get
			{
				return __TeamPresetID;
			}
			set
			{
				__TeamPresetID = value;
			}
		}

		public int GrandSlamDanceSameLeaderCnt
		{
			get
			{
				return __GrandSlamDanceSameLeaderCnt;
			}
			set
			{
				__GrandSlamDanceSameLeaderCnt = value;
			}
		}

		public int GrandSlamDanceSameTeamCnt
		{
			get
			{
				return __GrandSlamDanceSameTeamCnt;
			}
			set
			{
				__GrandSlamDanceSameTeamCnt = value;
			}
		}

		public List<int> MemoryCardScriptID
		{
			get
			{
				return __MemoryCardScriptID;
			}
			set
			{
				__MemoryCardScriptID = value;
			}
		}

		public int MaxMemoryCardNum
		{
			get
			{
				return __MaxMemoryCardNum;
			}
			set
			{
				__MaxMemoryCardNum = value;
			}
		}

		public List<ScriptUnlockTask> ScriptCommissionUnlockTaskList
		{
			get
			{
				return __ScriptCommissionUnlockTaskList;
			}
			set
			{
				__ScriptCommissionUnlockTaskList = value;
			}
		}

		public string SelectInstanceBg
		{
			get
			{
				return __SelectInstanceBg;
			}
			set
			{
				__SelectInstanceBg = value;
			}
		}

		public string CalendarBg
		{
			get
			{
				return __CalendarBg;
			}
			set
			{
				__CalendarBg = value;
			}
		}

		public List<int> PreviewBoard
		{
			get
			{
				return __PreviewBoard;
			}
			set
			{
				__PreviewBoard = value;
			}
		}

		public CCultivationScript(ByteBuf _buf)
		{
			int num = 11;
			int num16 = default;
			int num20 = default;
			int num17 = default;
			int num21 = default;
			int num8 = default;
			int num15 = default;
			int num13 = default;
			int num10 = default;
			int num14 = default;
			int num9 = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int num12 = default;
			int num19 = default;
			int num7 = default;
			int num6 = default;
			int num18 = default;
			int num11 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
				{
					int item7 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).AchievementList.Add(item7);
					num16 += 1;
					goto IL_044c;
				}
				case 4:
				{
					int item8 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).Board.Add(item8);
					num20 = ExprUtility.Add((num20), (1));
					goto IL_0170;
				}
				case 13:
					((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID = (((ByteBuf)(_buf)).ReadInt());
					num17 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).AchievementList = (List<int>)(new List<int>(num17));
					num16 = 0;
					goto IL_044c;
				default:
					base..ctor();
					((cfg.Cultivation.CCultivationScript)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Type = (cfg.Cultivation.EScriptType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Name = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Desc = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Visiable = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Duration = (((ByteBuf)(_buf)).ReadInt());
					num21 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).Board = (List<int>)(new List<int>(num21));
					num20 = 0;
					goto IL_0170;
				case 7:
					num = ((num8 < num15) ? 18 : 13);
					break;
				case 20:
					((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationScript)(this)).TeamPresetID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt = (((ByteBuf)(_buf)).ReadInt());
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).MemoryCardScriptID = (List<int>)(new List<int>(num13));
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bf;
				case 14:
					((cfg.Cultivation.CCultivationScript)(this)).SelectInstanceBg = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationScript)(this)).CalendarBg = (string)(((ByteBuf)(_buf)).ReadString());
					num14 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).PreviewBoard = (List<int>)(new List<int>(num14));
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_067c;
				case 18:
				{
					ScriptUnlockTask item2 = cfg.Cultivation.ScriptUnlockTask.DeserializeScriptUnlockTask((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList.Add(item2);
					num8 += 1;
					goto IL_0849;
				}
				case 24:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).AllowChessCard.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0164;
				}
				case 8:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList = (List<cfg.Cultivation.ScriptResultCfg>)(new List<ScriptResultCfg>(num4));
					num5 = 0;
					goto IL_0280;
				case 23:
				{
					int item10 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).UnlockBoard.Add(item10);
					num12 = ExprUtility.Add((num12), (1));
					goto IL_03c6;
				}
				case 0:
				{
					ScriptUnlockTask item9 = cfg.Cultivation.ScriptUnlockTask.DeserializeScriptUnlockTask((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList.Add(item9);
					num19 += 1;
					goto IL_0274;
				}
				case 10:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList = (List<cfg.Cultivation.StoryScriptSettleWinCfg>)(new List<StoryScriptSettleWinCfg>(num7));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0709;
				case 1:
					num = ((num19 < num18) ? 0 : 14);
					break;
				case 5:
					if (num9 >= num14)
					{
						return;
					}
					num = 16;
					break;
				case 25:
					num = ((num12 < num11) ? 23 : 19);
					break;
				case 3:
					num = ((num20 < num21) ? 4 : 17);
					break;
				case 15:
					((cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum = (((ByteBuf)(_buf)).ReadInt());
					num18 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList = (List<cfg.Cultivation.ScriptUnlockTask>)(new List<ScriptUnlockTask>(num18));
					num19 = 0;
					goto IL_0274;
				case 27:
					num = ((num16 < num17) ? 28 : 8);
					break;
				case 21:
				{
					StoryScriptSettleWinCfg item6 = cfg.Cultivation.StoryScriptSettleWinCfg.DeserializeStoryScriptSettleWinCfg((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList.Add(item6);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_0709;
				}
				case 22:
				{
					ScriptResultCfg item5 = cfg.Cultivation.ScriptResultCfg.DeserializeScriptResultCfg((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList.Add(item5);
					num5 += 1;
					goto IL_0280;
				}
				case 19:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).AllowChessCard = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_0164;
				case 29:
					((cfg.Cultivation.CCultivationScript)(this)).CostItemID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).PowerCost = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText = (((ByteBuf)(_buf)).ReadInt());
					num15 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList = (List<cfg.Cultivation.ScriptUnlockTask>)(new List<ScriptUnlockTask>(num15));
					num8 = 0;
					goto IL_0849;
				case 12:
					num = ((num10 >= num13) ? 15 : 9);
					break;
				case 17:
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).UnlockBoard = (List<int>)(new List<int>(num11));
					num12 = 0;
					goto IL_03c6;
				case 9:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).MemoryCardScriptID.Add(item4);
					num10 += 1;
					goto IL_00bf;
				}
				case 16:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).PreviewBoard.Add(item3);
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_067c;
				}
				case 26:
					num = ((num5 < num4) ? 22 : 10);
					break;
				case 6:
					num = ((num6 >= num7) ? 20 : 21);
					break;
				case 2:
					{
						num = ((num2 < num3) ? 24 : 29);
						break;
					}
					IL_0280:
					num = 26;
					break;
					IL_0164:
					num = 2;
					break;
					IL_0849:
					num = 7;
					break;
					IL_067c:
					num = 5;
					break;
					IL_00bf:
					num = 12;
					break;
					IL_044c:
					num = 27;
					break;
					IL_0170:
					num = 3;
					break;
					IL_0709:
					num = 6;
					break;
					IL_0274:
					num = 1;
					break;
					IL_03c6:
					num = 25;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 7;
			int num11 = default;
			int num10 = default;
			int num13 = default;
			int num12 = default;
			int num3 = default;
			int num2 = default;
			int num20 = default;
			int num16 = default;
			int num17 = default;
			int num6 = default;
			int num7 = default;
			int num21 = default;
			int num8 = default;
			int num15 = default;
			int num14 = default;
			int num9 = default;
			int num18 = default;
			int num19 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationScript)(this)).TeamPresetID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt = (((ByteBuf)(_buf)).ReadInt());
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).MemoryCardScriptID = (List<int>)(new List<int>(num11));
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_074b;
				case 0:
					num = ((num13 >= num12) ? 22 : 23);
					break;
				case 2:
					num12 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).UnlockBoard = (List<int>)(new List<int>(num12));
					num13 = 0;
					goto IL_0250;
				case 15:
					if (num3 < num2)
					{
						num = 18;
						break;
					}
					return;
				case 25:
				{
					int item9 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).AchievementList.Add(item9);
					num20 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0204;
				}
				case 27:
					num = ((num16 < num17) ? 11 : 26);
					break;
				case 5:
					num = ((num10 < num11) ? 9 : 17);
					break;
				case 1:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList = (List<cfg.Cultivation.ScriptResultCfg>)(new List<ScriptResultCfg>(num6));
					num7 = 0;
					goto IL_0556;
				case 13:
					((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID = (((ByteBuf)(_buf)).ReadInt());
					num21 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).AchievementList = (List<int>)(new List<int>(num21));
					num20 = 0;
					goto IL_0204;
				case 21:
				{
					int item10 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).AllowChessCard.Add(item10);
					num8 = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_06c3;
				}
				case 20:
					((cfg.Cultivation.CCultivationScript)(this)).CostItemID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).PowerCost = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText = (((ByteBuf)(_buf)).ReadInt());
					num15 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList = (List<cfg.Cultivation.ScriptUnlockTask>)(new List<ScriptUnlockTask>(num15));
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07b0;
				case 17:
					((cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum = (((ByteBuf)(_buf)).ReadInt());
					num17 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList = (List<cfg.Cultivation.ScriptUnlockTask>)(new List<ScriptUnlockTask>(num17));
					num16 = 0;
					goto IL_03de;
				case 22:
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).AllowChessCard = (List<int>)(new List<int>(num9));
					num8 = 0;
					goto IL_06c3;
				case 19:
					num = ((num18 < num19) ? 4 : 2);
					break;
				case 10:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList = (List<cfg.Cultivation.StoryScriptSettleWinCfg>)(new List<StoryScriptSettleWinCfg>(num5));
					num4 = 0;
					goto IL_01be;
				case 14:
					num = ((num20 < num21) ? 25 : 1);
					break;
				case 11:
				{
					ScriptUnlockTask item8 = cfg.Cultivation.ScriptUnlockTask.DeserializeScriptUnlockTask((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList.Add(item8);
					num16 += 1;
					goto IL_03de;
				}
				case 16:
				{
					ScriptUnlockTask item7 = cfg.Cultivation.ScriptUnlockTask.DeserializeScriptUnlockTask((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList.Add(item7);
					num14 += 1;
					goto IL_07b0;
				}
				case 9:
				{
					int item6 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).MemoryCardScriptID.Add(item6);
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_074b;
				}
				default:
					((cfg.Cultivation.CCultivationScript)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Type = (cfg.Cultivation.EScriptType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Name = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Desc = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Visiable = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationScript)(this)).Duration = (((ByteBuf)(_buf)).ReadInt());
					num19 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScript)(this)).Board = (List<int>)(new List<int>(num19));
					num18 = 0;
					goto IL_084c;
				case 3:
				{
					StoryScriptSettleWinCfg item5 = cfg.Cultivation.StoryScriptSettleWinCfg.DeserializeStoryScriptSettleWinCfg((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList.Add(item5);
					num4 += 1;
					goto IL_01be;
				}
				case 4:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).Board.Add(item4);
					num18 += 1;
					goto IL_084c;
				}
				case 18:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).PreviewBoard.Add(item3);
					num3 += 1;
					goto IL_073f;
				}
				case 29:
					num = ((num7 < num6) ? 6 : 10);
					break;
				case 8:
					num = ((num14 >= num15) ? 13 : 16);
					break;
				case 6:
				{
					ScriptResultCfg item2 = cfg.Cultivation.ScriptResultCfg.DeserializeScriptResultCfg((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList.Add(item2);
					num7 += 1;
					goto IL_0556;
				}
				case 23:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationScript)(this)).UnlockBoard.Add(item);
					num13 += 1;
					goto IL_0250;
				}
				case 12:
					num = ((num8 < num9) ? 21 : 20);
					break;
				case 28:
					num = ((num4 < num5) ? 3 : 24);
					break;
				case 26:
					{
						((cfg.Cultivation.CCultivationScript)(this)).SelectInstanceBg = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Cultivation.CCultivationScript)(this)).CalendarBg = (string)(((ByteBuf)(_buf)).ReadString());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.Cultivation.CCultivationScript)(this)).PreviewBoard = (List<int>)(new List<int>(num2));
						num3 = 0;
						goto IL_073f;
					}
					IL_0556:
					num = 29;
					break;
					IL_0250:
					num = 0;
					break;
					IL_073f:
					num = 15;
					break;
					IL_084c:
					num = 19;
					break;
					IL_0204:
					num = 14;
					break;
					IL_01be:
					num = 28;
					break;
					IL_074b:
					num = 5;
					break;
					IL_03de:
					num = 27;
					break;
					IL_07b0:
					num = 8;
					break;
					IL_06c3:
					num = 12;
					break;
				}
			}
		}

		public static CCultivationScript DeserializeCCultivationScript(ByteBuf _buf)
		{
			return new CCultivationScript(_buf);
		}

		public override int GetTypeId()
		{
			return 373478006;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ScriptUnlockTask>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList.GetEnumerator();
				try
				{
					ScriptUnlockTask scriptUnlockTask = default;
					while (true)
					{
						IL_0066:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							default:
							{
								ScriptUnlockTask current = enumerator.Current;
								if (current == null)
								{
									scriptUnlockTask = current;
									num = 2;
								}
								else
								{
									scriptUnlockTask = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0037;
								}
								num = 3;
								continue;
							}
							goto IL_0066;
							continue;
							end_IL_0037:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					cfg.Achievement.TbAchievement tbAchievement = (cfg.Achievement.TbAchievement)_tables["Achievement.TbAchievement"];
					((cfg.Cultivation.CCultivationScript)(this)).AchievementList_Ref = (List<cfg.Achievement.CAchievement>)(new List<cfg.Achievement.CAchievement>());
					List<int>.Enumerator enumerator2 = ((cfg.Cultivation.CCultivationScript)(this)).AchievementList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0144:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_012a;
								}
								int current2 = enumerator2.Current;
								((cfg.Cultivation.CCultivationScript)(this)).AchievementList_Ref.Add(((cfg.Achievement.TbAchievement)(tbAchievement)).GetOrDefault((current2)));
								goto IL_0144;
								continue;
								end_IL_012a:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						List<ScriptResultCfg>.Enumerator enumerator3 = ((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList.GetEnumerator();
						try
						{
							ScriptResultCfg scriptResultCfg = default;
							while (true)
							{
								IL_020f:
								int num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										((cfg.Cultivation.ScriptResultCfg)(scriptResultCfg)).Resolve((Dictionary<string, object>)(_tables));
										break;
									case 1:
										break;
									case 2:
										if (!enumerator3.MoveNext())
										{
											goto end_IL_01e5;
										}
										num = 3;
										continue;
									default:
									{
										ScriptResultCfg current3 = enumerator3.Current;
										if (current3 == null)
										{
											scriptResultCfg = current3;
											num = 1;
										}
										else
										{
											scriptResultCfg = current3;
											num = 0;
										}
										continue;
									}
									}
									goto IL_020f;
									continue;
									end_IL_01e5:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							List<StoryScriptSettleWinCfg>.Enumerator enumerator4 = ((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList.GetEnumerator();
							try
							{
								StoryScriptSettleWinCfg storyScriptSettleWinCfg = default;
								while (true)
								{
									IL_0302:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										default:
										{
											StoryScriptSettleWinCfg current4 = enumerator4.Current;
											if (current4 == null)
											{
												storyScriptSettleWinCfg = current4;
												num = 1;
											}
											else
											{
												storyScriptSettleWinCfg = current4;
												num = 3;
											}
											continue;
										}
										case 3:
											((cfg.Cultivation.StoryScriptSettleWinCfg)(storyScriptSettleWinCfg)).Resolve((Dictionary<string, object>)(_tables));
											break;
										case 0:
											if (enumerator4.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_02b8;
										case 1:
											break;
										}
										goto IL_0302;
										continue;
										end_IL_02b8:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							switch (0)
							{
							default:
								enumerator = ((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList.GetEnumerator();
								try
								{
									ScriptUnlockTask scriptUnlockTask2 = default;
									while (true)
									{
										int num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 1;
												continue;
											case 2:
												((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask2)).Resolve((Dictionary<string, object>)(_tables));
												break;
											case 3:
												break;
											default:
											{
												ScriptUnlockTask current5 = enumerator.Current;
												if (current5 == null)
												{
													scriptUnlockTask2 = current5;
													num = 3;
												}
												else
												{
													scriptUnlockTask2 = current5;
													num = 2;
												}
												continue;
											}
											}
											break;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
						}
						}
					}
					}
				}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<ScriptUnlockTask>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList.GetEnumerator();
				try
				{
					ScriptUnlockTask scriptUnlockTask = default;
					while (true)
					{
						IL_006d:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ScriptUnlockTask current = enumerator.Current;
								if (current == null)
								{
									scriptUnlockTask = current;
									num = 1;
								}
								else
								{
									scriptUnlockTask = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							}
							goto IL_006d;
							continue;
							end_IL_0033:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					List<ScriptResultCfg>.Enumerator enumerator2 = ((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList.GetEnumerator();
					try
					{
						ScriptResultCfg scriptResultCfg = default;
						while (true)
						{
							IL_011c:
							int num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_00f9;
									}
									num = 3;
									continue;
								case 1:
									break;
								case 0:
									((cfg.Cultivation.ScriptResultCfg)(scriptResultCfg)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									ScriptResultCfg current2 = enumerator2.Current;
									if (current2 == null)
									{
										scriptResultCfg = current2;
										num = 1;
									}
									else
									{
										scriptResultCfg = current2;
										num = 0;
									}
									continue;
								}
								}
								goto IL_011c;
								continue;
								end_IL_00f9:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						List<StoryScriptSettleWinCfg>.Enumerator enumerator3 = ((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList.GetEnumerator();
						try
						{
							StoryScriptSettleWinCfg storyScriptSettleWinCfg = default;
							while (true)
							{
								IL_01f1:
								int num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (enumerator3.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01bf;
									case 2:
										break;
									case 1:
										((cfg.Cultivation.StoryScriptSettleWinCfg)(storyScriptSettleWinCfg)).TranslateText((Func<string, string, string>)(translator));
										break;
									default:
									{
										StoryScriptSettleWinCfg current3 = enumerator3.Current;
										if (current3 == null)
										{
											storyScriptSettleWinCfg = current3;
											num = 2;
										}
										else
										{
											storyScriptSettleWinCfg = current3;
											num = 1;
										}
										continue;
									}
									}
									goto IL_01f1;
									continue;
									end_IL_01bf:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
							enumerator = ((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList.GetEnumerator();
							try
							{
								ScriptUnlockTask scriptUnlockTask2 = default;
								while (true)
								{
									int num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											return;
										case 0:
											break;
										case 3:
											((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask2)).TranslateText((Func<string, string, string>)(translator));
											break;
										default:
										{
											ScriptUnlockTask current4 = enumerator.Current;
											if (current4 == null)
											{
												scriptUnlockTask2 = current4;
												num = 0;
											}
											else
											{
												scriptUnlockTask2 = current4;
												num = 3;
											}
											continue;
										}
										}
										break;
									}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
					}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[0x7D30D9B4 ^ 2100353423];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.CCultivationScript)(this)).ID.ToString();
			array[2] = ",Type:";
			array[3] = ((cfg.Cultivation.CCultivationScript)(this)).Type.ToString();
			array[4] = ",Name:";
			array[5] = ((cfg.Cultivation.CCultivationScript)(this)).Name.ToString();
			array[6] = ",Desc:";
			array[7] = ((cfg.Cultivation.CCultivationScript)(this)).Desc.ToString();
			array[8] = ",Visiable:";
			array[9] = ((cfg.Cultivation.CCultivationScript)(this)).Visiable.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Order:";
			array[11] = ((cfg.Cultivation.CCultivationScript)(this)).Order.ToString();
			array[12] = ",Duration:";
			array[13] = ((cfg.Cultivation.CCultivationScript)(this)).Duration.ToString();
			array[14] = ",Board:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationScript)(this)).Board));
			array[16] = ",UnlockBoard:";
			array[17] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationScript)(this)).UnlockBoard));
			array[18] = ",AllowChessCard:";
			array[19] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationScript)(this)).AllowChessCard));
			array[20] = ",CostItemID:";
			array[21] = ((cfg.Cultivation.CCultivationScript)(this)).CostItemID.ToString();
			array[22] = ",PowerCost:";
			array[23] = ((cfg.Cultivation.CCultivationScript)(this)).PowerCost.ToString();
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",FlavorStoryText:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((cfg.Cultivation.CCultivationScript)(this)).FlavorStoryText.ToString();
			array[ExprUtility.Add((2138361805), (-2138361779))] = ",ScriptUnlockTaskList:";
			array[0x663CB294 ^ 1715253903] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.ScriptUnlockTask>)(((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskList));
			array[28] = ",ScriptUnlockTaskID:";
			array[ExprUtility.Xor((886044102), (886044123))] = ((cfg.Cultivation.CCultivationScript)(this)).ScriptUnlockTaskID.ToString();
			array[0x23965891 ^ 597055631] = ",AchievementList:";
			array[ExprUtility.Add((-883016648), (883016679))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationScript)(this)).AchievementList));
			array[32] = ",ScriptResultList:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.ScriptResultCfg>)(((cfg.Cultivation.CCultivationScript)(this)).ScriptResultList));
			array[34] = ",ScriptSettleWinImageList:";
			array[35] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StoryScriptSettleWinCfg>)(((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleWinImageList));
			array[36] = ",ScriptSettleLoseImage:";
			array[37] = ((cfg.Cultivation.CCultivationScript)(this)).ScriptSettleLoseImage;
			array[38] = ",ScriptCardPic:";
			array[39] = ((cfg.Cultivation.CCultivationScript)(this)).ScriptCardPic;
			array[ExprUtility.Add((878968331), (-878968291))] = ",TeamPresetID:";
			array[ExprUtility.Add((589979090), (-589979049))] = ((cfg.Cultivation.CCultivationScript)(this)).TeamPresetID.ToString();
			array[42] = ",GrandSlamDanceSameLeaderCnt:";
			array[43] = ((cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameLeaderCnt.ToString();
			array[44] = ",GrandSlamDanceSameTeamCnt:";
			array[ExprUtility.Multiply((-2142949513), (1299177083))] = ((cfg.Cultivation.CCultivationScript)(this)).GrandSlamDanceSameTeamCnt.ToString();
			array[46] = ",MemoryCardScriptID:";
			array[47] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationScript)(this)).MemoryCardScriptID));
			array[2107430259 ^ 0x7D9CD543] = ",MaxMemoryCardNum:";
			array[ExprUtility.Multiply((1701099547), (-457783901))] = ((cfg.Cultivation.CCultivationScript)(this)).MaxMemoryCardNum.ToString();
			array[50] = ",ScriptCommissionUnlockTaskList:";
			array[51] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.ScriptUnlockTask>)(((cfg.Cultivation.CCultivationScript)(this)).ScriptCommissionUnlockTaskList));
			array[52] = ",SelectInstanceBg:";
			array[53] = ((cfg.Cultivation.CCultivationScript)(this)).SelectInstanceBg;
			array[54] = ",CalendarBg:";
			array[55] = ((cfg.Cultivation.CCultivationScript)(this)).CalendarBg;
			array[56] = ",PreviewBoard:";
			array[57] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationScript)(this)).PreviewBoard));
			array[58] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CCultivationScript)(this)).Name.ToString();
		}
	}
}
