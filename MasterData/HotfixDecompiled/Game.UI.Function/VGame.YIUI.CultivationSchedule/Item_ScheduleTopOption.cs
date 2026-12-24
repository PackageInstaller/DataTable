namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_ScheduleTopOption : Item_ScheduleTopOptionBase
	{
		private IScheduleDetailData _scheduleData;

		private Action<IScheduleDetailData, RectTransform> _clickTopOptionCallback;

		private ScheduleStrategyBase _strategy;

		private readonly Dictionary<cfg.Cultivation.ECharacterScheduleType, ScheduleStrategyBase> _strategyCache = new Dictionary<cfg.Cultivation.ECharacterScheduleType, ScheduleStrategyBase>();

		public PooledUIElementCollection<Item_ScheduleList_Head_Small> HeadSmallList { get; private set; }

		protected override void Initialize()
		{
			((Item_ScheduleTopOption)(this)).HeadSmallList = (PooledUIElementCollection<Item_ScheduleList_Head_Small>)(((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ScheduleList_Head_Small>((UIBase)(this)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_ScheduleTopOptionBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAction)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationEditingCharacterChanged>)(new Action<Evt_UI_CultivationEditingCharacterChanged>(OnEditingCharacterChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Item_ScheduleTopOptionBase)(this)).u_ComClickUIButton.btnAudioId = ExprUtility.Xor((1959170034), (1959197371));
		}

		protected override void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).Update();
					((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).UpdateEntryState();
					return;
				}
				((Item_ScheduleTopOption)(this)).RegisterEvents();
				if (_strategy != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			ScheduleStrategyBase scheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((ScheduleStrategyBase)(scheduleStrategyBase)).CompleteFreeTween();
					return;
				}
				((Item_ScheduleTopOption)(this)).UnRegisterEvents();
				ScheduleStrategyBase strategy = _strategy;
				if (strategy == null)
				{
					scheduleStrategyBase = strategy;
					num = 1;
				}
				else
				{
					scheduleStrategyBase = strategy;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 3;
			ScheduleStrategyBase scheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((ScheduleStrategyBase)(scheduleStrategyBase)).CompleteFreeTween();
					goto case 0;
				case 1:
					_strategyCache.Clear();
					_strategy = null;
					return;
				}
				((UnityEngine.Events.UnityEvent)(((Button)(((Item_ScheduleTopOptionBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickAction)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationEditingCharacterChanged>)(new Action<Evt_UI_CultivationEditingCharacterChanged>(OnEditingCharacterChanged)));
				ScheduleStrategyBase strategy = _strategy;
				if (strategy == null)
				{
					scheduleStrategyBase = strategy;
					num = 0;
				}
				else
				{
					scheduleStrategyBase = strategy;
					num = 2;
				}
			}
		}

		private void RegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleLockChanged>)(new Action<Evt_CultivationCharacterScheduleLockChanged>(OnCharacterScheduleLockChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleTopOptionChange>)(new Action<Evt_UI_CultivationScheduleTopOptionChange>(OnScheduleTopOptionChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnSchedulePressureChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationActiveAssistCardChanged>)(new Action<Evt_CultivationActiveAssistCardChanged>(OnAssistCardChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationLiveGuestCharacterChanged>)(new Action<Evt_CultivationLiveGuestCharacterChanged>(OnLiveGuestCharacterChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleLockChanged>)(new Action<Evt_CultivationCharacterScheduleLockChanged>(OnCharacterScheduleLockChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationScheduleTopOptionChange>)(new Action<Evt_UI_CultivationScheduleTopOptionChange>(OnScheduleTopOptionChange)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnSchedulePressureChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationActiveAssistCardChanged>)(new Action<Evt_CultivationActiveAssistCardChanged>(OnAssistCardChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationLiveGuestCharacterChanged>)(new Action<Evt_CultivationLiveGuestCharacterChanged>(OnLiveGuestCharacterChanged)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_755_default;
			__obf_state_755_default:
				if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					goto __obf_state_755_4;
				}
				return;
			__obf_state_755_0:
				if (_scheduleData == null)
				{
					return;
				}
				goto __obf_state_755_5;
			__obf_state_755_5:
				if (((IScheduleDetailData)(_scheduleData)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)result)
				{
					return;
				}
				goto __obf_state_755_2;
			__obf_state_755_1:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_755_0;
			__obf_state_755_4:
				if (evt.Type != (EGuideSpecialTargetType)ExprUtility.Add((446772154), (-446770153)))
				{
					return;
				}
				goto __obf_state_755_1;
			__obf_state_755_2:
				evt.Result = OwnerRectTransform;
				return;


		}

		public void Update(IScheduleDetailData scheduleData, Action<IScheduleDetailData, RectTransform> callback)
		{
			if (scheduleData == null || callback == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_scheduleData = scheduleData;
					_clickTopOptionCallback = callback;
					_strategy = ((Item_ScheduleTopOption)(this)).GetOrCreateStrategy((IScheduleDetailData)(scheduleData));
					if (_strategy == null)
					{
						return;
					}
					break;
				case 0:
					((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).Update();
					((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).UpdateEntryState();
					return;
				}
				num = 0;
			}
		}

		private ScheduleStrategyBase GetOrCreateStrategy(IScheduleDetailData data)
		{
			int num = 3;
			ScheduleStrategyBase value = default;
			cfg.Cultivation.ECharacterScheduleType key = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(value)).Rebind((IScheduleDetailData)(data), (Action<IScheduleDetailData, RectTransform>)(_clickTopOptionCallback));
					break;
				case 1:
					value = ((Item_ScheduleTopOption)(this)).CreateScheduleStrategy((IScheduleDetailData)(data));
					if (value != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					key = ((IScheduleDetailData)(data)).ScheduleType;
					num = ((!_strategyCache.TryGetValue(key, out value) || value == null) ? 1 : 0);
					continue;
				case 2:
					_strategyCache[key] = value;
					break;
				}
				break;
			}
			return value;
		}

		private ScheduleStrategyBase CreateScheduleStrategy(IScheduleDetailData data)
		{
			int num = 3;
			cfg.Cultivation.ECharacterScheduleType eCharacterScheduleType = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)(4))
					{
						break;
					}
					num = 2;
					continue;
				case 0:
					if (eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)16)
					{
						break;
					}
					num = 5;
					continue;
				case 5:
					return new ScheduleStrategyDate(this, data, _clickTopOptionCallback);
				case 4:
					return new ScheduleStrategyLive(this, data, _clickTopOptionCallback);
				case 6:
					num = ((eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)2) ? 8 : 4);
					continue;
				case 1:
					num = ((eCharacterScheduleType == (cfg.Cultivation.ECharacterScheduleType)8) ? 7 : 0);
					continue;
				default:
					eCharacterScheduleType = ((IScheduleDetailData)(data)).ScheduleType;
					num = (((int)eCharacterScheduleType <= 4) ? 6 : 1);
					continue;
				case 7:
					return new ScheduleStrategyRest(this, data, _clickTopOptionCallback);
				case 2:
					return new ScheduleStrategyTraining(this, data, _clickTopOptionCallback);
				}
				break;
			}
			return null;
		}

		private void UpdateSelectedState(bool selected)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((ScheduleStrategyBase)(_strategy)).UpdateSelected(((selected ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
				if (_strategy != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public cfg.Cultivation.ECharacterScheduleType GetScheduleType()
		{
			int num = 0;
			IScheduleDetailData scheduleDetailData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (cfg.Cultivation.ECharacterScheduleType)(1);
				case 1:
					return ((IScheduleDetailData)(scheduleDetailData)).ScheduleType;
				}
				IScheduleDetailData scheduleData = _scheduleData;
				if (scheduleData == null)
				{
					scheduleDetailData = scheduleData;
					num = 2;
				}
				else
				{
					scheduleDetailData = scheduleData;
					num = 1;
				}
			}
		}

		public void OnClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_strategy != null)
					{
						break;
					}
					return;
				case 1:
					((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).OnClickAction();
					return;
				}
				num = 1;
			}
		}

		private void UpdateEntryState()
		{
						goto __obf_state_756_default;
			__obf_state_756_2:
				((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).UpdateEntryState();
				return;
			__obf_state_756_default:
				if (_scheduleData != null)
				{
					goto __obf_state_756_1;
				}
				return;
			__obf_state_756_1:
				if (_strategy != null)
				{
					goto __obf_state_756_2;
				}
				return;


		}

		private void UpdatePressure()
		{
						goto __obf_state_757_default;
			__obf_state_757_1:
				if (_strategy != null)
				{
					goto __obf_state_757_0;
				}
				return;
			__obf_state_757_0:
				((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).UpdatePressure();
				return;
			__obf_state_757_default:
				if (_scheduleData != null)
				{
					goto __obf_state_757_1;
				}
				return;


		}

		private void OnScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			((Item_ScheduleTopOption)(this)).UpdateEntryState();
		}

		private void OnCharacterScheduleLockChanged(Evt_CultivationCharacterScheduleLockChanged evt)
		{
						goto __obf_state_758_default;
			__obf_state_758_1:
				if (_strategy != null)
				{
					goto __obf_state_758_0;
				}
				return;
			__obf_state_758_default:
				if (_scheduleData != null)
				{
					goto __obf_state_758_1;
				}
				return;
			__obf_state_758_0:
				((ScheduleStrategyAbstract<Item_ScheduleTopOption, IScheduleDetailData, cfg.Cultivation.ECharacterScheduleType>)(_strategy)).UpdateEntryEnable();
				return;


		}

		private void OnScheduleTopOptionChange(Evt_UI_CultivationScheduleTopOptionChange evt)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((IScheduleDetailData)(_scheduleData)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)8)
					{
						num = 1;
						break;
					}
					goto IL_00a7;
				case 0:
					num = ((evt.TopOption != (int)((IScheduleDetailData)(_scheduleData)).ScheduleType) ? 4 : 6);
					break;
				default:
					if (_scheduleData == null)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					if (((IScheduleDetailData)(_scheduleData)).ScheduleType != (cfg.Cultivation.ECharacterScheduleType)16)
					{
						num = 0;
						break;
					}
					goto IL_00a7;
				case 3:
					((Item_ScheduleTopOption)(this)).UpdateSelectedState((((byte)(0))) != 0);
					return;
				case 6:
					((Item_ScheduleTopOption)(this)).UpdateSelectedState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 4:
					{
						((Item_ScheduleTopOption)(this)).UpdateSelectedState((((byte)(0))) != 0);
						return;
					}
					IL_00a7:
					num = 3;
					break;
				}
			}
		}

		private void OnEditingCharacterChanged(Evt_UI_CultivationEditingCharacterChanged evt)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_ScheduleTopOption)(this)).UpdateSelectedState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					num = ((evt.CharacterPosition == -1) ? 0 : 1);
					break;
				case 1:
					((Item_ScheduleTopOption)(this)).UpdateEntryState();
					return;
				}
			}
		}

		private void OnSchedulePressureChanged(Evt_UI_CultivationUpdateSchedulePressureBonus evt)
		{
			((Item_ScheduleTopOption)(this)).UpdatePressure();
		}

		private void OnAssistCardChanged(Evt_CultivationActiveAssistCardChanged evt)
		{
			int num = 0;
			ScheduleStrategyBase scheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ScheduleStrategyBase)(scheduleStrategyBase)).OnAssistCardChange();
					return;
				}
				ScheduleStrategyBase strategy = _strategy;
				if (strategy == null)
				{
					scheduleStrategyBase = strategy;
					num = 1;
				}
				else
				{
					scheduleStrategyBase = strategy;
					num = 2;
				}
			}
		}

		private void OnLiveGuestCharacterChanged(Evt_CultivationLiveGuestCharacterChanged evt)
		{
			int num = 2;
			ScheduleStrategyBase scheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ScheduleStrategyBase)(scheduleStrategyBase)).OnAssistCardChange();
					return;
				}
				ScheduleStrategyBase strategy = _strategy;
				if (strategy == null)
				{
					scheduleStrategyBase = strategy;
					num = 0;
				}
				else
				{
					scheduleStrategyBase = strategy;
					num = 1;
				}
			}
		}
	}
}
