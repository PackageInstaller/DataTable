namespace VGame.YIUI.Common
{
	public sealed class Pnl_StyleList : Pnl_StyleListBase
	{
		[CompilerGenerated]
		private sealed class <DelayScrollToSelectedItem>d__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public Pnl_StyleList <>4__this;

			public int index;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DelayScrollToSelectedItem>d__27(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 6;
				Pnl_StyleList pnl_StyleList = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						pnl_StyleList._scrollToSelectedCoroutine = null;
						return (byte)(0) != 0;
					case 3:
						return (byte)(0) != 0;
					case 5:
						pnl_StyleList._scrollToSelectedCoroutine = null;
						return (byte)(0) != 0;
					case 2:
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 4:
						<>2__current = new WaitForEndOfFrame();
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 7:
						<>1__state = -1;
						num = (((Pnl_StyleList)(pnl_StyleList)).TryScrollToSelectedItem((index)) ? 5 : 2);
						break;
					default:
					{
						int num2 = <>1__state;
						pnl_StyleList = <>4__this;
						num = num2 switch
						{
							2 => 8, 
							0 => 7, 
							1 => 0, 
							_ => 3, 
						};
						break;
					}
					case 0:
						<>1__state = -1;
						num = ((!((Pnl_StyleList)(pnl_StyleList)).TryScrollToSelectedItem((index))) ? 4 : 1);
						break;
					case 8:
						<>1__state = -1;
						((Pnl_StyleList)(pnl_StyleList)).TryScrollToSelectedItem((index));
						pnl_StyleList._scrollToSelectedCoroutine = null;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pnl_StyleList <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pnl_StyleList pnl_StyleList = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						default:
							pnl_StyleList._selectedIndex = -1;
							if (((UIBase)(pnl_StyleList)).ActiveSelf)
							{
								num2 = 1;
								continue;
							}
							goto IL_00e1;
						case 5:
							eTTask = ((ETTask)(((Animator)(((Pnl_StyleListBase)(pnl_StyleList)).u_ComPnl_StyleListAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ed;
						case 1:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-1062667231), (1062697261))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_00e1;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(pnl_StyleList)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_00ed:
							num2 = 4;
							continue;
							IL_00e1:
							num2 = 5;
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

		private readonly List<CNumericSkill> _skillList = new List<CNumericSkill>();

		private readonly List<Item_ChipBoxLogic> _type2Items = new List<Item_ChipBoxLogic>();

		private readonly List<Item_ChipBoxLogic_Small> _type1Items = new List<Item_ChipBoxLogic_Small>();

		private readonly Dictionary<int, int> _skillIndexMap = new Dictionary<int, int>();

		private readonly Dictionary<int, Item_ChipBoxLogic> _activeType2BySkillIndex = new Dictionary<int, Item_ChipBoxLogic>();

		private readonly Dictionary<int, Item_ChipBoxLogic_Small> _activeType1BySkillIndex = new Dictionary<int, Item_ChipBoxLogic_Small>();

		private Coroutine _scrollToSelectedCoroutine;

		private Action<CNumericSkill> _onShowSkillDetail;

		private int _selectedIndex = -1;

		public int CurSelectedSkillID
		{
			get
			{
				CNumericSkill cNumericSkill = default;
								goto __obf_state_1314_default;
				__obf_state_1314_0:
					cNumericSkill = _skillList[_selectedIndex];
					if (cNumericSkill != null)
					{
						goto __obf_state_1314_3;
					}
					return -1;
				__obf_state_1314_2:
					if (_selectedIndex < _skillList.Count)
					{
						goto __obf_state_1314_0;
					}
					goto IL_0045;
				__obf_state_1314_default:
					if (_selectedIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1314_2;
					}
					goto IL_0045;
				__obf_state_1314_3:
					{
						return ((CNumericSkill)(cNumericSkill)).Id;
					}
				IL_0045:
					return -1;


			}
		}

		protected override void Initialize()
		{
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
			while (true)
			{
				switch (num)
				{
				default:
					if (_scrollToSelectedCoroutine != null)
					{
						break;
					}
					return;
				case 0:
					SchedulerMgr.KillCoroutine((Coroutine)(_scrollToSelectedCoroutine));
					_scrollToSelectedCoroutine = null;
					return;
				}
				num = 0;
			}
		}

		protected override void OnDestroy()
		{
						goto __obf_state_1315_default;
			__obf_state_1315_default:
				if (_scrollToSelectedCoroutine != null)
				{
					goto __obf_state_1315_1;
				}
				goto IL_0045;
			__obf_state_1315_1:
				SchedulerMgr.KillCoroutine((Coroutine)(_scrollToSelectedCoroutine));
				_scrollToSelectedCoroutine = null;
				goto IL_0045;
			__obf_state_1315_0:
				{
					_skillList.Clear();
					_type1Items.Clear();
					_type2Items.Clear();
					_skillIndexMap.Clear();
					_activeType1BySkillIndex.Clear();
					_activeType2BySkillIndex.Clear();
					_onShowSkillDetail = null;
					_selectedIndex = -1;
					return;
				}
			IL_0045:
				goto __obf_state_1315_0;


		}

		public void SetTag(EStyleTag tag)
		{
			((UIStateBinder)(((Pnl_StyleListBase)(this)).u_ComColor)).ApplyState(((int)tag));
		}

		public void SetData(int vTypeID, int styleID, int curWillPower, int selectedSkillID, bool onlyShow, Action<CNumericSkill> onShowSkillDetail = null, int addWillPower = 0, bool isRoundedCorner = false)
		{
			int num = 7;
			int num12 = default;
			int num9 = default;
			int num3 = default;
			CNumericSkill cNumericSkill = default;
			bool flag = default;
			bool flag2 = default;
			List<CNumericSkill> value = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			CCharacterStyle cCharacterStyle = default;
			int num11 = default;
			TeamPresetComponent teamPresetComponent = default;
			Vector2_Int key = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			int num8 = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				int num13;
				int num14;
				int num7;
				int num15;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				int num16;
				switch (num)
				{
				case 5:
					num13 = num12;
					num14 = 0;
					goto IL_062d;
				case 12:
				{
					Item_ChipBoxLogic item_ChipBoxLogic = ((Pnl_StyleList)(this)).EnsureType2Item((num9));
					((Transform)(item_ChipBoxLogic.OwnerRectTransform)).SetSiblingIndex((ExprUtility.Add((num3), (1))));
					((GameObject)(item_ChipBoxLogic.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((Item_ChipBoxLogic)(item_ChipBoxLogic)).SetData((CNumericSkill)(cNumericSkill), (curWillPower), ((onlyShow ? ((byte)1) : ((byte)0))) != 0, (Action<CNumericSkill>)(new Action<CNumericSkill>(OnSkillItemClicked)), ((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					((Item_ChipBoxLogic)(item_ChipBoxLogic)).SetSelectState(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					_activeType2BySkillIndex[num3] = item_ChipBoxLogic;
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0084;
				}
				case 25:
					_skillList.AddRange(value);
					num2 = 0;
					num9 = 0;
					num3 = 0;
					goto IL_0424;
				case 1:
					_selectedIndex = num3;
					goto IL_01df;
				case 8:
					((Pnl_StyleList)(this)).ScheduleScrollToSelectedItem((_selectedIndex));
					return;
				case 19:
					_skillIndexMap[((CNumericSkill)(cNumericSkill)).Id] = num3;
					goto IL_02d6;
				case 13:
					cNumericSkill = _skillList[num3];
					if (cNumericSkill != null)
					{
						num = 19;
						continue;
					}
					goto IL_02d6;
				case 22:
					num7 = ((((CNumericSkill)(cNumericSkill)).Id == selectedSkillID) ? 1 : 0);
					goto IL_05f5;
				case 18:
					((Pnl_StyleList)(this)).SetAllItemInactive();
					return;
				case 16:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05f5;
				case 10:
					((Pnl_StyleList)(this)).SetTypeItemsInactiveFrom((num2), (num9));
					if (_selectedIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					num15 = (((uint)((CNumericSkill)(cNumericSkill)).IconType > (uint)(0)) ? 1 : 0);
					goto IL_0603;
				case 11:
					textMeshProUGUI = textMeshProUGUI2;
					text = ((CCharacterStyle)(cCharacterStyle)).Name;
					goto IL_05e5;
				case 24:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0424;
				case 21:
					num15 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0603;
				case 14:
					num13 = num12;
					num14 = ((num11 < ((CNumericSkill)(cNumericSkill)).UnlockValue) ? 1 : 0);
					goto IL_062d;
				case 23:
				{
					int num10 = ExprUtility.Xor((-2097817526), (-2097817525));
					num11 = ExprUtility.Subtract((curWillPower), (addWillPower));
					if (curWillPower >= ((CNumericSkill)(cNumericSkill)).UnlockValue)
					{
						num12 = num10;
						num = 14;
					}
					else
					{
						num12 = num10;
						num = 5;
					}
					continue;
				}
				case 20:
					if (((TeamPresetComponent)(teamPresetComponent)).numericSkillList.TryGetValue(key, out value) && value != null)
					{
						num = 17;
						continue;
					}
					goto IL_01bd;
				case 3:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					key = new Vector2_Int(vTypeID, styleID);
					teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					if (teamPresetComponent != null)
					{
						num = 20;
						continue;
					}
					goto IL_01bd;
				case 17:
					if (value.Count != 0)
					{
						num = 25;
						continue;
					}
					goto IL_01bd;
				case 9:
					flag2 = (byte)num8 != 0;
					if (flag2)
					{
						num = 1;
						continue;
					}
					goto IL_01df;
				case 0:
					num = ((num3 >= _skillList.Count) ? 10 : 13);
					continue;
				case 2:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_05e5;
				case 15:
				{
					int num4 = num5;
					flag = (byte)num6 != 0;
					num = ((num4 != 0) ? 12 : 4);
					continue;
				}
				case 4:
					{
						Item_ChipBoxLogic_Small item_ChipBoxLogic_Small = ((Pnl_StyleList)(this)).EnsureType1Item((num2));
						((Transform)(item_ChipBoxLogic_Small.OwnerRectTransform)).SetSiblingIndex((num3 + (1)));
						((GameObject)(item_ChipBoxLogic_Small.OwnerGameObject)).SetActive((((byte)(1))) != 0);
						((Item_ChipBoxLogic_Small)(item_ChipBoxLogic_Small)).SetData((CNumericSkill)(cNumericSkill), (curWillPower), ((onlyShow ? ((byte)1) : ((byte)0))) != 0, (Action<CNumericSkill>)(new Action<CNumericSkill>(OnSkillItemClicked)), ((flag ? ((byte)1) : ((byte)0))) != 0, ((isRoundedCorner ? ((byte)1) : ((byte)0))) != 0);
						((Item_ChipBoxLogic_Small)(item_ChipBoxLogic_Small)).SetSelectState(((flag2 ? ((byte)1) : ((byte)0))) != 0);
						_activeType1BySkillIndex[num3] = item_ChipBoxLogic_Small;
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0084;
					}
					IL_05f5:
					num8 = num7;
					num = 9;
					continue;
					IL_0424:
					num = 0;
					continue;
					IL_02d6:
					num = ((cNumericSkill == null) ? 16 : 22);
					continue;
					IL_0084:
					num = 24;
					continue;
					IL_01df:
					num = ((cNumericSkill == null) ? 21 : 6);
					continue;
					IL_01bd:
					num = 18;
					continue;
					IL_062d:
					num6 = num14;
					num5 = num13;
					num = 15;
					continue;
					IL_05e5:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 3;
					continue;
					IL_0603:
					num16 = num15;
					num = 23;
					continue;
				}
				_skillList.Clear();
				_skillIndexMap.Clear();
				_activeType1BySkillIndex.Clear();
				_activeType2BySkillIndex.Clear();
				_selectedIndex = -1;
				_onShowSkillDetail = onShowSkillDetail;
				cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((vTypeID), (styleID));
				TextMeshProUGUI textMeshProUGUI4 = ((Pnl_StyleListBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
				if (cCharacterStyle == null)
				{
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 2;
				}
				else
				{
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 11;
				}
			}
		}

		private void OnSkillItemClicked(CNumericSkill conf)
		{
			if (conf == null)
			{
				return;
			}
			int num = 1;
			Action<CNumericSkill> action = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Action<CNumericSkill> onShowSkillDetail = _onShowSkillDetail;
					if (onShowSkillDetail == null)
					{
						action = onShowSkillDetail;
						num = 2;
					}
					else
					{
						action = onShowSkillDetail;
						num = 4;
					}
					break;
				}
				case 2:
					return;
				default:
					if (_skillIndexMap.TryGetValue(((CNumericSkill)(conf)).Id, out value))
					{
						num = 3;
						break;
					}
					goto IL_0029;
				case 3:
					((Pnl_StyleList)(this)).UpdateSelectedState((value));
					goto IL_0029;
				case 4:
					{
						action(conf);
						return;
					}
					IL_0029:
					num = 0;
					break;
				}
			}
		}

		private void UpdateSelectedState(int newSelectedIndex)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					if (newSelectedIndex < 0)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					((Pnl_StyleList)(this)).SetItemSelected((_selectedIndex), (((byte)(0))) != 0);
					goto IL_0080;
				case 0:
					((Pnl_StyleList)(this)).SetItemSelected((newSelectedIndex), (((byte)(1))) != 0);
					return;
				case 3:
					if (_selectedIndex >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0080;
				case 6:
					num = ((_selectedIndex != newSelectedIndex) ? 3 : 0);
					break;
				case 1:
					if (newSelectedIndex >= _skillList.Count)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					{
						((Pnl_StyleList)(this)).SetItemSelected((newSelectedIndex), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						_selectedIndex = newSelectedIndex;
						return;
					}
					IL_0080:
					num = 5;
					break;
				}
			}
		}

		private void SetItemSelected(int index, bool selected)
		{
			Item_ChipBoxLogic value2 = default;
			Item_ChipBoxLogic_Small value = default;
						goto __obf_state_1316_default;
			__obf_state_1316_3:
				if (_activeType2BySkillIndex.TryGetValue(index, out value2) && value2 != null)
				{
					goto __obf_state_1316_2;
				}
				return;
			__obf_state_1316_2:
				((Item_ChipBoxLogic)(value2)).SetSelectState(((selected ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_1316_4:
				((Item_ChipBoxLogic_Small)(value)).SetSelectState(((selected ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0034;
			__obf_state_1316_default:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_1316_1;
			__obf_state_1316_1:
				{
					if (_activeType1BySkillIndex.TryGetValue(index, out value) && value != null)
					{
						goto __obf_state_1316_4;
					}
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_1316_3;


		}

		private Item_ChipBoxLogic_Small EnsureType1Item(int index)
		{
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((_type1Items.Count <= index) ? 1 : 0);
						continue;
					case 0:
						return _type1Items[index];
					}
					break;
				}
				_type1Items.Add(((Pnl_StyleList)(this)).CreateItem<Item_ChipBoxLogic_Small>((string)("VGameUI/Common/Prefabs/Item/Item_ChipBoxLogic_Small.prefab")));
			}
		}

		private Item_ChipBoxLogic EnsureType2Item(int index)
		{
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((_type2Items.Count > index) ? 1 : 0);
						continue;
					case 1:
						return _type2Items[index];
					}
					break;
				}
				_type2Items.Add(((Pnl_StyleList)(this)).CreateItem<Item_ChipBoxLogic>((string)("VGameUI/Common/Prefabs/Item/Item_ChipBoxLogic.prefab")));
			}
		}

		private T CreateItem<T>(string assPath) where T : UIBase
		{
			T val = YIUIFactory.CreateCommon<T>(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath)));
			RectTransform rectTransform = ((UnityEngine.Object)(((ScrollRect)(((Pnl_StyleListBase)(this)).u_ComLoopScrollVerticalScrollRect)).content) != (UnityEngine.Object)(null) ? ((ScrollRect)(((Pnl_StyleListBase)(this)).u_ComLoopScrollVerticalScrollRect)).content : OwnerRectTransform);
			((Transform)(val.OwnerRectTransform)).SetParent((Transform)(rectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			return val;
		}

		private void SetTypeItemsInactiveFrom(int type1StartIndex, int type2StartIndex)
		{
			int num = 8;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = type1StartIndex;
					goto IL_007d;
				case 9:
					((GameObject)(_type2Items[num3].OwnerGameObject)).SetActive((((byte)(0))) != 0);
					break;
				case 5:
					if (_type2Items[num3] != null)
					{
						num = 9;
						continue;
					}
					break;
				case 7:
					if (_type1Items[num2] != null)
					{
						num = 6;
						continue;
					}
					goto IL_00a8;
				case 0:
					num3 = type2StartIndex;
					goto IL_00b3;
				case 1:
					if (num3 < _type2Items.Count)
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					num = ((num2 >= _type1Items.Count) ? 0 : 7);
					continue;
				case 6:
					((GameObject)(_type1Items[num2].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00a8;
				case 4:
					num3 += 1;
					goto IL_00b3;
				case 2:
					{
						num2 += 1;
						goto IL_007d;
					}
					IL_007d:
					num = 3;
					continue;
					IL_00b3:
					num = 1;
					continue;
					IL_00a8:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		private void SetAllItemInactive()
		{
			_activeType1BySkillIndex.Clear();
			_activeType2BySkillIndex.Clear();
			((Pnl_StyleList)(this)).SetTypeItemsInactiveFrom((0), (0));
		}

		private void ScheduleScrollToSelectedItem(int index)
		{
						goto __obf_state_1317_default;
			__obf_state_1317_0:
				SchedulerMgr.KillCoroutine((Coroutine)(_scrollToSelectedCoroutine));
				_scrollToSelectedCoroutine = null;
				goto IL_004d;
			__obf_state_1317_default:
				if (_scrollToSelectedCoroutine != null)
				{
					goto __obf_state_1317_0;
				}
				goto IL_004d;
			__obf_state_1317_1:
				{
					_scrollToSelectedCoroutine = SchedulerMgr.RunCoroutine((IEnumerator)(((Pnl_StyleList)(this)).DelayScrollToSelectedItem((index))));
					return;
				}
			IL_004d:
				goto __obf_state_1317_1;


		}

		[IteratorStateMachine(typeof(<DelayScrollToSelectedItem>d__27))]
		private IEnumerator DelayScrollToSelectedItem(int index)
		{
			return new <DelayScrollToSelectedItem>d__27(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				index = index
			};
		}

		private unsafe bool TryScrollToSelectedItem(int index)
		{
			int num = 10;
			RectTransform rectTransform = default;
			object obj2 = default;
			ScrollRect scrollRect = default;
			Bounds bounds3 = default;
			Bounds bounds2 = default;
			RectTransform rectTransform2 = default;
			Bounds bounds = default;
			float num3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					rectTransform = (RectTransform)obj2;
					if (!(UnityEngine.Object)(scrollRect) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0244;
				case 12:
					if (!(UnityEngine.Object)(((ScrollRect)(scrollRect)).content) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0244;
				case 9:
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						goto IL_0244;
					}
					num = 3;
					break;
				case 7:
				{
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((ScrollRect)(scrollRect)).content));
					Rect rect = ((RectTransform)(rectTransform)).rect;
					Vector3 center = (Vector3)(((Rect*)((nint)(&rect)))->center);
					rect = ((RectTransform)(rectTransform)).rect;
					bounds3 = new Bounds(center, (Vector3)(((Rect*)((nint)(&rect)))->size));
					bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(rectTransform), (Transform)(rectTransform2));
					bounds = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(rectTransform), (Transform)(((ScrollRect)(scrollRect)).content));
					num3 = ((Bounds*)((nint)(&bounds)))->size.y - ((Bounds*)((nint)(&bounds3)))->size.y;
					num = ((!(num3 <= 1913848805)) ? 11 : 4);
					break;
				}
				case 5:
					num = ((UnityEngine.Object)(((ScrollRect)(scrollRect)).viewport) != (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					obj = ((ScrollRect)(scrollRect)).viewport;
					goto IL_02ae;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					rectTransform2 = ((Pnl_StyleList)(this)).GetItemRect((index));
					num = ((UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null) ? 0 : 7);
					break;
				case 1:
					obj = ((UnityEngine.Component)(scrollRect)).transform as RectTransform;
					goto IL_02ae;
				default:
					scrollRect = ((Pnl_StyleListBase)(this)).u_ComLoopScrollVerticalScrollRect;
					if ((UnityEngine.Object)(scrollRect) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					obj = null;
					goto IL_02ae;
				case 11:
					{
						float num2 = ExprUtility.Subtract((((Bounds*)((nint)(&bounds)))->max.y - ((Bounds*)((nint)(&bounds2)))->center.y), (((Bounds*)((nint)(&bounds3)))->extents.y));
						num2 = Mathf.Clamp((num2), (1913848805), (num3));
						float num4 = ExprUtility.Subtract((1908845755), (ExprUtility.Divide((num2), (num3))));
						((ScrollRect)(scrollRect)).verticalNormalizedPosition = (Mathf.Clamp01((num4)));
						return (byte)(1) != 0;
					}
					IL_0244:
					num = 8;
					break;
					IL_02ae:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private RectTransform GetItemRect(int index)
		{
			int num = 7;
			Item_ChipBoxLogic value2 = default;
			Item_ChipBoxLogic_Small value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return value2.OwnerRectTransform;
				case 2:
					if ((UnityEngine.Object)(value2.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				case 8:
					if ((UnityEngine.Object)(value.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					return value.OwnerRectTransform;
				case 5:
					if (((GameObject)(value2.OwnerGameObject)).activeSelf)
					{
						num = 1;
						continue;
					}
					goto IL_0051;
				case 6:
					if (_activeType2BySkillIndex.TryGetValue(index, out value2) && value2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 4:
					if (((GameObject)(value.OwnerGameObject)).activeSelf)
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (index < ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					num = 6;
					continue;
				case 0:
					{
						if (_activeType1BySkillIndex.TryGetValue(index, out value) && value != null)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_0051:
					num = 0;
					continue;
				}
				break;
			}
			return null;
		}

		public void Show()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					break;
				case 0:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-639625066), (639655095))), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((ETTask)(((Animator)(((Pnl_StyleListBase)(this)).u_ComPnl_StyleListAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Hide>d__31))]
		public unsafe ETTask Hide()
		{
			<Hide>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
