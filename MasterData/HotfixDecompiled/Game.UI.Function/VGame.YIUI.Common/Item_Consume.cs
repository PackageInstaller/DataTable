namespace VGame.YIUI.Common
{
	public sealed class Item_Consume : Item_ConsumeBase
	{
		private const string NotEnoughFormat = "<color=#FF4B4B>{0}</color>/{1}";

		private const float RefreshInterval = 1f;

		private cfg.Cultivation.CCultivationScript cultivationScript;

		private float timeSinceLastRefresh;

		protected override void OnEnable()
		{
			int num = 1;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 2:
				case 3:
					num = 4;
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(RefreshValue)), (((byte)(0))) != 0);
					goto case 2;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 2;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 0;
					}
					break;
				}
				case 4:
					YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
					timeSinceLastRefresh = 1913848805;
					((Item_Consume)(this)).RefreshValue();
					return;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 2;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 4;
					}
					break;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent<Evt_UI_UpdateEnergy>((System.Action)(new System.Action(RefreshValue)));
					goto case 1;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 3;
					}
					break;
				}
				case 1:
				case 2:
					num = 5;
					break;
				case 5:
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Update)));
					return;
				}
			}
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					timeSinceLastRefresh += Time.deltaTime;
					if (timeSinceLastRefresh < 1908845755)
					{
						return;
					}
					break;
				case 0:
					timeSinceLastRefresh -= 1908845755;
					((Item_Consume)(this)).RefreshValue();
					return;
				}
				num = 0;
			}
		}

		public void SetData(int scriptID, bool showConsumeText = true, bool showStrike = false)
		{
			int num = 2;
			Item_Consume item_Consume3 = default;
			Item_Consume item_Consume = default;
			int num2 = default;
			while (true)
			{
				Item_Consume item_Consume2;
				int num3;
				switch (num)
				{
				case 5:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 4:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_ConsumeBase)(this)).u_ComTxt_TitleRectTransform)).gameObject)).SetActive(((showConsumeText ? ((byte)1) : ((byte)0))) != 0);
					((Item_Consume)(this)).RefreshValue();
					if (!showStrike)
					{
						item_Consume3 = this;
						num = 3;
					}
					else
					{
						item_Consume3 = this;
						num = 1;
					}
					break;
				default:
					cultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					num = ((cultivationScript != null) ? 4 : 5);
					break;
				case 1:
					item_Consume2 = item_Consume3;
					num3 = 1;
					goto IL_011b;
				case 3:
					item_Consume2 = item_Consume3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011b;
				case 0:
					{
						((Item_ConsumeBase)(item_Consume)).ApplyStateValueStates((Item_ConsumeBase.EValueStates)(num2));
						return;
					}
					IL_011b:
					num2 = num3;
					item_Consume = item_Consume2;
					num = 0;
					break;
				}
			}
		}

		private void RefreshValue()
		{
			int num = 2;
			long num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = EnergyRecoverTimeUtil.GetDisplayEnergy();
					num3 = ((cfg.Cultivation.CCultivationScript)(cultivationScript)).PowerCost;
					num = ((num3 <= num2) ? 1 : 3);
					continue;
				case 3:
					((TMP_Text)(((Item_ConsumeBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("<color=#FF4B4B>{0}</color>/{1}"), (num2), (num3)));
					return;
				case 1:
					((TMP_Text)(((Item_ConsumeBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (num3)));
					return;
				}
				if (cultivationScript != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
