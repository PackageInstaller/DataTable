namespace VGame.YIUI.CultivationNightHealing
{
	public sealed class Item_NightScheduleTopOption : Item_NightScheduleTopOptionBase, IUIBasePoolable
	{
		private INightScheduleDetailData _nightScheduleData;

		private Action<INightScheduleDetailData, RectTransform> _clickNightTopOptionCallback;

		private bool _isSpecial;

		private System.Action _specialCallback;

		private NightScheduleStrategyBase _strategy;

		private readonly Dictionary<ENightScheduleType, NightScheduleStrategyBase> _strategyCache = new Dictionary<ENightScheduleType, NightScheduleStrategyBase>();

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_NightScheduleTopOptionBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAction)));
			((Item_NightScheduleTopOptionBase)(this)).u_ComClickUIButton.btnAudioId = ExprUtility.Multiply((1966246577), (1069259934));
		}

		protected override void OnEnable()
		{
			((Item_NightScheduleTopOption)(this)).RegisterEvents();
		}

		protected override void OnDisable()
		{
			((Item_NightScheduleTopOption)(this)).UnRegisterEvents();
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_NightScheduleTopOptionBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickAction)));
			_strategyCache.Clear();
			_strategy = null;
		}

		public void OnRelease()
		{
			int num = 1;
			NightScheduleStrategyBase nightScheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					break;
				default:
				{
					NightScheduleStrategyBase strategy = _strategy;
					if (strategy == null)
					{
						nightScheduleStrategyBase = strategy;
						num = 0;
					}
					else
					{
						nightScheduleStrategyBase = strategy;
						num = 3;
					}
					break;
				}
				case 3:
					((NightScheduleStrategyBase)(nightScheduleStrategyBase)).ResetForReuse();
					goto case 0;
				case 2:
					_strategy = null;
					_nightScheduleData = null;
					_clickNightTopOptionCallback = null;
					_isSpecial = (byte)(0) != 0;
					_specialCallback = null;
					((GameObject)(((UnityEngine.Component)(((Item_NightScheduleTopOptionBase)(this)).u_ComImg_DisableMaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private void RegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_NightScheduleTopOptionChange>)(new Action<Evt_UI_NightScheduleTopOptionChange>(OnNightScheduleTopOptionChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateNightChatPressureBonus>)(new Action<Evt_UI_CultivationUpdateNightChatPressureBonus>(OnNightChatPressureBonus)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_NightScheduleTopOptionChange>)(new Action<Evt_UI_NightScheduleTopOptionChange>(OnNightScheduleTopOptionChange)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationNightScheduleChanged>)(new Action<Evt_CultivationNightScheduleChanged>(OnNightScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateNightChatPressureBonus>)(new Action<Evt_UI_CultivationUpdateNightChatPressureBonus>(OnNightChatPressureBonus)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_765_default;
			__obf_state_765_1:
				if (((INightScheduleDetailData)(_nightScheduleData)).ScheduleType != (ENightScheduleType)result)
				{
					return;
				}
				goto __obf_state_765_5;
			__obf_state_765_2:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_765_3;
			__obf_state_765_default:
				if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_765_0;
			__obf_state_765_0:
				if (evt.Type != (EGuideSpecialTargetType)(2007))
				{
					return;
				}
				goto __obf_state_765_2;
			__obf_state_765_3:
				if (_nightScheduleData == null)
				{
					return;
				}
				goto __obf_state_765_1;
			__obf_state_765_5:
				evt.Result = OwnerRectTransform;
				return;


		}

		public void SetClickNightTopOptionCallback(Action<INightScheduleDetailData, RectTransform> callback)
		{
			_clickNightTopOptionCallback = callback;
		}

		public void SetSpecialCallback(System.Action callback)
		{
			_isSpecial = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_specialCallback = callback;
		}

		public void SetData(INightScheduleDetailData nightScheduleData)
		{
			if (nightScheduleData == null)
			{
				return;
			}
			int num = 3;
			NightScheduleStrategyBase nightScheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					NightScheduleStrategyBase strategy = _strategy;
					if (strategy == null)
					{
						nightScheduleStrategyBase = strategy;
						num = 0;
					}
					else
					{
						nightScheduleStrategyBase = strategy;
						num = 2;
					}
					break;
				}
				case 2:
					((NightScheduleStrategyBase)(nightScheduleStrategyBase)).ResetForReuse();
					goto case 0;
				case 5:
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(_strategy)).Update();
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(_strategy)).UpdateEntryState();
					return;
				case 4:
					if (((INightScheduleDetailData)(_nightScheduleData)).ScheduleType != ((INightScheduleDetailData)(nightScheduleData)).ScheduleType)
					{
						num = 6;
						break;
					}
					goto case 0;
				default:
					if (_nightScheduleData != null)
					{
						num = 4;
						break;
					}
					goto case 0;
				case 0:
					num = 1;
					break;
				case 1:
					_nightScheduleData = nightScheduleData;
					_strategy = ((Item_NightScheduleTopOption)(this)).GetOrCreateStrategy((INightScheduleDetailData)(nightScheduleData));
					if (_strategy != null)
					{
						num = 5;
						break;
					}
					return;
				}
			}
		}

		private NightScheduleStrategyBase GetOrCreateStrategy(INightScheduleDetailData data)
		{
			int num = 3;
			NightScheduleStrategyBase value = default;
			ENightScheduleType key = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(value)).Rebind((INightScheduleDetailData)(data), (Action<INightScheduleDetailData, RectTransform>)(_clickNightTopOptionCallback));
					break;
				case 2:
					value = ((Item_NightScheduleTopOption)(this)).CreateScheduleStrategy((INightScheduleDetailData)(data));
					if (value != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					key = ((INightScheduleDetailData)(data)).ScheduleType;
					num = ((!_strategyCache.TryGetValue(key, out value) || value == null) ? 2 : 0);
					continue;
				case 1:
					_strategyCache[key] = value;
					break;
				}
				break;
			}
			return value;
		}

		private NightScheduleStrategyBase CreateScheduleStrategy(INightScheduleDetailData data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new NightScheduleStrategyBattle(this, data, _clickNightTopOptionCallback);
				case 2:
					return new NightScheduleStrategyEmotion(this, data, _clickNightTopOptionCallback);
				case 0:
					return new NightScheduleStrategyParty(this, data, _clickNightTopOptionCallback);
				}
				ENightScheduleType eNightScheduleType = ((INightScheduleDetailData)(data)).ScheduleType;
				switch (ExprUtility.Subtract(((int)eNightScheduleType), (1)))
				{
				case 1:
					num = 1;
					break;
				case 0:
					num = 2;
					break;
				case 2:
					num = 0;
					break;
				default:
					return null;
				}
			}
		}

		private void UpdateSelectedState(bool selected)
		{
			int num = 2;
			NightScheduleStrategyBase nightScheduleStrategyBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((ETTask)(((NightScheduleStrategyBase)(nightScheduleStrategyBase)).UpdateSelected(((selected ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
				NightScheduleStrategyBase strategy = _strategy;
				if (strategy == null)
				{
					nightScheduleStrategyBase = strategy;
					num = 0;
				}
				else
				{
					nightScheduleStrategyBase = strategy;
					num = 1;
				}
			}
		}

		private void OnClickAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(_strategy)).OnClickAction();
					return;
				case 0:
					if (_nightScheduleData != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (_strategy != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					num = (_isSpecial ? 5 : 0);
					break;
				case 6:
					action();
					return;
				case 5:
				{
					System.Action specialCallback = _specialCallback;
					if (specialCallback == null)
					{
						action = specialCallback;
						num = 4;
					}
					else
					{
						action = specialCallback;
						num = 6;
					}
					break;
				}
				case 4:
					return;
				}
			}
		}

		private void UpdateEntryState()
		{
						goto __obf_state_766_default;
			__obf_state_766_default:
				if (_nightScheduleData != null)
				{
					goto __obf_state_766_2;
				}
				return;
			__obf_state_766_2:
				if (_strategy != null)
				{
					goto __obf_state_766_0;
				}
				return;
			__obf_state_766_0:
				((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(_strategy)).UpdateEntryState();
				return;


		}

		private void OnNightChatPressureBonus(Evt_UI_CultivationUpdateNightChatPressureBonus evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(_strategy)).UpdatePressure();
					return;
				}
				if (_strategy != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnNightScheduleTopOptionChange(Evt_UI_NightScheduleTopOptionChange evt)
		{
						goto __obf_state_767_default;
			__obf_state_767_0:
				if (3 != (int)((INightScheduleDetailData)(_nightScheduleData)).ScheduleType)
				{
					goto __obf_state_767_1;
				}
				return;
			__obf_state_767_default:
				if (_nightScheduleData == null)
				{
					return;
				}
				goto __obf_state_767_0;
			__obf_state_767_1:
				((Item_NightScheduleTopOption)(this)).UpdateSelectedState((((evt.TopOption == (int)((INightScheduleDetailData)(_nightScheduleData)).ScheduleType) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void OnNightScheduleChanged(Evt_CultivationNightScheduleChanged evt)
		{
			((Item_NightScheduleTopOption)(this)).UpdateEntryState();
		}
	}
}
