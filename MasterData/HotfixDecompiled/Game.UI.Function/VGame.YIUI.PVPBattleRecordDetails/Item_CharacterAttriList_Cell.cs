namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_CharacterAttriList_Cell : Item_CharacterAttriList_CellBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchAndShow>d__16<TData, TItem> : IAsyncStateMachine where TItem : UIBase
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const string PoZhao = "破招";

		private const string GeDang = "格挡";

		private const string HuiXin = "会心";

		private const string ShanBi = "闪避";

		private PooledUIElementCollection<Group_RecordDetails_Token_2> _tokens;

		private List<TokenShowData> _tokenDatas = new List<TokenShowData>();

		private PooledUIElementCollection<Item_CharacterAttri_Value> _characterAttrs;

		private List<CharacterAttriShowData> _characterAttrDatas = new List<CharacterAttriShowData>();

		private PooledUIElementCollection<Item_CharacterAttri_Value> _bonusAttrs;

		private List<CharacterAttriShowData> _bonusAttrDatas = new List<CharacterAttriShowData>();

		protected override void Initialize()
		{
			_tokens = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Group_RecordDetails_Token_2>((UIBase)(this));
			_characterAttrs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CharacterAttri_Value>((UIBase)(this));
			_bonusAttrs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CharacterAttri_Value>((UIBase)(this));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 7;
			PooledUIElementCollection<Item_CharacterAttri_Value> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_CharacterAttri_Value> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Group_RecordDetails_Token_2> pooledUIElementCollection3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					PooledUIElementCollection<Item_CharacterAttri_Value> bonusAttrs = _bonusAttrs;
					if (bonusAttrs == null)
					{
						pooledUIElementCollection = bonusAttrs;
						num = 1;
					}
					else
					{
						pooledUIElementCollection = bonusAttrs;
						num = 5;
					}
					break;
				}
				case 1:
					return;
				case 6:
				{
					PooledUIElementCollection<Item_CharacterAttri_Value> characterAttrs = _characterAttrs;
					if (characterAttrs == null)
					{
						pooledUIElementCollection2 = characterAttrs;
						num = 2;
					}
					else
					{
						pooledUIElementCollection2 = characterAttrs;
						num = 8;
					}
					break;
				}
				case 0:
					((PooledUIElementCollection<Group_RecordDetails_Token_2>)(pooledUIElementCollection3)).Clear();
					goto case 4;
				default:
				{
					PooledUIElementCollection<Group_RecordDetails_Token_2> tokens = _tokens;
					if (tokens == null)
					{
						pooledUIElementCollection3 = tokens;
						num = 4;
					}
					else
					{
						pooledUIElementCollection3 = tokens;
						num = 0;
					}
					break;
				}
				case 4:
					num = 6;
					break;
				case 2:
					num = 3;
					break;
				case 8:
					((PooledUIElementCollection<Item_CharacterAttri_Value>)(pooledUIElementCollection2)).Clear();
					goto case 2;
				case 5:
					((PooledUIElementCollection<Item_CharacterAttri_Value>)(pooledUIElementCollection)).Clear();
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 3;
			PooledUIElementCollection<Item_CharacterAttri_Value> pooledUIElementCollection3 = default;
			PooledUIElementCollection<Group_RecordDetails_Token_2> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_CharacterAttri_Value> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 5;
					break;
				case 6:
					((PooledUIElementCollection<Item_CharacterAttri_Value>)(pooledUIElementCollection3)).Dispose();
					goto case 8;
				case 2:
					((PooledUIElementCollection<Group_RecordDetails_Token_2>)(pooledUIElementCollection2)).Dispose();
					goto case 4;
				case 8:
					num = 0;
					break;
				case 5:
				{
					_characterAttrs = null;
					PooledUIElementCollection<Item_CharacterAttri_Value> bonusAttrs = _bonusAttrs;
					if (bonusAttrs == null)
					{
						pooledUIElementCollection3 = bonusAttrs;
						num = 8;
					}
					else
					{
						pooledUIElementCollection3 = bonusAttrs;
						num = 6;
					}
					break;
				}
				default:
				{
					PooledUIElementCollection<Group_RecordDetails_Token_2> tokens = _tokens;
					if (tokens == null)
					{
						pooledUIElementCollection2 = tokens;
						num = 4;
					}
					else
					{
						pooledUIElementCollection2 = tokens;
						num = 2;
					}
					break;
				}
				case 4:
					num = 9;
					break;
				case 7:
					((PooledUIElementCollection<Item_CharacterAttri_Value>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 9:
				{
					_tokens = null;
					PooledUIElementCollection<Item_CharacterAttri_Value> characterAttrs = _characterAttrs;
					if (characterAttrs == null)
					{
						pooledUIElementCollection = characterAttrs;
						num = 1;
					}
					else
					{
						pooledUIElementCollection = characterAttrs;
						num = 7;
					}
					break;
				}
				case 0:
					_bonusAttrs = null;
					return;
				}
			}
		}

		public void SetData(CharacterAttriCellData data)
		{
			int num = 10;
			RecordHeadData head = default;
			RecordTokenData token = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			TextMeshProUGUI textMeshProUGUI8 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			long num3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI3;
				long num2;
				TextMeshProUGUI textMeshProUGUI5;
				string text2;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				default:
					head = data.Head;
					token = data.Token;
					if (head != null)
					{
						num = 14;
						break;
					}
					goto IL_0062;
				case 11:
					((Item_CharacterAttriList_CellBase)(this)).ApplyStateIsMVP((Item_CharacterAttriList_CellBase.EIsMVP)(0));
					goto IL_01d8;
				case 3:
					((Item_CharacterAttriList_CellBase)(this)).ApplyStateIsMVP((Item_CharacterAttriList_CellBase.EIsMVP)(1));
					goto IL_01d8;
				case 12:
				{
					((TMP_Text)(textMeshProUGUI7)).text = (string)(obj);
					TextMeshProUGUI textMeshProUGUI10 = ((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI4 = textMeshProUGUI10;
						num = 19;
					}
					else
					{
						textMeshProUGUI4 = textMeshProUGUI10;
						num = 18;
					}
					break;
				}
				case 16:
				{
					((TMP_Text)(textMeshProUGUI8)).text = (string)(obj2);
					TextMeshProUGUI textMeshProUGUI12 = ((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_SubNameTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI2 = textMeshProUGUI12;
						num = 8;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI12;
						num = 17;
					}
					break;
				}
				case 18:
					textMeshProUGUI3 = textMeshProUGUI4;
					num2 = head.Score;
					goto IL_036a;
				case 5:
					((Item_PVPPeak_Head)(((Item_CharacterAttriList_CellBase)(this)).u_UIItem_PVPPeak_Head)).LoadHeadImg((cfg.ip_character.IPCharacterEnum)((int)head.Ip));
					goto IL_0201;
				case 14:
					if (head.IsMvp)
					{
						num = 3;
						break;
					}
					goto IL_0062;
				case 20:
				{
					TextMeshProUGUI textMeshProUGUI11 = ((Item_CharacterAttriList_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (head == null)
					{
						textMeshProUGUI6 = textMeshProUGUI11;
						num = 0;
					}
					else
					{
						textMeshProUGUI6 = textMeshProUGUI11;
						num = 7;
					}
					break;
				}
				case 2:
					if (head.Ip != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 5;
						break;
					}
					goto IL_0201;
				case 15:
					_tokenDatas.Clear();
					if (token != null)
					{
						num = 1;
						break;
					}
					goto IL_00a8;
				case 9:
					((TMP_Text)(textMeshProUGUI9)).text = (string)(RecordHeadData.FormatScore((num3)));
					if (head != null)
					{
						num = 2;
						break;
					}
					goto IL_0201;
				case 7:
					textMeshProUGUI5 = textMeshProUGUI6;
					text2 = head.Name;
					goto IL_0318;
				case 13:
					((Item_CharacterAttriList_CellBase)(this)).ApplyStateIsMVP((Item_CharacterAttriList_CellBase.EIsMVP)(2));
					goto IL_01d8;
				case 17:
					textMeshProUGUI = textMeshProUGUI2;
					text = head.SubName;
					goto IL_0341;
				case 0:
					textMeshProUGUI5 = textMeshProUGUI6;
					text2 = string.Empty;
					goto IL_0318;
				case 1:
					((Item_CharacterAttriList_Cell)(this)).AddToken((string)("破招"), (token.Counter), (Item_RecordDetails_TokenBase.EType)(ExprUtility.Multiply((-1691519837), (0))));
					((Item_CharacterAttriList_Cell)(this)).AddToken((string)("格挡"), (token.Block), (Item_RecordDetails_TokenBase.EType)(ExprUtility.Xor((-2097817526), (-2097817525))));
					((Item_CharacterAttriList_Cell)(this)).AddToken((string)("会心"), (token.Crit), (Item_RecordDetails_TokenBase.EType)(2));
					((Item_CharacterAttriList_Cell)(this)).AddToken((string)("闪避"), (token.Dodge), (Item_RecordDetails_TokenBase.EType)(3));
					goto IL_00a8;
				case 19:
					textMeshProUGUI3 = textMeshProUGUI4;
					num2 = 0;
					goto IL_036a;
				case 8:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0341;
				case 6:
					if (head.IsSvp)
					{
						num = 13;
						break;
					}
					goto IL_01ad;
				case 4:
					{
						_characterAttrDatas.Clear();
						Item_CharacterAttriList_Cell.AddAttrList((List<AttrRecordData>)(data.CharacterAttrs), (List<CharacterAttriShowData>)(_characterAttrDatas), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						_bonusAttrDatas.Clear();
						Item_CharacterAttriList_Cell.AddAttrList((List<AttrRecordData>)(data.BonusAttrs), (List<CharacterAttriShowData>)(_bonusAttrDatas), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((ETTask)(Item_CharacterAttriList_Cell.MatchAndShow<TokenShowData, Group_RecordDetails_Token_2>((IReadOnlyList<TokenShowData>)(_tokenDatas), (PooledUIElementCollection<Group_RecordDetails_Token_2>)(_tokens), (Action<TokenShowData, Group_RecordDetails_Token_2, int>)(new Action<TokenShowData, Group_RecordDetails_Token_2, int>(SetToken)), (RectTransform)(((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_Group_TokenYIUIMatchUIElementSlot.rectTransform)))).Coroutine();
						((ETTask)(Item_CharacterAttriList_Cell.MatchAndShow<CharacterAttriShowData, Item_CharacterAttri_Value>((IReadOnlyList<CharacterAttriShowData>)(_characterAttrDatas), (PooledUIElementCollection<Item_CharacterAttri_Value>)(_characterAttrs), (Action<CharacterAttriShowData, Item_CharacterAttri_Value, int>)(new Action<CharacterAttriShowData, Item_CharacterAttri_Value, int>(SetAttr)), (RectTransform)(((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot_1.rectTransform)))).Coroutine();
						((ETTask)(Item_CharacterAttriList_Cell.MatchAndShow<CharacterAttriShowData, Item_CharacterAttri_Value>((IReadOnlyList<CharacterAttriShowData>)(_bonusAttrDatas), (PooledUIElementCollection<Item_CharacterAttri_Value>)(_bonusAttrs), (Action<CharacterAttriShowData, Item_CharacterAttri_Value, int>)(new Action<CharacterAttriShowData, Item_CharacterAttri_Value, int>(SetAttr)), (RectTransform)(((Item_CharacterAttriList_CellBase)(this)).u_ComSlot_AttributesYIUIMatchUIElementSlot.rectTransform)))).Coroutine();
						return;
					}
					IL_01d8:
					num = 20;
					break;
					IL_0341:
					obj = text;
					textMeshProUGUI7 = textMeshProUGUI;
					num = 12;
					break;
					IL_0318:
					obj2 = text2;
					textMeshProUGUI8 = textMeshProUGUI5;
					num = 16;
					break;
					IL_00a8:
					num = 4;
					break;
					IL_01ad:
					num = 11;
					break;
					IL_0062:
					if (head != null)
					{
						num = 6;
						break;
					}
					goto IL_01ad;
					IL_0201:
					num = 15;
					break;
					IL_036a:
					num3 = num2;
					textMeshProUGUI9 = textMeshProUGUI3;
					num = 9;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchAndShow>d__16<, >))]
		private unsafe static ETTask MatchAndShow<TData, TItem>(IReadOnlyList<TData> list, PooledUIElementCollection<TItem> items, Action<TData, TItem, int> setData, RectTransform parent) where TItem : UIBase
		{
			<MatchAndShow>d__16<TData, TItem> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.list = list;
			stateMachine.items = items;
			stateMachine.setData = setData;
			stateMachine.parent = parent;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private void AddToken(string name, int value, Item_RecordDetails_TokenBase.EType type)
		{
			TokenShowData item = default;
			item.Name = name;
			item.Value = value;
			item.Type = type;
			_tokenDatas.Add(item);
		}

		private static void AddAttrList(List<AttrRecordData> list, List<CharacterAttriShowData> dst, bool isBonus)
		{
			if (list == null)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			CharacterAttriShowData item = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					AttrRecordData attrRecordData = list[num2];
					item.Name = attrRecordData.Name;
					item.ValueText = attrRecordData.ValueText;
					item.IsBonus = isBonus;
					dst.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		private void SetToken(TokenShowData data, Group_RecordDetails_Token_2 item, int index)
		{
			((Group_RecordDetails_Token_2)(item)).LoadRecordDetails((string)(data.Name), (data.Value), (Item_RecordDetails_TokenBase.EType)((int)data.Type), (Item_RecordDetails_TokenBase.EWithFrame)(0));
		}

		private void SetAttr(CharacterAttriShowData data, Item_CharacterAttri_Value item, int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_CharacterAttri_Value)(item)).SetBonusAttriData((string)(data.Name), (string)(data.ValueText));
					return;
				default:
					num = (data.IsBonus ? 2 : 1);
					break;
				case 1:
					((Item_CharacterAttri_Value)(item)).SetCharacterAttriData((string)(data.Name), (string)(data.ValueText));
					return;
				}
			}
		}
	}
}
