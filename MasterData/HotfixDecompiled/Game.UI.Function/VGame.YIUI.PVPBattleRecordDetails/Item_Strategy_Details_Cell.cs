namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_Strategy_Details_Cell : Item_Strategy_Details_CellBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetData>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StrategyDetailsCellData data;

			public Item_Strategy_Details_Cell <>4__this;

			private List<StrategyBuffData> <enemyBuffs>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Strategy_Details_Cell item_Strategy_Details_Cell = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 11);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					ref <SetData>d__7 reference2 = default;
					PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection = default;
					Item_Strategy_Details_Cell item_Strategy_Details_Cell3 = default;
					PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection3 = default;
					List<StrategyBuffData> list = default;
					PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection4 = default;
					object obj2 = default;
					ref <SetData>d__7 reference3 = default;
					object obj4 = default;
					PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection2 = default;
					Item_Strategy_Details_Cell item_Strategy_Details_Cell4 = default;
					int num4 = default;
					while (true)
					{
						ref <SetData>d__7 reference;
						object obj3;
						Item_Strategy_Details_Cell item_Strategy_Details_Cell2;
						int num3;
						object obj;
						switch (num2)
						{
						case 27:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							goto case 1;
						case 20:
							num2 = ((data != null) ? 12 : 15);
							continue;
						case 7:
							reference = ref reference2;
							obj3 = data.Enemy.Buffs;
							goto IL_06a0;
						case 3:
						{
							PooledUIElementCollection<Item_Strategy_buff> mineBuffs2 = item_Strategy_Details_Cell._mineBuffs;
							if (mineBuffs2 == null)
							{
								pooledUIElementCollection = mineBuffs2;
								num2 = 1;
							}
							else
							{
								pooledUIElementCollection = mineBuffs2;
								num2 = 8;
							}
							continue;
						}
						case 6:
							item_Strategy_Details_Cell2 = item_Strategy_Details_Cell3;
							num3 = 0;
							goto IL_0666;
						case 14:
							break;
						case 21:
						{
							PooledUIElementCollection<Item_Strategy_buff> enemyBuffs2 = item_Strategy_Details_Cell._enemyBuffs;
							if (enemyBuffs2 == null)
							{
								pooledUIElementCollection3 = enemyBuffs2;
								num2 = 14;
							}
							else
							{
								pooledUIElementCollection3 = enemyBuffs2;
								num2 = 9;
							}
							continue;
						}
						case 16:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<StrategyBuffData>)(list), (PooledUIElementCollection<Item_Strategy_buff>)(item_Strategy_Details_Cell._mineBuffs), (Action<StrategyBuffData, Item_Strategy_buff, int>)(new Action<StrategyBuffData, Item_Strategy_buff, int>(item_Strategy_Details_Cell.SetMineBuff)), (RectTransform)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComSlot_BuffListYIUIMatchUIElementSlot_1.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_0186;
						case 1:
							num2 = 22;
							continue;
						case 22:
							num2 = ((<enemyBuffs>5__2 == null) ? 21 : 10);
							continue;
						case 29:
							obj = data.Mine.Buffs;
							goto IL_0676;
						case 26:
							((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection4)).Clear();
							goto case 2;
						case 13:
							list = (List<StrategyBuffData>)obj2;
							if (data.Enemy == null)
							{
								reference2 = ref this;
								num2 = 5;
							}
							else
							{
								reference2 = ref this;
								num2 = 7;
							}
							continue;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0186;
						case 15:
						{
							((TMP_Text)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComTxt_RoundTextMeshProUGUI)).text = (string)(string.Empty);
							Item_Strategy_Details_Cell.SetTeam((StrategyTeamData)(null), (TextMeshProUGUI)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComTxt_NameTextMeshProUGUI), (Image)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComImg_StrategyImage));
							Item_Strategy_Details_Cell.SetTeam((StrategyTeamData)(null), (TextMeshProUGUI)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComTxt_NameTextMeshProUGUI_1), (Image)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComImg_StrategyImage_1));
							((Item_Strategy_Details_Cell)(item_Strategy_Details_Cell)).SetCenter((string)(string.Empty), (string)(string.Empty));
							((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).ApplyStateWinSide((Item_Strategy_Details_CellBase.EWinSide)(0));
							PooledUIElementCollection<Item_Strategy_buff> mineBuffs = item_Strategy_Details_Cell._mineBuffs;
							if (mineBuffs == null)
							{
								pooledUIElementCollection4 = mineBuffs;
								num2 = 2;
							}
							else
							{
								pooledUIElementCollection4 = mineBuffs;
								num2 = 26;
							}
							continue;
						}
						case 9:
							((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection3)).Clear();
							break;
						case 31:
							reference3.<enemyBuffs>5__2 = (List<StrategyBuffData>)obj4;
							num2 = ((list == null) ? 3 : 16);
							continue;
						case 2:
							num2 = 30;
							continue;
						case 30:
						{
							PooledUIElementCollection<Item_Strategy_buff> enemyBuffs = item_Strategy_Details_Cell._enemyBuffs;
							if (enemyBuffs == null)
							{
								pooledUIElementCollection2 = enemyBuffs;
								num2 = 17;
							}
							else
							{
								pooledUIElementCollection2 = enemyBuffs;
								num2 = 25;
							}
							continue;
						}
						case 0:
							((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell4)).ApplyStateWinSide((Item_Strategy_Details_CellBase.EWinSide)(num4));
							if (data.Mine == null)
							{
								obj = null;
								goto IL_0676;
							}
							num2 = 29;
							continue;
						case 12:
							((TMP_Text)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComTxt_RoundTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((302110), (((byte)(0))) != 0)), (data.Round)));
							Item_Strategy_Details_Cell.SetTeam((StrategyTeamData)(data.Mine), (TextMeshProUGUI)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComTxt_NameTextMeshProUGUI), (Image)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComImg_StrategyImage));
							Item_Strategy_Details_Cell.SetTeam((StrategyTeamData)(data.Enemy), (TextMeshProUGUI)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComTxt_NameTextMeshProUGUI_1), (Image)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComImg_StrategyImage_1));
							((Item_Strategy_Details_Cell)(item_Strategy_Details_Cell)).SetCenter((string)(data.CenterName), (string)(data.CenterIcon));
							if (!data.MineWin)
							{
								item_Strategy_Details_Cell3 = item_Strategy_Details_Cell;
								num2 = 19;
							}
							else
							{
								item_Strategy_Details_Cell3 = item_Strategy_Details_Cell;
								num2 = 6;
							}
							continue;
						case 28:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<StrategyBuffData>)(<enemyBuffs>5__2), (PooledUIElementCollection<Item_Strategy_buff>)(item_Strategy_Details_Cell._enemyBuffs), (Action<StrategyBuffData, Item_Strategy_buff, int>)(new Action<StrategyBuffData, Item_Strategy_buff, int>(item_Strategy_Details_Cell.SetEnemyBuff)), (RectTransform)(((Item_Strategy_Details_CellBase)(item_Strategy_Details_Cell)).u_ComSlot_BuffListYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 27;
								continue;
							}
							goto IL_0138;
						case 19:
							item_Strategy_Details_Cell2 = item_Strategy_Details_Cell3;
							num3 = 1;
							goto IL_0666;
						case 18:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0138;
						case 5:
							reference = ref reference2;
							obj3 = null;
							goto IL_06a0;
						case 25:
							((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection2)).Clear();
							break;
						case 8:
							((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection)).Clear();
							goto case 1;
						default:
							num2 = ((num == (1)) ? 18 : 20);
							continue;
						case 17:
							break;
						case 24:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0676:
							obj2 = obj;
							num2 = 13;
							continue;
							IL_0138:
							num2 = 24;
							continue;
							IL_06a0:
							obj4 = obj3;
							reference3 = ref reference;
							num2 = 31;
							continue;
							IL_0186:
							num2 = 23;
							continue;
							IL_0666:
							num4 = num3;
							item_Strategy_Details_Cell4 = item_Strategy_Details_Cell2;
							num2 = 0;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<enemyBuffs>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<enemyBuffs>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private PooledUIElementCollection<Item_Strategy_buff> _mineBuffs;

		private PooledUIElementCollection<Item_Strategy_buff> _enemyBuffs;

		protected override void Initialize()
		{
			_mineBuffs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Strategy_buff>((UIBase)(this));
			_enemyBuffs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Strategy_buff>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 2;
			PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					PooledUIElementCollection<Item_Strategy_buff> mineBuffs = _mineBuffs;
					if (mineBuffs == null)
					{
						pooledUIElementCollection2 = mineBuffs;
						num = 4;
					}
					else
					{
						pooledUIElementCollection2 = mineBuffs;
						num = 1;
					}
					break;
				}
				case 1:
					((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection2)).Clear();
					goto case 4;
				case 4:
					num = 0;
					break;
				case 5:
					return;
				case 0:
				{
					PooledUIElementCollection<Item_Strategy_buff> enemyBuffs = _enemyBuffs;
					if (enemyBuffs == null)
					{
						pooledUIElementCollection = enemyBuffs;
						num = 5;
					}
					else
					{
						pooledUIElementCollection = enemyBuffs;
						num = 3;
					}
					break;
				}
				case 3:
					((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection)).Clear();
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 4;
			PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_Strategy_buff> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 2;
					break;
				case 6:
					num = 3;
					break;
				case 3:
				{
					_mineBuffs = null;
					PooledUIElementCollection<Item_Strategy_buff> enemyBuffs = _enemyBuffs;
					if (enemyBuffs == null)
					{
						pooledUIElementCollection2 = enemyBuffs;
						num = 5;
					}
					else
					{
						pooledUIElementCollection2 = enemyBuffs;
						num = 1;
					}
					break;
				}
				case 1:
					((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection2)).Dispose();
					goto case 5;
				case 0:
					((PooledUIElementCollection<Item_Strategy_buff>)(pooledUIElementCollection)).Dispose();
					goto case 6;
				default:
				{
					PooledUIElementCollection<Item_Strategy_buff> mineBuffs = _mineBuffs;
					if (mineBuffs == null)
					{
						pooledUIElementCollection = mineBuffs;
						num = 6;
					}
					else
					{
						pooledUIElementCollection = mineBuffs;
						num = 0;
					}
					break;
				}
				case 2:
					_enemyBuffs = null;
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<SetData>d__7))]
		public unsafe ETTask SetData(StrategyDetailsCellData data)
		{
			<SetData>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetTeam(StrategyTeamData team, TextMeshProUGUI nameText, Image icon)
		{
			object obj = ((team != null) ? team.Name : string.Empty);
			int num = 1;
			string text3 = default;
			object obj3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text2;
				switch (num)
				{
				default:
					text3 = (string)obj;
					obj3 = ((team != null) ? team.Icon : string.Empty);
					num = 0;
					break;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI;
					text2 = string.Empty;
					goto IL_007f;
				case 0:
					text = (string)obj3;
					textMeshProUGUI2 = nameText;
					text2 = text3;
					if (text2 == null)
					{
						obj2 = text2;
						textMeshProUGUI = textMeshProUGUI2;
						num = 3;
						break;
					}
					goto IL_007f;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj2);
						Item_Strategy_Details_Cell.SetIcon((Image)(icon), (string)(text));
						return;
					}
					IL_007f:
					obj2 = text2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		private void SetCenter(string name, string iconStr)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_0047;
				default:
					textMeshProUGUI2 = ((Item_Strategy_Details_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI_2;
					text = name;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 1;
						break;
					}
					goto IL_0047;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						Item_Strategy_Details_Cell.SetIcon((Image)(((Item_Strategy_Details_CellBase)(this)).u_ComImg_IconImage), (string)(iconStr));
						return;
					}
					IL_0047:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
				}
			}
		}

		private static void SetIcon(Image image, string iconStr)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((Image)(image)).SetImageSpriteByIconStr((string)(iconStr), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
				bool flag = (string.IsNullOrEmpty(iconStr) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				if (flag)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void SetMineBuff(StrategyBuffData data, Item_Strategy_buff item, int index)
		{
			((Item_Strategy_buff)(item)).SetBuffData((Item_Strategy_buffBase.EBuffRarity)((int)Item_Strategy_Details_Cell.ToBuffRarity((cfg.Board.ERarityType)((int)data.Rarity))), (Item_Strategy_buffBase.EBuffSide)(ExprUtility.Multiply((-1691519837), (0))), (string)(data.Icon));
		}

		private void SetEnemyBuff(StrategyBuffData data, Item_Strategy_buff item, int index)
		{
			((Item_Strategy_buff)(item)).SetBuffData((Item_Strategy_buffBase.EBuffRarity)((int)Item_Strategy_Details_Cell.ToBuffRarity((cfg.Board.ERarityType)((int)data.Rarity))), (Item_Strategy_buffBase.EBuffSide)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(data.Icon));
		}

		private static Item_Strategy_buffBase.EBuffRarity ToBuffRarity(cfg.Board.ERarityType rarity)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (rarity == (cfg.Board.ERarityType)2)
					{
						return (Item_Strategy_buffBase.EBuffRarity)2;
					}
					num = 1;
					break;
				case 0:
					return (Item_Strategy_buffBase.EBuffRarity)(1);
				case 4:
					num = ((rarity == (cfg.Board.ERarityType)3) ? 0 : 3);
					break;
				case 6:
					return (Item_Strategy_buffBase.EBuffRarity)(0);
				default:
					num = ((rarity == (cfg.Board.ERarityType)(4)) ? 6 : 4);
					break;
				case 1:
					if (rarity != (cfg.Board.ERarityType)(1))
					{
						num = 5;
						break;
					}
					return (Item_Strategy_buffBase.EBuffRarity)3;
				case 5:
					return (Item_Strategy_buffBase.EBuffRarity)(4);
				}
			}
		}
	}
}
