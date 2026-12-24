namespace VGame.YIUI.CultivationSchedule
{
	public abstract class ScheduleStrategyBase : ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpdateSelected>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScheduleStrategyBase <>4__this;

			public bool selected;

			private ETCancellationToken <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScheduleStrategyBase scheduleStrategyBase = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 2);
					ETTask eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyBase)).Owner)).u_ComUIAnimationAdapter_Select)).Play((string)("UI_Item_ScheduleTopOption_ImgSelect_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(scheduleStrategyBase._selectCancellationToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0113;
						case 9:
							<token>5__2 = (scheduleStrategyBase._selectCancellationToken = new ETCancellationToken());
							num2 = ((!selected) ? 4 : 7);
							continue;
						case 0:
							num2 = 9;
							continue;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 12:
							((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyBase)).Owner)).u_ComImg_SelectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (!((ETCancellationToken)(<token>5__2)).IsCancel())
							{
								num2 = 12;
								continue;
							}
							break;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
						{
							ETCancellationToken selectCancellationToken = scheduleStrategyBase._selectCancellationToken;
							if (selectCancellationToken == null)
							{
								eTCancellationToken = selectCancellationToken;
								num2 = 0;
							}
							else
							{
								eTCancellationToken = selectCancellationToken;
								num2 = 13;
							}
							continue;
						}
						default:
							num2 = ((num != (1)) ? 6 : 5);
							continue;
						case 7:
							((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyBase)).Owner)).u_ComImg_SelectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(scheduleStrategyBase)).Owner)).u_ComUIAnimationAdapter_Select)).Play((string)("UI_Item_ScheduleTopOption_ImgSelect_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(scheduleStrategyBase._selectCancellationToken), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0107;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							{
								((ETCancellationToken)(eTCancellationToken)).Cancel();
								goto case 0;
							}
							IL_0107:
							num2 = 3;
							continue;
							IL_0113:
							num2 = 10;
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
					<token>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<token>5__2 = null;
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

		private readonly Dictionary<cfg.Cultivation.ECharacterScheduleType, int> StateBinderDict = new Dictionary<cfg.Cultivation.ECharacterScheduleType, int>
		{
			{
				(cfg.Cultivation.ECharacterScheduleType)2,
				0
			},
			{
				(cfg.Cultivation.ECharacterScheduleType)(4),
				ExprUtility.Xor((-2097817526), (-2097817525))
			},
			{
				(cfg.Cultivation.ECharacterScheduleType)8,
				2
			},
			{
				(cfg.Cultivation.ECharacterScheduleType)16,
				3
			}
		};

		private List<(cfg.ip_character.IPCharacterEnum, bool, bool)> CharacterIPs = new List<(cfg.ip_character.IPCharacterEnum, bool, bool)>();

		protected override cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				int num = 1;
				IScheduleDetailData scheduleDetailData = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (cfg.Cultivation.ECharacterScheduleType)ExprUtility.Xor((-2097817526), (-2097817525));
					case 0:
						return ((IScheduleDetailData)(scheduleDetailData)).ScheduleType;
					}
					IScheduleDetailData scheduleDetailData2 = ((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data;
					if (scheduleDetailData2 == null)
					{
						scheduleDetailData = scheduleDetailData2;
						num = 2;
					}
					else
					{
						scheduleDetailData = scheduleDetailData2;
						num = 0;
					}
				}
			}
		}

		protected ScheduleStrategyBase(Item_ScheduleTopOption owner, IScheduleDetailData data, Action<IScheduleDetailData, RectTransform> clickTopOptionCallback)
			: base(owner, data, clickTopOptionCallback)
		{
		}

		private void ResetEntryState()
		{
						goto __obf_state_762_default;
			__obf_state_762_default:
				if (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)2)
				{
					goto __obf_state_762_1;
				}
				goto IL_0084;
			__obf_state_762_1:
				((UIBase)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_UITips_NotAchieved)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0084;
			__obf_state_762_3:
				((GameObject)(((UnityEngine.Component)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComPanel_FreeRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_762_0:
				{
					if (((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)8)
					{
						goto __obf_state_762_3;
					}
					return;
				}
			IL_0084:
				goto __obf_state_762_0;


		}

		public override void UpdateEntryState()
		{
			((ScheduleStrategyBase)(this)).ResetEntryState();
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdateEntryEnable();
			((ScheduleStrategyBase)(this)).UpdateAvatars();
			((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).UpdatePressure();
		}

		[AsyncStateMachine(typeof(<UpdateSelected>d__7))]
		public unsafe ETTask UpdateSelected(bool selected)
		{
			<UpdateSelected>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selected = selected;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void OnAssistCardChange()
		{
		}

		public virtual void CompleteFreeTween()
		{
		}

		public override void UpdatePressure()
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("+{0}"), (num2));
					goto IL_00d2;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = num2.ToString();
					goto IL_00d2;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00d2:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetEditingCharacter();
				num2 = ((CultivationSnapshotComponent)(((CultivationComponent)(cultivationComponent)).SnapshotComp())).GetPressureBonus((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data), (CultivationCharacterData)(cultivationCharacterData));
				TextMeshProUGUI textMeshProUGUI4 = ((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComTxt_Pressure;
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
			}
		}

		protected void ApplyState()
		{
			((UIStateBinder)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComScheduleTypeStateBinder)).ApplyState((StateBinderDict[((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType]));
		}

		protected CultivationCharacterData GetEditingCharacter()
		{
			return ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
		}

		protected void InvokeClickTopOption()
		{
			int num = 0;
			Action<IScheduleDetailData, RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					action(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data, ((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner.OwnerRectTransform);
					goto case 2;
				case 2:
					num = 3;
					continue;
				case 3:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = ZString.Concat((string)("CultivationTopOption"), ((int)((IScheduleDetailData)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Data)).ScheduleType))
					}));
					return;
				}
				Action<IScheduleDetailData, RectTransform> clickCallback = ClickCallback;
				if (clickCallback == null)
				{
					action = clickCallback;
					num = 2;
				}
				else
				{
					action = clickCallback;
					num = 1;
				}
			}
		}

		protected void UpdateAvatars()
		{
			switch (0)
			{
			default:
			{
				IEnumerable<CultivationCharacterData> enumerable = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetScheduledCharacters((cfg.Cultivation.ECharacterScheduleType)((int)((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType));
				CharacterIPs.Clear();
				int num;
				using (IEnumerator<CultivationCharacterData> enumerator = enumerable.GetEnumerator())
				{
					int num3 = default;
					List<(cfg.ip_character.IPCharacterEnum, bool, bool)> list2 = default;
					int item = default;
					int item2 = default;
					List<(cfg.ip_character.IPCharacterEnum, bool, bool)> list3 = default;
					while (true)
					{
						IL_00cd:
						num = 3;
						while (true)
						{
							List<(cfg.ip_character.IPCharacterEnum, bool, bool)> list;
							int num2;
							int num4;
							switch (num)
							{
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0065;
							default:
							{
								CultivationCharacterData current = enumerator.Current;
								List<(cfg.ip_character.IPCharacterEnum, bool, bool)> characterIPs = CharacterIPs;
								cfg.ip_character.IPCharacterEnum iP = current.IP;
								if (((CultivationCharacterData)(current)).GetLiveHostFlag())
								{
									num3 = (int)iP;
									list2 = characterIPs;
									num = 2;
								}
								else
								{
									num3 = (int)iP;
									list2 = characterIPs;
									num = 0;
								}
								continue;
							}
							case 0:
								list = list2;
								num2 = num3;
								num4 = 0;
								break;
							case 2:
								list = list2;
								num2 = num3;
								num4 = ((((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).ScheduleType == (cfg.Cultivation.ECharacterScheduleType)2) ? 1 : 0);
								break;
							case 4:
								goto IL_00ee;
							}
							item = num4;
							item2 = num2;
							list3 = list;
							num = 4;
							continue;
							IL_00ee:
							list3.Add(((cfg.ip_character.IPCharacterEnum)item2, (byte)item != 0, (byte)(0) != 0));
							goto IL_00cd;
							continue;
							end_IL_0065:
							break;
						}
						break;
					}
				}
				num = 0;
				int num5 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num5 = 0;
						goto IL_01f0;
					case 5:
					{
						(cfg.ip_character.IPCharacterEnum, bool, bool) item3 = CharacterIPs[num5];
						CharacterIPs.RemoveAt(num5);
						CharacterIPs.Add(item3);
						goto IL_01e4;
					}
					case 4:
						num = (CharacterIPs[num5].Item2 ? 5 : 2);
						break;
					case 2:
						num5 += 1;
						goto IL_01f0;
					case 3:
						if (num5 < CharacterIPs.Count)
						{
							num = 4;
							break;
						}
						goto IL_01e4;
					case 1:
						{
							((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(cfg.ip_character.IPCharacterEnum, bool, bool)>)(CharacterIPs), (PooledUIElementCollection<Item_ScheduleList_Head_Small>)(((Item_ScheduleTopOption)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).HeadSmallList), (Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>)(new Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>(SetAvatarInfo)), (RectTransform)(((Item_ScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(this)).Owner)).u_ComSlot_Head_SmallYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
							return;
						}
						IL_01e4:
						num = 1;
						break;
						IL_01f0:
						num = 3;
						break;
					}
				}
			}
			}
		}

		private void SetAvatarInfo((cfg.ip_character.IPCharacterEnum, bool, bool) data, Item_ScheduleList_Head_Small cmp, int arg3)
		{
			((Item_ScheduleList_Head_Small)(cmp)).Update((cfg.ip_character.IPCharacterEnum)((int)data.Item1), ((data.Item2 ? ((byte)1) : ((byte)0))) != 0, ((data.Item3 ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
