namespace VGame.YIUI.SkillActivate
{
	public sealed class Item_SkillActivateTips : Item_SkillActivateTipsBase
	{
		private enum SkillActivateTipsState
		{
			Deactive,
			Active,
			ActiveTimerOut
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeActiveHide>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillActivateTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillActivateTips item_SkillActivateTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (item_SkillActivateTips.skillActivateTipsState == (SkillActivateTipsState)(1))
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							item_SkillActivateTips.skillActivateTipsState = (SkillActivateTipsState)2;
							eTTask = ((ETTask)(((Item_SkillActivateTips)(item_SkillActivateTips)).Hide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_011a;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 3:
							{
								item_SkillActivateTips.skillActivateTipsState = (SkillActivateTipsState)(0);
								item_SkillActivateTips.lastActiveSkillId = -1;
								item_SkillActivateTips.lastLogicId = 0;
								item_SkillActivateTips._activeCount = 0;
								break;
							}
							IL_011a:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SkillActivateTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SkillActivateTips item_SkillActivateTips = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (item_SkillActivateTips.skillActivateTipsState == (SkillActivateTipsState)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_SkillActivateTipsBase)(item_SkillActivateTips)).u_ComItem_SkillTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cb;
						case 1:
							{
								((Behaviour)(((Item_SkillActivateTipsBase)(item_SkillActivateTips)).u_ComItem_SkillTipsAnimator)).enabled = (((byte)(0))) != 0;
								((UIStateBinder)(((Item_SkillActivateTipsBase)(item_SkillActivateTips)).u_ComIsActive)).ApplyState((0));
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetJumpBlockArea
								{
									IsOn = ((byte)(0) != 0),
									key = item_SkillActivateTips.GetHashCode().ToString(),
									rect = item_SkillActivateTips.OwnerRectTransform
								}));
								break;
							}
							IL_00cb:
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

		private SkillActivateTipsState skillActivateTipsState;

		private const float hideAnimDuration = 0.267f;

		private int lastActiveSkillId = -1;

		private int lastLogicId;

		private int m_Priority;

		private int _timerGuid;

		private int _activeCount;

		private float ActiveTimeOut => ExprUtility.Subtract((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).SkillTipsTime), (-1532093147));

		public bool IsIdle => skillActivateTipsState == (SkillActivateTipsState)(0);

		protected override void Initialize()
		{
			((UIStateBinder)(((Item_SkillActivateTipsBase)(this)).u_ComIsActive)).ApplyState((0));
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
			((Item_SkillActivateTips)(this)).StopTimer();
		}

		public bool IsShowing(int logicId, int skillId)
		{
						goto __obf_state_225_default;
			__obf_state_225_1:
				if (lastLogicId == logicId)
				{
					goto __obf_state_225_2;
				}
				goto IL_0029;
			__obf_state_225_default:
				if (skillActivateTipsState == (SkillActivateTipsState)(1))
				{
					goto __obf_state_225_1;
				}
				goto IL_0029;
			__obf_state_225_2:
				return lastActiveSkillId == skillId;
			__obf_state_225_0:
				{
					return (byte)(0) != 0;
				}
			IL_0029:
				goto __obf_state_225_0;


		}

		public bool CanReplace(int newSkillId, int newPriority)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((skillActivateTipsState == (SkillActivateTipsState)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					num = ((((lastActiveSkillId == newSkillId) ? 1 : 0) != ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					break;
				case 1:
					return ((m_Priority > newPriority) ? 1 : 0) == 0;
				}
			}
		}

		public unsafe void SetTipsActive(bool active, int skillId, bool ignoreCount = false)
		{
			int num = 10;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Item_SkillActivateTips)(this)).StopTimer();
					((ETTask)(((Item_SkillActivateTips)(this)).DeActiveHide())).Coroutine();
					return;
				case 9:
					if (_activeCount > 0)
					{
						num = 6;
						break;
					}
					goto IL_00b2;
				case 6:
					_activeCount -= 1;
					goto IL_00b2;
				case 7:
					num = ((skillActivateTipsState == (SkillActivateTipsState)(1) && !flag) ? 11 : 1);
					break;
				case 11:
					_activeCount += 1;
					return;
				case 8:
					if (ExprUtility.Or(((((skillActivateTipsState == (SkillActivateTipsState)(1)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (flag ? 1 : 0)) != 0)
					{
						return;
					}
					num = ((!ignoreCount) ? 9 : 2);
					break;
				case 2:
					_activeCount = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b2;
				case 1:
					((Item_SkillActivateTips)(this)).StopTimer();
					if (skillActivateTipsState == (SkillActivateTipsState)(1))
					{
						num = 4;
						break;
					}
					goto IL_0041;
				case 3:
					if (_activeCount > 0)
					{
						return;
					}
					num = 5;
					break;
				default:
					flag = ((lastActiveSkillId == skillId) ? 1 : 0) == 0;
					num = (active ? 7 : 8);
					break;
				case 4:
					skillActivateTipsState = (SkillActivateTipsState)(0);
					((UIStateBinder)(((Item_SkillActivateTipsBase)(this)).u_ComIsActive)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					goto IL_0041;
				case 0:
					{
						_activeCount = 1;
						((Item_SkillActivateTips)(this)).ActiveShow((skillId));
						((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _timerGuid, (((Item_SkillActivateTips)(this)).ActiveTimeOut), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimeOutDeactive)), (((byte)(0))) != 0);
						return;
					}
					IL_0041:
					num = 0;
					break;
					IL_00b2:
					num = 3;
					break;
				}
			}
		}

		private unsafe void StopTimer()
		{
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove(ref _timerGuid);
			_timerGuid = 0;
		}

		private void TimeOutDeactive(double residuetime, double elapsetime, double totaltime)
		{
			_activeCount = 0;
			((Item_SkillActivateTips)(this)).StopTimer();
			((ETTask)(((Item_SkillActivateTips)(this)).DeActiveHide())).Coroutine();
		}

		public void ForceHide()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_SetJumpBlockArea
					{
						IsOn = ((byte)(0) != 0),
						key = GetHashCode().ToString(),
						rect = OwnerRectTransform
					}));
					return;
				}
				_activeCount = 0;
				((Item_SkillActivateTips)(this)).StopTimer();
				skillActivateTipsState = (SkillActivateTipsState)(0);
				lastActiveSkillId = -1;
				((Behaviour)(((Item_SkillActivateTipsBase)(this)).u_ComItem_SkillTipsAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				((UIStateBinder)(((Item_SkillActivateTipsBase)(this)).u_ComIsActive)).ApplyState((0));
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<DeActiveHide>d__23))]
		public unsafe ETTask DeActiveHide()
		{
			<DeActiveHide>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ActiveShow(int skillId)
		{
			skillActivateTipsState = (SkillActivateTipsState)(1);
			lastActiveSkillId = skillId;
			((Item_SkillActivateTips)(this)).Show();
		}

		public void Show()
		{
			((Behaviour)(((Item_SkillActivateTipsBase)(this)).u_ComItem_SkillTipsAnimator)).enabled = (((byte)(1))) != 0;
			((ETTask)(((Animator)(((Item_SkillActivateTipsBase)(this)).u_ComItem_SkillTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
			((UIStateBinder)(((Item_SkillActivateTipsBase)(this)).u_ComIsActive)).ApplyState((1));
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Item_SkillActivateTipsBase)(this)).u_ComInfoRectTransform));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetJumpBlockArea
			{
				IsOn = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
				key = GetHashCode().ToString(),
				rect = OwnerRectTransform
			}));
		}

		[AsyncStateMachine(typeof(<Hide>d__26))]
		public unsafe ETTask Hide()
		{
			<Hide>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public int CalculatePriority(PassiveSkill cfg)
		{
			int num = 4;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 = 2;
					goto IL_0146;
				case 12:
					num3 = 3;
					goto IL_0146;
				case 11:
					num4 = 1;
					goto IL_005e;
				case 2:
					num4 = 0;
					goto IL_005e;
				case 0:
					num4 = num2;
					num = ((CharacterPassiveSkill)(characterPassiveSkill)).SkillType switch
					{
						ECharacterPassiveType.Other => 6, 
						ECharacterPassiveType.Strategy => 1, 
						ECharacterPassiveType.Chess => 5, 
						ECharacterPassiveType.Super => 7, 
						ECharacterPassiveType.Passive => 12, 
						ECharacterPassiveType.State => 9, 
						ECharacterPassiveType.Normal => 10, 
						_ => 3, 
					};
					continue;
				case 6:
					num3 = 0;
					goto IL_0146;
				case 13:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005e;
				case 7:
					num3 = 5;
					goto IL_0146;
				case 15:
					num2 = ExprUtility.Add((num4), (ExprUtility.Add((-201418147), (201418157)) * num3));
					num3 = num2;
					num = ((CharacterPassiveSkill)(characterPassiveSkill)).CharacterUIType switch
					{
						ECharacterPassiveUIType.Default => 14, 
						ECharacterPassiveUIType.Hide => 13, 
						ECharacterPassiveUIType.Continuously => 11, 
						_ => 2, 
					};
					continue;
				case 9:
					num3 = 1;
					goto IL_0146;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0146;
				case 14:
					num4 = 2;
					goto IL_005e;
				case 1:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0146;
				case 10:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0146;
				default:
					num2 = 0;
					characterPassiveSkill = cfg as CharacterPassiveSkill;
					if (characterPassiveSkill != null)
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					{
						num2 = num3 + num4;
						break;
					}
					IL_0146:
					num = 15;
					continue;
					IL_005e:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		public unsafe void SetCfg(PassiveSkill cfg, BattleWorldSnapshot snapshot, int logicId, int showState = 0)
		{
			int num = 11;
			CPSkillShowTips cPSkillShowTips = default;
			int num2 = default;
			CNumericSkill cNumericSkill = default;
			string text3 = default;
			CNumericSkill cNumericSkill2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					Log.Error((string)(ZString.Format((string)("SkillActivateTips: TBPSkillShowTips 配置的 ShowNumericSkillId={0} 不存在，NumericSkill={1}, ShowState={2}。"), (((CPSkillShowTips)(cPSkillShowTips)).ShowNumericSkillId), (num2), (showState))));
					goto IL_0119;
				case 10:
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((((CPSkillShowTips)(cPSkillShowTips)).ShowNumericSkillId));
					num = ((cNumericSkill != null) ? 3 : 5);
					break;
				case 0:
					text3 = NumericSkillDescription.GetTextByTemplate((((CNumericSkill)(cNumericSkill2)).Id), (string)(((CPSkillShowTips)(cPSkillShowTips)).BattleDesc));
					goto IL_00a6;
				case 1:
					if (((CPSkillShowTips)(cPSkillShowTips)).ShowNumericSkillId != 0)
					{
						num = 10;
						break;
					}
					goto IL_0119;
				case 9:
					if (showState > ExprUtility.Multiply((-1691519837), (0)) && cNumericSkill2 != null)
					{
						num = 6;
						break;
					}
					goto IL_00a6;
				case 7:
					text = ((CNumericSkill)(cNumericSkill2)).Icon;
					text2 = ((CNumericSkill)(cNumericSkill2)).Name;
					text3 = NumericSkillDescription.GetText((((CNumericSkill)(cNumericSkill2)).Id), (NumericSkillDescriptionKind)(2), (((byte)(0))) != 0);
					goto IL_00b2;
				default:
					text = ((PassiveSkill)(cfg)).Icon;
					text3 = string.Empty;
					text2 = ((PassiveSkill)(cfg)).Name;
					cNumericSkill2 = ((Item_SkillActivateTips)(this)).GetNumericSkill((PassiveSkill)(cfg), (BattleWorldSnapshot)(snapshot), (logicId), out num2);
					if (cNumericSkill2 != null)
					{
						num = 7;
						break;
					}
					goto IL_00b2;
				case 6:
					cPSkillShowTips = ((TBPSkillShowTips)(((Tables)(CfgManager.tables)).TBPSkillShowTips)).Get((num2), (showState));
					num = ((cPSkillShowTips != null) ? 1 : 2);
					break;
				case 3:
					text = ((CNumericSkill)(cNumericSkill)).Icon;
					text2 = ((CNumericSkill)(cNumericSkill)).Name;
					text3 = NumericSkillDescription.GetText((((CNumericSkill)(cNumericSkill)).Id), (NumericSkillDescriptionKind)(2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0119;
				case 8:
					if (!string.IsNullOrEmpty(((CPSkillShowTips)(cPSkillShowTips)).BattleDesc))
					{
						num = 0;
						break;
					}
					goto IL_00a6;
				case 2:
					Log.Error((string)(ZString.Format((string)("SkillActivateTips: TBPSkillShowTips 缺少配置 NumericSkill={0}, ShowState={1}，使用默认显示。"), (num2), (showState))));
					goto IL_00a6;
				case 4:
					{
						((ETTask)(((Image)(((Item_SkillActivateTipsBase)(this)).u_ComImg_SkillImage)).SetImageSpriteByIconStr((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
						((TMP_Text)(((Item_SkillActivateTipsBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(3), (string)(text2), (((byte)(1))) != 0);
						((TMP_Text)(((Item_SkillActivateTipsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(4), (string)(text3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						m_Priority = ((Item_SkillActivateTips)(this)).CalculatePriority((PassiveSkill)(cfg));
						lastLogicId = logicId;
						return;
					}
					IL_0119:
					num = 8;
					break;
					IL_00a6:
					num = 4;
					break;
					IL_00b2:
					num = 9;
					break;
				}
			}
		}

		private CNumericSkill GetNumericSkill(PassiveSkill skillCfg, BattleWorldSnapshot snapshot, int logicId, out int sourceNumericSkillId)
		{
			ref BattleWorldUnit reference2 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			ref BattleWorldSkill reference = default;
						goto __obf_state_226_default;
			__obf_state_226_5:
				reference2 = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num4));
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num2 = 0;
				goto IL_00b6;
			__obf_state_226_0:
				{
					CNumericSkill cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((num3));
					if (cNumericSkill == null)
					{
						return null;
					}
					return cNumericSkill;
				}
			__obf_state_226_8:
				num3 = (sourceNumericSkillId = reference.SourceId);
				goto IL_00b1;
			__obf_state_226_1:
				if (reference.Level == ((PassiveSkill)(skillCfg)).Level)
				{
					goto __obf_state_226_8;
				}
				goto IL_00c2;
			__obf_state_226_4:
				num4 = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
				if (num4 < 0)
				{
					return null;
				}
				goto __obf_state_226_5;
			__obf_state_226_3:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00b6;
			__obf_state_226_default:
				sourceNumericSkillId = 0;
				if (snapshot == null || logicId == 0)
				{
					return null;
				}
				goto __obf_state_226_4;
			__obf_state_226_2:
				if (num2 < reference2.SkillCount)
				{
					goto __obf_state_226_6;
				}
				goto IL_00b1;
			__obf_state_226_6:
				{
					reference = ref ((BattleWorldSnapshot)(snapshot)).SkillAt((ExprUtility.Add((reference2.SkillStart), (num2))));
					if (reference.SkillId == ((PassiveSkill)(skillCfg)).Id)
					{
						goto __obf_state_226_1;
					}
					goto IL_00c2;
				}
			IL_00b1:
				if (num3 == 0)
				{
					return null;
				}
				goto __obf_state_226_0;
			IL_00c2:
				goto __obf_state_226_3;
			IL_00b6:
				goto __obf_state_226_2;


		}

		public int GetPriority()
		{
			return m_Priority;
		}

		public void SetCharacterIcon(int configId)
		{
			switch ((configId != 0) ? 1 : 0)
			{
			default:
				((GameObject)(((UnityEngine.Component)(((Item_SkillActivateTipsBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				break;
			case 1:
				((GameObject)(((UnityEngine.Component)(((Item_SkillActivateTipsBase)(this)).u_ComHeadRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((ETTask)(((Image)(((Item_SkillActivateTipsBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByID((configId), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
				break;
			}
		}
	}
}
