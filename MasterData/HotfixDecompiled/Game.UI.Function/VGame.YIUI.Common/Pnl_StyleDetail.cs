namespace VGame.YIUI.Common
{
	public sealed class Pnl_StyleDetail : Pnl_StyleDetailBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pnl_StyleDetail <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pnl_StyleDetail pnl_StyleDetail = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((GameObject)(((UnityEngine.Component)(((Pnl_StyleDetailBase)(pnl_StyleDetail)).u_ComVideoContentRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((Animator)(((Pnl_StyleDetailBase)(pnl_StyleDetail)).u_ComPnl_StyleDetailAnimator)).PlayAndWaitAnimation((string)("pnl_StyleDetail_Hide"), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0198;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0198;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(pnl_StyleDetail)).SetActive((((byte)(0))) != 0);
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
								break;
							}
							IL_0198:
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

		[CompilerGenerated]
		private sealed class <SmoothScroll>d__38 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public ScrollRect scrollRect;

			public float duration;

			public float targetPosition;

			private float <startPosition>5__2;

			private float <elapsed>5__3;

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
			public <SmoothScroll>d__38(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				int num2 = default;
				float num5 = default;
				float num4 = default;
				while (true)
				{
					float num3;
					switch (num)
					{
					case 1:
						num = ((num2 == (1)) ? 7 : 5);
						break;
					case 9:
					{
						float num6 = num5;
						((ScrollRect)(scrollRect)).verticalNormalizedPosition = (Mathf.Lerp((<startPosition>5__2), (targetPosition), (num6)));
						<>2__current = null;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					case 7:
						<>1__state = -1;
						goto IL_00ec;
					case 5:
						return (byte)(0) != 0;
					case 6:
						<elapsed>5__3 = ExprUtility.Add((<elapsed>5__3), (Time.deltaTime));
						num4 = Mathf.Clamp01((<elapsed>5__3 / duration));
						num = ((num4 < 1671585825) ? 10 : 4);
						break;
					case 10:
						num3 = -1492999995 * num4 * num4;
						goto IL_01fa;
					case 2:
						<>1__state = -1;
						<startPosition>5__2 = ((ScrollRect)(scrollRect)).verticalNormalizedPosition;
						<elapsed>5__3 = 1913848805;
						goto IL_00ec;
					default:
						num2 = <>1__state;
						num = ((num2 != 0) ? 1 : 2);
						break;
					case 4:
						num3 = 943836882 + ExprUtility.Subtract((454113491), (-1492999995 * num4)) * num4;
						goto IL_01fa;
					case 0:
						num = ((<elapsed>5__3 < duration) ? 6 : 8);
						break;
					case 8:
						{
							((ScrollRect)(scrollRect)).verticalNormalizedPosition = (targetPosition);
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_00ec:
						num = 0;
						break;
						IL_01fa:
						num5 = num3;
						num = 9;
						break;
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

		private const int SkillDemoTitleTextId = 201033;

		private const int SkillDescriptionTitleTextId = 201034;

		private const int StyleDemoTitleTextId = 201035;

		private const int StyleDescriptionTitleTextId = 201036;

		private RectTransform _content;

		private VerticalLayoutGroup _layoutGroup;

		private int _originalBottomPadding;

		private List<Item_StyleTxtContent> _itemList = new List<Item_StyleTxtContent>();

		private Coroutine _smoothScrollCoroutine;

		private string _originPanel;

		private List<CNumericSkill> _numericSkillList;

		private int _playerLogic;

		private int _selectedSkillIndex;

		private static readonly Color ColorSelectedUnlocked = (Color)(new Color32((byte)(255), (byte)(254), (byte)117, (byte)(255)));

		private static readonly Color ColorSelectedLocked = (Color)(new Color32((byte)(255), (byte)(153), (byte)51, (byte)(255)));

		private static readonly Color ColorUnselectedUnlocked = Color.white;

		private static readonly Color ColorUnselectedLocked = (Color)(new Color32((byte)187, (byte)187, (byte)187, (byte)(255)));

		private const float ITEM_HEIGHT = 155.97f;

		private const float ITEM_SPACING = 45f;

		private const float CONTENT_TOP_PADDING = 0f;

		protected override void Initialize()
		{
			int num = 3;
			Pnl_StyleDetail pnl_StyleDetail3 = default;
			Pnl_StyleDetail pnl_StyleDetail = default;
			int originalBottomPadding = default;
			while (true)
			{
				Pnl_StyleDetail pnl_StyleDetail2;
				int num2;
				switch (num)
				{
				case 0:
					pnl_StyleDetail2 = pnl_StyleDetail3;
					num2 = ((RectOffset)(((LayoutGroup)(_layoutGroup)).padding)).bottom;
					goto IL_00b0;
				case 1:
					pnl_StyleDetail2 = pnl_StyleDetail3;
					num2 = 0;
					goto IL_00b0;
				case 2:
					{
						pnl_StyleDetail._originalBottomPadding = originalBottomPadding;
						((CriVideoPanel)(((Pnl_StyleDetailBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetStyle((EBottomPanelStyle)(ExprUtility.Multiply((-1691519837), (0))));
						((CriVideoPanel)(((Pnl_StyleDetailBase)(this)).u_ComCriVideoPanelCriVideoPanel)).CanOperate = (((byte)(0))) != 0;
						return;
					}
					IL_00b0:
					originalBottomPadding = num2;
					pnl_StyleDetail = pnl_StyleDetail2;
					num = 2;
					continue;
				}
				_content = ((ScrollRect)(((Pnl_StyleDetailBase)(this)).u_ComScrollRectScrollRectScrollRect)).content;
				_layoutGroup = ((UnityEngine.Component)(_content)).GetComponent<VerticalLayoutGroup>();
				if (!(UnityEngine.Object)(_layoutGroup) != (UnityEngine.Object)(null))
				{
					pnl_StyleDetail3 = this;
					num = 1;
				}
				else
				{
					pnl_StyleDetail3 = this;
					num = 0;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_1312_default;
			__obf_state_1312_default:
				if (!string.IsNullOrEmpty(_originPanel))
				{
					goto __obf_state_1312_1;
				}
				return;
			__obf_state_1312_0:
				((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).OpenSpecialPanelNumberLog((string)("Pnl_StyleDetail"), (string)(_originPanel));
				return;
			__obf_state_1312_1:
				if (((PlayerComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<PlayerComponent>())).bFromLogin)
				{
					goto __obf_state_1312_0;
				}
				return;


		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((Pnl_StyleDetail)(this)).ClearAllItems();
		}

		protected override void OnEventCloseAction()
		{
			((Pnl_StyleDetail)(this)).Hide();
		}

		protected override void OnEventSkillDetailsAction()
		{
		}

		public void InitPos(bool isLeft)
		{
			((UIStateBinder)(((Pnl_StyleDetailBase)(this)).u_ComPos)).ApplyState(((isLeft ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetTag(EStyleTag tag)
		{
			((UIStateBinder)(((Pnl_StyleDetailBase)(this)).u_ComColor)).ApplyState(((int)tag));
		}

		private void RefreshView(string name, string des, string videoPath, string originPanel, bool isStyle, bool isOpen = true)
		{
						goto __obf_state_1313_default;
			__obf_state_1313_3:
				((GameObject)(((UnityEngine.Component)(((Pnl_StyleDetailBase)(this)).u_ComPnl_StyleDetailRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_016b;
			__obf_state_1313_default:
				_numericSkillList = null;
				_originPanel = originPanel;
				((TMP_Text)(((Pnl_StyleDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(5), (string)(name), (((byte)(1))) != 0);
				((Pnl_StyleDetail)(this)).RefreshSectionTitles(((isStyle ? ((byte)1) : ((byte)0))) != 0);
				if (isOpen)
				{
					goto __obf_state_1313_3;
				}
				goto IL_016b;
			__obf_state_1313_2:
				{
					((Pnl_StyleDetail)(this)).RefreshDescription((string)(des.Replace((char)13, (char)ExprUtility.Add((-201418147), (201418157)))));
					bool flag = string.IsNullOrEmpty(videoPath);
					((GameObject)(((UnityEngine.Component)(((Pnl_StyleDetailBase)(this)).u_ComImg_TitleBgRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Pnl_StyleDetailBase)(this)).u_ComVideoContentRectTransform)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Pnl_StyleDetailBase)(this)).u_ComLayoutRectTransform));
					if (flag)
					{
						return;
					}
					goto __obf_state_1313_1;
				}
			__obf_state_1313_1:
				{
					((CriVideoPanel)(((Pnl_StyleDetailBase)(this)).u_ComCriVideoPanelCriVideoPanel)).SetVideoAutoSound((string)(videoPath), (((byte)(1))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				}
			IL_016b:
				goto __obf_state_1313_2;


		}

		public void RefreshView(CCharacterStyle conf, string originPanel, bool isOpen = true, bool hasBtn = true)
		{
			int num = 2;
			Pnl_StyleDetail pnl_StyleDetail3 = default;
			Pnl_StyleDetail pnl_StyleDetail = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				Pnl_StyleDetail pnl_StyleDetail2;
				int num3;
				switch (num)
				{
				case 3:
					pnl_StyleDetail2 = pnl_StyleDetail3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0070;
				case 1:
					pnl_StyleDetail2 = pnl_StyleDetail3;
					num3 = 0;
					goto IL_0070;
				case 0:
					{
						((Pnl_StyleDetailBase)(pnl_StyleDetail)).ApplyStateHasBtn((Pnl_StyleDetailBase.EHasBtn)(num2));
						((Pnl_StyleDetail)(this)).RefreshView((string)(((CCharacterStyle)(conf)).Name), (string)(text), (string)(((CCharacterStyle)(conf)).VideoPath), (string)(originPanel), (((byte)(1))) != 0, ((isOpen ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0070:
					num2 = num3;
					pnl_StyleDetail = pnl_StyleDetail2;
					num = 0;
					continue;
				}
				text = CharacterStyleDescription.GetText((CCharacterStyle)(conf));
				if (!hasBtn)
				{
					pnl_StyleDetail3 = this;
					num = 3;
				}
				else
				{
					pnl_StyleDetail3 = this;
					num = 1;
				}
			}
		}

		public void RefreshView(CCharacterSkill conf, string originPanel, bool isOpen = true)
		{
			((Pnl_StyleDetailBase)(this)).ApplyStateHasBtn((Pnl_StyleDetailBase.EHasBtn)(0));
			((Pnl_StyleDetail)(this)).RefreshView((string)(((CCharacterSkill)(conf)).Name), (string)(((CCharacterSkill)(conf)).Desc), (string)(((CCharacterSkill)(conf)).VideoPath), (string)(originPanel), (((byte)(0))) != 0, ((isOpen ? ((byte)1) : ((byte)0))) != 0);
		}

		public void RefreshView(CNumericSkill conf, string originPanel)
		{
			((Pnl_StyleDetailBase)(this)).ApplyStateHasBtn((Pnl_StyleDetailBase.EHasBtn)(1));
			((Pnl_StyleDetail)(this)).RefreshView((string)(((CNumericSkill)(conf)).Name), (string)(NumericSkillDescription.GetText((((CNumericSkill)(conf)).Id), (NumericSkillDescriptionKind)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0)), (string)(((CNumericSkill)(conf)).VideoPath), (string)(originPanel), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}

		private void RefreshSectionTitles(bool isStyle)
		{
			int num = 5;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI7 = default;
			int num5 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				int num3;
				TextMeshProUGUI textMeshProUGUI4;
				int num4;
				switch (num)
				{
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = 201034;
					goto IL_00f7;
				case 2:
				{
					((TMP_Text)(textMeshProUGUI7)).SetText((string)(Lang.GetText((num5), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					TextMeshProUGUI textMeshProUGUI8 = ((Pnl_StyleDetailBase)(this)).u_ComTxt_DescriptionTitleTextMeshProUGUI;
					if (!isStyle)
					{
						textMeshProUGUI3 = textMeshProUGUI8;
						num = 4;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI8;
						num = 3;
					}
					break;
				}
				case 6:
					textMeshProUGUI4 = textMeshProUGUI5;
					num4 = 201033;
					goto IL_00d0;
				default:
				{
					TextMeshProUGUI textMeshProUGUI6 = ((Pnl_StyleDetailBase)(this)).u_ComTxt_DemoTitleTextMeshProUGUI;
					if (!isStyle)
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 6;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 0;
					}
					break;
				}
				case 0:
					textMeshProUGUI4 = textMeshProUGUI5;
					num4 = 0x3488DA24 ^ 881576815;
					goto IL_00d0;
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					num3 = 201036;
					goto IL_00f7;
				case 1:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(1))) != 0);
						return;
					}
					IL_00f7:
					num2 = num3;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					break;
					IL_00d0:
					num5 = num4;
					textMeshProUGUI7 = textMeshProUGUI4;
					num = 2;
					break;
				}
			}
		}

		public void RefreshView(List<CNumericSkill> allConfs, int selectedIndex, int playerLogic, string originPanel, bool isOpen = false)
		{
			int num;
			if (allConfs != null)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 6:
					if (selectedIndex >= allConfs.Count)
					{
						goto IL_0045;
					}
					if (isOpen)
					{
						num = 2;
						continue;
					}
					goto IL_0055;
				case 5:
					Log.LogError((string)($"Pnl_StyleDetail.RefreshView: selectedIndex {selectedIndex} out of range [0, {allConfs.Count})"));
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Pnl_StyleDetailBase)(this)).u_ComPnl_StyleDetailRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0055;
				case 1:
					if (selectedIndex >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_0045;
				case 3:
					Log.LogError((string)("Pnl_StyleDetail.RefreshView: allConfs is null or empty"));
					return;
				case 0:
					{
						_originPanel = originPanel;
						_playerLogic = playerLogic;
						_selectedSkillIndex = selectedIndex;
						_numericSkillList = allConfs;
						CNumericSkill cNumericSkill = allConfs[selectedIndex];
						((TMP_Text)(((Pnl_StyleDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(5), (string)(ZString.Format((string)("逻辑{0} | {1}"), (((CNumericSkill)(cNumericSkill)).UnlockValue), (string)(((CNumericSkill)(cNumericSkill)).Name))), (((byte)(1))) != 0);
						((Pnl_StyleDetail)(this)).RefreshSectionTitles((((byte)(0))) != 0);
						((TMP_Text)(((Pnl_StyleDetailBase)(this)).u_ComTxt_LevelunlockTextMeshProUGUI)).SetText((string)(ZString.Format((string)("当前逻辑：<color=#fffe75>{0}</color>"), (playerLogic))), (((byte)(1))) != 0);
						((Pnl_StyleDetail)(this)).CreateItemsForNumericSkills((List<CNumericSkill>)(allConfs));
						((Pnl_StyleDetail)(this)).ScrollToItem((selectedIndex));
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Pnl_StyleDetailBase)(this)).u_ComLayoutRectTransform));
						return;
					}
					IL_0055:
					num = 0;
					continue;
					IL_0045:
					num = 5;
					continue;
				}
				if (allConfs.Count != 0)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_004d;
		}

		private void CreateItemsForNumericSkills(List<CNumericSkill> allConfs)
		{
			int num = 10;
			Color color = default;
			int num2 = default;
			Item_StyleTxtContent item_StyleTxtContent = default;
			CNumericSkill cNumericSkill = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					color = ColorSelectedLocked;
					goto IL_0159;
				case 0:
					color = ColorUnselectedUnlocked;
					goto IL_0159;
				case 2:
					color = ColorSelectedUnlocked;
					goto IL_0159;
				default:
					((Pnl_StyleDetail)(this)).ClearAllItems();
					num2 = 0;
					goto IL_0063;
				case 7:
				{
					bool flag3 = num2 == allConfs.Count - (1);
					((Item_StyleTxtContent)(item_StyleTxtContent)).UpdateData((string)(ZString.Format((string)("逻辑{0} | {1}"), (((CNumericSkill)(cNumericSkill)).UnlockValue), (string)(((CNumericSkill)(cNumericSkill)).Name))), (string)(NumericSkillDescription.GetText((((CNumericSkill)(cNumericSkill)).Id), (NumericSkillDescriptionKind)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0).Replace((char)13, (char)(10))), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (color), (color));
					_itemList.Add(item_StyleTxtContent);
					goto IL_0170;
				}
				case 9:
					num = ((num2 >= allConfs.Count) ? 3 : 1);
					break;
				case 1:
					cNumericSkill = allConfs[num2];
					item_StyleTxtContent = YIUIFactory.Instantiate<Item_StyleTxtContent>((RectTransform)(_content));
					num = ((item_StyleTxtContent != null) ? 8 : 5);
					break;
				case 5:
					Log.LogError((string)($"Pnl_StyleDetail: Failed to create Item_StyleTxtContent at index {num2}"));
					goto IL_0170;
				case 8:
				{
					bool flag = ((_playerLogic < ((CNumericSkill)(cNumericSkill)).UnlockValue) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					bool flag2 = num2 == _selectedSkillIndex;
					if (!(flag2 & flag))
					{
						if (flag2)
						{
							num = 6;
							break;
						}
						if (flag)
						{
							num = 0;
							break;
						}
						color = ColorUnselectedLocked;
						goto IL_0159;
					}
					num = 2;
					break;
				}
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0063;
				case 3:
					{
						((Pnl_StyleDetail)(this)).ApplyBottomPadding();
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_content));
						return;
					}
					IL_0159:
					num = 7;
					break;
					IL_0170:
					num = 4;
					break;
					IL_0063:
					num = 9;
					break;
				}
			}
		}

		private void CreateItemsForDescription(List<TextParagraph> paragraphs)
		{
			int num = 1;
			int num2 = default;
			TextParagraph textParagraph = default;
			Item_StyleTxtContent item_StyleTxtContent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_012d;
				case 5:
					num = ((num2 >= paragraphs.Count) ? 6 : 3);
					break;
				default:
					((Pnl_StyleDetail)(this)).ClearAllItems();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012d;
				case 3:
					textParagraph = paragraphs[num2];
					item_StyleTxtContent = YIUIFactory.Instantiate<Item_StyleTxtContent>((RectTransform)(_content));
					num = ((item_StyleTxtContent == null) ? 0 : 2);
					break;
				case 2:
				{
					bool flag = num2 == ExprUtility.Subtract((paragraphs.Count), (1));
					((Item_StyleTxtContent)(item_StyleTxtContent)).UpdateData((string)(textParagraph.Title), (string)(textParagraph.Content), ((flag ? ((byte)1) : ((byte)0))) != 0);
					_itemList.Add(item_StyleTxtContent);
					goto IL_003f;
				}
				case 0:
					Log.LogError((string)($"Pnl_StyleDetail: Failed to create Item_StyleTxtContent at index {num2}"));
					goto IL_003f;
				case 6:
					{
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_content));
						return;
					}
					IL_003f:
					num = 4;
					break;
					IL_012d:
					num = 5;
					break;
				}
			}
		}

		private unsafe void ScrollToItem(int itemIndex)
		{
			int num = 2;
			float num3 = default;
			float num9 = default;
			int num8 = default;
			float num10 = default;
			float num6 = default;
			float num2 = default;
			while (true)
			{
				float num5;
				int num7;
				switch (num)
				{
				case 0:
					num3 = ExprUtility.Subtract((num9 + (float)num8), (num10));
					if (num3 <= 1913848805)
					{
						return;
					}
					num = 7;
					break;
				case 4:
					if (itemIndex >= _itemList.Count)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (itemIndex >= 0)
					{
						num = 4;
						break;
					}
					return;
				case 6:
				{
					Rect rect = ((RectTransform)(((ScrollRect)(((Pnl_StyleDetailBase)(this)).u_ComScrollRectScrollRectScrollRect)).viewport)).rect;
					num10 = ((Rect*)((nint)(&rect)))->height;
					num2 = ExprUtility.Subtract(((float)itemIndex * 1275340311), (num10 * 1671585825));
					float num11 = ExprUtility.Add((ExprUtility.Add((1913848805), ((float)_itemList.Count * -189237264))), ((float)(_itemList.Count - ExprUtility.Xor((-2097817526), (-2097817525))) * 497178723));
					if (!(UnityEngine.Object)(_layoutGroup) != (UnityEngine.Object)(null))
					{
						num6 = num11;
						num = 3;
					}
					else
					{
						num6 = num11;
						num = 5;
					}
					break;
				}
				case 1:
					if (_smoothScrollCoroutine != null)
					{
						num = 8;
						break;
					}
					goto IL_0175;
				case 3:
					num5 = num6;
					num7 = 0;
					goto IL_01e1;
				case 8:
					SchedulerMgr.KillCoroutine((Coroutine)(_smoothScrollCoroutine));
					_smoothScrollCoroutine = null;
					goto IL_0175;
				case 5:
					num5 = num6;
					num7 = ((RectOffset)(((LayoutGroup)(_layoutGroup)).padding)).bottom;
					goto IL_01e1;
				case 7:
					{
						num2 = Mathf.Clamp((num2), (1913848805), (num3));
						float num4 = 1908845755 - num2 / num3;
						_smoothScrollCoroutine = SchedulerMgr.RunCoroutine((IEnumerator)(Pnl_StyleDetail.SmoothScroll((ScrollRect)(((Pnl_StyleDetailBase)(this)).u_ComScrollRectScrollRectScrollRect), (num4), (-1530698754))));
						return;
					}
					IL_01e1:
					num8 = num7;
					num9 = num5;
					num = 0;
					break;
					IL_0175:
					num = 6;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<SmoothScroll>d__38))]
		private static IEnumerator SmoothScroll(ScrollRect scrollRect, float targetPosition, float duration)
		{
			return new <SmoothScroll>d__38(0)
			{
				scrollRect = scrollRect,
				targetPosition = targetPosition,
				duration = duration
			};
		}

		private void RefreshDescription(string desc)
		{
			List<TextParagraph> list = Lang.GetTextParagraphs((string)(desc));
			((Pnl_StyleDetail)(this)).CreateItemsForDescription((List<TextParagraph>)(list));
			((ScrollRect)(((Pnl_StyleDetailBase)(this)).u_ComScrollRectScrollRectScrollRect)).verticalNormalizedPosition = (1908845755);
		}

		private void ClearAllItems()
		{
			switch (0)
			{
			}
			List<Item_StyleTxtContent>.Enumerator enumerator = _itemList.GetEnumerator();
			try
			{
				Item_StyleTxtContent current = default;
				while (true)
				{
					IL_0088:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 0;
							continue;
						case 3:
							UnityEngine.Object.Destroy((UnityEngine.Object)(current.OwnerGameObject));
							break;
						case 1:
							if ((UnityEngine.Object)(current.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num = 3;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							if (current != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						goto IL_0088;
						continue;
						end_IL_002e:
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
			}
			_itemList.Clear();
			((Pnl_StyleDetail)(this)).RestoreBottomPadding();
		}

		private unsafe void ApplyBottomPadding()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_layoutGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					Rect rect = ((RectTransform)(((ScrollRect)(((Pnl_StyleDetailBase)(this)).u_ComScrollRectScrollRectScrollRect)).viewport)).rect;
					int num2 = Mathf.RoundToInt((((Rect*)((nint)(&rect)))->height * -1597760510));
					RectOffset rectOffset = ((LayoutGroup)(_layoutGroup)).padding;
					((LayoutGroup)(_layoutGroup)).padding = (RectOffset)(new RectOffset(((RectOffset)(rectOffset)).left, ((RectOffset)(rectOffset)).right, ((RectOffset)(rectOffset)).top, ExprUtility.Add((_originalBottomPadding), (num2))));
					return;
				}
				}
				num = 0;
			}
		}

		private void RestoreBottomPadding()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_layoutGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					RectOffset rectOffset = ((LayoutGroup)(_layoutGroup)).padding;
					((LayoutGroup)(_layoutGroup)).padding = (RectOffset)(new RectOffset(((RectOffset)(rectOffset)).left, ((RectOffset)(rectOffset)).right, ((RectOffset)(rectOffset)).top, _originalBottomPadding));
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Hide>d__43))]
		public unsafe ETTask Hide()
		{
			<Hide>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Show()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30038), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					if (((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Animator)(((Pnl_StyleDetailBase)(this)).u_ComPnl_StyleDetailAnimator)).PlayAndWaitAnimation((string)("pnl_StyleDetail"), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}
	}
}
