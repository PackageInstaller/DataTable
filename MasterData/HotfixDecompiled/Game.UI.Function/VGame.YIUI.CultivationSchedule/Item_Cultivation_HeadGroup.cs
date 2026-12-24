namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_Cultivation_HeadGroup : Item_Cultivation_HeadGroupBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAction>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Cultivation_HeadGroup <>4__this;

			private CultivationScheduleComponent <scheduleComp>5__2;

			private CultivationScriptComponent <scriptComp>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Cultivation_HeadGroup item_Cultivation_HeadGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 0);
					ETTask<bool> eTTask = default;
					CultivationComponent cultivationComponent = default;
					CultivationCharacterData cultivationCharacterData = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 8:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
							{
								Key = ZString.Concat((string)("CultivationArrangeAvatarByPosition"), (item_Cultivation_HeadGroup._character.Position))
							}));
							if (!((CultivationScriptComponent)(<scriptComp>5__3)).IsPressureReachMax((CultivationCharacterData)(item_Cultivation_HeadGroup._character), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							<scheduleComp>5__2 = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
							<scriptComp>5__3 = ((CultivationComponent)(cultivationComponent)).ScriptComp();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							cultivationCharacterData = ((CultivationScriptComponent)(<scriptComp>5__3)).GetEditingCharacter();
							if (cultivationCharacterData != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0204;
						case 4:
							((CultivationScheduleComponent)(<scheduleComp>5__2)).SetEditingCharacterPosition((item_Cultivation_HeadGroup._character.Position), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_02ca;
						default:
							if (item_Cultivation_HeadGroup._character == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
						{
							CultivationNetworkComponent cultivationNetworkComponent = ((CultivationComponent)(cultivationComponent)).NetworkComp();
							CultivationCharacterData[] array = new CultivationCharacterData[1];
							array[0] = cultivationCharacterData;
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(cultivationNetworkComponent)).RequestCultivateArrange((IEnumerable<CultivationCharacterData>)(array), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_006c;
						}
						case 6:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_0204;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 2:
							{
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
								{
									Key = "GuideCompleteKey_ScheduleCharacterChange"
								}));
								break;
							}
							IL_006c:
							num2 = 6;
							continue;
							IL_02ca:
							num2 = 8;
							continue;
							IL_0204:
							if (flag)
							{
								num2 = 4;
								continue;
							}
							goto IL_02ca;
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
					<scheduleComp>5__2 = null;
					<scriptComp>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scheduleComp>5__2 = null;
				<scriptComp>5__3 = null;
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

		private List<Item_SpecialityValue_1Data> specialityValueList = new List<Item_SpecialityValue_1Data>();

		private CultivationCharacterData _character;

		private ETCancellationToken _cancellationToken;

		private const string collapseAnimStr = "UI_Item_Cultivation_BigHead_Switch";

		private const string expandAnimStr = "UI_Item_Cultivation_SmallHead_Switch";

		private bool _isExpand;

		public void Update(CultivationCharacterData character)
		{
			switch ((character != null) ? 1 : 0)
			{
			default:
				((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			case 1:
				_character = character;
				((Item_Cultivation_Head)(((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head)).Update((_character.StoryCharacterID), ((_character.IsScheduleConfirmed ? ((byte)1) : ((byte)0))) != 0, (cfg.ip_character.IPCharacterEnum)((int)character.IP));
				((Item_Cultivation_HeadGroup)(this)).BuildSpecialityValueList();
				((Item_Cultivation_Head_Speciality)(((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head_Speciality)).SetSpecialityValue((List<Item_SpecialityValue_1Data>)(specialityValueList));
				break;
			}
		}

		public void UpdateSelect(bool isSelected)
		{
			((Item_Cultivation_Head)(((Item_Cultivation_HeadGroupBase)(this)).u_UIItem_Cultivation_Head)).UpdateSelected(((isSelected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetIsExpand(bool isExpand)
		{
			int num = 2;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_isExpand = isExpand;
					obj = (isExpand ? "UI_Item_Cultivation_SmallHead_Switch" : "UI_Item_Cultivation_BigHead_Switch");
					num = 1;
					continue;
				case 1:
				{
					string text = (string)obj;
					((ETTask)(((UIAnimationAdapter)(((Item_Cultivation_HeadGroupBase)(this)).u_ComUIAnimationAdapter)).Play((string)(text), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					((UIStateBinder)(((Item_Cultivation_HeadGroupBase)(this)).u_ComItem_Cultivation_HeadGroupUIStateBinder)).ApplyState(((isExpand ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				if (_isExpand != isExpand)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void BuildSpecialityValueList()
		{
			int num = 1;
			int num2 = default;
			KeyValuePair<int, int> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_0085;
				default:
					if (_character.Specialities == null)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					specialityValueList.RemoveAt(specialityValueList.Count - ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_0085;
				case 4:
					num = ((specialityValueList.Count > _character.Specialities.Count) ? 3 : 2);
					break;
				case 2:
					{
						Dictionary<int, int>.Enumerator enumerator = _character.Specialities.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										((Item_SpecialityValue_1Data)(specialityValueList[num2])).Update((cfg.Cultivation.ESpecialityType)(current.Key), (((current.Value > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (current.Value));
										goto IL_00f5;
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 3:
										specialityValueList.Add(new Item_SpecialityValue_1Data((cfg.Cultivation.ESpecialityType)current.Key, current.Value > 0, current.Value));
										goto IL_00f5;
									case 4:
										break;
									default:
										{
											current = enumerator.Current;
											num = ((specialityValueList.Count > num2) ? 1 : 3);
											continue;
										}
										IL_00f5:
										num = 4;
										continue;
									}
									break;
								}
								num2 += 1;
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
					}
					IL_0085:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickAction>d__10))]
		protected unsafe override ETTask OnEventClickAction()
		{
			<OnEventClickAction>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_746_default;
			__obf_state_746_0:
				if (_character.Position != result)
				{
					return;
				}
				goto __obf_state_746_4;
			__obf_state_746_3:
				if (_character != null)
				{
					goto __obf_state_746_0;
				}
				return;
			__obf_state_746_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_746_5;
			__obf_state_746_5:
				if (evt.Type != (EGuideSpecialTargetType)2005)
				{
					return;
				}
				goto __obf_state_746_1;
			__obf_state_746_1:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_746_3;
			__obf_state_746_4:
				evt.Result = OwnerRectTransform;
				return;


		}
	}
}
