namespace VGame.YIUI.SkillDisplayHud
{
	public sealed class Item_SkillTips : Item_SkillTipsBase
	{
		[CompilerGenerated]
		private sealed class <DelayRebuildLayout>d__11 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Item_SkillTips <>4__this;

			float IEnumerator<float>.Current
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
			public <DelayRebuildLayout>d__11(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				int num2 = default;
				Item_SkillTips item_SkillTips = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					case 0:
						num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
						break;
					default:
						num2 = <>1__state;
						item_SkillTips = <>4__this;
						num = ((num2 == 0) ? 3 : 0);
						break;
					case 3:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 1:
						<>1__state = -1;
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Item_SkillTipsBase)(item_SkillTips)).u_ComInfoRectTransform));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
		private struct <Hide>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillTips item_SkillTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((UIStateBinder)(((Item_SkillTipsBase)(item_SkillTips)).u_ComIsActive)).ApplyState((0));
							goto end_IL_0037;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!item_SkillTips._isActive)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ae;
						default:
							{
								eTTask = ((ETTask)(((Animator)(((Item_SkillTipsBase)(item_SkillTips)).u_ComItem_SkillTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_00ae;
							}
							IL_00ae:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0037:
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

		private bool _isActive;

		protected override void Initialize()
		{
			((UIStateBinder)(((Item_SkillTipsBase)(this)).u_ComIsActive)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SwitchActive(bool isActive)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_SkillTips)(this)).Show();
					return;
				default:
					_isActive = isActive;
					num = (isActive ? 2 : 0);
					break;
				case 0:
					((ETTask)(((Item_SkillTips)(this)).Hide())).Coroutine();
					return;
				}
			}
		}

		public void Show()
		{
			((ETTask)(((Animator)(((Item_SkillTipsBase)(this)).u_ComItem_SkillTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
			((UIStateBinder)(((Item_SkillTipsBase)(this)).u_ComIsActive)).ApplyState((1));
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Item_SkillTipsBase)(this)).u_ComInfoRectTransform));
		}

		[AsyncStateMachine(typeof(<Hide>d__8))]
		public unsafe ETTask Hide()
		{
			<Hide>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetCfg(PassiveSkill cfg)
		{
			((ETTask)(((Image)(((Item_SkillTipsBase)(this)).u_ComImg_SkillImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(cfg)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
			((TMP_Text)(((Item_SkillTipsBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((PassiveSkill)(cfg)).Name), (((byte)(1))) != 0);
			((TMP_Text)(((Item_SkillTipsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(((PassiveSkill)(cfg)).Desc), (((byte)(1))) != 0);
		}

		public void RebuildLayout()
		{
			Timing.RunCoroutine((IEnumerator<float>)(((Item_SkillTips)(this)).DelayRebuildLayout()), (GameObject)(OwnerGameObject));
		}

		[IteratorStateMachine(typeof(<DelayRebuildLayout>d__11))]
		private IEnumerator<float> DelayRebuildLayout()
		{
			return new <DelayRebuildLayout>d__11(0)
			{
				<>4__this = this
			};
		}

		public void SetCharacterIcon(int configId)
		{
			switch ((configId != 0) ? 0 : 1)
			{
			default:
				((GameObject)(((UnityEngine.Component)(((Item_SkillTipsBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				break;
			case 0:
				((GameObject)(((UnityEngine.Component)(((Item_SkillTipsBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((ETTask)(((Image)(((Item_SkillTipsBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((configId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				break;
			}
		}
	}
}
