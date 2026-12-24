namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_SkillStatisticsList_Cell : Item_SkillStatisticsList_CellBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAndShow>d__10<TData, TItem> : IAsyncStateMachine where TItem : UIBase
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IReadOnlyList<TData> list;

			public PooledUIElementCollection<TItem> items;

			public RectTransform parent;

			public Action<TData, TItem, int> setData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask<YIUIAsyncMatchResult> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<YIUIAsyncMatchResult>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00c9;
					}
					if (list != null && items != null && !(UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						awaiter = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync(list, items, setData, parent))).GetAwaiter();
						if (!((ETTask<YIUIAsyncMatchResult>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c9;
					}
					goto end_IL_0007;
					IL_00c9:
					if (((ETTask<YIUIAsyncMatchResult>)(awaiter)).GetResult() == YIUIAsyncMatchResult.Committed)
					{
						YIUIMatchUIElementHelper.PlayElementsAnim(items, parent, (UIAnimationAdapter.UIAnimEvent)(0));
					}
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		private PooledUIElementCollection<Group_RecordDetails_Token_1> _tokens;

		private List<TokenShowData> _tokenDatas = new List<TokenShowData>();

		private PooledUIElementCollection<Item_SkillStatistics_Skill> _activeItems;

		private PooledUIElementCollection<Item_SkillStatistics_Skill> _passiveItems;

		protected override void Initialize()
		{
			_tokens = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Group_RecordDetails_Token_1>((UIBase)(this));
			_activeItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SkillStatistics_Skill>((UIBase)(this));
			_passiveItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_SkillStatistics_Skill>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 6;
			PooledUIElementCollection<Group_RecordDetails_Token_1> pooledUIElementCollection3 = default;
			PooledUIElementCollection<Item_SkillStatistics_Skill> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_SkillStatistics_Skill> pooledUIElementCollection2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					PooledUIElementCollection<Group_RecordDetails_Token_1> tokens = _tokens;
					if (tokens == null)
					{
						pooledUIElementCollection3 = tokens;
						num = 8;
					}
					else
					{
						pooledUIElementCollection3 = tokens;
						num = 3;
					}
					break;
				}
				case 5:
				{
					PooledUIElementCollection<Item_SkillStatistics_Skill> passiveItems = _passiveItems;
					if (passiveItems == null)
					{
						pooledUIElementCollection = passiveItems;
						num = 4;
					}
					else
					{
						pooledUIElementCollection = passiveItems;
						num = 7;
					}
					break;
				}
				case 2:
					num = 5;
					break;
				case 8:
					num = 1;
					break;
				case 1:
				{
					PooledUIElementCollection<Item_SkillStatistics_Skill> activeItems = _activeItems;
					if (activeItems == null)
					{
						pooledUIElementCollection2 = activeItems;
						num = 2;
					}
					else
					{
						pooledUIElementCollection2 = activeItems;
						num = 0;
					}
					break;
				}
				case 3:
					((PooledUIElementCollection<Group_RecordDetails_Token_1>)(pooledUIElementCollection3)).Clear();
					goto case 8;
				case 4:
					return;
				case 0:
					((PooledUIElementCollection<Item_SkillStatistics_Skill>)(pooledUIElementCollection2)).Clear();
					goto case 2;
				case 7:
					((PooledUIElementCollection<Item_SkillStatistics_Skill>)(pooledUIElementCollection)).Clear();
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 5;
			PooledUIElementCollection<Item_SkillStatistics_Skill> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_SkillStatistics_Skill> pooledUIElementCollection3 = default;
			PooledUIElementCollection<Group_RecordDetails_Token_1> pooledUIElementCollection2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 3;
					break;
				case 9:
				{
					_activeItems = null;
					PooledUIElementCollection<Item_SkillStatistics_Skill> passiveItems = _passiveItems;
					if (passiveItems == null)
					{
						pooledUIElementCollection = passiveItems;
						num = 0;
					}
					else
					{
						pooledUIElementCollection = passiveItems;
						num = 6;
					}
					break;
				}
				case 3:
				{
					_tokens = null;
					PooledUIElementCollection<Item_SkillStatistics_Skill> activeItems = _activeItems;
					if (activeItems == null)
					{
						pooledUIElementCollection3 = activeItems;
						num = 8;
					}
					else
					{
						pooledUIElementCollection3 = activeItems;
						num = 1;
					}
					break;
				}
				case 0:
					num = 2;
					break;
				case 8:
					num = 9;
					break;
				default:
				{
					PooledUIElementCollection<Group_RecordDetails_Token_1> tokens = _tokens;
					if (tokens == null)
					{
						pooledUIElementCollection2 = tokens;
						num = 4;
					}
					else
					{
						pooledUIElementCollection2 = tokens;
						num = 7;
					}
					break;
				}
				case 1:
					((PooledUIElementCollection<Item_SkillStatistics_Skill>)(pooledUIElementCollection3)).Dispose();
					goto case 8;
				case 7:
					((PooledUIElementCollection<Group_RecordDetails_Token_1>)(pooledUIElementCollection2)).Dispose();
					goto case 4;
				case 6:
					((PooledUIElementCollection<Item_SkillStatistics_Skill>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 2:
					_passiveItems = null;
					return;
				}
			}
		}

		public void SetData(SkillStatisticsCellData data)
		{
			int num = 7;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI10 = default;
			object obj2 = default;
			RecordHeadData head = default;
			RecordTokenData token = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI8 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			long num3 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				long num2;
				TextMeshProUGUI textMeshProUGUI3;
				string text;
				TextMeshProUGUI textMeshProUGUI9;
				string text2;
				switch (num)
				{
				case 19:
					textMeshProUGUI = textMeshProUGUI2;
					num2 = 0;
					goto IL_0347;
				case 0:
				{
					((TMP_Text)(textMeshProUGUI10)).text = (string)(obj2);
					TextMeshProUGUI textMeshProUGUI12 = ((Item_SkillStatisticsList_CellBase)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI2 = textMeshProUGUI12;
						num = 19;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI12;
						num = 2;
					}
					break;
				}
				case 18:
					((Item_SkillStatisticsList_CellBase)(this)).ApplyStateIsMvp((Item_SkillStatisticsList_CellBase.EIsMvp)(2));
					goto IL_01ce;
				case 14:
					_tokenDatas.Clear();
					if (token != null)
					{
						num = 8;
						break;
					}
					goto IL_012b;
				case 1:
					((Item_PVPPeak_Head)(((Item_SkillStatisticsList_CellBase)(this)).u_UIItem_PVPPeak_Head)).LoadHeadImg((cfg.ip_character.IPCharacterEnum)((int)head.Ip));
					goto IL_01b6;
				case 15:
				{
					TextMeshProUGUI textMeshProUGUI11 = ((Item_SkillStatisticsList_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI4 = textMeshProUGUI11;
						num = 4;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI11;
						num = 10;
					}
					break;
				}
				case 4:
					textMeshProUGUI3 = textMeshProUGUI4;
					text = string.Empty;
					goto IL_02f5;
				case 17:
					textMeshProUGUI9 = textMeshProUGUI8;
					text2 = head.SubName;
					goto IL_031e;
				case 3:
					textMeshProUGUI9 = textMeshProUGUI8;
					text2 = string.Empty;
					goto IL_031e;
				case 12:
					((TMP_Text)(textMeshProUGUI5)).text = (string)(RecordHeadData.FormatScore((num3)));
					if (head != null)
					{
						num = 11;
						break;
					}
					goto IL_01b6;
				case 20:
				{
					((TMP_Text)(textMeshProUGUI6)).text = (string)(obj);
					TextMeshProUGUI textMeshProUGUI7 = ((Item_SkillStatisticsList_CellBase)(this)).u_ComTxt_SubNameTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI8 = textMeshProUGUI7;
						num = 3;
					}
					else
					{
						textMeshProUGUI8 = textMeshProUGUI7;
						num = 17;
					}
					break;
				}
				case 9:
					if (head.IsSvp)
					{
						num = 18;
						break;
					}
					goto IL_01ab;
				case 16:
					if (head.IsMvp)
					{
						num = 13;
						break;
					}
					goto IL_01a6;
				case 13:
					((Item_SkillStatisticsList_CellBase)(this)).ApplyStateIsMvp((Item_SkillStatisticsList_CellBase.EIsMvp)(1));
					goto IL_01ce;
				case 2:
					textMeshProUGUI = textMeshProUGUI2;
					num2 = head.Score;
					goto IL_0347;
				default:
					head = data.Head;
					token = data.Token;
					if (head != null)
					{
						num = 16;
						break;
					}
					goto IL_01a6;
				case 8:
					((Item_SkillStatisticsList_Cell)(this)).AddToken((token.Counter), (Item_RecordDetails_TokenBase.EType)(ExprUtility.Multiply((-1691519837), (0))));
					((Item_SkillStatisticsList_Cell)(this)).AddToken((token.Block), (Item_RecordDetails_TokenBase.EType)(1));
					((Item_SkillStatisticsList_Cell)(this)).AddToken((token.Crit), (Item_RecordDetails_TokenBase.EType)(2));
					((Item_SkillStatisticsList_Cell)(this)).AddToken((token.Dodge), (Item_RecordDetails_TokenBase.EType)(3));
					goto IL_012b;
				case 10:
					textMeshProUGUI3 = textMeshProUGUI4;
					text = head.Name;
					goto IL_02f5;
				case 5:
					((Item_SkillStatisticsList_CellBase)(this)).ApplyStateIsMvp((Item_SkillStatisticsList_CellBase.EIsMvp)(0));
					goto IL_01ce;
				case 11:
					if (head.Ip != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 1;
						break;
					}
					goto IL_01b6;
				case 6:
					{
						((ETTask)(Item_SkillStatisticsList_Cell.MatchAndShow<TokenShowData, Group_RecordDetails_Token_1>((IReadOnlyList<TokenShowData>)(_tokenDatas), (PooledUIElementCollection<Group_RecordDetails_Token_1>)(_tokens), (Action<TokenShowData, Group_RecordDetails_Token_1, int>)(new Action<TokenShowData, Group_RecordDetails_Token_1, int>(SetToken)), (RectTransform)(((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_Group_TokenYIUIMatchUIElementSlot.rectTransform)))).Coroutine();
						((ETTask)(Item_SkillStatisticsList_Cell.MatchAndShow<SkillRecordData, Item_SkillStatistics_Skill>((IReadOnlyList<SkillRecordData>)(data.ActiveSkills), (PooledUIElementCollection<Item_SkillStatistics_Skill>)(_activeItems), (Action<SkillRecordData, Item_SkillStatistics_Skill, int>)(new Action<SkillRecordData, Item_SkillStatistics_Skill, int>(SetSkill)), (RectTransform)(((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot_1.rectTransform)))).Coroutine();
						((ETTask)(Item_SkillStatisticsList_Cell.MatchAndShow<SkillRecordData, Item_SkillStatistics_Skill>((IReadOnlyList<SkillRecordData>)(data.PassiveSkills), (PooledUIElementCollection<Item_SkillStatistics_Skill>)(_passiveItems), (Action<SkillRecordData, Item_SkillStatistics_Skill, int>)(new Action<SkillRecordData, Item_SkillStatistics_Skill, int>(SetSkill)), (RectTransform)(((Item_SkillStatisticsList_CellBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot.rectTransform)))).Coroutine();
						return;
					}
					IL_01b6:
					num = 14;
					break;
					IL_01a6:
					if (head != null)
					{
						num = 9;
						break;
					}
					goto IL_01ab;
					IL_0347:
					num3 = num2;
					textMeshProUGUI5 = textMeshProUGUI;
					num = 12;
					break;
					IL_01ab:
					num = 5;
					break;
					IL_012b:
					num = 6;
					break;
					IL_01ce:
					num = 15;
					break;
					IL_031e:
					obj2 = text2;
					textMeshProUGUI10 = textMeshProUGUI9;
					num = 0;
					break;
					IL_02f5:
					obj = text;
					textMeshProUGUI6 = textMeshProUGUI3;
					num = 20;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchAndShow>d__10<, >))]
		private unsafe static ETTask MatchAndShow<TData, TItem>(IReadOnlyList<TData> list, PooledUIElementCollection<TItem> items, Action<TData, TItem, int> setData, RectTransform parent) where TItem : UIBase
		{
			<MatchAndShow>d__10<TData, TItem> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.list = list;
			stateMachine.items = items;
			stateMachine.setData = setData;
			stateMachine.parent = parent;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private void AddToken(int value, Item_RecordDetails_TokenBase.EType type)
		{
			TokenShowData item = default;
			item.Name = string.Empty;
			item.Value = value;
			item.Type = type;
			_tokenDatas.Add(item);
		}

		private void SetToken(TokenShowData data, Group_RecordDetails_Token_1 item, int index)
		{
			((Group_RecordDetails_Token_1)(item)).LoadRecordDetails((data.Value), (Item_RecordDetails_TokenBase.EType)((int)data.Type), (Item_RecordDetails_TokenBase.EWithFrame)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void SetSkill(SkillRecordData data, Item_SkillStatistics_Skill item, int index)
		{
			((Item_SkillStatistics_Skill)(item)).SetData((SkillRecordData)(data));
		}
	}
}
