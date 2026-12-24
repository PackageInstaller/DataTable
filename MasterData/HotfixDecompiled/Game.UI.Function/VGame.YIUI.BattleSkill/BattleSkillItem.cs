namespace VGame.YIUI.BattleSkill
{
	public sealed class BattleSkillItem : BattleSkillItemBase, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSkillItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSkillItem battleSkillItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (battleSkillItem.isReleased)
							{
								break;
							}
							num2 = 3;
							continue;
						case 3:
							battleSkillItem.isReleased = (byte)(1) != 0;
							eTTask = ((ETTask)(((Animator)(((BattleSkillItemBase)(battleSkillItem)).u_ComGroupAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0122;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								UIBasePoolManager<BattleSkillItem>.Release((string)(battleSkillItem._assPath), (BattleSkillItem)(battleSkillItem));
								break;
							}
							IL_0122:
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

		private bool isActive;

		private bool isReleased;

		private string _assPath;

		private float activeTime = 1671585825;

		private int _countDownGuid;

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
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(BattleSkillItemData battleSkillItemData, Transform parentTransform, string assPath, bool isFirst)
		{
			int num = 5;
			int num5 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitIndexOf((battleSkillItemData.logicId));
					if (num5 >= 0)
					{
						num = 0;
						break;
					}
					goto IL_0068;
				case 8:
					num3 = ((battleSkillItemData.battleSkillItemBelong == (BattleSkillItemBelong)(4)) ? 1 : 0);
					goto IL_0276;
				default:
					_assPath = assPath;
					num = ((battleSkillItemData.battleSkillItemBelong != (BattleSkillItemBelong)2) ? 8 : 6);
					break;
				case 0:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).UnitAt((num5)).ConfigId;
					goto IL_0068;
				case 4:
				{
					bool flag = (byte)num4 != 0;
					((UIDataValueBase<bool>)(((BattleSkillItemBase)(this)).u_DataIsTeammate)).SetValue(((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<bool>)(((BattleSkillItemBase)(this)).u_DataIsFirst)).SetValue(((isFirst ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_01ff;
				}
				case 6:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0276;
				case 9:
					if (battleSkillItemData.logicId != 0)
					{
						num = 1;
						break;
					}
					goto IL_01ff;
				case 7:
					((Image)(((BattleSkillItemBase)(this)).u_ComPic_Head_BigImage)).SetCharacterIconByID((num2), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0));
					((Image)(((BattleSkillItemBase)(this)).u_ComPic_HeadImage)).SetCharacterIconByID((num2), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_01ff;
				case 1:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					TraceRt.ViewEnter((159771386));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					if (battleWorldSnapshot2 != null)
					{
						num = 3;
						break;
					}
					goto IL_0068;
				}
				case 2:
					{
						PassiveSkill passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((battleSkillItemData.skillId), (battleSkillItemData.skillLv));
						((Image)(((BattleSkillItemBase)(this)).u_ComPic_Icon_BigImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Image)(((BattleSkillItemBase)(this)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((UIDataValueBase<string>)(((BattleSkillItemBase)(this)).u_DataSkillName)).SetValue((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)(0))) != 0, (((byte)(1))) != 0);
						((UIDataValueString)(((BattleSkillItemBase)(this)).u_DataSkillDesc)).SetTextWithStyle((ETextStyle)(4), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((BattleSkillItem)(this)).Relayout((Transform)(parentTransform));
						((Animator)(((BattleSkillItemBase)(this)).u_ComGroupAnimator)).Play((string)("Show"), (0), (1913848805));
						((TextAnimation)(((BattleSkillItemBase)(this)).u_ComTxt_Desc_BigTextAnimation)).PlayAnimation((string)(null));
						return;
					}
					IL_0276:
					num4 = num3;
					num = 4;
					break;
					IL_01ff:
					num = 2;
					break;
					IL_0068:
					if (num2 != 0)
					{
						num = 7;
						break;
					}
					goto IL_01ff;
				}
			}
		}

		private void Relayout(Transform parentTransform = null)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(OwnerRectTransform)).SetParent((Transform)(parentTransform), (((byte)(0))) != 0);
					((Transform)(OwnerRectTransform)).SetAsLastSibling();
					return;
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((BattleSkillItemBase)(this)).u_ComGroupRectTransform));
				((RectTransform)(OwnerRectTransform)).sizeDelta = (((RectTransform)(((BattleSkillItemBase)(this)).u_ComGroupRectTransform)).sizeDelta);
				if ((UnityEngine.Object)(parentTransform))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetIsFirst(bool isFirst)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = ((UIDataValueBase<bool>)(((BattleSkillItemBase)(this)).u_DataIsFirst)).GetValue();
					((UIDataValueBase<bool>)(((BattleSkillItemBase)(this)).u_DataIsFirst)).SetValue(((isFirst ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
					if (flag != isFirst)
					{
						break;
					}
					return;
				}
				case 1:
					((BattleSkillItem)(this)).Relayout((Transform)(null));
					return;
				}
				num = 1;
			}
		}

		public unsafe void HandleStateOpActive()
		{
						goto __obf_state_999_default;
			__obf_state_999_0:
				((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_countDownGuid));
				goto IL_0022;
			__obf_state_999_default:
				if (isActive)
				{
					goto __obf_state_999_0;
				}
				goto IL_0022;
			__obf_state_999_2:
				{
					((BattleSkillItem)(this)).SetOpActive((((byte)(1))) != 0);
					((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Add(ref _countDownGuid, (activeTime), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(OnActiveOver)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0022:
				goto __obf_state_999_2;


		}

		private void OnActiveOver(double residuetime, double elapsetime, double totaltime)
		{
			((BattleSkillItem)(this)).SetOpActive((((byte)(0))) != 0);
		}

		private void SetOpActive(bool active)
		{
			isActive = active;
		}

		[AsyncStateMachine(typeof(<Hide>d__16))]
		public unsafe ETTask Hide()
		{
			<Hide>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnRelease()
		{
			((Animator)(((BattleSkillItemBase)(this)).u_ComGroupAnimator)).StopPlayback();
			((Animator)(((BattleSkillItemBase)(this)).u_ComGroupAnimator)).Rebind();
			((UnityEngine.Component)(OwnerRectTransform)).DOKill((((byte)(1))) != 0);
			((CountDownMgr)(YIUIFramework.Singleton<CountDownMgr>.Inst)).Remove((_countDownGuid));
			((BattleSkillItem)(this)).SetOpActive((((byte)(0))) != 0);
			isReleased = (byte)(0) != 0;
		}
	}
}
