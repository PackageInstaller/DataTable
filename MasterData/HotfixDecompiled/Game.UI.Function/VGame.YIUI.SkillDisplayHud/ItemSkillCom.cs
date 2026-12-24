namespace VGame.YIUI.SkillDisplayHud
{
	public sealed class ItemSkillCom : ItemSkillComBase
	{
		[CompilerGenerated]
		private sealed class <DelaySetSkillUIPos>d__16 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public ItemSkillCom <>4__this;

			public int skillId;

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
			public <DelaySetSkillUIPos>d__16(int <>1__state)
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
				ItemSkillCom itemSkillCom = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 6:
						return (byte)(0) != 0;
					case 1:
						<>1__state = -1;
						<>2__current = 338362722;
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
					{
						int num2 = <>1__state;
						itemSkillCom = <>4__this;
						num = num2 switch
						{
							2 => 5, 
							1 => 1, 
							0 => 3, 
							_ => 2, 
						};
						break;
					}
					case 5:
						<>1__state = -1;
						num = ((!(UnityEngine.Object)(itemSkillCom.OwnerRectTransform)) ? 6 : 0);
						break;
					case 0:
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetSkllBuffJumpTextPos
						{
							IsMine = ((itemSkillCom.isRightSide ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))),
							SkillId = skillId,
							Pos = ((UICameraMgr)(UICameraMgr.Instance)).UIPosToCanvasPos((((Transform)(itemSkillCom.OwnerRectTransform)).position))
						}));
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

		[CompilerGenerated]
		private sealed class <TimeOutDeactive>d__20 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public ItemSkillCom <>4__this;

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
			public <TimeOutDeactive>d__20(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				int num2 = default;
				ItemSkillCom itemSkillCom = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((-2146324607));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 3:
						num = ((num2 == (1)) ? 1 : 4);
						break;
					default:
						num2 = <>1__state;
						itemSkillCom = <>4__this;
						num = ((num2 != 0) ? 3 : 0);
						break;
					case 1:
						<>1__state = -1;
						((ItemSkillCom)(itemSkillCom)).SetThisActive((((byte)(0))) != 0);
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

		private const float activeTimeOut = 5f;

		private CoroutineHandle coroutineHandle;

		private Panel_SkillGroup _skillGroup;

		private bool isTiggerTipsActive;

		private bool isRightSide;

		public ItemSkillComData Item_SkillData { get; private set; }

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((ItemSkillComBase)(this)).u_ComSkill_btnPressBtn)).OnPointDown)).AddListener((UnityAction)(new UnityAction(OnEventBtnDown)));
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((ItemSkillComBase)(this)).u_ComSkill_btnPressBtn)).OnPointUp)).AddListener((UnityAction)(new UnityAction(OnEventBtnUp)));
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((ItemSkillComBase)(this)).u_ComSkill_btnPressBtn)).OnPointDown)).RemoveListener((UnityAction)(new UnityAction(OnEventBtnDown)));
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((ItemSkillComBase)(this)).u_ComSkill_btnPressBtn)).OnPointUp)).RemoveListener((UnityAction)(new UnityAction(OnEventBtnUp)));
		}

		protected override void OnDestroy()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Timing.KillCoroutines((coroutineHandle));
					coroutineHandle = default;
					return;
				}
				if ((coroutineHandle) != (default))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetSide(bool isRight)
		{
			isRightSide = isRight;
			((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).SetIsRightSide(((isRight ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetData(Panel_SkillGroup group, ItemSkillComData item_SkillData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Item_SkillClickTips)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTips)).SetCfg((PassiveSkill)(item_SkillData.conf));
					goto IL_00c2;
				case 2:
					((Item_SkillClickTipsRight)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTipsRight)).SetCfg((PassiveSkill)(item_SkillData.conf));
					goto IL_00c2;
				case 1:
					{
						Timing.RunCoroutine((IEnumerator<float>)(((ItemSkillCom)(this)).DelaySetSkillUIPos((((PassiveSkill)(item_SkillData.conf)).Id))), (GameObject)(OwnerGameObject));
						return;
					}
					IL_00c2:
					num = 1;
					continue;
				}
				_skillGroup = group;
				((ItemSkillCom)(this)).Item_SkillData = (ItemSkillComData)(item_SkillData);
				((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).SetCfg((PassiveSkill)(item_SkillData.conf));
				((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).SetCharacterIcon((item_SkillData.characterId));
				((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).SetTriggerTips((ItemSkillComData)(item_SkillData));
				num = (isRightSide ? 2 : 3);
			}
		}

		[IteratorStateMachine(typeof(<DelaySetSkillUIPos>d__16))]
		private IEnumerator<float> DelaySetSkillUIPos(int skillId)
		{
			return new <DelaySetSkillUIPos>d__16(0)
			{
				<>4__this = this,
				skillId = skillId
			};
		}

		public void SetCharacter(int characterId)
		{
			((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).SetCharacterIcon((characterId));
		}

		public void SetTipsActive(bool active)
		{
						goto __obf_state_221_default;
			__obf_state_221_3:
				coroutineHandle = Timing.RunCoroutine((IEnumerator<float>)(((ItemSkillCom)(this)).TimeOutDeactive()), (GameObject)(OwnerGameObject));
				goto IL_002a;
			__obf_state_221_default:
				if ((coroutineHandle) != (default))
				{
					goto __obf_state_221_4;
				}
				goto IL_00b5;
			__obf_state_221_4:
				Timing.KillCoroutines((coroutineHandle));
				coroutineHandle = default;
				goto IL_00b5;
			__obf_state_221_1:
				if (isTiggerTipsActive)
				{
					return;
				}
				goto IL_0022;
			__obf_state_221_0:
				{
					isTiggerTipsActive = active;
					((ItemSkillCom)(this)).SetThisActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_002a:
				if (active)
				{
					goto __obf_state_221_1;
				}
				goto IL_0022;
			IL_00b5:
				if (active)
				{
					goto __obf_state_221_3;
				}
				goto IL_002a;
			IL_0022:
				goto __obf_state_221_0;


		}

		private void SetThisActive(bool active)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!isRightSide) ? 3 : 1);
					break;
				case 3:
					((UIBase)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTips)).SetActive((((byte)(0))) != 0);
					goto IL_0062;
				case 1:
					((UIBase)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTipsRight)).SetActive((((byte)(0))) != 0);
					goto IL_0062;
				case 0:
					{
						((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).TriggerTips(((isRightSide ? ((byte)1) : ((byte)0))) != 0, ((active ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0062:
					num = 0;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<TimeOutDeactive>d__20))]
		private IEnumerator<float> TimeOutDeactive()
		{
			return new <TimeOutDeactive>d__20(0)
			{
				<>4__this = this
			};
		}

		public void ChangeSkillState(int state)
		{
			((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).ChangSkillItemState((state));
		}

		public void PlayTriggerAnimation()
		{
			((Item_Skill)(((ItemSkillComBase)(this)).u_UIItem_Skill)).PlayTriggerAnimation();
		}

		public void CloseSkillTips()
		{
			((ItemSkillCom)(this)).SetPressTipsActive((((byte)(0))) != 0);
		}

		public void SetPressTipsActive(bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!isRightSide) ? 2 : 1);
					break;
				case 1:
					((GameObject)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTipsRight.OwnerGameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTipsRight)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 2:
					((GameObject)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTips.OwnerGameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((ItemSkillComBase)(this)).u_UIItem_SkillClickTips)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private void OnEventBtnDown()
		{
			((Panel_SkillGroup)(_skillGroup)).CloseSkillTips();
			((ItemSkillCom)(this)).SetPressTipsActive((((byte)(1))) != 0);
		}

		private void OnEventBtnUp()
		{
			((Panel_SkillGroup)(_skillGroup)).CloseSkillTips();
		}
	}
}
