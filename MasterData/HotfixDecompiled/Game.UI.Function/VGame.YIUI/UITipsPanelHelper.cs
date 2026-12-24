namespace VGame.YIUI
{
	public static class UITipsPanelHelper
	{
		public const float ItemTipsMinHeight = 180f;

		private const int ProtocolCardDescTextId = 300901;

		private const int AutoExpandDescTextId = 300902;

		private const int OwnedDescTextId = 300903;

		private const char TypeNameSeparator = '：';

		public static void ShowItemTips(RectTransform target, int itemId, TipsAlignCorner corner = TipsAlignCorner.LeftDown, TipsAlignDir dir = TipsAlignDir.Center, bool pivotOnVisualCorner = false, Vector2 offset = default(Vector2))
		{
			int num = 0;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf == null)
					{
						return;
					}
					break;
				case 1:
					UITipsPanelHelper.ShowItemTips((RectTransform)(target), (itemId), (string)(((CItemConf)(cItemConf)).Name), (string)(((CItemConf)(cItemConf)).Desc), (TipsAlignCorner)((int)corner), (TipsAlignDir)((int)dir), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0, (offset));
					return;
				}
				num = 1;
			}
		}

		public static void ShowItemTips(RectTransform target, int itemId, string title, string desc, TipsAlignCorner corner = TipsAlignCorner.LeftDown, TipsAlignDir dir = TipsAlignDir.Center, bool pivotOnVisualCorner = false, Vector2 offset = default(Vector2))
		{
			int num = 2;
			CItemConf cItemConf = default;
			string text = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf != null)
					{
						num = 1;
						break;
					}
					text2 = string.Empty;
					goto IL_0088;
				case 1:
					text2 = UITipsPanelHelper.GetItemTypeName((EItemShowType)((int)((CItemConf)(cItemConf)).ShowType));
					goto IL_0088;
				case 0:
					text = (string)obj2;
					obj = ((!string.IsNullOrEmpty(text)) ? text : title);
					num = 3;
					break;
				case 3:
					{
						string title2 = (string)obj;
						string desc2 = UITipsPanelHelper.BuildTipDesc((string)(title), (string)(text), (string)(desc));
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
						{
							target = target,
							title = title2,
							desc = desc2,
							corner = corner,
							dir = dir,
							pivotOnVisualCorner = pivotOnVisualCorner,
							offset = offset,
							fixedWidth = (Panel_SmallTipsBase.EWidth)2,
							minHeightOverride = 1281707553,
							descriptionText = UITipsPanelHelper.BuildDescriptionText((itemId))
						}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
						return;
					}
					IL_0088:
					obj2 = text2;
					num = 0;
					break;
				}
			}
		}

		private static string GetItemTypeName(EItemShowType showType)
		{
			int num = 0;
			CItemTypeName cItemTypeName = default;
			while (true)
			{
				switch (num)
				{
				default:
					cItemTypeName = ((TbItemTypeName)(((Tables)(CfgManager.tables)).TbItemTypeName)).GetOrDefault((EItemShowType)((int)showType));
					if (cItemTypeName != null)
					{
						break;
					}
					return string.Empty;
				case 1:
					return Lang.GetText((((CItemTypeName)(cItemTypeName)).Textid), (((byte)(0))) != 0);
				}
				num = 1;
			}
		}

		private unsafe static string BuildTipDesc(string name, string typeName, string desc)
		{
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 1:
					num4 = name.IndexOf((char)(0x1B28B4CD ^ 455625687));
					goto IL_0064;
				case 2:
					if (!string.IsNullOrEmpty(typeName))
					{
						num = 1;
						break;
					}
					goto IL_0036;
				default:
					if (!string.IsNullOrEmpty(name))
					{
						num = 2;
						break;
					}
					goto IL_0036;
				case 0:
					{
						int num2 = num3;
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							num = 1;
														goto __obf_state_34_3;
							__obf_state_34_2:
								if (name.AsSpan(0, num2).SequenceEqual(typeName))
								{
									goto __obf_state_34_4;
								}
								goto IL_00c2;
							__obf_state_34_default:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("<h>"));
								if (num2 > ExprUtility.Multiply((-1691519837), (0)))
								{
									goto __obf_state_34_2;
								}
								goto IL_00c2;
							__obf_state_34_4:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(name), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Subtract((name.Length - num2), (ExprUtility.Xor((-2097817526), (-2097817525))))));
								goto IL_00ca;
							__obf_state_34_3:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(name));
								goto IL_00ca;
							__obf_state_34_0:
								{
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("</h>"));
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(desc));
									return utf16ValueStringBuilder.ToString();
								}
							IL_00ca:
								goto __obf_state_34_0;
							IL_00c2:
								goto __obf_state_34_3;


						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0064:
					num3 = num4;
					num = 0;
					break;
					IL_0036:
					num4 = -1;
					goto IL_0064;
				}
			}
		}

		public static string BuildDescriptionText(int itemId)
		{
			int num = 3;
			CItemConf cItemConf = default;
			BackpackComponent backpackComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_01ed;
				case 10:
					num = ((((CItemConf)(cItemConf)).ShowType == (EItemShowType)5) ? 8 : 4);
					break;
				case 11:
					if (((CItemConf)(cItemConf)).ShowType == (EItemShowType)2)
					{
						num = 12;
						break;
					}
					goto IL_013a;
				case 4:
					if (((CItemConf)(cItemConf)).Type != (EItemType)5)
					{
						num = 7;
						break;
					}
					goto IL_0108;
				case 2:
					return Lang.GetText((300902), (((byte)(0))) != 0);
				case 0:
					backpackComponent = (BackpackComponent)obj2;
					if (backpackComponent == null)
					{
						return string.Empty;
					}
					num = 6;
					break;
				case 8:
					return Lang.GetText((300901), (((byte)(0))) != 0);
				case 5:
					obj = ((Entity)(scene)).BackpackComp();
					goto IL_01ed;
				case 9:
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
						num = 5;
					}
					break;
				}
				case 7:
					if (((CItemConf)(cItemConf)).Type != (EItemType)6)
					{
						num = 11;
						break;
					}
					goto IL_0108;
				case 12:
					if (((CItemConf)(cItemConf)).AwardAutoExpand == (1))
					{
						num = 2;
						break;
					}
					goto IL_013a;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					if (cItemConf != null)
					{
						num = 10;
						break;
					}
					return string.Empty;
				case 6:
					{
						return ZString.Format((string)(Lang.GetText((300903), (((byte)(0))) != 0)), (((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((itemId))));
					}
					IL_0108:
					return string.Empty;
					IL_01ed:
					obj2 = obj;
					num = 0;
					break;
					IL_013a:
					num = 9;
					break;
				}
			}
		}

		public static void ShowLinkTips(string linkValue, RectTransform rt)
		{
			int num = 3;
			string text = default;
			cfg.Board.CChess cChess = default;
			int result = default;
			int lv = default;
			string[] array = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num = ((!(text == "item")) ? 4 : 1);
					break;
				case 12:
					cChess = ItemHelper.GetChessCfgByItemID((result));
					if (cChess == null)
					{
						return;
					}
					num = 9;
					break;
				case 9:
					lv = 1;
					if (array.Length >= 3)
					{
						num = 7;
						break;
					}
					goto IL_025a;
				case 8:
					if (((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((result)) != null)
					{
						num = 6;
						break;
					}
					return;
				case 10:
					text = array[ExprUtility.Multiply((-1691519837), (0))];
					num = ((!(text == "chess")) ? 5 : 12);
					break;
				default:
					array = linkValue.Split((char)ExprUtility.Multiply((1449687789), (-2044524574)), (StringSplitOptions)(0));
					if (array.Length >= 2)
					{
						num = 0;
						break;
					}
					return;
				case 13:
					lv = num3;
					goto IL_025a;
				case 1:
					UITipsPanelHelper.ShowItemTips((RectTransform)(rt), (result), (TipsAlignCorner)(1), (TipsAlignDir)(0), (((byte)(0))) != 0, (default));
					return;
				case 2:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_ExpCardPanel, Popup_ExpCardPanelData>((Popup_ExpCardPanelData)(new Popup_ExpCardPanelData
					{
						confID = ((cfg.Board.CChess)(cChess)).Id,
						lv = lv,
						rarity = (int)((cfg.Board.CChess)(cChess)).Rarity,
						rt = rt,
						ShowStars = ((byte)(0) != 0)
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				case 11:
					num2 = 1;
					goto IL_02c3;
				case 0:
					if (int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))], out result))
					{
						num = 10;
						break;
					}
					return;
				case 7:
				{
					if (!int.TryParse(array[2], out var result2))
					{
						num = 11;
						break;
					}
					num2 = result2;
					goto IL_02c3;
				}
				case 4:
					if (text == "board")
					{
						num = 8;
						break;
					}
					return;
				case 6:
					{
						UITipsPanelHelper.ShowCoreBoxTips((RectTransform)(rt), (result), (string)(""), (TipsAlignCorner)(1), (TipsAlignDir)(0));
						return;
					}
					IL_025a:
					num = 2;
					break;
					IL_02c3:
					num3 = num2;
					num = 13;
					break;
				}
			}
		}

		public static void ShowCoreBoxTips(RectTransform target, int boardId, string unlockConditionText = "", TipsAlignCorner corner = TipsAlignCorner.LeftDown, TipsAlignDir dir = TipsAlignDir.Center)
		{
			int num = 0;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData = default;
			while (true)
			{
				switch (num)
				{
				default:
					panel_SmallTipsPanelData = UITipsPanelHelper.BuildCoreBoxTipsData((RectTransform)(target), (boardId), (string)(unlockConditionText), (TipsAlignCorner)((int)corner), (TipsAlignDir)((int)dir));
					if (panel_SmallTipsPanelData == null)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(panel_SmallTipsPanelData), (EWindowOpenOption)(0)))).Coroutine();
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30077), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				}
				num = 1;
			}
		}

		public static Panel_SmallTipsPanelData BuildCoreBoxTipsData(RectTransform target, int boardId, string unlockConditionText = "", TipsAlignCorner corner = TipsAlignCorner.LeftDown, TipsAlignDir dir = TipsAlignDir.Center)
		{
			int num = 3;
			List<(string, string)> list2 = default;
			cfg.Board.CBoard cBoard = default;
			int num3 = default;
			int num4 = default;
			string text = default;
			CFeature cFeature = default;
			List<CConditionTask> list = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list2 = new List<(string, string)>(3);
					if (((cfg.Board.CBoard)(cBoard)).BoardFeatures != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardId));
					num = ((cBoard == null) ? 1 : 2);
					continue;
				case 1:
					Log.Warning((string)(ZString.Format((string)("[UITipsPanelHelper] 芯盒ID错误{0}"), (boardId))));
					return null;
				case 0:
				{
					List<int>.Enumerator enumerator = ((cfg.Board.CBoard)(cBoard)).BoardFeatures.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01ed:
							num = 13;
							while (true)
							{
								int num2;
								int num5;
								int num8;
								switch (num)
								{
								case 15:
									num2 = num3;
									text = text.Substring(0, num4);
									goto IL_04dd;
								case 6:
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_04a5;
								case 0:
								{
									int num9 = num3;
									text = text.Replace("\n\n", "\n<line-height=0.45em>\n</line-height>");
									text = ZString.Concat((string)("<size=85%>"), (string)(text), (string)("</size>"));
									if (num9 != 0)
									{
										num = 2;
										continue;
									}
									goto IL_0190;
								}
								case 4:
									num2 = num3;
									num4 = text.LastIndexOf((char)(10));
									if (num4 >= 0)
									{
										num3 = num2;
										num = 11;
										continue;
									}
									goto IL_04dd;
								case 7:
									num5 = (((string.IsNullOrEmpty(((CFeature)(cFeature)).EffectCondiDesc) ? 1 : 0) == 0) ? 1 : 0);
									goto IL_04a5;
								case 13:
									if (enumerator.MoveNext())
									{
										num = 9;
										continue;
									}
									goto end_IL_00bc;
								case 14:
									if (!string.IsNullOrEmpty(((CFeature)(cFeature)).Desc))
									{
										num = 5;
										continue;
									}
									break;
								default:
								{
									int current = enumerator.Current;
									cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).Get((current));
									if (cFeature != null)
									{
										num = 14;
										continue;
									}
									break;
								}
								case 2:
									text = ZString.Format((string)("{0}\n<size=75%><color=#707583>{1}时生效</color></size>"), (string)(text), (string)(((CFeature)(cFeature)).EffectCondiDesc));
									goto IL_0190;
								case 17:
								{
									List<CConditionTask> list3 = ((CFeature)(cFeature)).ConditionList;
									if (list3 == null)
									{
										list = list3;
										num = 16;
									}
									else
									{
										list = list3;
										num = 3;
									}
									continue;
								}
								case 16:
									num8 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0497;
								case 19:
									list2.Add((((CFeature)(cFeature)).Name, text));
									break;
								case 3:
									num8 = ((list.Count > 0) ? 1 : 0);
									goto IL_0497;
								case 18:
									num2 = num7;
									if (num2 != 0)
									{
										num3 = num2;
										num = 4;
										continue;
									}
									goto IL_04dd;
								case 10:
									text = text.Substring(((CFeature)(cFeature)).Name.Length + (1));
									goto IL_02dc;
								case 5:
									text = FeatureDescription.GetText((CFeature)(cFeature), (string)(((CFeature)(cFeature)).Desc), (null));
									if (!string.IsNullOrEmpty(text))
									{
										num = 12;
										continue;
									}
									break;
								case 1:
									if (text.StartsWith(((CFeature)(cFeature)).Name + "\n", (StringComparison)(4)))
									{
										num = 10;
										continue;
									}
									goto IL_02dc;
								case 8:
									num = ((num6 == 0) ? 6 : 7);
									continue;
								case 12:
									text = text.Replace("\r\n", "\n");
									if (!string.IsNullOrEmpty(((CFeature)(cFeature)).Name))
									{
										num = 1;
										continue;
									}
									goto IL_02dc;
								case 11:
									{
										num2 = num3;
										if (text.Substring(num4 + (1)).Replace(" ", "") == "（" + ((CFeature)(cFeature)).EffectCondiDesc.Replace(" ", "") + "）")
										{
											num3 = num2;
											num = 15;
											continue;
										}
										goto IL_04dd;
									}
									IL_04a5:
									num7 = num5;
									num = 18;
									continue;
									IL_02dc:
									num = 17;
									continue;
									IL_0497:
									num6 = num8;
									num = 8;
									continue;
									IL_04dd:
									num3 = num2;
									num = 0;
									continue;
									IL_0190:
									num = 19;
									continue;
								}
								goto IL_01ed;
								continue;
								end_IL_00bc:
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
			}
			num = 5;
			cfg.Board.CCellBuff cCellBuff = default;
			object unlockConditionText2 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData3 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData2 = default;
			while (true)
			{
				Panel_SmallTipsPanelData panel_SmallTipsPanelData4;
				Panel_SmallTipsPanelData panel_SmallTipsPanelData5;
				string text2;
				switch (num)
				{
				default:
					cCellBuff = ((cfg.Board.TbCellBuff)(((Tables)(CfgManager.tables)).TbCellBuff)).GetOrDefault((cfg.Board.ECellBuff)((int)((cfg.Board.CBoard)(cBoard)).CellBuffType));
					if (cCellBuff != null)
					{
						num = 2;
						break;
					}
					goto IL_0632;
				case 3:
					panel_SmallTipsPanelData4 = new Panel_SmallTipsPanelData
					{
						target = target,
						title = ZString.Format((string)("{0}  等级：{1}"), (string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (string)(((cfg.Board.CBoard)(cBoard)).Rarity.ToString())),
						contentList = list2
					};
					panel_SmallTipsPanelData5 = panel_SmallTipsPanelData4;
					text2 = unlockConditionText;
					if (text2 == null)
					{
						unlockConditionText2 = text2;
						panel_SmallTipsPanelData3 = panel_SmallTipsPanelData5;
						panel_SmallTipsPanelData2 = panel_SmallTipsPanelData4;
						num = 4;
						break;
					}
					goto IL_0650;
				case 2:
					if (!string.IsNullOrEmpty(((cfg.Board.CCellBuff)(cCellBuff)).CellSkillText))
					{
						num = 0;
						break;
					}
					goto IL_0632;
				case 4:
					panel_SmallTipsPanelData4 = panel_SmallTipsPanelData2;
					panel_SmallTipsPanelData5 = panel_SmallTipsPanelData3;
					text2 = string.Empty;
					goto IL_0650;
				case 0:
					list2.Add(("特殊芯盒格子效果", ((cfg.Board.CCellBuff)(cCellBuff)).CellSkillText));
					goto IL_0632;
				case 1:
					{
						Panel_SmallTipsPanelData panel_SmallTipsPanelData = panel_SmallTipsPanelData2;
						panel_SmallTipsPanelData3.unlockConditionText = (string)unlockConditionText2;
						panel_SmallTipsPanelData.corner = corner;
						panel_SmallTipsPanelData.dir = dir;
						return panel_SmallTipsPanelData;
					}
					IL_0632:
					num = 3;
					break;
					IL_0650:
					unlockConditionText2 = text2;
					panel_SmallTipsPanelData3 = panel_SmallTipsPanelData5;
					panel_SmallTipsPanelData2 = panel_SmallTipsPanelData4;
					num = 1;
					break;
				}
			}
		}
	}
}
