namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class Item_AvatarFrame : Item_AvatarFrameBase
	{
		private const string DefaultTeamName = "队伍";

		private const int HelpTitleTextID = 300776;

		private const int HelpTipsTextID = 300777;

		private readonly List<cfg.Cultivation.ESpecialityType> _specialityData = new List<cfg.Cultivation.ESpecialityType>();

		private PooledUIElementCollection<Item_OptionCard> _specialityItems;

		private readonly Dictionary<cfg.Cultivation.ESpecialityType, int> _specialityTotal = new Dictionary<cfg.Cultivation.ESpecialityType, int>();

		private System.Action _onClickSwitch;

		protected override void Initialize()
		{
			_specialityItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_OptionCard>((UIBase)(this));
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
			_onClickSwitch = null;
		}

		protected override void OnEventBtnSwitchAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				System.Action onClickSwitch = _onClickSwitch;
				if (onClickSwitch == null)
				{
					action = onClickSwitch;
					num = 0;
				}
				else
				{
					action = onClickSwitch;
					num = 1;
				}
			}
		}

		protected override void OnEventBtnHelpAction()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = (((UnityEngine.Component)(((Item_AvatarFrameBase)(this)).u_ComBtn_HelpUIButton)).transform as RectTransform),
				title = Lang.GetText((300776), (((byte)(0))) != 0),
				desc = Lang.GetText((ExprUtility.Xor((1056364690), (1056067195))), (((byte)(0))) != 0),
				corner = (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525)),
				dir = (TipsAlignDir)ExprUtility.Add((2018297415), (-2018297411))
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		public void SetClickSwitch(System.Action onClickSwitch)
		{
			_onClickSwitch = onClickSwitch;
		}

		public void Update(List<IPCharacterData> selectedIPs)
		{
			((Item_AvatarFrame)(this)).UpdateTeamName((List<IPCharacterData>)(selectedIPs));
			((Item_AvatarFrame)(this)).UpdateSpecialities((List<IPCharacterData>)(selectedIPs));
		}

		private void UpdateTeamName(List<IPCharacterData> selectedIPs)
		{
			int num = 0;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Item_AvatarFrameBase)(this)).ApplyStateShowAvtar((Item_AvatarFrameBase.EShowAvtar)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 1:
					((ETTask)(((Image)(((Item_AvatarFrameBase)(this)).u_ComImg_LogoImage)).SetImageSpriteByIconStr((string)(text2), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				case 2:
					((Item_AvatarFrameBase)(this)).ApplyStateShowAvtar((Item_AvatarFrameBase.EShowAvtar)(0));
					if ((UnityEngine.Object)(((Item_AvatarFrameBase)(this)).u_ComImg_LogoImage) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				default:
				{
					string text;
					(text, text2) = CultivationViewUtil.GetTeamDisplayInfo((List<IPCharacterData>)(selectedIPs), (string)("队伍"), (((byte)(1))) != 0);
					((Item_AvatarFrame)(this)).SetTeamName((string)(text));
					num = ((!string.IsNullOrEmpty(text2)) ? 2 : 3);
					break;
				}
				}
			}
		}

		private void SetTeamName(string teamName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_AvatarFrameBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI)).text = (string)(teamName);
					return;
				}
				if ((UnityEngine.Object)(((Item_AvatarFrameBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateSpecialities(List<IPCharacterData> selectedIPs)
		{
			int num = 3;
			int num2 = default;
			cfg.Cultivation.ESpecialityType[] specialityOrder = default;
			IPCharacterData current = default;
			object obj = default;
			cfg.Cultivation.ESpecialityType key = default;
			KeyValuePair<int, int> current2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= specialityOrder.Length)
					{
						if (selectedIPs != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					num = 2;
					continue;
				default:
					_specialityTotal.Clear();
					specialityOrder = CultivationViewUtil.SpecialityOrder;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0042;
				case 2:
				{
					cfg.Cultivation.ESpecialityType key2 = specialityOrder[num2];
					_specialityTotal[key2] = ExprUtility.Multiply((-1691519837), (0));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0042;
				}
				case 1:
					{
						List<IPCharacterData>.Enumerator enumerator = selectedIPs.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											obj = current?.Specialities;
											num = 2;
											continue;
										case 2:
											if (obj != null)
											{
												num = 1;
												continue;
											}
											break;
										case 1:
										{
											Dictionary<int, int>.Enumerator enumerator2 = current.Specialities.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0159:
													num = 2;
													while (true)
													{
														switch (num)
														{
														case 1:
															_specialityTotal[key] += current2.Value;
															break;
														default:
															current2 = enumerator2.Current;
															key = (cfg.Cultivation.ESpecialityType)current2.Key;
															if (_specialityTotal.ContainsKey(key))
															{
																num = 1;
																continue;
															}
															break;
														case 2:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_013b;
														}
														goto IL_0159;
														continue;
														end_IL_013b:
														break;
													}
													break;
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										}
										break;
									}
									continue;
								}
								break;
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
						break;
					}
					IL_0042:
					num = 0;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			_specialityData.Clear();
			_specialityData.AddRange(CultivationViewUtil.SpecialityOrder);
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.ESpecialityType>)(_specialityData), (PooledUIElementCollection<Item_OptionCard>)(_specialityItems), (Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>)(new Action<cfg.Cultivation.ESpecialityType, Item_OptionCard, int>(SetSpecialityData)), (RectTransform)(((Item_AvatarFrameBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void SetSpecialityData(cfg.Cultivation.ESpecialityType type, Item_OptionCard item, int idx)
		{
			((Item_OptionCard)(item)).Update((cfg.Cultivation.ESpecialityType)((int)type), (_specialityTotal[type]));
		}
	}
}
