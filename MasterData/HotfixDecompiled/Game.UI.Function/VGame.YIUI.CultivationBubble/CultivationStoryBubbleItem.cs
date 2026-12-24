namespace VGame.YIUI.CultivationBubble
{
	public sealed class CultivationStoryBubbleItem : CultivationStoryBubbleItemBase, ICultivationBubbleItem, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStoryBubbleItem <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryBubbleItem cultivationStoryBubbleItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							<version>5__2 = (cultivationStoryBubbleItem._animVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
							cultivationStoryBubbleItem._hiding = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask)(((Animator)(((CultivationStoryBubbleItemBase)(cultivationStoryBubbleItem)).u_ComCultivationStoryBubbleItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0063;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == cultivationStoryBubbleItem._animVersion)
							{
								num2 = 6;
								continue;
							}
							break;
						default:
							if ((UnityEngine.Object)(cultivationStoryBubbleItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							if (((GameObject)(cultivationStoryBubbleItem.OwnerGameObject)).activeSelf)
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							if (!cultivationStoryBubbleItem._hiding)
							{
								num2 = 3;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 6:
							{
								cultivationStoryBubbleItem._hiding = (byte)(0) != 0;
								((UIBase)(cultivationStoryBubbleItem)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0063:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStoryBubbleItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStoryBubbleItem cultivationStoryBubbleItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							cultivationStoryBubbleItem._animVersion += 1;
							cultivationStoryBubbleItem._hiding = (byte)(0) != 0;
							((UIBase)(cultivationStoryBubbleItem)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(((CultivationStoryBubbleItemBase)(cultivationStoryBubbleItem)).u_ComCultivationStoryBubbleItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_014a;
						default:
							if ((UnityEngine.Object)(cultivationStoryBubbleItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 2;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014a;
						case 4:
							if (!cultivationStoryBubbleItem._hiding)
							{
								break;
							}
							goto IL_0194;
						case 2:
							if (((GameObject)(cultivationStoryBubbleItem.OwnerGameObject)).activeSelf)
							{
								num2 = 4;
								continue;
							}
							goto IL_0194;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0194:
							num2 = 6;
							continue;
							IL_014a:
							num2 = 3;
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

		private const int SoundClickBubble = 30023;

		private bool lastEnabled;

		private UIButton[] _entryButtons;

		private int _animVersion;

		private bool _hiding;

		private cfg.ip_character.IPCharacterEnum _ownerIP;

		public ICultivationBubbleTag Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		protected override void Initialize()
		{
			_entryButtons = ((GameObject)(OwnerGameObject)).GetComponentsInChildren<UIButton>((((byte)(1))) != 0);
		}

		protected override void OnDestroy()
		{
			((UISpineController)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconUISpineController)).Stop();
		}

		protected override void OnDisable()
		{
						goto __obf_state_805_default;
			__obf_state_805_default:
				if (lastEnabled)
				{
					goto __obf_state_805_0;
				}
				goto IL_0022;
			__obf_state_805_0:
				lastEnabled = (byte)(0) != 0;
				((Transform)(((CultivationStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform)).SetLocalScale((1913848805), (1908845755), (1908845755));
				goto IL_0022;
			__obf_state_805_1:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
					return;
				}
			IL_0022:
				goto __obf_state_805_1;


		}

		protected override void OnEnable()
		{
						goto __obf_state_806_default;
			__obf_state_806_1:
				lastEnabled = (byte)(1) != 0;
				((Animator)(((CultivationStoryBubbleItemBase)(this)).u_ComCultivationStoryBubbleItemAnimator)).Play((UIAnimNameDefine.ShowHash));
				goto IL_004f;
			__obf_state_806_default:
				if (!lastEnabled)
				{
					goto __obf_state_806_1;
				}
				goto IL_004f;
			__obf_state_806_2:
				{
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
					return;
				}
			IL_004f:
				goto __obf_state_806_2;


		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			IStoryDataProvider storyDataProvider = default;
			int result = default;
						goto __obf_state_807_default;
			__obf_state_807_1:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((result));
					if (_ownerIP != iPCharacterEnum)
					{
						return;
					}
					goto __obf_state_807_0;
				}
			__obf_state_807_2:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					goto __obf_state_807_1;
				}
				return;
			__obf_state_807_5:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_807_2;
			__obf_state_807_3:
				if (evt.Type != (EGuideSpecialTargetType)2004)
				{
					return;
				}
				goto __obf_state_807_5;
			__obf_state_807_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_807_3;
			__obf_state_807_0:
				evt.Result = ((CultivationStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform;
				return;


		}

		protected override void OnEventClickAction()
		{
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData = default;
						goto __obf_state_808_default;
			__obf_state_808_0:
				cultivationBubbleLogicStoryData = ((CultivationStoryBubbleItem)(this)).Data as CultivationBubbleLogicStoryData;
				if (cultivationBubbleLogicStoryData == null)
				{
					return;
				}
				goto __obf_state_808_2;
			__obf_state_808_default:
				if (((Selectable)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_BGUIButton)).interactable)
				{
					goto __obf_state_808_0;
				}
				return;
			__obf_state_808_2:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30023), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				((ETTask<ECultivationStoryEndType>)(CultivationStoryUtil.PlayBubbleStory((cfg.ip_character.IPCharacterEnum)((int)((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Owner), (cfg.Cultivation.EBubbleType)((int)((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).BubbleType), (System.Action)(new System.Action(OnStoryAccepted))))).Coroutine();
				return;


		}

		private void OnStoryAccepted()
		{
			((CultivationStoryBubbleItem)(this)).SetEntryInteractable((((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = "GuideCompleteKey_LeaderBubbleClick"
			}));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
		}

		private void SetEntryInteractable(bool interactable)
		{
			UIButton[] entryButtons = default;
			int num2 = default;
						goto __obf_state_809_default;
			__obf_state_809_1:
				((Selectable)(entryButtons[num2])).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0052;
			__obf_state_809_0:
				if (num2 < entryButtons.Length)
				{
					goto __obf_state_809_1;
				}
				return;
			__obf_state_809_default:
				{
					entryButtons = _entryButtons;
					num2 = 0;
					goto IL_0052;
				}
			IL_0052:
				goto __obf_state_809_0;


		}

		public void Update()
		{
			int num = 3;
			CultivationBubbleLogicStoryData cultivationBubbleLogicStoryData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_ownerIP = ((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Owner;
					((UnityEngine.Object)(((CultivationStoryBubbleItem)(this)).Owner)).name = (string)(ZString.Format((string)("Story_{0}_IP_{1}"), (((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).LogicID), (cfg.ip_character.IPCharacterEnum)((int)((CultivationBubbleLogicStoryData)(cultivationBubbleLogicStoryData)).Owner)));
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationStoryBubbleItem)(this)).SetEntryInteractable((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = (((CultivationStoryBubbleItem)(this)).UpdateText((cultivationBubbleLogicStoryData.TextID)) ? 4 : 2);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					cultivationBubbleLogicStoryData = ((CultivationStoryBubbleItem)(this)).Data as CultivationBubbleLogicStoryData;
					num = ((cultivationBubbleLogicStoryData == null) ? 1 : 0);
					break;
				case 2:
					((CultivationStoryBubbleItem)(this)).UpdateImage((string)(cultivationBubbleLogicStoryData.IconPath), (cultivationBubbleLogicStoryData.EmojiID));
					return;
				}
			}
		}

		private bool UpdateText(int description)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = YIUIL10N.GetText((description));
					num = (string.IsNullOrEmpty(text) ? 0 : 1);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).gameObject)).Active((((byte)(1))) != 0);
					((TMP_Text)(((CultivationStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).text = (string)(text);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private void UpdateImage(string icon, int emoji)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((UISpineController)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconUISpineController)).Stop();
					if (((CultivationStoryBubbleItem)(this)).UpdateEmoji((emoji)))
					{
						return;
					}
					break;
				case 1:
					((CultivationStoryBubbleItem)(this)).UpdateIcon((string)(icon));
					return;
				}
				num = 1;
			}
		}

		private bool UpdateEmoji(int emojiID)
		{
			int num = 0;
			Emoji emoji = default;
			while (true)
			{
				switch (num)
				{
				default:
					emoji = ((TbEmoji)(((Tables)(CfgManager.tables)).TbEmoji)).GetOrDefault((emojiID));
					num = ((emoji == null) ? 2 : 1);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Behaviour)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).enabled = (((byte)(0))) != 0;
					((UISpineController)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconUISpineController)).Play((SpineType)(0), (string)(((Emoji)(emoji)).Atlas), (string)(((Emoji)(emoji)).AnimName), (((byte)(1))) != 0, (-1530698754), (-1530698754), (ExprUtility.Multiply((-1691519837), (0))));
					return (byte)(1) != 0;
				}
			}
		}

		private void UpdateIcon(string iconName)
		{
			int num = 0;
			Icon icon = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)(0))) != 0);
					return;
				default:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(iconName));
					num = ((icon != null) ? 2 : 1);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)(1))) != 0);
					((Behaviour)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).enabled = (((byte)(1))) != 0;
					((ETTask)(((Image)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconImage)).SetImageSprite((string)(((Icon)(icon)).Path), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
			}
		}

		public void SetAnchoredPosition(Vector2 position)
		{
			((RectTransform)(OwnerRectTransform)).anchoredPosition = (position);
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__26))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__27))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnRelease()
		{
			_animVersion += 1;
			_hiding = (byte)(0) != 0;
			((CultivationStoryBubbleItem)(this)).Data = (ICultivationBubbleTag)(null);
			((UISpineController)(((CultivationStoryBubbleItemBase)(this)).u_ComImg_IconUISpineController)).Stop();
		}
	}
}
