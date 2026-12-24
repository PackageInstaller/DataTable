namespace VGame.YIUI.CultivationSurvey
{
	public sealed class Item_SurveyAwardList : Item_SurveyAwardListBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase.ValueOneofCase> <>9__2_0;

			public static Action<RectTransform, int> <>9__2_1;

			public static Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> <>9__2_2;

			internal Cfg.Cultivation.InquiryRewardBase.ValueOneofCase <SetData>b__2_0(Cfg.Cultivation.InquiryRewardBase reward)
			{
				return ((Cfg.Cultivation.InquiryRewardBase)(reward)).ValueCase;
			}

			internal void <SetData>b__2_1(RectTransform rect, int boardID)
			{
				UITipsPanelHelper.ShowCoreBoxTips((RectTransform)(rect), (boardID), (string)(""), (TipsAlignCorner)(5), (TipsAlignDir)(1));
			}

			internal void <SetData>b__2_2(Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData data)
			{
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
				{
					confID = data.confID,
					lv = data.lv,
					rarity = data.rarity,
					rt = cardItem.OwnerRectTransform,
					IsClickPenetration = ((byte)(1) != 0),
					ShowStars = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
				}), (EWindowOpenOption)(0)))).Coroutine();
			}
		}

		public const string RewardCoreBoxPrefabPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCoreBox.prefab";

		public const string RewardCardPrefabPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCard.prefab";

		public void SetData(List<Cfg.Cultivation.InquiryRewardBase> rewards)
		{
			int num = 1;
			List<Cfg.Cultivation.InquiryRewardBase> list = default;
			Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase.ValueOneofCase> func = default;
			Cfg.Cultivation.InquiryRewardBase.ValueOneofCase valueOneofCase = default;
			Item_CoreBox item_CoreBox2 = default;
			int num3 = default;
			int num5 = default;
			Action<RectTransform, int> action4 = default;
			Cfg.Cultivation.InquiryRewardBase current = default;
			cfg.Board.CChess cChess = default;
			Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> action2 = default;
			Item_ExpCard_Origin item_ExpCard_Origin2 = default;
			while (true)
			{
				List<Cfg.Cultivation.InquiryRewardBase> list2;
				Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase.ValueOneofCase> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__2_0 = (Cfg.Cultivation.InquiryRewardBase reward) => ((Cfg.Cultivation.InquiryRewardBase)(reward)).ValueCase);
					goto IL_005a;
				default:
					list2 = rewards;
					func2 = <>c.<>9__2_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_005a;
				case 0:
					{
						using IEnumerator<Cfg.Cultivation.InquiryRewardBase> enumerator = ((IEnumerable<Cfg.Cultivation.InquiryRewardBase>)(list)).OrderBy((Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase.ValueOneofCase>)(func)).GetEnumerator();
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 2;
							while (true)
							{
								Item_CoreBox item_CoreBox;
								int num2;
								int num4;
								Action<RectTransform, int> action3;
								switch (num)
								{
								case 5:
									if (valueOneofCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
									{
										num = 1;
										continue;
									}
									break;
								case 4:
									((Item_CoreBox)(item_CoreBox2)).SetData((num3), (((byte)num5)) != 0, (Action<RectTransform, int>)(action4), (Action<RectTransform, int, bool>)(null));
									break;
								case 1:
									item_CoreBox = YIUIFactory.Instantiate<Item_CoreBox>((string)("VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCoreBox.prefab"), (RectTransform)(((Item_SurveyAwardListBase)(this)).u_ComContentRectTransform));
									num2 = ((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(current)).UnlockBoard)).BoardID;
									num4 = 1;
									action3 = <>c.<>9__2_1;
									if (action3 == null)
									{
										action4 = action3;
										num5 = num4;
										num3 = num2;
										item_CoreBox2 = item_CoreBox;
										num = 0;
										continue;
									}
									goto IL_01a4;
								default:
									current = enumerator.Current;
									valueOneofCase = ((Cfg.Cultivation.InquiryRewardBase)(current)).ValueCase;
									num = ((valueOneofCase != (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)3) ? 5 : 3);
									continue;
								case 0:
									item_CoreBox = item_CoreBox2;
									num2 = num3;
									num4 = num5;
									action3 = (<>c.<>9__2_1 = (RectTransform rect, int boardID) =>
									{
										UITipsPanelHelper.ShowCoreBoxTips((RectTransform)(rect), (boardID), (string)(""), (TipsAlignCorner)(5), (TipsAlignDir)(1));
									});
									goto IL_01a4;
								case 3:
									{
										using (IEnumerator<int> enumerator2 = ((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(current)).StoreNewCard)).CardID.GetEnumerator())
										{
											while (true)
											{
												IL_01fc:
												num = 1;
												while (true)
												{
													Item_ExpCard_Origin item_ExpCard_Origin;
													Action<Item_ExpCard_Origin, Item_ExpCard_OriginData> action;
													switch (num)
													{
													case 3:
														item_ExpCard_Origin = YIUIFactory.Instantiate<Item_ExpCard_Origin>((string)("VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyRewardCard.prefab"), (RectTransform)(((Item_SurveyAwardListBase)(this)).u_ComContentRectTransform));
														((Item_ExpCard_Origin)(item_ExpCard_Origin)).UpdateData((Item_ExpCard_OriginData)(new Item_ExpCard_OriginData
														{
															confID = ((cfg.Board.CChess)(cChess)).Id,
															lv = (1),
															rarity = (int)((cfg.Board.CChess)(cChess)).Rarity
														}));
														action = <>c.<>9__2_2;
														if (action == null)
														{
															action2 = action;
															item_ExpCard_Origin2 = item_ExpCard_Origin;
															num = 0;
															continue;
														}
														goto IL_02f3;
													default:
														cChess = ItemHelper.GetChessCfgByItemID((enumerator2.Current));
														if (cChess != null)
														{
															num = 3;
															continue;
														}
														break;
													case 4:
														((Item_ExpCard_Origin)(item_ExpCard_Origin2)).SetClickCallback((Action<Item_ExpCard_Origin, Item_ExpCard_OriginData>)(action2));
														break;
													case 1:
														if (enumerator2.MoveNext())
														{
															num = 2;
															continue;
														}
														goto end_IL_01df;
													case 0:
														{
															item_ExpCard_Origin = item_ExpCard_Origin2;
															action = (<>c.<>9__2_2 = (Item_ExpCard_Origin cardItem, Item_ExpCard_OriginData data) =>
															{
																((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
																{
																	confID = data.confID,
																	lv = data.lv,
																	rarity = data.rarity,
																	rt = cardItem.OwnerRectTransform,
																	IsClickPenetration = ((byte)(1) != 0),
																	ShowStars = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
																}), (EWindowOpenOption)(0)))).Coroutine();
															});
															goto IL_02f3;
														}
														IL_02f3:
														action2 = action;
														item_ExpCard_Origin2 = item_ExpCard_Origin;
														num = 4;
														continue;
													}
													goto IL_01fc;
													continue;
													end_IL_01df:
													break;
												}
												break;
											}
										}
										break;
									}
									IL_01a4:
									action4 = action3;
									num5 = num4;
									num3 = num2;
									item_CoreBox2 = item_CoreBox;
									num = 4;
									continue;
								}
								break;
							}
						}
					}
					IL_005a:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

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
	}
}
