namespace VGame.YIUI.Common
{
	public sealed class Tips_BattleFeature : Tips_BattleFeatureBase
	{
		private readonly List<RectTransform> _clonedArrows = new List<RectTransform>();

		private Tips_BattleFeature _scrollPartner;

		private RectTransform _buffTitle;

		private TextMeshProUGUI _characteristicName;

		private RectTransform _normalEffect;

		private TextMeshProUGUI _normalDesc;

		private RectTransform _againstWinEffect;

		private TextMeshProUGUI _againstWinTitle;

		private TextMeshProUGUI _againstWinDesc;

		private RectTransform ArrowTemplate
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((Tips_BattleFeatureBase)(this)).u_ComImg_ArrowImage) != (UnityEngine.Object)(null))
						{
							return null;
						}
						break;
					case 0:
						return ((Graphic)(((Tips_BattleFeatureBase)(this)).u_ComImg_ArrowImage)).rectTransform;
					}
					num = 0;
				}
			}
		}

		private UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect Scroll => ((Tips_BattleFeatureBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect;

		private RectTransform ScrollView => (RectTransform)((UnityEngine.Component)(((Tips_BattleFeature)(this)).Scroll)).transform;

		private unsafe float MaxScrollY
		{
			get
			{
				float num = 1913848805;
				Rect rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).content)).rect;
				float num2 = ((Rect*)((nint)(&rect)))->height;
				rect = ((RectTransform)(((Tips_BattleFeature)(this)).ScrollView)).rect;
				return Mathf.Max((num), (ExprUtility.Subtract((num2), (((Rect*)((nint)(&rect)))->height))));
			}
		}

		protected override void Initialize()
		{
			_buffTitle = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBuffTitleRectTransform"));
			_characteristicName = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCharacteristicNameTextMeshProUGUI"));
			_normalEffect = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalEffectRectTransform"));
			_normalDesc = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNormalDescTextMeshProUGUI"));
			_againstWinEffect = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAgainstWinEffectRectTransform"));
			_againstWinTitle = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAgainstWinTitleTextMeshProUGUI"));
			_againstWinDesc = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAgainstWinDescTextMeshProUGUI"));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).vertical = (((byte)(0))) != 0;
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).inertia = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).SetOnDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnScrollDrag)));
			((Tips_BattleFeature)(this)).BindScrollWheel();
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
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
						goto __obf_state_1332_default;
			__obf_state_1332_0:
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRect)).SetOnDragCB((Action<PointerEventData>)(null));
				goto IL_002a;
			__obf_state_1332_default:
				loopVerticalScrollRect = ((Tips_BattleFeatureBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect;
				if ((UnityEngine.Object)(loopVerticalScrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1332_0;
				}
				goto IL_002a;
			__obf_state_1332_2:
				{
					((Tips_BattleFeature)(this)).ClearClonedArrows();
					return;
				}
			IL_002a:
				goto __obf_state_1332_2;


		}

		public void SetScrollPartner(Tips_BattleFeature partner)
		{
			_scrollPartner = partner;
			((Tips_BattleFeature)(this)).UpdateScrollAvailability();
		}

		public void SetData(ChessSaveInfo chessInfo, bool isUpgradePreview, FP? totalLogic = null, int? totalStar = null)
		{
			((Tips_BattleFeature)(this)).SetData((chessInfo), ((isUpgradePreview ? ((byte)1) : ((byte)0))) != 0, (default), (totalLogic), (totalStar));
		}

		public unsafe void SetData(ChessSaveInfo chessInfo, bool isUpgradePreview, ChessSaveInfo compareFrom, FP? totalLogic = null, int? totalStar = null)
		{
			int num = 16;
			Tips_BattleFeature tips_BattleFeature = default;
			int num2 = default;
			cfg.Board.CChess cChess = default;
			Tips_BattleFeature tips_BattleFeature3 = default;
			cfg.Board.CChessLevel cChessLevel = default;
			CFeature cFeature = default;
			cfg.Board.CChessLevel cChessLevel2 = default;
			(string, string) tuple = default;
			bool flag = default;
			object obj2 = default;
			while (true)
			{
				Tips_BattleFeature tips_BattleFeature2;
				int num3;
				object obj;
				switch (num)
				{
				case 8:
					((Tips_BattleFeatureBase)(tips_BattleFeature)).ApplyStateupgrade((Tips_BattleFeatureBase.Eupgrade)(num2));
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
					if (cChess != null)
					{
						num = 15;
						break;
					}
					goto IL_03b1;
				case 2:
					tips_BattleFeature2 = tips_BattleFeature3;
					num3 = 0;
					goto IL_0419;
				case 0:
					cChessLevel = Tips_BattleFeature.FindLevelConf((IList<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(cChess)).LevelList), (compareFrom.level));
					goto IL_0292;
				case 14:
					((GameObject)(((UnityEngine.Component)(((Tips_BattleFeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Tips_BattleFeature)(this)).RefreshBuff((string)(null));
					((Tips_BattleFeature)(this)).ClearChangeArrows();
					return;
				case 6:
					cFeature = Tips_BattleFeature.FindFirstFeature((cfg.Board.CChessLevel)(cChessLevel2));
					tuple = Tips_BattleFeature.GetFeatureEffects((CFeature)(cFeature), (totalLogic), out flag);
					((Tips_BattleFeature)(this)).RefreshFeature((CFeature)(cFeature), (tuple), (string)(FeatureDescription.GetLogicHint((totalLogic), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					if (cFeature != null)
					{
						num = 13;
						break;
					}
					obj = null;
					goto IL_0429;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Tips_BattleFeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((Tips_BattleFeature)(this)).RefreshBuff((string)(null));
					((Tips_BattleFeature)(this)).ClearChangeArrows();
					return;
				case 15:
					if (((cfg.Board.CChess)(cChess)).LevelList != null)
					{
						num = 10;
						break;
					}
					goto IL_03b1;
				case 11:
					if (compareFrom.id != 0)
					{
						num = 0;
						break;
					}
					goto IL_0292;
				default:
					if (!isUpgradePreview)
					{
						tips_BattleFeature3 = this;
						num = 2;
					}
					else
					{
						tips_BattleFeature3 = this;
						num = 9;
					}
					break;
				case 10:
					if (((cfg.Board.CChess)(cChess)).LevelList.Count == 0)
					{
						goto IL_03b1;
					}
					num = 7;
					break;
				case 7:
					((Tips_BattleFeatureBase)(this)).ApplyStateTypeColor((Tips_BattleFeatureBase.ETypeColor)((int)((cfg.Board.CChess)(cChess)).Rarity));
					cChessLevel2 = Tips_BattleFeature.FindLevelConf((IList<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(cChess)).LevelList), (chessInfo.level));
					num = ((cChessLevel2 == null) ? 14 : 6);
					break;
				case 5:
					((Tips_BattleFeature)(this)).RefreshChangeArrows((cfg.Board.CChessLevel)(cChessLevel2), (cfg.Board.CChessLevel)(cChessLevel), (CFeature)(cFeature), (tuple), (totalLogic));
					if (((cfg.Board.CChess)(cChess)).Type == cfg.Board.ECellType.Feature && cChessLevel != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
				{
					string text = (string)obj2;
					((Tips_BattleFeature)(this)).RefreshAttr((cfg.Board.CChessLevel)(cChessLevel2), (string)(text), (totalStar));
					((Tips_BattleFeature)(this)).RefreshBuff((string)(Tips_Feature.FormatPlacementEffect((cfg.Board.CChess)(cChess), (((cfg.Board.CChessLevel)(cChessLevel2)).Star), (Tips_Feature)(null))));
					((Tips_BattleFeature)(this)).RefreshStars((((cfg.Board.CChessLevel)(cChessLevel2)).Star), (((Tips_BattleFeature)(this)).GetMaxStar((cfg.Board.CChess)(cChess))));
					((Tips_BattleFeature)(this)).RebuildScroll();
					cChessLevel = null;
					if (isUpgradePreview)
					{
						num = 11;
						break;
					}
					goto IL_0292;
				}
				case 9:
					tips_BattleFeature2 = tips_BattleFeature3;
					num3 = 1;
					goto IL_0419;
				case 3:
					if (((cfg.Board.CChessLevel)(cChessLevel)).Star != ((cfg.Board.CChessLevel)(cChessLevel2)).Star)
					{
						num = 12;
						break;
					}
					return;
				case 12:
					((Tips_BattleFeature)(this)).PlaceArrowOnText((RectTransform)(((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI)).rectTransform), (-1492999995));
					return;
				case 13:
					{
						obj = ZString.Format((string)(Lang.GetText((201025), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((CFeature)(cFeature)).Name));
						goto IL_0429;
					}
					IL_0419:
					num2 = num3;
					tips_BattleFeature = tips_BattleFeature2;
					num = 8;
					break;
					IL_03b1:
					num = 1;
					break;
					IL_0429:
					obj2 = obj;
					num = 4;
					break;
					IL_0292:
					num = 5;
					break;
				}
			}
		}

		private void RebuildScroll()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).content));
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Tips_BattleFeature)(this)).ScrollView));
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
			((Tips_BattleFeature)(this)).SetScrollY((1913848805));
			((Tips_BattleFeature)(this)).UpdateScrollAvailability();
		}

		private void BindScrollWheel()
		{
			EventTrigger eventTrigger = default;
						goto __obf_state_1333_default;
			__obf_state_1333_default:
				eventTrigger = ((UnityEngine.Component)(((Tips_BattleFeature)(this)).Scroll)).GetComponent<EventTrigger>();
				if ((UnityEngine.Object)(eventTrigger) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1333_0;
				}
				goto IL_0072;
			__obf_state_1333_0:
				eventTrigger = ((GameObject)(((UnityEngine.Component)(((Tips_BattleFeature)(this)).Scroll)).gameObject)).AddComponent<EventTrigger>();
				goto IL_0072;
			__obf_state_1333_2:
				{
					EventTrigger.Entry entry = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)7
					};
					((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)((UnityAction<BaseEventData>)((BaseEventData data) =>
					{
						((Tips_BattleFeature)(this)).OnScrollWheel((PointerEventData)((PointerEventData)data));
					})));
					((EventTrigger)(eventTrigger)).triggers.Add(entry);
					return;
				}
			IL_0072:
				goto __obf_state_1333_2;


		}

		private unsafe void OnScrollDrag(PointerEventData data)
		{
			Vector2 vector = default;
			Vector2 vector2 = default;
						goto __obf_state_1334_default;
			__obf_state_1334_default:
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((Tips_BattleFeature)(this)).ScrollView), (((PointerEventData)(data)).position), (Camera)(((PointerEventData)(data)).pressEventCamera), out vector))
				{
					goto __obf_state_1334_2;
				}
				return;
			__obf_state_1334_2:
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((Tips_BattleFeature)(this)).ScrollView), ((((PointerEventData)(data)).position) - (((PointerEventData)(data)).delta)), (Camera)(((PointerEventData)(data)).pressEventCamera), out vector2))
				{
					goto __obf_state_1334_1;
				}
				return;
			__obf_state_1334_1:
				((Tips_BattleFeature)(this)).MoveScroll((ExprUtility.Subtract((vector.y), (vector2.y))));
				return;


		}

		private void OnScrollWheel(PointerEventData data)
		{
			int num = 1;
			Vector2 vector = default;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				default:
					vector = ((PointerEventData)(data)).scrollDelta;
					if (!(Mathf.Abs((vector.x)) > Mathf.Abs((vector.y))))
					{
						num = 2;
						break;
					}
					num4 = vector.x;
					goto IL_006b;
				case 2:
					num4 = 0f - vector.y;
					goto IL_006b;
				case 0:
					{
						float num2 = num3;
						((Tips_BattleFeature)(this)).MoveScroll((num2 * ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).scrollSensitivity));
						return;
					}
					IL_006b:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private void UpdateScrollAvailability()
		{
			int num = 3;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect4 = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect3 = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
			int canDrag = default;
			while (true)
			{
				UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect2;
				int num2;
				switch (num)
				{
				default:
				{
					UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect6 = ((Tips_BattleFeature)(this)).Scroll;
					if (!(((Tips_BattleFeature)(this)).MaxScrollY > 1908845755))
					{
						loopVerticalScrollRect4 = loopVerticalScrollRect6;
						num = 0;
					}
					else
					{
						loopVerticalScrollRect4 = loopVerticalScrollRect6;
						num = 2;
					}
					break;
				}
				case 1:
					loopVerticalScrollRect2 = loopVerticalScrollRect3;
					num2 = 0;
					goto IL_00c7;
				case 0:
				{
					UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect5 = loopVerticalScrollRect4;
					if (_scrollPartner != null)
					{
						loopVerticalScrollRect3 = loopVerticalScrollRect5;
						num = 5;
					}
					else
					{
						loopVerticalScrollRect3 = loopVerticalScrollRect5;
						num = 1;
					}
					break;
				}
				case 2:
					loopVerticalScrollRect2 = loopVerticalScrollRect4;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c7;
				case 5:
					loopVerticalScrollRect2 = loopVerticalScrollRect3;
					num2 = ((((Tips_BattleFeature)(_scrollPartner)).MaxScrollY > 1908845755) ? 1 : 0);
					goto IL_00c7;
				case 4:
					{
						loopVerticalScrollRect.canDrag = (byte)canDrag != 0;
						return;
					}
					IL_00c7:
					canDrag = num2;
					loopVerticalScrollRect = loopVerticalScrollRect2;
					num = 4;
					break;
				}
			}
		}

		private void MoveScroll(float delta)
		{
			int num = 2;
			float num2 = default;
			Tips_BattleFeature tips_BattleFeature = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = Mathf.Max((num2), (((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(_scrollPartner)).Scroll)).content)).anchoredPosition.y));
					goto IL_0093;
				case 1:
					return;
				default:
					num2 = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).content)).anchoredPosition.y;
					if (_scrollPartner != null)
					{
						num = 4;
						break;
					}
					goto IL_0093;
				case 3:
				{
					num2 = ExprUtility.Add((num2), (delta));
					((Tips_BattleFeature)(this)).SetScrollY((num2));
					Tips_BattleFeature scrollPartner = _scrollPartner;
					if (scrollPartner == null)
					{
						tips_BattleFeature = scrollPartner;
						num = 1;
					}
					else
					{
						tips_BattleFeature = scrollPartner;
						num = 0;
					}
					break;
				}
				case 0:
					{
						((Tips_BattleFeature)(tips_BattleFeature)).SetScrollY((num2));
						return;
					}
					IL_0093:
					num = 3;
					break;
				}
			}
		}

		private void SetScrollY(float y)
		{
			RectTransform rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((Tips_BattleFeature)(this)).Scroll)).content;
			Vector2 vector = ((RectTransform)(rectTransform)).anchoredPosition;
			vector.y = Mathf.Clamp((y), (1913848805), (((Tips_BattleFeature)(this)).MaxScrollY));
			((RectTransform)(rectTransform)).anchoredPosition = (vector);
		}

		private static cfg.Board.CChessLevel FindLevelConf(IList<cfg.Board.CChessLevel> list, int serverLevel)
		{
			if (list != null)
			{
				int num = 5;
				int num3 = default;
				int num2 = default;
				cfg.Board.CChessLevel cChessLevel2 = default;
				cfg.Board.CChessLevel cChessLevel = default;
				cfg.Board.CChessLevel result = default;
				while (true)
				{
					cfg.Board.CChessLevel cChessLevel3;
					switch (num)
					{
					case 8:
						num3 += 1;
						goto IL_0074;
					case 4:
						num2 = ExprUtility.Subtract((serverLevel), (1));
						cChessLevel2 = null;
						num3 = 0;
						goto IL_0074;
					case 3:
						cChessLevel = list[num3];
						if (cChessLevel != null)
						{
							num = 9;
							continue;
						}
						goto IL_011d;
					case 2:
						cChessLevel3 = list[0];
						goto IL_0156;
					case 1:
						cChessLevel3 = cChessLevel2;
						if (cChessLevel3 == null)
						{
							result = cChessLevel3;
							num = 2;
							continue;
						}
						goto IL_0156;
					case 9:
						if (((cfg.Board.CChessLevel)(cChessLevel)).ChessLevel == num2)
						{
							return cChessLevel;
						}
						num = 7;
						continue;
					case 6:
						num = ((num3 >= list.Count) ? 1 : 3);
						continue;
					case 7:
						if (((cfg.Board.CChessLevel)(cChessLevel)).ChessLevel <= num2)
						{
							cChessLevel2 = cChessLevel;
						}
						goto IL_011d;
					case 0:
						{
							return result;
						}
						IL_0156:
						result = cChessLevel3;
						num = 0;
						continue;
						IL_0074:
						num = 6;
						continue;
						IL_011d:
						num = 8;
						continue;
					}
					if (list.Count == 0)
					{
						break;
					}
					num = 4;
				}
			}
			return null;
		}

		private int GetMaxStar(cfg.Board.CChess conf)
		{
			CRarityColor cRarityColor = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return ((CRarityColor)(cRarityColor)).MaxStar;
				}
				cRarityColor = ((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((cfg.Board.ERarityType)((int)((cfg.Board.CChess)(conf)).Rarity));
				num = ((cRarityColor != null) ? 1 : 0);
			}
		}

		private unsafe void RefreshAttr(cfg.Board.CChessLevel levelConf, string extraLine, int? totalStar)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					switch (0)
					{
					default:
					{
						int num;
						using (IEnumerator<cfg.Board.ChessNumGroup> enumerator = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).AllEnableNum().GetEnumerator())
						{
							cfg.Board.CChessNumericConf cChessNumericConf = default;
							string text = default;
							cfg.Board.ChessNumGroup current = default;
							while (true)
							{
								IL_03ae:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 7:
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(ZString.Format((string)(Lang.GetText((201023), (((byte)(0))) != 0)), (string)(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name), (string)(text))));
										break;
									case 8:
									{
										string text2 = BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(cChessNumericConf)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(cChessNumericConf)).NumericPart), (((cfg.Board.ChessNumGroup)(current)).BaseValue));
										string text3 = BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(cChessNumericConf)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(cChessNumericConf)).NumericPart), ((((cfg.Board.ChessNumGroup)(current)).BaseValue) + ((((cfg.Board.ChessNumGroup)(current)).AddValue) * ((FP)(totalStar.Value)))));
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(ZString.Format((string)(Lang.GetText((201017), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name), (string)(text2), (string)(text), (string)(text3))));
										break;
									}
									case 2:
										text = BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericPart), (((cfg.Board.ChessNumGroup)(current)).AddValue));
										num = (totalStar.HasValue ? 8 : 7);
										continue;
									case 5:
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(10))));
										goto IL_0356;
									default:
										current = enumerator.Current;
										cChessNumericConf = ((cfg.Board.ChessNumGroup)(current)).Type_Ref;
										if (cChessNumericConf != null)
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										num = ((((cfg.Board.ChessNumGroup)(current)).AddValue) != ((FP)(ExprUtility.Multiply((-1691519837), (0)))) ? 2 : 6);
										continue;
									case 6:
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(ZString.Format((string)(Lang.GetText((201018), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name), (string)(BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericPart), (((cfg.Board.ChessNumGroup)(current)).BaseValue))))));
										break;
									case 4:
										if (((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 5;
											continue;
										}
										goto IL_0356;
									case 1:
										{
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_006c;
										}
										IL_0356:
										num = 3;
										continue;
									}
									goto IL_03ae;
									continue;
									end_IL_006c:
									break;
								}
								break;
							}
						}
						num = 3;
						bool flag = default;
												goto __obf_state_1335_2;
						__obf_state_1335_2:
							flag = ((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length > 0;
							if (flag)
							{
								goto __obf_state_1335_5;
							}
							goto IL_044b;
						__obf_state_1335_default:
							if (!string.IsNullOrEmpty(extraLine))
							{
								goto __obf_state_1335_6;
							}
							goto IL_04f5;
						__obf_state_1335_1:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(extraLine));
							goto IL_04f5;
						__obf_state_1335_5:
							((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(utf16ValueStringBuilder.ToString()), (((byte)(1))) != 0);
							goto IL_044b;
						__obf_state_1335_0:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Add((-201418147), (201418157)))));
							goto IL_04ad;
						__obf_state_1335_6:
							if (((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length > ExprUtility.Multiply((-1691519837), (0)))
							{
								goto __obf_state_1335_0;
							}
							goto IL_04ad;
						__obf_state_1335_4:
							{
								((GameObject)(((UnityEngine.Component)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
								return;
							}
						IL_04ad:
							goto __obf_state_1335_1;
						IL_044b:
							goto __obf_state_1335_4;
						IL_04f5:
							goto __obf_state_1335_2;


					}
					}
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
			}
		}

		private void RefreshFeature(CFeature feature, (string Normal, string AgainstWin) effects, string logicHint)
		{
			int num = ((feature != null) ? 5 : 3);
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)((CFeature)(feature)).AgainstTag));
					((TMP_Text)(_againstWinTitle)).SetTextWithStyle((ETextStyle)(2), (string)(ZString.Format((string)("{0}策略对抗胜利效果"), (string)(((CTactic)(cTactic)).Name))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(_againstWinDesc)).SetTextWithStyle((ETextStyle)(2), (string)(effects.AgainstWin), (((byte)(1))) != 0);
					goto IL_025a;
				}
				case 7:
					((TMP_Text)(_normalDesc)).SetTextWithStyle((ETextStyle)(2), (string)(effects.Normal), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0163;
				case 1:
					((TMP_Text)(_characteristicName)).SetTextWithStyle((ETextStyle)(2), (string)(text), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(_normalEffect)).gameObject)).SetActive((((effects.Normal != null) ? ((byte)1) : ((byte)0))) != 0);
					if (effects.Normal != null)
					{
						num = 7;
						break;
					}
					goto IL_0163;
				case 0:
					((GameObject)(((UnityEngine.Component)(_againstWinEffect)).gameObject)).SetActive((((effects.AgainstWin != null) ? ((byte)1) : ((byte)0))) != 0);
					if (effects.AgainstWin != null)
					{
						num = 2;
						break;
					}
					goto IL_025a;
				default:
					((GameObject)(((UnityEngine.Component)(((Tips_BattleFeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 5:
					text = ZString.Format((string)(Lang.GetText((201026), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((CFeature)(feature)).Name), (string)(string.Empty));
					if (!string.IsNullOrEmpty(logicHint))
					{
						num = 4;
						break;
					}
					goto IL_024f;
				case 4:
					text = ZString.Concat((string)(text), (string)("\n"), (string)(logicHint));
					goto IL_024f;
				case 6:
					{
						((GameObject)(((UnityEngine.Component)(((Tips_BattleFeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						return;
					}
					IL_0163:
					num = 0;
					break;
					IL_024f:
					num = 1;
					break;
					IL_025a:
					num = 6;
					break;
				}
			}
		}

		private unsafe static (string Normal, string AgainstWin) GetFeatureEffects(CFeature feature, FP? totalLogic, out bool scalesWithLogic)
		{
			int num = 0;
			object obj6 = default;
			object obj4 = default;
			bool flag2 = default;
			bool flag = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj5;
				object obj7;
				switch (num)
				{
				case 6:
				{
					object obj8 = obj6;
					if (!string.IsNullOrWhiteSpace(((CFeature)(feature)).AgainstWinDesc))
					{
						obj4 = obj8;
						num = 7;
					}
					else
					{
						obj4 = obj8;
						num = 2;
					}
					break;
				}
				case 7:
					obj3 = obj4;
					obj5 = FeatureDescription.GetText((CFeature)(feature), (string)(((CFeature)(feature)).AgainstWinDesc), (totalLogic), out flag2);
					goto IL_013a;
				case 4:
					obj7 = FeatureDescription.GetText((CFeature)(feature), (string)(((CFeature)(feature)).NormalDesc), (totalLogic), out flag);
					goto IL_0110;
				case 5:
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					if (!string.IsNullOrWhiteSpace(((CFeature)(feature)).NormalDesc))
					{
						num = 4;
						break;
					}
					obj7 = null;
					goto IL_0110;
				case 1:
					return default;
				default:
					scalesWithLogic = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((feature == null) ? 1 : 5);
					break;
				case 2:
					obj3 = obj4;
					obj5 = null;
					goto IL_013a;
				case 3:
					{
						object item = obj;
						string item2 = (string)obj2;
						scalesWithLogic = flag | flag2;
						return (Normal: (string)item, AgainstWin: item2);
					}
					IL_0110:
					obj6 = obj7;
					num = 6;
					break;
					IL_013a:
					obj2 = obj5;
					obj = obj3;
					num = 3;
					break;
				}
			}
		}

		private void RefreshBuff(string placementEffect)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = placementEffect != null;
					textMeshProUGUI = ((Tips_BattleFeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI;
					((GameObject)(((UnityEngine.Component)(_buffTitle)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						break;
					}
					return;
				}
				case 0:
					((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(placementEffect), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void RefreshStars(int starCnt, int maxStar)
		{
			int num2 = default;
			Item_Star item_Star = default;
						goto __obf_state_1336_default;
			__obf_state_1336_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_008f;
			__obf_state_1336_0:
				if (num2 >= ((Tips_BattleFeatureBase)(this)).Item_StarList.Count)
				{
					return;
				}
				goto __obf_state_1336_2;
			__obf_state_1336_default:
				num2 = 0;
				goto IL_008f;
			__obf_state_1336_1:
				((GameObject)(item_Star.OwnerGameObject)).SetActive((((num2 < maxStar) ? ((byte)1) : ((byte)0))) != 0);
				((Item_Star)(item_Star)).SetState((((num2 < starCnt) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00b1;
			__obf_state_1336_2:
				{
					item_Star = ((Tips_BattleFeatureBase)(this)).Item_StarList[num2];
					if (item_Star != null)
					{
						goto __obf_state_1336_1;
					}
					goto IL_00b1;
				}
			IL_00b1:
				goto __obf_state_1336_3;
			IL_008f:
				goto __obf_state_1336_0;


		}

		private unsafe void RefreshChangeArrows(cfg.Board.CChessLevel levelConf, cfg.Board.CChessLevel compareLevel, CFeature currFeature, (string Normal, string AgainstWin) featureEffects, FP? totalLogic)
		{
			int num = 2;
			List<cfg.Board.ChessNumGroup> list = default;
			List<cfg.Board.ChessNumGroup> list2 = default;
			List<int> list3 = default;
			CFeature cFeature = default;
			(string, string) tuple = default;
			(string, string) tuple2 = default;
			bool flag = default;
			int num2 = default;
			int num4 = default;
			int num6 = default;
			EAgainstTag? eAgainstTag4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Tips_BattleFeature)(this)).ClearChangeArrows();
					if (compareLevel != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (!(UnityEngine.Object)(((Tips_BattleFeature)(this)).ArrowTemplate) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					VGame.Core.Pool.PooledObject<List<cfg.Board.ChessNumGroup>> pooledObject = VGame.Core.Pool.ListPool<cfg.Board.ChessNumGroup>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							VGame.Core.Pool.PooledObject<List<cfg.Board.ChessNumGroup>> pooledObject2 = VGame.Core.Pool.ListPool<cfg.Board.ChessNumGroup>.Get(out list2);
							try
							{
								switch (0)
								{
								default:
								{
									VGame.Core.Pool.PooledObject<List<int>> pooledObject3 = VGame.Core.Pool.ListPool<int>.Get(out list3);
									try
									{
										num = 18;
										while (true)
										{
											int num3;
											EAgainstTag? eAgainstTag;
											switch (num)
											{
											case 4:
												if (string.IsNullOrEmpty(((CFeature)(currFeature)).Name))
												{
													goto IL_017e;
												}
												if (cFeature != null)
												{
													num = 7;
													break;
												}
												goto IL_026d;
											case 13:
												tuple = featureEffects;
												tuple2 = Tips_BattleFeature.GetFeatureEffects((CFeature)(cFeature), (totalLogic), out flag);
												if (!(tuple.Item1 != tuple2.Item1))
												{
													num = 9;
													break;
												}
												goto IL_0218;
											default:
												Tips_BattleFeature.CollectEnableNums((cfg.Board.CChessLevel)(levelConf), (List<cfg.Board.ChessNumGroup>)(list));
												Tips_BattleFeature.CollectEnableNums((cfg.Board.CChessLevel)(compareLevel), (List<cfg.Board.ChessNumGroup>)(list2));
												num2 = 0;
												goto IL_038b;
											case 9:
												if (!(tuple.Item2 != tuple2.Item2))
												{
													num = 16;
													break;
												}
												goto IL_0218;
											case 7:
												if (((CFeature)(currFeature)).Id == ((CFeature)(cFeature)).Id)
												{
													num = 10;
													break;
												}
												goto IL_026d;
											case 0:
												list3.Add(num2);
												goto IL_020c;
											case 6:
												num3 = num4;
												eAgainstTag = ((CFeature)(cFeature)).AgainstTag;
												goto IL_0442;
											case 8:
											{
												int num5 = num6;
												EAgainstTag? eAgainstTag3 = eAgainstTag4;
												if (ExprUtility.And(((num5 == (int)eAgainstTag3.GetValueOrDefault()) ? 1 : 0), (eAgainstTag3.HasValue ? 1 : 0)) == 0)
												{
													goto IL_0218;
												}
												return;
											}
											case 14:
												if (currFeature != cFeature)
												{
													num = 13;
													break;
												}
												return;
											case 2:
											{
												EAgainstTag eAgainstTag2 = ((CFeature)(currFeature)).AgainstTag;
												if (cFeature == null)
												{
													num4 = (int)eAgainstTag2;
													num = 17;
												}
												else
												{
													num4 = (int)eAgainstTag2;
													num = 6;
												}
												break;
											}
											case 19:
												num2 += 1;
												goto IL_038b;
											case 16:
												if (featureEffects.AgainstWin != null)
												{
													num = 2;
													break;
												}
												return;
											case 1:
												num = ((num2 >= list.Count) ? 20 : 5);
												break;
											case 20:
												cFeature = Tips_BattleFeature.FindFirstFeature((cfg.Board.CChessLevel)(compareLevel));
												if (currFeature != null)
												{
													num = 4;
													break;
												}
												goto IL_017e;
											case 11:
												if (Tips_BattleFeature.IsSameNum((cfg.Board.ChessNumGroup)(list[num2]), (cfg.Board.ChessNumGroup)(list2[num2])))
												{
													goto IL_020c;
												}
												goto IL_040e;
											case 3:
												((Tips_BattleFeature)(this)).PlaceArrowOnText((RectTransform)(((TMP_Text)(_characteristicName)).rectTransform), (-1492999995));
												return;
											case 12:
												((Tips_BattleFeature)(this)).PlaceArrowsOnAttrLines((List<int>)(list3));
												if (currFeature != null)
												{
													num = 14;
													break;
												}
												return;
											case 17:
												num3 = num4;
												eAgainstTag = null;
												goto IL_0442;
											case 10:
												if (!(((CFeature)(currFeature)).Name != ((CFeature)(cFeature)).Name))
												{
													goto IL_017e;
												}
												goto IL_026d;
											case 15:
												list3.Add(list.Count);
												goto IL_017e;
											case 5:
												{
													if (num2 < list2.Count)
													{
														num = 11;
														break;
													}
													goto IL_040e;
												}
												IL_040e:
												num = 0;
												break;
												IL_026d:
												num = 15;
												break;
												IL_038b:
												num = 1;
												break;
												IL_017e:
												num = 12;
												break;
												IL_0218:
												num = 3;
												break;
												IL_0442:
												eAgainstTag4 = eAgainstTag;
												num6 = num3;
												num = 8;
												break;
												IL_020c:
												num = 19;
												break;
											}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private static void CollectEnableNums(cfg.Board.CChessLevel levelConf, List<cfg.Board.ChessNumGroup> dest)
		{
			int num = 1;
			object obj = default;
			cfg.Board.ChessNumGroup current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					dest.Clear();
					if (levelConf != null)
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_0057;
				case 2:
					obj2 = ((cfg.Board.CChessLevel)(levelConf)).BaseInfo;
					goto IL_0057;
				case 3:
					if (obj == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					{
						using IEnumerator<cfg.Board.ChessNumGroup> enumerator = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).AllEnableNum().GetEnumerator();
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((cfg.Board.ChessNumGroup)(current)).Type_Ref != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									dest.Add(current);
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
						}
					}
					IL_0057:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private static bool IsSameNum(cfg.Board.ChessNumGroup curr, cfg.Board.ChessNumGroup prev)
		{
						goto __obf_state_1337_default;
			__obf_state_1337_1:
				return (((cfg.Board.ChessNumGroup)(curr)).AddValue) == (((cfg.Board.ChessNumGroup)(prev)).AddValue);
			__obf_state_1337_default:
				if (((cfg.Board.ChessNumGroup)(curr)).Type == ((cfg.Board.ChessNumGroup)(prev)).Type)
				{
					goto __obf_state_1337_3;
				}
				goto IL_0047;
			__obf_state_1337_3:
				if ((((cfg.Board.ChessNumGroup)(curr)).BaseValue) == (((cfg.Board.ChessNumGroup)(prev)).BaseValue))
				{
					goto __obf_state_1337_1;
				}
				goto IL_0047;
			__obf_state_1337_0:
				{
					return (byte)(0) != 0;
				}
			IL_0047:
				goto __obf_state_1337_0;


		}

		private static CFeature FindFirstFeature(cfg.Board.CChessLevel levelConf)
		{
			int num;
			if (levelConf != null)
			{
				num = 5;
				goto IL_000b;
			}
			object obj = null;
			goto IL_0141;
			IL_000b:
			cfg.Board.CChessInfo cChessInfo = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					obj = ((cfg.Board.CChessInfo)(cChessInfo)).FeatureIds;
					break;
				case 0:
					if (num2 < ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).FeatureIds.Count)
					{
						num = 6;
						continue;
					}
					return null;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006f;
				default:
				{
					cfg.Board.CChessInfo cChessInfo2 = ((cfg.Board.CChessLevel)(levelConf)).BaseInfo;
					if (cChessInfo2 == null)
					{
						cChessInfo = cChessInfo2;
						num = 7;
					}
					else
					{
						cChessInfo = cChessInfo2;
						num = 2;
					}
					continue;
				}
				case 1:
					num2 = 0;
					goto IL_006f;
				case 6:
				{
					CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(levelConf)).BaseInfo)).FeatureIds[num2]));
					if (cFeature != null)
					{
						return cFeature;
					}
					num = 4;
					continue;
				}
				case 3:
					if (obj2 == null)
					{
						return null;
					}
					num = 1;
					continue;
				case 7:
					{
						obj = null;
						break;
					}
					IL_006f:
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0141;
			IL_0141:
			obj2 = obj;
			num = 3;
			goto IL_000b;
		}

		private unsafe void PlaceArrowsOnAttrLines(List<int> changedLines)
		{
			int num = 3;
			int num7 = default;
			float num8 = default;
			TMP_TextInfo tMP_TextInfo = default;
			List<int> list = default;
			int num4 = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			int firstCharacterIndex = default;
			float ascender = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Tips_BattleFeature)(this)).PlaceArrowOnText((RectTransform)(((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).rectTransform), (-1492999995 - ExprUtility.Multiply((changedLines[num7]), (num8))));
					num7 += 1;
					goto IL_01c7;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).gameObject)).activeSelf)
					{
						return;
					}
					num = 7;
					break;
				default:
					if (changedLines.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					num8 = ((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).fontSize;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c7;
				case 0:
					if (tMP_TextInfo.lineCount > 0)
					{
						num = 6;
						break;
					}
					goto IL_00c7;
				case 7:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).rectTransform));
					((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
					tMP_TextInfo = ((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).textInfo;
					if (tMP_TextInfo != null)
					{
						num = 0;
						break;
					}
					goto IL_00c7;
				case 2:
					if (num7 < changedLines.Count)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					{
						VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
						try
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									num4 += 1;
									goto IL_022f;
								case 7:
									if (num6 < list.Count)
									{
										num = 4;
										break;
									}
									goto IL_0263;
								case 14:
									list.Add(num4);
									goto IL_038d;
								case 13:
									if (num3 < tMP_TextInfo.lineCount)
									{
										num = 6;
										break;
									}
									goto IL_0263;
								case 11:
									num = ((num4 < tMP_TextInfo.lineCount) ? 5 : 8);
									break;
								case 0:
									num2 += 1;
									goto IL_0335;
								case 10:
									if (tMP_TextInfo.characterInfo[ExprUtility.Subtract((firstCharacterIndex), (1))].character == 10)
									{
										num = 14;
										break;
									}
									goto IL_038d;
								case 12:
									num6 = changedLines[num2];
									if (num6 >= 0)
									{
										num = 7;
										break;
									}
									goto IL_0263;
								case 8:
									ascender = tMP_TextInfo.lineInfo[ExprUtility.Multiply((-1691519837), (0))].ascender;
									num2 = 0;
									goto IL_0335;
								case 4:
									num3 = list[num6];
									if (num3 >= 0)
									{
										num = 13;
										break;
									}
									goto IL_0263;
								case 6:
								{
									float num5 = -1492999995 + (tMP_TextInfo.lineInfo[num3].ascender - ascender);
									((Tips_BattleFeature)(this)).PlaceArrowOnText((RectTransform)(((TMP_Text)(((Tips_BattleFeatureBase)(this)).u_ComAttr1TextMeshProUGUI)).rectTransform), (num5));
									goto IL_0263;
								}
								default:
									list.Add(ExprUtility.Multiply((-1691519837), (0)));
									num4 = 1;
									goto IL_022f;
								case 5:
									firstCharacterIndex = tMP_TextInfo.lineInfo[num4].firstCharacterIndex;
									if (firstCharacterIndex > 0)
									{
										num = 1;
										break;
									}
									goto IL_038d;
								case 1:
									if (firstCharacterIndex <= tMP_TextInfo.characterCount)
									{
										num = 10;
										break;
									}
									goto IL_038d;
								case 9:
									{
										if (num2 < changedLines.Count)
										{
											num = 12;
											break;
										}
										return;
									}
									IL_0263:
									num = 0;
									break;
									IL_038d:
									num = 2;
									break;
									IL_0335:
									num = 9;
									break;
									IL_022f:
									num = 11;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00c7:
					num = 1;
					break;
					IL_01c7:
					num = 2;
					break;
				}
			}
		}

		private void PlaceArrowOnText(RectTransform parent, float posY = 2f)
		{
						goto __obf_state_1338_default;
			__obf_state_1338_2:
				if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1338_1;
			__obf_state_1338_default:
				if (!(UnityEngine.Object)(((Tips_BattleFeature)(this)).ArrowTemplate) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1338_2;
				}
				return;
			__obf_state_1338_1:
				{
					RectTransform rectTransform = UnityEngine.Object.Instantiate((RectTransform)(((Tips_BattleFeature)(this)).ArrowTemplate), (Transform)(parent));
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(-867741354, posY));
					_clonedArrows.Add(rectTransform);
					return;
				}


		}

		private void ClearChangeArrows()
		{
						goto __obf_state_1339_default;
			__obf_state_1339_2:
				((GameObject)(((UnityEngine.Component)(((Tips_BattleFeature)(this)).ArrowTemplate)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0070;
			__obf_state_1339_default:
				if ((UnityEngine.Object)(((Tips_BattleFeature)(this)).ArrowTemplate) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1339_2;
				}
				goto IL_0070;
			__obf_state_1339_0:
				{
					((Tips_BattleFeature)(this)).ClearClonedArrows();
					return;
				}
			IL_0070:
				goto __obf_state_1339_0;


		}

		private void ClearClonedArrows()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_008e;
				case 2:
					if ((UnityEngine.Object)(_clonedArrows[num2]) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0099;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(_clonedArrows[num2])).gameObject));
					goto IL_0099;
				case 3:
					num = ((num2 < _clonedArrows.Count) ? 2 : 5);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008e;
				case 5:
					{
						_clonedArrows.Clear();
						return;
					}
					IL_0099:
					num = 4;
					break;
					IL_008e:
					num = 3;
					break;
				}
			}
		}
	}
}
