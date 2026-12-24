namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class Item_SubEmotionOption : Item_SubEmotionOptionBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SubEmotionOption <>4__this;

			public ETCancellationToken cancellationToken;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SubEmotionOption item_SubEmotionOption = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SubEmotionOptionBase)(item_SubEmotionOption)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SubEmotionOption_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(cancellationToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(item_SubEmotionOption)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_004d:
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

		private NightScheduleEmotionData _emotionData;

		private Action<NightScheduleEmotionData> _clickCallback;

		private CultivationScheduleComponent _component => ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();

		protected override void OnEnable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SubEmotionOptionBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
			((Item_SubEmotionOptionBase)(this)).u_ComClickUIButton.btnAudioId = 30022;
			((Item_SubEmotionOption)(this)).PlayShowAnimation();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateNightChatPressureBonus>)(new Action<Evt_UI_CultivationUpdateNightChatPressureBonus>(OnNightChatPressureBonus)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SubEmotionOptionBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateNightChatPressureBonus>)(new Action<Evt_UI_CultivationUpdateNightChatPressureBonus>(OnNightChatPressureBonus)));
		}

		public void Update(NightScheduleEmotionData emotionData, Action<NightScheduleEmotionData> clickCallback)
		{
			switch ((emotionData == null) ? 1 : 0)
			{
			default:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				break;
			case 0:
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				_emotionData = emotionData;
				_clickCallback = clickCallback;
				((Item_SubEmotionOption)(this)).UpdateEntryState();
				break;
			}
		}

		private void UpdateEntryState()
		{
			((Item_SubEmotionOption)(this)).UpdateEnable(((((Item_SubEmotionOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_SubEmotionOption)(this)).UpdateSelected(((((Item_SubEmotionOption)(this)).IsSelected() ? ((byte)1) : ((byte)0))) != 0);
			((Item_SubEmotionOption)(this)).UpdateLocalLabel();
			((Item_SubEmotionOption)(this)).UpdatePressure();
			((Item_SubEmotionOption)(this)).UpdateAvatar();
			((Item_SubEmotionOption)(this)).UpdateName();
		}

		private bool IsEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Item_SubEmotionOption)(this))._component.CurrentNightArrangeID == ((NightScheduleEmotionData)(_emotionData)).ID;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = (((CultivationScheduleComponent)(((Item_SubEmotionOption)(this))._component)).HasSelectedNightArrange() ? 2 : 0);
			}
		}

		private bool IsSelected()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Item_SubEmotionOption)(this))._component.CurrentNightArrangeType == (int)((NightScheduleEmotionData)(_emotionData)).ScheduleType;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((((Item_SubEmotionOption)(this))._component.CurrentNightArrangeID != ((NightScheduleEmotionData)(_emotionData)).ID) ? 0 : 2);
			}
		}

		private void UpdateEnable(bool enable)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SubEmotionOptionBase)(this)).u_ComImg_DissableMaskRectTransform)).gameObject)).SetActive(((((enable ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateSelected(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SubEmotionOptionBase)(this)).u_ComImg_SelectRectTransform)).gameObject)).SetActive(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateAvatar()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_emotionData != null)
					{
						break;
					}
					return;
				case 0:
					((ETTask)(((Image)(((Item_SubEmotionOptionBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)_emotionData.CharacterIP), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void UpdateName()
		{
			((TMP_Text)(((Item_SubEmotionOptionBase)(this)).u_ComTxt_CharacterName)).text = (string)(_emotionData.Name);
		}

		private void UpdatePressure()
		{
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetCharacterByStoryID((_emotionData.StoryCharacterID));
			_emotionData.ChangePressure = ((CultivationSnapshotComponent)(((CultivationComponent)(cultivationComponent)).SnapshotComp())).GetNightEmotionPressureBonus((INightScheduleDetailData)(_emotionData), (CultivationCharacterData)(cultivationCharacterData));
			((Item_PressureValue)(((Item_SubEmotionOptionBase)(this)).u_UIItem_PressureValue)).SetData((_emotionData.BeforePressure), (((NightScheduleEmotionData)(_emotionData)).AfterPressure), (_emotionData.MaxPressure));
		}

		private void UpdateLocalLabel()
		{
			int num = 6;
			bool flag = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationNightInviteLogicStoryData cultivationNightInviteLogicStoryData = default;
			CultivationComponent cultivationComponent = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					flag = cultivationCharacterData.HasLocalEvent;
					cultivationNightInviteLogicStoryData = ((CultivationStoryComponent)(((CultivationComponent)(cultivationComponent)).StoryComp())).GetNightInviteLogicStory((cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP));
					if (cultivationNightInviteLogicStoryData != null)
					{
						num = 1;
						break;
					}
					goto IL_002c;
				case 0:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0128;
				case 1:
					flag2 = ((CultivationNightInviteLogicStoryData)(cultivationNightInviteLogicStoryData)).IsSpecial;
					goto IL_002c;
				case 5:
					num = ((!(flag | flag2)) ? 0 : 3);
					break;
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetCharacterByStoryID((_emotionData.StoryCharacterID));
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					if (cultivationCharacterData != null)
					{
						num = 2;
						break;
					}
					goto IL_002c;
				case 3:
					num3 = 0;
					goto IL_0128;
				case 4:
					{
						EisLocal eisLocal = (EisLocal)num2;
						((Item_SubEmotionOptionBase)(this)).ApplyStateisLocal((Item_SubEmotionOptionBase.EisLocal)((int)eisLocal));
						((TMP_Text)(((Item_SubEmotionOptionBase)(this)).u_ComTxt_LocalEvent)).text = (string)(Lang.GetText((0x5DE0ACA5 ^ 1575238551), (((byte)(0))) != 0));
						return;
					}
					IL_0128:
					num2 = num3;
					num = 4;
					break;
					IL_002c:
					num = 5;
					break;
				}
			}
		}

		private void OnClick()
		{
			int num = 2;
			Action<NightScheduleEmotionData> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(_emotionData);
					return;
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
				{
					Key = "CultivationNightEmotion"
				}));
				Action<NightScheduleEmotionData> clickCallback = _clickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 1;
				}
				else
				{
					action = clickCallback;
					num = 0;
				}
			}
		}

		private void OnNightScheduleChanged(Evt_CultivationNightScheduleChanged evt)
		{
			((Item_SubEmotionOption)(this)).UpdateEnable(((((Item_SubEmotionOption)(this)).IsEnable() ? ((byte)1) : ((byte)0))) != 0);
			((Item_SubEmotionOption)(this)).UpdateSelected(((((Item_SubEmotionOption)(this)).IsSelected() ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnNightChatPressureBonus(Evt_UI_CultivationUpdateNightChatPressureBonus evt)
		{
			((Item_SubEmotionOption)(this)).UpdatePressure();
		}

		public void PlayShowAnimation()
		{
			((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((UIAnimationAdapter)(((Item_SubEmotionOptionBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SubEmotionOption_Show"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__20))]
		public unsafe ETTask PlayHideAnimation(ETCancellationToken cancellationToken)
		{
			<PlayHideAnimation>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
