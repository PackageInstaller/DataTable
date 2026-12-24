namespace VGame.YIUI.CultivationBubble
{
	public sealed class CultivationRPStoryBubbleItem : CultivationRPStoryBubbleItemBase, ICultivationBubbleItem, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationRPStoryBubbleItem <>4__this;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationRPStoryBubbleItem cultivationRPStoryBubbleItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							<version>5__2 = (cultivationRPStoryBubbleItem._animVersion += 1);
							cultivationRPStoryBubbleItem._hiding = (byte)(1) != 0;
							eTTask = ((ETTask)(((Animator)(((CultivationRPStoryBubbleItemBase)(cultivationRPStoryBubbleItem)).u_ComCultivationStoryBubbleItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_016b;
						case 5:
							if (cultivationRPStoryBubbleItem._hiding)
							{
								break;
							}
							num2 = 6;
							continue;
						default:
							if ((UnityEngine.Object)(cultivationRPStoryBubbleItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 7;
							continue;
						case 7:
							if (((GameObject)(cultivationRPStoryBubbleItem.OwnerGameObject)).activeSelf)
							{
								num2 = 5;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 == cultivationRPStoryBubbleItem._animVersion)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							{
								cultivationRPStoryBubbleItem._hiding = (byte)(0) != 0;
								((UIBase)(cultivationRPStoryBubbleItem)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_016b:
							num2 = 4;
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
		private struct <PlayShowAnimation>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationRPStoryBubbleItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationRPStoryBubbleItem cultivationRPStoryBubbleItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							cultivationRPStoryBubbleItem._animVersion += ExprUtility.Xor((-2097817526), (-2097817525));
							cultivationRPStoryBubbleItem._hiding = (byte)(0) != 0;
							((UIBase)(cultivationRPStoryBubbleItem)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Animator)(((CultivationRPStoryBubbleItemBase)(cultivationRPStoryBubbleItem)).u_ComCultivationStoryBubbleItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01d6;
						default:
							if ((UnityEngine.Object)(cultivationRPStoryBubbleItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 0:
							if (((GameObject)(cultivationRPStoryBubbleItem.OwnerGameObject)).activeSelf)
							{
								num2 = 5;
								continue;
							}
							goto IL_0204;
						case 5:
							if (!cultivationRPStoryBubbleItem._hiding)
							{
								break;
							}
							goto IL_0204;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d6;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0204:
							num2 = 4;
							continue;
							IL_01d6:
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

		private const int SoundClickBubble = 30023;

		private bool lastEnabled;

		private UIButton[] _entryButtons;

		private int _animVersion;

		private bool _hiding;

		public ICultivationBubbleTag Data { get; set; }

		public GameObject Owner => OwnerGameObject;

		protected override void Initialize()
		{
			_entryButtons = ((GameObject)(OwnerGameObject)).GetComponentsInChildren<UIButton>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!lastEnabled)
					{
						return;
					}
					break;
				case 1:
					lastEnabled = (byte)(0) != 0;
					((Transform)(((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform)).SetLocalScale((1913848805), (1908845755), (1908845755));
					return;
				}
				num = 1;
			}
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (lastEnabled)
					{
						return;
					}
					break;
				case 0:
					lastEnabled = (byte)(1) != 0;
					((Animator)(((CultivationRPStoryBubbleItemBase)(this)).u_ComCultivationStoryBubbleItemAnimator)).Play((UIAnimNameDefine.ShowHash));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventClickAction()
		{
			CultivationRPBubbleItemData cultivationRPBubbleItemData = default;
						goto __obf_state_803_default;
			__obf_state_803_0:
				cultivationRPBubbleItemData = ((CultivationRPStoryBubbleItem)(this)).Data as CultivationRPBubbleItemData;
				if (cultivationRPBubbleItemData == null)
				{
					return;
				}
				goto __obf_state_803_1;
			__obf_state_803_default:
				if (!((Selectable)(((CultivationRPStoryBubbleItemBase)(this)).u_ComImg_BGUIButton)).interactable)
				{
					return;
				}
				goto __obf_state_803_0;
			__obf_state_803_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30023), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((ETTask<ECultivationStoryEndType>)(CultivationStoryUtil.PlayBubbleStory((cfg.ip_character.IPCharacterEnum)((int)((CultivationRPBubbleItemData)(cultivationRPBubbleItemData)).Owner), (cfg.Cultivation.EBubbleType)((int)cultivationRPBubbleItemData.BubbleType), (System.Action)(new System.Action(OnStoryAccepted))))).Coroutine();
				return;


		}

		private void OnStoryAccepted()
		{
			((CultivationRPStoryBubbleItem)(this)).SetEntryInteractable((((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
		}

		private void SetEntryInteractable(bool interactable)
		{
			int num = 2;
			UIButton[] entryButtons = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Selectable)(entryButtons[num2])).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
					num2 += 1;
					break;
				case 0:
					if (num2 >= entryButtons.Length)
					{
						return;
					}
					num = 1;
					continue;
				default:
					entryButtons = _entryButtons;
					num2 = 0;
					break;
				}
				num = 0;
			}
		}

		public void Update()
		{
			int num = 2;
			CultivationRPBubbleItemData cultivationRPBubbleItemData = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_RPRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				case 3:
					((UnityEngine.Object)(((CultivationRPStoryBubbleItem)(this)).Owner)).name = (string)(ZString.Format((string)("Story_{0}_IP_{1}"), (((CultivationRPBubbleItemData)(cultivationRPBubbleItemData)).LogicID), (cfg.ip_character.IPCharacterEnum)((int)((CultivationRPBubbleItemData)(cultivationRPBubbleItemData)).Owner)));
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationRPStoryBubbleItem)(this)).SetEntryInteractable((((byte)(1))) != 0);
					num = (((CultivationRPStoryBubbleItem)(this)).UpdateText((cultivationRPBubbleItemData.TextID)) ? 4 : 0);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					cultivationRPBubbleItemData = ((CultivationRPStoryBubbleItem)(this)).Data as CultivationRPBubbleItemData;
					num = ((cultivationRPBubbleItemData != null) ? 3 : 1);
					break;
				case 0:
					((CultivationRPStoryBubbleItem)(this)).UpdateIcon((cfg.Cultivation.EBubbleType)((int)cultivationRPBubbleItemData.BubbleType));
					return;
				}
			}
		}

		private bool UpdateText(int description)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = YIUIL10N.GetText((description));
					num = ((!string.IsNullOrEmpty(text)) ? 2 : 0);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).gameObject)).Active((((byte)(1))) != 0);
					((TMP_Text)(((CultivationRPStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI)).text = (string)(text);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private void UpdateIcon(cfg.Cultivation.EBubbleType bubbleType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					((CultivationRPStoryBubbleItemBase)(this)).ApplyStateBubbleRank((CultivationRPStoryBubbleItemBase.EBubbleRank)(0));
					return;
				case 0:
					if (bubbleType == (cfg.Cultivation.EBubbleType)2)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((CultivationRPStoryBubbleItemBase)(this)).ApplyStateBubbleRank((CultivationRPStoryBubbleItemBase.EBubbleRank)(1));
					return;
				default:
					((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_RPRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					num = ((bubbleType == (cfg.Cultivation.EBubbleType)(1)) ? 1 : 0);
					break;
				}
			}
		}

		public void SetAnchoredPosition(Vector2 position)
		{
						goto __obf_state_804_default;
			__obf_state_804_2:
				position.y -= 1120489511;
				goto IL_001a;
			__obf_state_804_default:
				if (((GameObject)(((UnityEngine.Component)(((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform)).gameObject)).activeSelf)
				{
					goto __obf_state_804_2;
				}
				goto IL_001a;
			__obf_state_804_1:
				{
					((RectTransform)(OwnerRectTransform)).anchoredPosition = (position);
					return;
				}
			IL_001a:
				goto __obf_state_804_1;


		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__22))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__23))]
		public unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__23 obj = default;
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
			((CultivationRPStoryBubbleItem)(this)).Data = (ICultivationBubbleTag)(null);
		}
	}
}
