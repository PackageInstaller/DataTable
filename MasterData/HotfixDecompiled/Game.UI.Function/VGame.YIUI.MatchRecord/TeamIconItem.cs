namespace VGame.YIUI.MatchRecord
{
	public sealed class TeamIconItem : TeamIconItemBase
	{
		private MemoryCardStatusData _statusData;

		private cfg.MemoryCard.CMemoryCardEffect _cfgs;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((TeamIconItemBase)(this)).u_ComIcon_DetaiUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ClickStatus)));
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

		public bool SetTeamIcon(MemoryCardStatusData statusData, bool isClick)
		{
			int num = 1;
			Icon icon = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				default:
					_statusData = statusData;
					((Selectable)(((TeamIconItemBase)(this)).u_ComIcon_DetaiUIButton)).interactable = ((isClick ? ((byte)1) : ((byte)0))) != 0;
					_cfgs = ((cfg.MemoryCard.TbMemoryCardEffect)(((Tables)(CfgManager.tables)).TbMemoryCardEffect)).GetOrDefault((((MemoryCardStatusData)(_statusData)).ID));
					num = ((_cfgs != null) ? 2 : 4);
					break;
				case 2:
					icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(((cfg.MemoryCard.CMemoryCardEffect)(_cfgs)).Icon));
					num = ((icon == null) ? 3 : 0);
					break;
				case 3:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					((ETTask)(((Image)(((TeamIconItemBase)(this)).u_ComIcon_DetaiImage)).SetImageSprite((string)(((Icon)(icon)).Path), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return (byte)(1) != 0;
				}
			}
		}

		private void ClickStatus()
		{
						goto __obf_state_544_default;
			__obf_state_544_default:
				if (_statusData != null)
				{
					goto __obf_state_544_0;
				}
				return;
			__obf_state_544_0:
				if (_cfgs == null)
				{
					return;
				}
				goto __obf_state_544_1;
			__obf_state_544_1:
				{
					string title = YIUIL10N.GetText((((cfg.MemoryCard.CMemoryCardEffect)(_cfgs)).NameTextID));
					string desc = ((TeamIconItem)(this)).GetMemoryCardStatusDescription((MemoryCardStatusData)(_statusData));
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CommonStatusTipsPanel, Panel_CommonStatusTipsPanelData>((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
					{
						target = ((Graphic)(((TeamIconItemBase)(this)).u_ComIcon_DetaiImage)).rectTransform,
						arrow = (CommonStatusTips.ArrowDirection)2,
						offset = new Vector2(1913848805, -601172789),
						title = title,
						desc = desc
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}


		}

		private unsafe string GetMemoryCardStatusDescription(MemoryCardStatusData data)
		{
			switch (0)
			{
			default:
			{
				Utf8ValueStringBuilder utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder();
				try
				{
					int num = 3;
					int num2 = default;
					string text = default;
					while (true)
					{
						switch (num)
						{
						case 7:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0108;
						default:
							num2 = 0;
							goto IL_0108;
						case 2:
							text = CultivationViewUtil.GetMemoryCardEffectDescription((Cfg.Memorycard.StateEffectType)((int)((MemoryCardStatusEffectData)(((MemoryCardStatusData)(data)).EffectList[num2])).Type), (((MemoryCardStatusEffectData)(((MemoryCardStatusData)(data)).EffectList[num2])).Value), (((byte)(1))) != 0);
							if (!string.IsNullOrEmpty(text))
							{
								num = 4;
								break;
							}
							goto IL_00fc;
						case 4:
							num = ((num2 == ((MemoryCardStatusData)(data)).EffectList.Count - (1)) ? 1 : 0);
							break;
						case 1:
							((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(text));
							goto IL_00fc;
						case 0:
							((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(ZString.Concat((string)(text), (string)("\n"))));
							goto IL_00fc;
						case 6:
							num = ((num2 >= ((MemoryCardStatusData)(data)).EffectList.Count) ? 5 : 2);
							break;
						case 5:
							{
								return utf8ValueStringBuilder.ToString();
							}
							IL_0108:
							num = 6;
							break;
							IL_00fc:
							num = 7;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf8ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
