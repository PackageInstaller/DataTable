namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_DataCard : Item_DataCardBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAndShow>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_DataCard <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_DataCard item_DataCard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 5);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 1:
							if (item_DataCard._cells == null)
							{
								break;
							}
							num2 = 3;
							continue;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<DataCellShowData>)(item_DataCard._cellDatas), (PooledUIElementCollection<Item_Data_Cell>)(item_DataCard._cells), (Action<DataCellShowData, Item_Data_Cell, int>)(new Action<DataCellShowData, Item_Data_Cell, int>(item_DataCard.SetDataCell)), (RectTransform)(((Item_DataCardBase)(item_DataCard)).u_ComSlot_Data_CellYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ea;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 1;
							continue;
						case 3:
							{
								((Item_DataCard)(item_DataCard)).PlayCellShow();
								break;
							}
							IL_00ea:
							num2 = 2;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		private PooledUIElementCollection<Item_Data_Cell> _cells;

		private readonly List<DataCellShowData> _cellDatas = new List<DataCellShowData>();

		protected override void Initialize()
		{
			_cells = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Data_Cell>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 1;
			PooledUIElementCollection<Item_Data_Cell> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((PooledUIElementCollection<Item_Data_Cell>)(pooledUIElementCollection)).Clear();
					return;
				}
				PooledUIElementCollection<Item_Data_Cell> cells = _cells;
				if (cells == null)
				{
					pooledUIElementCollection = cells;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = cells;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<Item_Data_Cell> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 2:
					((PooledUIElementCollection<Item_Data_Cell>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 1:
					_cells = null;
					return;
				}
				PooledUIElementCollection<Item_Data_Cell> cells = _cells;
				if (cells == null)
				{
					pooledUIElementCollection = cells;
					num = 3;
				}
				else
				{
					pooledUIElementCollection = cells;
					num = 2;
				}
			}
		}

		public void SetData(BattleDataCardData data, int teamDamage, int teamTaken, int teamHeal)
		{
			int num = ((data != null) ? 14 : 10);
			TextMeshProUGUI textMeshProUGUI5 = default;
			RecordHeadData head = default;
			TextMeshProUGUI textMeshProUGUI11 = default;
			long num3 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI8 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			object obj2 = default;
			PooledUIElementCollection<Item_Data_Cell> pooledUIElementCollection = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				long num2;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				TextMeshProUGUI textMeshProUGUI7;
				string text2;
				switch (num)
				{
				case 12:
					textMeshProUGUI4 = textMeshProUGUI5;
					num2 = head.Score;
					goto IL_0353;
				case 18:
					((Item_DataCardBase)(this)).ApplyStateCardType((Item_DataCardBase.ECardType)(1));
					goto IL_02b7;
				case 11:
					((TMP_Text)(textMeshProUGUI11)).text = (string)(RecordHeadData.FormatScore((num3)));
					if (head != null)
					{
						num = 19;
						break;
					}
					goto IL_029f;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI5;
					num2 = 0;
					goto IL_0353;
				case 2:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_02fb;
				case 16:
					if (head.IsMvp)
					{
						num = 18;
						break;
					}
					goto IL_0275;
				case 20:
					textMeshProUGUI7 = textMeshProUGUI8;
					text2 = head.SubName;
					goto IL_0327;
				case 8:
					((Item_DataCardBase)(this)).ApplyStateCardType((Item_DataCardBase.ECardType)(2));
					goto IL_02b7;
				case 0:
				{
					((TMP_Text)(textMeshProUGUI6)).text = (string)(obj);
					TextMeshProUGUI textMeshProUGUI12 = ((Item_DataCardBase)(this)).u_ComTxt_SubNameTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI8 = textMeshProUGUI12;
						num = 21;
					}
					else
					{
						textMeshProUGUI8 = textMeshProUGUI12;
						num = 20;
					}
					break;
				}
				case 9:
				{
					((TMP_Text)(textMeshProUGUI9)).text = (string)(obj2);
					TextMeshProUGUI textMeshProUGUI10 = ((Item_DataCardBase)(this)).u_ComTxt_ValueTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI5 = textMeshProUGUI10;
						num = 5;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI10;
						num = 12;
					}
					break;
				}
				case 17:
					((Item_DataCardBase)(this)).ApplyStateCardType((Item_DataCardBase.ECardType)(0));
					goto IL_02b7;
				case 6:
					((Item_PVPPeak_Head)(((Item_DataCardBase)(this)).u_UIItem_PVPPeak_Head)).LoadHeadImg((cfg.ip_character.IPCharacterEnum)((int)head.Ip));
					goto IL_029f;
				case 15:
					((PooledUIElementCollection<Item_Data_Cell>)(pooledUIElementCollection)).Clear();
					return;
				case 3:
					if (head.IsSvp)
					{
						num = 8;
						break;
					}
					goto IL_0181;
				case 21:
					textMeshProUGUI7 = textMeshProUGUI8;
					text2 = string.Empty;
					goto IL_0327;
				case 19:
					if (head.Ip != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 6;
						break;
					}
					goto IL_029f;
				default:
				{
					((Item_DataCardBase)(this)).ApplyStateCardStates((Item_DataCardBase.ECardStates)(1));
					PooledUIElementCollection<Item_Data_Cell> cells = _cells;
					if (cells == null)
					{
						pooledUIElementCollection = cells;
						num = 7;
					}
					else
					{
						pooledUIElementCollection = cells;
						num = 15;
					}
					break;
				}
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI3 = ((Item_DataCardBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 2;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 1;
					}
					break;
				}
				case 14:
					((Item_DataCardBase)(this)).ApplyStateCardStates((Item_DataCardBase.ECardStates)(ExprUtility.Multiply((-1691519837), (0))));
					head = data.Head;
					if (head != null)
					{
						num = 16;
						break;
					}
					goto IL_0275;
				case 7:
					return;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					text = head.Name;
					goto IL_02fb;
				case 13:
					{
						_cellDatas.Clear();
						DataCellShowData item = new DataCellShowData
						{
							Type = (Item_Data_CellBase.EDataType)(0),
							Value = data.Damage,
							TeamTotal = teamDamage
						};
						DataCellShowData item2 = new DataCellShowData
						{
							Type = (Item_Data_CellBase.EDataType)ExprUtility.Xor((-2097817526), (-2097817525)),
							Value = data.Taken,
							TeamTotal = teamTaken
						};
						DataCellShowData item3 = new DataCellShowData
						{
							Type = (Item_Data_CellBase.EDataType)2,
							Value = data.Heal,
							TeamTotal = teamHeal
						};
						_cellDatas.Add(item);
						_cellDatas.Add(item2);
						_cellDatas.Add(item3);
						((ETTask)(((Item_DataCard)(this)).MatchAndShow())).Coroutine();
						return;
					}
					IL_02b7:
					num = 4;
					break;
					IL_0275:
					if (head != null)
					{
						num = 3;
						break;
					}
					goto IL_0181;
					IL_0181:
					num = 17;
					break;
					IL_02fb:
					obj = text;
					textMeshProUGUI6 = textMeshProUGUI;
					num = 0;
					break;
					IL_0353:
					num3 = num2;
					textMeshProUGUI11 = textMeshProUGUI4;
					num = 11;
					break;
					IL_029f:
					num = 13;
					break;
					IL_0327:
					obj2 = text2;
					textMeshProUGUI9 = textMeshProUGUI7;
					num = 9;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchAndShow>d__8))]
		private unsafe ETTask MatchAndShow()
		{
			<MatchAndShow>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void PlayCellShow()
		{
			YIUIMatchUIElementHelper.PlayElementsAnim((IReadOnlyList<Item_Data_Cell>)(_cells), (RectTransform)(((Item_DataCardBase)(this)).u_ComSlot_Data_CellYIUIMatchUIElementSlot.rectTransform), (UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void SetDataCell(DataCellShowData data, Item_Data_Cell item, int index)
		{
			((Item_Data_Cell)(item)).SetData((Item_Data_CellBase.EDataType)((int)data.Type), (data.Value), (data.TeamTotal));
		}
	}
}
