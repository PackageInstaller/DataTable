namespace VGame.YIUI
{
	public static class GuideSpecialTargetUtil
	{
		private static readonly Dictionary<(EGuideSpecialTargetType type, string param), RectTransform> _resolvedCache = new Dictionary<(EGuideSpecialTargetType, string), RectTransform>();

		private static readonly Vector3[] s_iconCorners = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];

		private static readonly List<RectTransform> s_awardIconSlots = new List<RectTransform>();

		private static RectTransform s_dormAwardIconRect;

		private static RectTransform s_statusTipsAreaRect;

		private static readonly List<RectTransform> s_tipsChildren = new List<RectTransform>();

		private static RectTransform s_screenAnchorRect;

		private static RectTransform s_rect;

		public static void ClearTargetCache()
		{
			_resolvedCache.Clear();
		}

		public static bool TryNotifyWaitEvent(EGuideSpecialTargetType type, List<string> paramCandidates)
		{
			int num;
			if (paramCandidates != null)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_00a5;
			IL_00a5:
			num = 13;
			goto IL_000c;
			IL_000c:
			string text3 = default;
			int num2 = default;
			object obj2 = default;
			object obj = default;
			string text = default;
			NewbieGuideStylePanel newbieGuideStylePanel = default;
			while (true)
			{
				object obj3;
				string text2;
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 7:
					obj3 = text3;
					text2 = paramCandidates[num2];
					if (text2 == null)
					{
						obj2 = text2;
						obj = obj3;
						num = 15;
						continue;
					}
					goto IL_029e;
				case 12:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = text
					}));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					newbieGuideStylePanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NewbieGuideStylePanel>();
					num = ((newbieGuideStylePanel == null) ? 1 : 4);
					continue;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0282;
				case 1:
					return (byte)(0) != 0;
				case 16:
					num2 += 1;
					goto IL_0282;
				case 2:
					return (byte)(0) != 0;
				case 15:
					obj3 = obj;
					text2 = string.Empty;
					goto IL_029e;
				case 14:
					text3 = GuideSpecialTargetKeys.GetKeyPrefix((EGuideSpecialTargetType)((int)type));
					num = ((!string.IsNullOrEmpty(text3)) ? 5 : 11);
					continue;
				case 3:
					num = ((num2 >= paramCandidates.Count) ? 6 : 7);
					continue;
				case 5:
					if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
					{
						num = 9;
						continue;
					}
					goto IL_017d;
				case 0:
					text = ZString.Concat((string)(obj), (string)(obj2));
					num = ((!((NewbieGuideStylePanel)(newbieGuideStylePanel)).IsWaitingCompleteEvent((string)(text))) ? 16 : 12);
					continue;
				case 9:
					if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<NewbieGuideStylePanel>((((byte)(1))) != 0))
					{
						num = 8;
						continue;
					}
					goto IL_017d;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_0282:
					num = 3;
					continue;
					IL_029e:
					obj2 = text2;
					obj = obj3;
					num = 0;
					continue;
					IL_017d:
					num = 2;
					continue;
				}
				if (paramCandidates.Count != 0)
				{
					num = 14;
					continue;
				}
				break;
			}
			goto IL_00a5;
		}

		public unsafe static bool TryResolve(EGuideSpecialTargetType type, string param, out RectTransform rect)
		{
			return GuideSpecialTargetUtil.TryResolve((EGuideSpecialTargetType)((int)type), (string)(param), (((byte)(0))) != 0, out rect);
		}

		public unsafe static bool TryResolve(EGuideSpecialTargetType type, string param, bool live, out RectTransform rect)
		{
			int num = 8;
			(EGuideSpecialTargetType, string) key = default;
			int num3 = default;
			int num2 = default;
			RectTransform value = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 12:
					if (type != (EGuideSpecialTargetType)300108)
					{
						num = 9;
						break;
					}
					goto IL_0052;
				default:
					key = (type, param);
					if (!live)
					{
						num = 12;
						break;
					}
					goto IL_0052;
				case 3:
				{
					int num5 = num3;
					if (live)
					{
						num2 = num5;
						num = 10;
					}
					else
					{
						num2 = num5;
						num = 11;
					}
					break;
				}
				case 4:
					num4 = num3;
					if ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null))
					{
						num3 = num4;
						num = 5;
						break;
					}
					goto IL_017b;
				case 1:
					rect = value;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0158;
				case 7:
					_resolvedCache.Remove(key);
					goto IL_0052;
				case 5:
				{
					int result3 = num3;
					_resolvedCache[key] = rect;
					return (byte)result3 != 0;
				}
				case 6:
					if (((GameObject)(((UnityEngine.Component)(value)).gameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					goto IL_0158;
				case 0:
					num4 = (GuideSpecialTargetUtil.TryResolveInternal((EGuideSpecialTargetType)((int)type), (string)(param), out rect) ? 1 : 0);
					if (num4 != 0)
					{
						num3 = num4;
						num = 4;
						break;
					}
					goto IL_017b;
				case 10:
				{
					int result2 = num2;
					_resolvedCache.Remove(key);
					return (byte)result2 != 0;
				}
				case 9:
					if (_resolvedCache.TryGetValue(key, out value))
					{
						num = 2;
						break;
					}
					goto IL_0052;
				case 11:
					{
						int result = num2;
						Log.LogInfo((string)(ZString.Format((string)("[新手引导] 特殊目标未找到(界面未打开/已进缓存/上下文不满足/无应答) type:{0} param:{1}"), (EGuideSpecialTargetType)((int)type), (string)(param))));
						return (byte)result != 0;
					}
					IL_017b:
					num3 = num4;
					num = 3;
					break;
					IL_0052:
					num = 0;
					break;
					IL_0158:
					num = 7;
					break;
				}
			}
		}

		private unsafe static bool TryResolveInternal(EGuideSpecialTargetType type, string param, out RectTransform rect)
		{
			int num = 65;
			int result10 = default;
			int result3 = default;
			int result8 = default;
			int result11 = default;
			int result9 = default;
			int result4 = default;
			int result6 = default;
			int result7 = default;
			int result15 = default;
			int result12 = default;
			int result2 = default;
			int result14 = default;
			int result13 = default;
			int result5 = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					return GuideSpecialTargetUtil.TryResolveFindCultivationFailurePopBtn(out rect);
				case 7:
					return GuideSpecialTargetUtil.TryResolveFindChessInPackById((result10), out rect);
				case 77:
					return GuideSpecialTargetUtil.TryResolveFindCultivationBubbleByPosition((result3), out rect);
				case 59:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					return GuideSpecialTargetUtil.TryResolveFindCultivationSubOption((string)(param), out rect);
				case 24:
					return GuideSpecialTargetUtil.TryResolveFindCultivationDaySettlementItemByPosition((result8), out rect);
				case 70:
					return GuideSpecialTargetUtil.TryResolveFindCoachPrivilegrById((result11), out rect);
				case 66:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 78:
					return GuideSpecialTargetUtil.TryResolveFindMatchRecordListDurabilityByDurability((result9), out rect);
				case 58:
					return (byte)(0) != 0;
				case 1:
					rect = null;
					num = ((!int.TryParse(param, out result4)) ? 79 : 40);
					break;
				case 63:
					rect = null;
					num = (int.TryParse(param, out result11) ? 70 : 46);
					break;
				case 17:
					return GuideSpecialTargetUtil.TryResolveByHostPanel<CharacterCreatTeamPanel>((EGuideSpecialTargetType)((int)type), (string)(param), out rect);
				case 0:
					rect = null;
					num = ((!int.TryParse(param, out result6)) ? 58 : 19);
					break;
				case 3:
					return (byte)(0) != 0;
				case 20:
					return GuideSpecialTargetUtil.TryResolveByHostPanel<ReflectionCardBagSelectPanel>((EGuideSpecialTargetType)((int)type), (string)(param), out rect);
				case 25:
					switch (type - (2000))
					{
					case EGuideSpecialTargetType.CoreBoxByInquiryStory:
						num = 27;
						goto end_IL_0009;
					case EGuideSpecialTargetType.ChessInPack:
						num = 26;
						goto end_IL_0009;
					case EGuideSpecialTargetType.AssistCardInSelectList:
						num = 18;
						goto end_IL_0009;
					case (EGuideSpecialTargetType)10:
						num = 33;
						goto end_IL_0009;
					case EGuideSpecialTargetType.BoxInBoard:
						num = 54;
						goto end_IL_0009;
					case (EGuideSpecialTargetType)6:
						num = 43;
						goto end_IL_0009;
					case (EGuideSpecialTargetType)11:
						num = 45;
						goto end_IL_0009;
					case EGuideSpecialTargetType.None:
						num = 35;
						goto end_IL_0009;
					case EGuideSpecialTargetType.RubbingCardInList:
						num = 41;
						goto end_IL_0009;
					case EGuideSpecialTargetType.ChessInBoard:
						num = 8;
						goto end_IL_0009;
					case (EGuideSpecialTargetType)5:
						num = 22;
						goto end_IL_0009;
					case EGuideSpecialTargetType.CoachPrivilege:
						num = 0;
						goto end_IL_0009;
					}
					goto IL_01a0;
				case 46:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 47:
					return GuideSpecialTargetUtil.TryResolveByHostPanel<MatchRecordPanel>((EGuideSpecialTargetType)((int)type), (string)(param), out rect);
				case 56:
					switch (ExprUtility.Subtract(((int)type), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 4:
					case 5:
					case 9:
					case 10:
					case 11:
						break;
					case 12:
						num = 69;
						goto end_IL_0009;
					case 2:
						num = 64;
						goto end_IL_0009;
					case 1:
						num = 73;
						goto end_IL_0009;
					case 3:
						num = 50;
						goto end_IL_0009;
					default:
						num = 25;
						goto end_IL_0009;
					case 0:
						num = 5;
						goto end_IL_0009;
					case 7:
						num = 71;
						goto end_IL_0009;
					case 6:
						num = 1;
						goto end_IL_0009;
					case 13:
						num = 53;
						goto end_IL_0009;
					case 8:
						num = 63;
						goto end_IL_0009;
					case 14:
						num = 48;
						goto end_IL_0009;
					}
					goto IL_01a0;
				case 41:
					rect = null;
					num = (int.TryParse(param, out result7) ? 67 : 66);
					break;
				case 16:
					num = (((int)type <= 2011) ? 56 : 32);
					break;
				case 53:
					rect = null;
					num = ((!int.TryParse(param, out result9)) ? 3 : 78);
					break;
				case 43:
					return GuideSpecialTargetUtil.TryResolveFindCultivationInquiryWatchTarget(out rect);
				case 55:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemoryFirstUsableSlot((string)(param), out rect);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return GuideSpecialTargetUtil.TryResolveFindCultivationCalendarItemByScheduleID((result6), out rect);
				case 72:
					rect = null;
					num = (int.TryParse(param, out result15) ? 52 : 2);
					break;
				case 57:
					return (byte)(0) != 0;
				case 30:
					return GuideSpecialTargetUtil.TryResolveFindMatchRecordListByDurability((result12), out rect);
				case 60:
					return (byte)(0) != 0;
				case 4:
					return GuideSpecialTargetUtil.TryResolveFindAssistCardInSelectList((result2), out rect);
				case 13:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemoryFirstBadgeCell((string)(param), out rect);
				case 36:
					return GuideSpecialTargetUtil.TryResolveDormAwardIconColumn(out rect);
				case 52:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemoryCharacterSlot((result15), out rect);
				case 14:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemoryTeamSwitchListCellWithSlot((string)(param), out rect);
				case 18:
					return GuideSpecialTargetUtil.TryResolveFindCultivationRoleModelByOverPressure(out rect);
				case 29:
					return (byte)(0) != 0;
				case 62:
					num = ((type != (EGuideSpecialTargetType)(220002)) ? 9 : 36);
					break;
				case 32:
					num = (type - 5801) switch
					{
						EGuideSpecialTargetType.ChessInPack => 44, 
						EGuideSpecialTargetType.BoxInBoard => 13, 
						EGuideSpecialTargetType.None => 14, 
						(EGuideSpecialTargetType)6 => 72, 
						EGuideSpecialTargetType.ChessInBoard => 31, 
						(EGuideSpecialTargetType)5 => 55, 
						EGuideSpecialTargetType.CoreBoxByInquiryStory => 68, 
						_ => 76, 
					};
					break;
				case 37:
					return GuideSpecialTargetUtil.TryResolveCultivateRoleModelBySlot((result14), out rect);
				case 74:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 64:
					return GuideSpecialTargetUtil.TryResolveFindChessInBoard((string)(param), out rect);
				case 40:
					return GuideSpecialTargetUtil.TryResolveFindRubbingCardInList((result4), out rect);
				case 61:
					return (byte)(0) != 0;
				case 75:
					return GuideSpecialTargetUtil.TryResolveInBattleSideTab((string)(param), out rect);
				case 48:
					rect = null;
					num = (int.TryParse(param, out result13) ? 6 : 74);
					break;
				case 34:
					if (type == (EGuideSpecialTargetType)ExprUtility.Add((-1313873262), (1316773463)))
					{
						num = 80;
						break;
					}
					goto IL_01a0;
				case 51:
					return GuideSpecialTargetUtil.TryResolveByHostPanel<DungeonPrepPanel>((EGuideSpecialTargetType)((int)type), (string)(param), out rect);
				case 35:
					rect = null;
					num = (int.TryParse(param, out result14) ? 37 : 15);
					break;
				case 6:
					return GuideSpecialTargetUtil.TryResolveFindShopBuyCardItem((result13), out rect);
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 68:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemorySlotDetailBtn((string)(param), out rect);
				case 69:
					rect = null;
					num = ((!int.TryParse(param, out result12)) ? 29 : 30);
					break;
				case 9:
					switch (type - 300101)
					{
					case EGuideSpecialTargetType.None:
					case EGuideSpecialTargetType.CoreBoxByInquiryStory:
						num = 17;
						goto end_IL_0009;
					case EGuideSpecialTargetType.ChessInBoard:
						num = 51;
						goto end_IL_0009;
					case (EGuideSpecialTargetType)5:
						num = 10;
						goto end_IL_0009;
					case EGuideSpecialTargetType.ChessInPack:
					case (EGuideSpecialTargetType)6:
						num = 47;
						goto end_IL_0009;
					case EGuideSpecialTargetType.RubbingCardInList:
						num = 11;
						goto end_IL_0009;
					case EGuideSpecialTargetType.BoxInBoard:
						num = 20;
						goto end_IL_0009;
					}
					goto IL_01a0;
				case 10:
					return GuideSpecialTargetUtil.TryResolveCharacterUnlockNthUnlocked((string)(param), out rect);
				case 44:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemorySlotTagArea((string)(param), out rect);
				case 54:
					rect = null;
					num = (int.TryParse(param, out result3) ? 77 : 59);
					break;
				case 8:
					return GuideSpecialTargetUtil.TryResolveFindCultivationSubLiveByRequire((string)(param), out rect);
				case 80:
					return GuideSpecialTargetUtil.TryResolveLobbyStoryAvatar((string)(param), out rect);
				case 76:
					if (type == (EGuideSpecialTargetType)(220001))
					{
						num = 38;
						break;
					}
					goto IL_01a0;
				case 39:
					num = (((int)type > 300108) ? 49 : 62);
					break;
				case 28:
					return GuideSpecialTargetUtil.TryResolveFindCultivationArrangeAvatarByPosition((result5), out rect);
				case 15:
					return (byte)(0) != 0;
				case 73:
					rect = null;
					num = ((!int.TryParse(param, out result10)) ? 23 : 7);
					break;
				default:
					num = (((int)type > 220001) ? 39 : 16);
					break;
				case 38:
					return GuideSpecialTargetUtil.TryResolveDormitoryCharacterItem((string)(param), out rect);
				case 49:
					num = ((type != (EGuideSpecialTargetType)(700101)) ? 34 : 75);
					break;
				case 11:
					return GuideSpecialTargetUtil.TryResolveCreatTeamStatusTips(out rect);
				case 33:
					rect = null;
					num = (int.TryParse(param, out result8) ? 24 : 61);
					break;
				case 79:
					return (byte)(0) != 0;
				case 67:
					return GuideSpecialTargetUtil.TryResolveFindCultivationNightOptionByType((result7), out rect);
				case 31:
					return GuideSpecialTargetUtil.TryResolveFindGloryMemoryBadgeArea((string)(param), out rect);
				case 27:
					rect = null;
					num = ((!int.TryParse(param, out result)) ? 12 : 21);
					break;
				case 22:
					rect = null;
					num = (int.TryParse(param, out result5) ? 28 : 57);
					break;
				case 71:
					rect = null;
					num = ((!int.TryParse(param, out result2)) ? 60 : 4);
					break;
				case 12:
					return (byte)(0) != 0;
				case 50:
					return GuideSpecialTargetUtil.TryResolveFindBoxInBoard((string)(param), out rect);
				case 21:
					return GuideSpecialTargetUtil.TryResolveFindCultivationTopOption((result), out rect);
				case 5:
					return GuideSpecialTargetUtil.TryResolveFindCoreBoxByInquiryStory((string)(param), out rect);
				case 42:
					{
						rect = null;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01a0:
					num = 42;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private static bool TryResolveDormitoryCharacterItem(string param, out RectTransform rect)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<LobbyPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 4 : 2);
					break;
				case 2:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(220001),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				}
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private unsafe static bool TryResolveDormAwardIconColumn(out RectTransform rect)
		{
			int num = 23;
			RectTransform rectTransform = default;
			object obj8 = default;
			Canvas canvas = default;
			bool flag = default;
			object obj4 = default;
			float num2 = default;
			float num3 = default;
			int num6 = default;
			DormPanel dormPanel = default;
			UICameraMgr uICameraMgr2 = default;
			float num7 = default;
			RectTransform rectTransform2 = default;
			float num9 = default;
			Camera camera = default;
			object obj7 = default;
			RectTransform rectTransform3 = default;
			float num10 = default;
			float num4 = default;
			float num8 = default;
			float num5 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj5;
				object obj6;
				object obj;
				switch (num)
				{
				case 11:
					rectTransform = (RectTransform)obj8;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 13 : 21);
					break;
				case 21:
					if (((Canvas)(canvas)).renderMode != RenderMode.ScreenSpaceOverlay)
					{
						num = 14;
						break;
					}
					obj3 = null;
					goto IL_0490;
				case 12:
					obj5 = null;
					goto IL_0474;
				case 20:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00a3;
				case 19:
					canvas = (Canvas)obj4;
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					obj6 = null;
					goto IL_0482;
				case 13:
					return (byte)(0) != 0;
				case 9:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 198212703;
					num3 = -1069793968;
					num6 = 0;
					goto IL_0123;
				case 27:
					return (byte)(0) != 0;
				case 4:
					if (!((DormPanel)(dormPanel)).TryCollectAwardIconRects((List<RectTransform>)(s_awardIconSlots)))
					{
						goto IL_016e;
					}
					num = 5;
					break;
				case 5:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					if (uICameraMgr == null)
					{
						uICameraMgr2 = uICameraMgr;
						num = 12;
					}
					else
					{
						uICameraMgr2 = uICameraMgr;
						num = 7;
					}
					break;
				}
				case 14:
					obj3 = ((Canvas)(canvas)).worldCamera;
					goto IL_0490;
				case 18:
					num6 += 1;
					goto IL_0123;
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<DormPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 2 : 0);
					break;
				case 1:
					if (num7 < num2)
					{
						num2 = num7;
					}
					num = 24;
					break;
				case 10:
					rectTransform2 = GuideSpecialTargetUtil.GetDormAwardIconRect();
					num = ((!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null)) ? 16 : 15);
					break;
				case 29:
					return (byte)(0) != 0;
				case 24:
					if (num9 > num3)
					{
						num3 = num9;
					}
					num = 20;
					break;
				case 6:
					camera = (Camera)obj7;
					num = ((!GuideSpecialTargetUtil.TryGetCanvasBounds((RectTransform)(rectTransform3), (RectTransform)(rectTransform), (Camera)(camera), out num10, out num4, out num8, out num5)) ? 27 : 9);
					break;
				case 28:
					if (!(UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_016e;
				case 26:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 17:
					if (GuideSpecialTargetUtil.TryGetCanvasBounds((RectTransform)(s_awardIconSlots[num6]), (RectTransform)(rectTransform), (Camera)(camera), out num7, out num8, out num9, out num10))
					{
						num = 1;
						break;
					}
					goto IL_00a3;
				case 7:
					obj5 = ((UICameraMgr)(uICameraMgr2)).Canvas;
					goto IL_0474;
				case 22:
					obj6 = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					goto IL_0482;
				case 8:
					if (num6 < s_awardIconSlots.Count)
					{
						num = 17;
					}
					else
					{
						num = (flag ? 10 : 29);
					}
					break;
				case 0:
					dormPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DormPanel>();
					if (dormPanel != null)
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_044a;
				case 25:
					rectTransform3 = (RectTransform)obj2;
					if (dormPanel != null)
					{
						num = 28;
						break;
					}
					goto IL_016e;
				case 3:
					obj = ((DormPanel)(dormPanel)).AwardListViewport;
					goto IL_044a;
				case 16:
					{
						Rect rect2 = ((RectTransform)(rectTransform)).rect;
						Vector2 vector = ((Rect*)((nint)(&rect2)))->center;
						((RectTransform)(rectTransform2)).anchoredPosition = (new Vector2((num2 + num3) * 1671585825 - vector.x, ExprUtility.Subtract((ExprUtility.Add((num4), (num5)) * 1671585825), (vector.y))));
						((RectTransform)(rectTransform2)).sizeDelta = (new Vector2(num3 - num2, num5 - num4));
						rect = rectTransform2;
						return (byte)(1) != 0;
					}
					IL_00a3:
					num = 18;
					break;
					IL_044a:
					obj2 = obj;
					num = 25;
					break;
					IL_0474:
					obj4 = obj5;
					num = 19;
					break;
					IL_016e:
					num = 26;
					break;
					IL_0123:
					num = 8;
					break;
					IL_0490:
					obj7 = obj3;
					num = 6;
					break;
					IL_0482:
					obj8 = obj6;
					num = 11;
					break;
				}
			}
		}

		private unsafe static bool TryResolveCreatTeamStatusTips(out RectTransform rect)
		{
			int num = 0;
			CharacterCreatTeamPanel characterCreatTeamPanel = default;
			bool flag = default;
			int num6 = default;
			RectTransform rectTransform = default;
			Camera camera = default;
			float num2 = default;
			float num4 = default;
			float num3 = default;
			float num5 = default;
			Canvas canvas = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform3 = default;
			object obj4 = default;
			UICameraMgr uICameraMgr2 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj6;
				object obj5;
				switch (num)
				{
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CharacterCreatTeamPanel>((((byte)(1))) != 0)) ? 18 : 6);
					break;
				case 6:
					characterCreatTeamPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CharacterCreatTeamPanel>();
					if (characterCreatTeamPanel != null)
					{
						num = 13;
						break;
					}
					goto IL_016c;
				case 17:
					flag |= GuideSpecialTargetUtil.AppendCanvasBounds((RectTransform)(s_tipsChildren[num6]), (RectTransform)(rectTransform), (Camera)(camera), ref num2, ref num4, ref num3, ref num5);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_01f0;
				case 12:
					if ((UnityEngine.Object)(s_statusTipsAreaRect) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0178;
				case 14:
					s_tipsChildren.Clear();
					num = ((!flag) ? 10 : 12);
					break;
				case 20:
					obj3 = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					goto IL_045e;
				case 13:
					if (((CharacterCreatTeamPanel)(characterCreatTeamPanel)).TryGetGuideStatusRects(out rectTransform2, out rectTransform3))
					{
						num = 5;
						break;
					}
					goto IL_016c;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					rectTransform = (RectTransform)obj4;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 19 : 3);
					break;
				case 1:
					obj6 = ((UICameraMgr)(uICameraMgr2)).Canvas;
					goto IL_0450;
				case 4:
					obj6 = null;
					goto IL_0450;
				case 10:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 9:
					num = ((num6 < s_tipsChildren.Count) ? 17 : 14);
					break;
				case 2:
					obj5 = ((Canvas)(canvas)).worldCamera;
					goto IL_046c;
				case 3:
					if (((Canvas)(canvas)).renderMode == RenderMode.ScreenSpaceOverlay)
					{
						obj5 = null;
						goto IL_046c;
					}
					num = 2;
					break;
				case 5:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					if (uICameraMgr == null)
					{
						uICameraMgr2 = uICameraMgr;
						num = 4;
					}
					else
					{
						uICameraMgr2 = uICameraMgr;
						num = 1;
					}
					break;
				}
				case 7:
					return (byte)(0) != 0;
				case 11:
					canvas = (Canvas)obj2;
					if (!(UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						obj3 = null;
						goto IL_045e;
					}
					num = 20;
					break;
				case 21:
					camera = (Camera)obj;
					num2 = 198212703;
					num4 = 198212703;
					num3 = -1069793968;
					num5 = -1069793968;
					flag = GuideSpecialTargetUtil.AppendCanvasBounds((RectTransform)(rectTransform2), (RectTransform)(rectTransform), (Camera)(camera), ref num2, ref num4, ref num3, ref num5);
					s_tipsChildren.Clear();
					((UnityEngine.Component)(rectTransform3)).GetComponentsInChildren((((byte)(0))) != 0, (List<RectTransform>)(s_tipsChildren));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f0;
				case 8:
				{
					System.Type[] array = new System.Type[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
					s_statusTipsAreaRect = ((GameObject)(new GameObject("GuideCreatTeamStatusTipsRect", array))).GetComponent<RectTransform>();
					((Transform)(s_statusTipsAreaRect)).SetParent((Transform)(((UnityEngine.Component)(canvas)).transform), (((byte)(0))) != 0);
					((RectTransform)(s_statusTipsAreaRect)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(s_statusTipsAreaRect)).anchorMax = (new Vector2(1671585825, 1671585825));
					((RectTransform)(s_statusTipsAreaRect)).pivot = (new Vector2(1671585825, 1671585825));
					goto IL_0178;
				}
				case 15:
					{
						Rect rect2 = ((RectTransform)(rectTransform)).rect;
						Vector2 vector = ((Rect*)((nint)(&rect2)))->center;
						((RectTransform)(s_statusTipsAreaRect)).anchoredPosition = (new Vector2(ExprUtility.Multiply((ExprUtility.Add((num2), (num3))), (1671585825)) - vector.x, ExprUtility.Multiply((num4 + num5), (1671585825)) - vector.y));
						((RectTransform)(s_statusTipsAreaRect)).sizeDelta = (new Vector2(num3 - num2, num5 - num4));
						rect = s_statusTipsAreaRect;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01f0:
					num = 9;
					break;
					IL_045e:
					obj4 = obj3;
					num = 16;
					break;
					IL_046c:
					obj = obj5;
					num = 21;
					break;
					IL_016c:
					num = 7;
					break;
					IL_0450:
					obj2 = obj6;
					num = 11;
					break;
					IL_0178:
					num = 15;
					break;
				}
			}
		}

		private unsafe static bool AppendCanvasBounds(RectTransform target, RectTransform canvasRt, Camera canvasCam, ref float minX, ref float minY, ref float maxX, ref float maxY)
		{
			float num3 = default;
			float num4 = default;
			float num2 = default;
			float num5 = default;
						goto __obf_state_101_default;
			__obf_state_101_5:
				minX = num3;
				goto IL_00df;
			__obf_state_101_1:
				if (num4 > maxY)
				{
					goto __obf_state_101_0;
				}
				goto IL_0117;
			__obf_state_101_9:
				if (num3 < minX)
				{
					goto __obf_state_101_5;
				}
				goto IL_00df;
			__obf_state_101_2:
				minY = num2;
				goto IL_00ff;
			__obf_state_101_7:
				if (!GuideSpecialTargetUtil.TryGetCanvasBounds((RectTransform)(target), (RectTransform)(canvasRt), (Camera)(canvasCam), out num3, out num2, out num5, out num4))
				{
					goto IL_00eb;
				}
				goto __obf_state_101_9;
			__obf_state_101_0:
				maxY = num4;
				goto IL_0117;
			__obf_state_101_10:
				maxX = num5;
				goto IL_0097;
			__obf_state_101_3:
				return (byte)(0) != 0;
			__obf_state_101_6:
				if (num5 > maxX)
				{
					goto __obf_state_101_10;
				}
				goto IL_0097;
			__obf_state_101_default:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					goto __obf_state_101_7;
				}
				goto IL_00eb;
			__obf_state_101_4:
				if (num2 < minY)
				{
					goto __obf_state_101_2;
				}
				goto IL_00ff;
			__obf_state_101_11:
				{
					return (byte)(1) != 0;
				}
			IL_00df:
				goto __obf_state_101_4;
			IL_0097:
				goto __obf_state_101_1;
			IL_00eb:
				goto __obf_state_101_3;
			IL_0117:
				goto __obf_state_101_11;
			IL_00ff:
				goto __obf_state_101_6;


		}

		private unsafe static bool TryGetCanvasBounds(RectTransform target, RectTransform canvasRt, Camera canvasCam, out float minX, out float minY, out float maxX, out float maxY)
		{
			int num = 7;
			Vector2 vector = default;
			Canvas canvas = default;
			int num2 = default;
			bool result = default;
			Camera camera = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					if (vector.y > maxY)
					{
						num = 11;
						break;
					}
					goto IL_0174;
				case 0:
					maxX = vector.x;
					goto IL_00b1;
				case 10:
					minX = vector.x;
					goto IL_0084;
				case 5:
					if (((Canvas)(canvas)).renderMode == RenderMode.ScreenSpaceOverlay)
					{
						goto IL_022f;
					}
					num = 14;
					break;
				case 8:
					if (num2 < 4)
					{
						num = 15;
						break;
					}
					return result;
				case 1:
					result = (byte)(1) != 0;
					goto IL_01bc;
				default:
					minX = (minY = 198212703);
					maxX = (maxY = -1069793968);
					canvas = ((UnityEngine.Component)(target)).GetComponentInParent<Canvas>();
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_022f;
				case 11:
					maxY = vector.y;
					goto IL_0174;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00d4;
				case 2:
					if (vector.x < minX)
					{
						num = 10;
						break;
					}
					goto IL_0084;
				case 15:
				{
					Vector2 vector2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (s_iconCorners[num2]));
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(canvasRt), (vector2), (Camera)(canvasCam), out vector))
					{
						num = 2;
						break;
					}
					goto IL_01bc;
				}
				case 4:
					camera = (Camera)obj;
					((RectTransform)(target)).GetWorldCorners((s_iconCorners));
					result = (byte)(0) != 0;
					num2 = 0;
					goto IL_00d4;
				case 13:
					if (vector.y < minY)
					{
						num = 9;
						break;
					}
					goto IL_0243;
				case 9:
					minY = vector.y;
					goto IL_0243;
				case 14:
					obj2 = ((Canvas)(canvas)).worldCamera;
					goto IL_028b;
				case 12:
					{
						if (vector.x > maxX)
						{
							num = 0;
							break;
						}
						goto IL_00b1;
					}
					IL_028b:
					obj = obj2;
					num = 4;
					break;
					IL_0174:
					num = 1;
					break;
					IL_0243:
					num = 12;
					break;
					IL_0084:
					num = 13;
					break;
					IL_00d4:
					num = 8;
					break;
					IL_01bc:
					num = 6;
					break;
					IL_00b1:
					num = 3;
					break;
					IL_022f:
					obj2 = null;
					goto IL_028b;
				}
			}
		}

		private static RectTransform GetDormAwardIconRect()
		{
			int num = 0;
			UICameraMgr uICameraMgr = default;
			Canvas canvas = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_00a5;
				case 5:
				{
					UICameraMgr uICameraMgr2 = UICameraMgr.Instance;
					if (uICameraMgr2 == null)
					{
						uICameraMgr = uICameraMgr2;
						num = 3;
					}
					else
					{
						uICameraMgr = uICameraMgr2;
						num = 2;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(s_dormAwardIconRect) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return s_dormAwardIconRect;
				case 1:
					canvas = (Canvas)obj2;
					if (!(UnityEngine.Object)(canvas) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return null;
				case 2:
					obj = ((UICameraMgr)(uICameraMgr)).Canvas;
					goto IL_00a5;
				case 4:
					{
						System.Type[] array = new System.Type[1];
						array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
						s_dormAwardIconRect = ((GameObject)(new GameObject("GuideDormAwardIconRect", array))).GetComponent<RectTransform>();
						((Transform)(s_dormAwardIconRect)).SetParent((Transform)(((UnityEngine.Component)(canvas)).transform), (((byte)(0))) != 0);
						((RectTransform)(s_dormAwardIconRect)).anchorMin = (new Vector2(1671585825, 1671585825));
						((RectTransform)(s_dormAwardIconRect)).anchorMax = (new Vector2(1671585825, 1671585825));
						((RectTransform)(s_dormAwardIconRect)).pivot = (new Vector2(1671585825, 1671585825));
						return s_dormAwardIconRect;
					}
					IL_00a5:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static bool TryResolveInBattleSideTab(string param, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
				{
					Type = (EGuideSpecialTargetType)(700101),
					Param = param
				};
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
				rect = evt_NewbieGuideFindTargetUI.Result;
				num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 0 : 1);
			}
		}

		private static bool TryResolveLobbyStoryAvatar(string param, out RectTransform rect)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			Evt_FindGuidedInteractionButtonRect evt_FindGuidedInteractionButtonRect = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((Evt_FindGuidedInteractionButtonRect)(evt_FindGuidedInteractionButtonRect));
					goto case 3;
				case 1:
					rect = evt_FindGuidedInteractionButtonRect.Result;
					return (UnityEngine.Object)(rect) != (UnityEngine.Object)(null);
				}
				rect = null;
				evt_FindGuidedInteractionButtonRect = new Evt_FindGuidedInteractionButtonRect();
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 3;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
			}
		}

		private unsafe static bool TryResolveCultivateRoleModelBySlot(int slot, out RectTransform rect)
		{
			int num = 2;
			object obj4 = default;
			object obj5 = default;
			Scene scene2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				default:
					rect = null;
					num = (GuideSpecialTargetUtil.CheckCultivationContext((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 5 : 8);
					break;
				case 4:
					obj2 = null;
					goto IL_010f;
				case 7:
				{
					object obj6 = obj4;
					if (obj6 == null)
					{
						obj5 = obj6;
						num = 4;
					}
					else
					{
						obj5 = obj6;
						num = 3;
					}
					break;
				}
				case 3:
					obj2 = ((StoryComponent)(obj5)).GetCharacterGameObject((slot));
					goto IL_010f;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					obj3 = ((Entity)(scene2)).GetComponent<StoryComponent>();
					goto IL_00eb;
				case 0:
					obj3 = null;
					goto IL_00eb;
				case 5:
				{
					Scene scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 0;
					}
					else
					{
						scene2 = scene;
						num = 6;
					}
					break;
				}
				case 1:
					{
						return GuideSpecialTargetUtil.TryBuildColliderRect((GameObject)(obj), out rect);
					}
					IL_00eb:
					obj4 = obj3;
					num = 7;
					break;
					IL_010f:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private static bool TryResolveFindMatchRecordListDurabilityByDurability(int durabilityNum, out RectTransform rect)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					rect = null;
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<MatchRecordPanel>((((byte)(1))) != 0) ? 0 : 3);
					break;
				case 0:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(14),
						Param = durabilityNum.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 2 : 1);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindMatchRecordListByDurability(int durability, out RectTransform rect)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)13,
						Param = durability.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 0 : 1);
					break;
				}
				case 2:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<MatchRecordPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 2 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindCoachPrivilegrById(int privilegeId, out RectTransform rect)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)9,
						Param = privilegeId.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 1 : 4);
					break;
				}
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<PVECoachAssessmentPanel>((((byte)(1))) != 0)) ? 2 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindCoreBoxByInquiryStory(string param, out RectTransform rect)
		{
			int num = 7;
			int result = default;
			string[] array = default;
			int result3 = default;
			object obj2 = default;
			cfg.Cultivation.CInquiryStory cInquiryStory = default;
			int result2 = default;
			cfg.Cultivation.UnlockBoard unlockBoard = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					result = 1;
					if (array.Length == 3)
					{
						num = 6;
						break;
					}
					goto IL_020a;
				case 9:
					if (!int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))].Trim(), out result3))
					{
						goto IL_00bb;
					}
					num = 0;
					break;
				case 16:
					if (result >= (1))
					{
						goto IL_020a;
					}
					goto IL_0291;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					rect = null;
					num = (GuideSpecialTargetUtil.CheckCultivationContext((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) ? 17 : 4);
					break;
				case 14:
					return (byte)(0) != 0;
				case 6:
					if (int.TryParse(array[2].Trim(), out result))
					{
						num = 16;
						break;
					}
					goto IL_0291;
				case 2:
					num = ((obj2 == null) ? 11 : 10);
					break;
				case 15:
					array = param.Split((char)ExprUtility.Xor((-1719841873), (-1719841917)), (StringSplitOptions)(0));
					if (array.Length >= 2)
					{
						num = 5;
						break;
					}
					goto IL_00bb;
				case 5:
					if (array.Length <= 3)
					{
						num = 12;
						break;
					}
					goto IL_00bb;
				case 3:
					cInquiryStory = ((cfg.Cultivation.TbInquiryStory)(((Tables)(CfgManager.tables)).TbInquiryStory)).Get((result2), (result3));
					if (cInquiryStory != null)
					{
						num = 13;
						break;
					}
					obj = null;
					goto IL_02fe;
				case 1:
					return (byte)(0) != 0;
				case 13:
					obj = ((cfg.Cultivation.CInquiryStory)(cInquiryStory)).InquiryRewardList;
					goto IL_02fe;
				case 12:
					if (int.TryParse(array[0].Trim(), out result2))
					{
						num = 9;
						break;
					}
					goto IL_00bb;
				case 17:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 1 : 15);
					break;
				case 10:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						int num3 = 0;
						List<cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator = ((cfg.Cultivation.CInquiryStory)(cInquiryStory)).InquiryRewardList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03b8:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										num2 = ((cfg.Cultivation.UnlockBoard)(unlockBoard)).BoardID;
										goto end_IL_034b;
									case 3:
										num3 += ExprUtility.Xor((-2097817526), (-2097817525));
										if (num3 == result)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_034b;
										}
										num = 1;
										continue;
									default:
										unlockBoard = enumerator.Current as cfg.Cultivation.UnlockBoard;
										if (unlockBoard != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_03b8;
									continue;
									end_IL_034b:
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
						num = ((num2 == 0) ? 3 : 2);
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)(1) != 0;
							default:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 2:
							{
								Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
								{
									Type = (EGuideSpecialTargetType)(1),
									Param = num2.ToString()
								};
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
								rect = evt_NewbieGuideFindTargetUI.Result;
								num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 1 : 0);
								break;
							}
							case 0:
								return (byte)(0) != 0;
							}
						}
					}
					IL_020a:
					num = 3;
					break;
					IL_02fe:
					obj2 = obj;
					num = 2;
					break;
					IL_0291:
					num = 14;
					break;
					IL_00bb:
					num = 8;
					break;
				}
			}
		}

		private static bool TryResolveFindChessInPackById(int chessId, out RectTransform rect)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 1:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)(1))) != 0) ? 2 : 0);
					break;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 6 : 1);
					break;
				case 2:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)2,
						Param = chessId.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 4 : 3);
					break;
				}
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindChessInBoard(string param, out RectTransform rect)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					rect = null;
					num = (GuideSpecialTargetUtil.CheckCultivationContext((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) ? 6 : 5);
					break;
				case 3:
					return (byte)(1) != 0;
				case 6:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)(1))) != 0) ? 0 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)3,
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 3 : 2);
					break;
				}
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindBoxInBoard(string param, out RectTransform rect)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)) ? 2 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 0 : 1);
					break;
				case 1:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(4),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 4 : 3);
					break;
				}
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindShopBuyCardItem(int index, out RectTransform rect)
		{
			int num = 1;
			int num2 = default;
			BoardEditorPanelPanel boardEditorPanelPanel = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 15:
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 10 : 8);
					break;
				case 0:
					num2 += 1;
					if (num2 == index)
					{
						num = 14;
						break;
					}
					goto IL_0121;
				case 17:
					obj2 = ((CardShopBase)(((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UICardShop)).u_ComBuyContentRectTransform;
					goto IL_02f0;
				case 11:
					rectTransform2 = ((Transform)(rectTransform)).GetChild((num3)) as RectTransform;
					if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0121;
				case 4:
					if (((BoardEditorPanelPanelBase)(boardEditorPanelPanel)).u_UICardShop != null)
					{
						num = 17;
						break;
					}
					goto IL_0287;
				case 16:
					num = ((num3 >= ((Transform)(rectTransform)).childCount) ? 2 : 11);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<BoardEditorPanelPanel>((((byte)(1))) != 0) ? 5 : 18);
					break;
				case 14:
					rect = rectTransform2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num3 += 1;
					goto IL_028a;
				case 10:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((index < (1)) ? 12 : 15);
					break;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_028a;
				case 5:
					boardEditorPanelPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<BoardEditorPanelPanel>();
					if (boardEditorPanelPanel != null)
					{
						num = 4;
						break;
					}
					goto IL_0287;
				case 12:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					if (((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).activeInHierarchy)
					{
						num = 0;
						break;
					}
					goto IL_0121;
				case 13:
					rectTransform = (RectTransform)obj;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 3 : 7);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_02f0:
					obj = obj2;
					num = 13;
					break;
					IL_0287:
					obj2 = null;
					goto IL_02f0;
					IL_028a:
					num = 16;
					break;
					IL_0121:
					num = 9;
					break;
				}
			}
		}

		private static bool TryResolveFindCultivationTopOption(int scheduleType, out RectTransform rect)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationSchedulePanel>((((byte)(1))) != 0) ? 6 : 0);
					break;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 1 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(2001),
						Param = scheduleType.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 2 : 5);
					break;
				}
				case 0:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindRubbingCardInList(int cardOrder, out RectTransform rect)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					rect = null;
					num = ((cardOrder <= 0) ? 6 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<RubbingAssistPanel>((((byte)(1))) != 0) ? 4 : 2);
					break;
				case 4:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)7,
						Param = cardOrder.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				}
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindAssistCardInSelectList(int cardOrder, out RectTransform rect)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 0:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)8,
						Param = cardOrder.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 6 : 3);
					break;
				}
				default:
					rect = null;
					num = ((cardOrder <= 0) ? 1 : 2);
					break;
				case 2:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<AssistCardPanel>((((byte)(1))) != 0)) ? 4 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationBubbleByPosition(int position, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 4 : 3);
					break;
				case 3:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationBubblePanel>((((byte)(1))) != 0)) ? 0 : 5);
					break;
				case 5:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)2004,
						Param = position.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 6 : 1);
					break;
				}
				case 6:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationSubLiveByRequire(string param, out RectTransform rect)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(1) != 0;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)) ? 2 : 3);
					break;
				case 3:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationSchedulePanel>((((byte)(1))) != 0) ? 4 : 1);
					break;
				case 4:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)2003,
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 0 : 5);
					break;
				}
				case 5:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationInquiryWatchTarget(out RectTransform rect)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 2:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(2006),
						Param = string.Empty
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 1 : 3);
					break;
				}
				case 4:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationMainPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 5 : 2);
					break;
				default:
					rect = null;
					num = (GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0) ? 4 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationNightOptionByType(int nightType, out RectTransform rect)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationNightHealingPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 5 : 4);
					break;
				case 5:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(2007),
						Param = nightType.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 3 : 2);
					break;
				}
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 1 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationArrangeAvatarByPosition(int position, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationSchedulePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 6 : 5);
					break;
				case 6:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)2005,
						Param = position.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 4 : 0);
					break;
				}
				case 5:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 3 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemoryTeamSwitchListCellWithSlot(string param, out RectTransform rect)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)(1))) != 0)) ? 3 : 0);
					break;
				case 0:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)5801,
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 2 : 4);
					break;
				}
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemorySlotDetailBtn(string param, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					rect = null;
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 1 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(5802),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 0 : 3);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemorySlotTagArea(string param, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(0x7D91C984 ^ 2106711855),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 0 : 3);
					break;
				}
				case 0:
					return (byte)(1) != 0;
				default:
					rect = null;
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 1 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemoryBadgeArea(string param, out RectTransform rect)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)(1))) != 0) ? 4 : 2);
					break;
				case 4:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(5804),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 1 : 3);
					break;
				}
				case 1:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemoryFirstBadgeCell(string param, out RectTransform rect)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(5805),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				}
				case 0:
					return (byte)(1) != 0;
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 3 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemoryFirstUsableSlot(string param, out RectTransform rect)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					rect = null;
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)(1))) != 0) ? 3 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(0x3BE8F781 ^ 1005117743),
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				}
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindGloryMemoryCharacterSlot(int slotIndex, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)5807,
						Param = slotIndex.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 0 : 1);
					break;
				}
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					rect = null;
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<GloryMemoryPanel>((((byte)(1))) != 0)) ? 3 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private unsafe static bool TryResolveCharacterUnlockNthUnlocked(string param, out RectTransform rect)
		{
			int num = 4;
			CharacterUnlockPanel characterUnlockPanel = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!((CharacterUnlockPanel)(characterUnlockPanel)).TryGetNthUnlockedCharacterRect((num2), (string)(text), out rect))
					{
						goto IL_008d;
					}
					num = 1;
					break;
				case 2:
					characterUnlockPanel = GuideSpecialTargetUtil.GetOpenedCharacterUnlockPanel();
					if (characterUnlockPanel != null)
					{
						num = 5;
						break;
					}
					goto IL_008d;
				case 3:
					return (byte)(0) != 0;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.TryParseCharacterUnlockParam((string)(param), out num2, out text)) ? 3 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_008d:
					num = 0;
					break;
				}
			}
		}

		private static bool TryParseCharacterUnlockParam(string param, out int n, out string direction)
		{
			int num = 0;
			string[] array = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 5:
					array = param.Split((char)(44), (StringSplitOptions)(0));
					if (int.TryParse(array[0].Trim(), out n))
					{
						num = 9;
						break;
					}
					goto IL_00fb;
				default:
					n = 0;
					direction = null;
					num = (string.IsNullOrEmpty(param) ? 7 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					if (string.Equals(text, "back", (StringComparison)5))
					{
						goto IL_015b;
					}
					num = 1;
					break;
				case 10:
					text = array[ExprUtility.Xor((-2097817526), (-2097817525))].Trim();
					if (!string.Equals(text, "front", (StringComparison)5))
					{
						num = 6;
						break;
					}
					goto IL_015b;
				case 12:
					direction = text;
					return (byte)(1) != 0;
				case 4:
					num = ((array.Length != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					if (n <= 0)
					{
						goto IL_00fb;
					}
					num = 4;
					break;
				case 8:
					num = ((array.Length == 2) ? 10 : 3);
					break;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_015b:
					num = 12;
					break;
					IL_00fb:
					num = 11;
					break;
				}
			}
		}

		private static CharacterUnlockPanel GetOpenedCharacterUnlockPanel()
		{
						goto __obf_state_102_default;
			__obf_state_102_2:
				if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CharacterUnlockPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
				{
					goto IL_0022;
				}
				goto __obf_state_102_0;
			__obf_state_102_default:
				if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
				{
					goto __obf_state_102_2;
				}
				goto IL_0022;
			__obf_state_102_0:
				{
					return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CharacterUnlockPanel>();
				}
			IL_0022:
				return null;


		}

		private static bool TryResolveByHostPanel<THost>(EGuideSpecialTargetType type, string param, out RectTransform rect) where THost : BasePanel
		{
			rect = null;
			if (!YIUIFramework.Singleton<PanelMgr>.Inst.HasOpened<THost>((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
			{
				Type = type,
				Param = param
			};
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
			rect = evt_NewbieGuideFindTargetUI.Result;
			if ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null))
			{
				return (byte)(1) != 0;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private static bool TryResolveFindCultivationCalendarItemByScheduleID(int scheduleId, out RectTransform rect)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					rect = null;
					num = (GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0) ? 5 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(0x5CE20EE2 ^ 1558317371),
						Param = scheduleId.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 2 : 3);
					break;
				}
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CalendarInterfacePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 6 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationDaySettlementItemByPosition(int position, out RectTransform rect)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 4 : 5);
					break;
				case 1:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(2010),
						Param = position.ToString()
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 3 : 6);
					break;
				}
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationDaySettlementPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 1 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static bool TryResolveFindCultivationFailurePopBtn(out RectTransform rect)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
				rect = null;
				Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
				{
					Type = (EGuideSpecialTargetType)2011
				};
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
				rect = evt_NewbieGuideFindTargetUI.Result;
				num = ((UnityEngine.Object)(rect) != (UnityEngine.Object)(null) ? 1 : 2);
			}
		}

		private unsafe static bool TryResolveFindCultivationRoleModelByOverPressure(out RectTransform rect)
		{
			int num = 2;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)(2008),
						Param = string.Empty
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					num = (int.TryParse(evt_NewbieGuideFindTargetUI.Param, out result) ? 3 : 5);
					break;
				}
				default:
					rect = null;
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 6 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationMainPanel>((((byte)(1))) != 0)) ? 0 : 1);
					break;
				case 3:
					return GuideSpecialTargetUtil.TryResolveCultivateRoleModelBySlot((result), out rect);
				}
			}
		}

		private static bool TryParseSubOptionParam(string param, out int scheduleType, out int subType)
		{
			int num = 3;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (int.TryParse(array[0].Trim(), out scheduleType) ? 5 : 6);
					continue;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					num = (int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))].Trim(), out subType) ? 0 : 2);
					continue;
				case 0:
					return (byte)(1) != 0;
				}
				scheduleType = 0;
				subType = 0;
				array = param.Trim().Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
				num = ((array.Length != 2) ? 1 : 4);
			}
		}

		private unsafe static bool TryResolveFindCultivationSubOption(string param, out RectTransform rect)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Evt_NewbieGuideFindTargetUI evt_NewbieGuideFindTargetUI = new Evt_NewbieGuideFindTargetUI
					{
						Type = (EGuideSpecialTargetType)2002,
						Param = param
					};
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((Evt_NewbieGuideFindTargetUI)(evt_NewbieGuideFindTargetUI));
					rect = evt_NewbieGuideFindTargetUI.Result;
					num = ((!(UnityEngine.Object)(rect) != (UnityEngine.Object)(null)) ? 8 : 4);
					break;
				}
				case 7:
					num = (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationSchedulePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? 3 : 0);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!GuideSpecialTargetUtil.CheckCultivationContext((((byte)(0))) != 0)) ? 6 : 7);
					break;
				default:
					rect = null;
					num = (GuideSpecialTargetUtil.TryParseSubOptionParam((string)(param), out num2, out num3) ? 1 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				}
			}
		}

		private static bool CheckCultivationContext(bool checkScheduleStage = true)
		{
			int num = 5;
			SystemDomainComponent systemDomainComponent = default;
			Scene scene = default;
			CultivationComponent cultivationComponent = default;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					systemDomainComponent = ((Entity)(scene)).SystemDomainComp();
					if (systemDomainComponent != null)
					{
						num = 8;
						break;
					}
					goto IL_0069;
				case 8:
					if (!((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(2)))
					{
						goto IL_0069;
					}
					num = 11;
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					cultivationComponent = ((Entity)(scene)).CultivationComp();
					if (cultivationComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_0100;
				default:
					scene = SceneUtil.FirstClientScene();
					num = ((scene != null) ? 10 : 0);
					break;
				case 4:
					eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 2;
						break;
					}
					goto IL_01a0;
				case 1:
					if (((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) != 0)
					{
						if (checkScheduleStage)
						{
							num = 4;
							break;
						}
						goto IL_01a0;
					}
					goto IL_0100;
				case 2:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)90)
					{
						num = 6;
						break;
					}
					goto IL_01a0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 9:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0100:
					num = 3;
					break;
					IL_01a0:
					num = 9;
					break;
					IL_0069:
					num = 7;
					break;
				}
			}
		}

		private unsafe static bool TryBuildColliderRect(GameObject model, out RectTransform rect)
		{
			int num = 24;
			Vector2 vector2 = default;
			Vector2 vector4 = default;
			ref Vector3 reference4 = default;
			Bounds bounds = default;
			ref Vector3 reference10 = default;
			float num13 = default;
			Vector2 vector = default;
			ref Vector3 reference3 = default;
			float x = default;
			float y = default;
			float z2 = default;
			Vector3 vector5 = default;
			ref Vector3 reference2 = default;
			float num3 = default;
			float num5 = default;
			ref Vector3 reference5 = default;
			float num7 = default;
			int num6 = default;
			Collider collider = default;
			object obj2 = default;
			RectTransform rectTransform = default;
			Vector2 vector3 = default;
			ref Vector3 reference8 = default;
			float num9 = default;
			float num11 = default;
			while (true)
			{
				ref Vector3 reference6;
				float x2;
				ref Vector3 reference9;
				float num12;
				float y2;
				ref Vector3 reference;
				float num2;
				float num4;
				float z;
				object obj;
				switch (num)
				{
				case 23:
					vector2.y = vector4.y;
					goto IL_028b;
				case 7:
					return (byte)(0) != 0;
				case 6:
					reference6 = ref reference4;
					x2 = ((Bounds*)((nint)(&bounds)))->min.x;
					goto IL_049d;
				case 17:
					if (vector4.x > vector2.x)
					{
						num = 20;
						break;
					}
					goto IL_02ad;
				case 29:
					reference9 = ref reference10;
					num12 = num13;
					y2 = ((Bounds*)((nint)(&bounds)))->min.y;
					goto IL_04cd;
				case 18:
					if (vector4.y < vector.y)
					{
						num = 26;
						break;
					}
					goto IL_02b9;
				case 3:
					reference3 = new Vector3(x, y, z2);
					vector4 = ((UICameraMgr)(UICameraMgr.Instance)).WorldToLocalPoint((vector5));
					if (vector4.x < vector.x)
					{
						num = 0;
						break;
					}
					goto IL_02c5;
				case 22:
					if (vector4.y > vector2.y)
					{
						num = 23;
						break;
					}
					goto IL_028b;
				case 14:
					reference = ref reference2;
					num2 = num3;
					num4 = num5;
					z = ((Bounds*)((nint)(&bounds)))->max.z;
					goto IL_0503;
				case 0:
					vector.x = vector4.x;
					goto IL_02c5;
				case 2:
				{
					ref Vector3 reference11 = ref reference5;
					float num14 = num7;
					if ((num6 & 2) != 0)
					{
						num13 = num14;
						reference10 = ref reference11;
						num = 27;
					}
					else
					{
						num13 = num14;
						reference10 = ref reference11;
						num = 29;
					}
					break;
				}
				case 27:
					reference9 = ref reference10;
					num12 = num13;
					y2 = ((Bounds*)((nint)(&bounds)))->max.y;
					goto IL_04cd;
				case 26:
					vector.y = vector4.y;
					goto IL_02b9;
				case 4:
					collider = (Collider)obj2;
					num = ((!(UnityEngine.Object)(collider) == (UnityEngine.Object)(null)) ? 25 : 16);
					break;
				case 1:
					rectTransform = GuideSpecialTargetUtil.GetRect();
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 10 : 12);
					break;
				case 21:
					num = ((num6 < 8) ? 8 : 28);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					if (!(vector3.y <= 1913848805))
					{
						num = 1;
						break;
					}
					goto IL_03b8;
				case 20:
					vector2.x = vector4.x;
					goto IL_02ad;
				case 19:
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a3;
				case 25:
					bounds = ((Collider)(collider)).bounds;
					vector = new Vector2(198212703, 198212703);
					vector2 = new Vector2(-1069793968, -1069793968);
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a3;
				case 5:
					reference = ref reference2;
					num2 = num3;
					num4 = num5;
					z = ((Bounds*)((nint)(&bounds)))->min.z;
					goto IL_0503;
				case 15:
				{
					ref Vector3 reference7 = ref reference8;
					float num8 = num9;
					float num10 = num11;
					if ((num6 & ExprUtility.Add((2018297415), (-2018297411))) != 0)
					{
						num5 = num10;
						num3 = num8;
						reference2 = ref reference7;
						num = 14;
					}
					else
					{
						num5 = num10;
						num3 = num8;
						reference2 = ref reference7;
						num = 5;
					}
					break;
				}
				case 16:
					return (byte)(0) != 0;
				case 11:
					obj = ((GameObject)(model)).GetComponentInChildren<Collider>();
					goto IL_0473;
				case 13:
					reference6 = ref reference4;
					x2 = ((Bounds*)((nint)(&bounds)))->max.x;
					goto IL_049d;
				case 8:
					if (ExprUtility.And((num6), (1)) != 0)
					{
						reference4 = ref vector5;
						num = 13;
					}
					else
					{
						reference4 = ref vector5;
						num = 6;
					}
					break;
				default:
					rect = null;
					if ((UnityEngine.Object)(model) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					obj = null;
					goto IL_0473;
				case 28:
					vector3 = (vector2) - (vector);
					if (!(vector3.x <= 1913848805))
					{
						num = 9;
						break;
					}
					goto IL_03b8;
				case 12:
					{
						((RectTransform)(rectTransform)).anchoredPosition = (((vector) + (vector2)) * (1671585825));
						((RectTransform)(rectTransform)).sizeDelta = (vector3);
						rect = rectTransform;
						return (byte)(1) != 0;
					}
					IL_0503:
					z2 = z;
					y = num4;
					x = num2;
					reference3 = ref reference;
					num = 3;
					break;
					IL_049d:
					num7 = x2;
					reference5 = ref reference6;
					num = 2;
					break;
					IL_0473:
					obj2 = obj;
					num = 4;
					break;
					IL_02c5:
					num = 18;
					break;
					IL_00a3:
					num = 21;
					break;
					IL_03b8:
					num = 7;
					break;
					IL_02b9:
					num = 17;
					break;
					IL_04cd:
					num11 = y2;
					num9 = num12;
					reference8 = ref reference9;
					num = 15;
					break;
					IL_028b:
					num = 19;
					break;
					IL_02ad:
					num = 22;
					break;
				}
			}
		}

		public unsafe static bool TryResolveScreenCenter(bool top, out RectTransform rect)
		{
			return GuideSpecialTargetUtil.TryResolveScreenAnchor(((top ? ((byte)1) : ((byte)0))) != 0, (string)(null), out rect);
		}

		private unsafe static bool TryResolveScreenAnchor(bool top, string param, out RectTransform rect)
		{
			int num = 2;
			Canvas canvas = default;
			object obj2 = default;
			RectTransform rectTransform2 = default;
			float num4 = default;
			RectTransform rectTransform = default;
			float result = default;
			UICameraMgr uICameraMgr = default;
			float num2 = default;
			while (true)
			{
				float num3;
				object obj;
				switch (num)
				{
				case 6:
					canvas = (Canvas)obj2;
					num = ((UnityEngine.Object)(canvas) == (UnityEngine.Object)(null) ? 4 : 0);
					continue;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					rectTransform2 = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					num = ((!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null)) ? 9 : 8);
					continue;
				case 10:
				{
					Rect rect2 = ((RectTransform)(rectTransform2)).rect;
					num4 = ((Rect*)((nint)(&rect2)))->height * 1671585825;
					num = (top ? 7 : 13);
					continue;
				}
				case 9:
					rectTransform = GuideSpecialTargetUtil.GetScreenAnchorRect();
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 11 : 12);
					continue;
				case 11:
					result = 1913848805;
					if (!string.IsNullOrEmpty(param))
					{
						num = 3;
						continue;
					}
					goto IL_0171;
				case 13:
					num3 = 0f - num4 + result;
					goto IL_0212;
				case 12:
					return (byte)(0) != 0;
				case 7:
					num3 = ExprUtility.Subtract((num4), (result));
					goto IL_0212;
				case 14:
					obj = ((UICameraMgr)(uICameraMgr)).Canvas;
					goto IL_0204;
				case 5:
					obj = null;
					goto IL_0204;
				case 3:
					float.TryParse(param, (NumberStyles)167, CultureInfo.InvariantCulture, out result);
					goto IL_0171;
				case 8:
					return (byte)(0) != 0;
				case 1:
					{
						float y = num2;
						((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(1913848805, y));
						((RectTransform)(rectTransform)).sizeDelta = (new Vector2(1908845755, 1908845755));
						rect = rectTransform;
						return (byte)(1) != 0;
					}
					IL_0204:
					obj2 = obj;
					num = 6;
					continue;
					IL_0212:
					num2 = num3;
					num = 1;
					continue;
					IL_0171:
					num = 10;
					continue;
				}
				rect = null;
				UICameraMgr uICameraMgr2 = UICameraMgr.Instance;
				if (uICameraMgr2 == null)
				{
					uICameraMgr = uICameraMgr2;
					num = 5;
				}
				else
				{
					uICameraMgr = uICameraMgr2;
					num = 14;
				}
			}
		}

		private static RectTransform GetScreenAnchorRect()
		{
			int num = 5;
			UICameraMgr uICameraMgr2 = default;
			Canvas canvas = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					if (uICameraMgr == null)
					{
						uICameraMgr2 = uICameraMgr;
						num = 4;
					}
					else
					{
						uICameraMgr2 = uICameraMgr;
						num = 3;
					}
					break;
				}
				case 2:
					canvas = (Canvas)obj;
					if (!(UnityEngine.Object)(canvas) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return null;
				case 3:
					obj2 = ((UICameraMgr)(uICameraMgr2)).Canvas;
					goto IL_00a8;
				case 4:
					obj2 = null;
					goto IL_00a8;
				default:
					if ((UnityEngine.Object)(s_screenAnchorRect) != (UnityEngine.Object)(null))
					{
						return s_screenAnchorRect;
					}
					num = 0;
					break;
				case 1:
					{
						System.Type[] array = new System.Type[1];
						array[0] = typeof(RectTransform);
						s_screenAnchorRect = ((GameObject)(new GameObject("GuideScreenAnchorRect", array))).GetComponent<RectTransform>();
						((Transform)(s_screenAnchorRect)).SetParent((Transform)(((UnityEngine.Component)(canvas)).transform), (((byte)(0))) != 0);
						((RectTransform)(s_screenAnchorRect)).anchorMin = (new Vector2(1671585825, 1671585825));
						((RectTransform)(s_screenAnchorRect)).anchorMax = (new Vector2(1671585825, 1671585825));
						((RectTransform)(s_screenAnchorRect)).pivot = (new Vector2(1671585825, 1671585825));
						return s_screenAnchorRect;
					}
					IL_00a8:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static RectTransform GetRect()
		{
			Canvas canvas = default;
						goto __obf_state_103_default;
			__obf_state_103_default:
				if (!(UnityEngine.Object)(s_rect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_103_1;
				}
				return s_rect;
			__obf_state_103_1:
				canvas = ((UICameraMgr)(UICameraMgr.Instance)).Canvas;
				if (!(UnityEngine.Object)(canvas) == (UnityEngine.Object)(null))
				{
					goto __obf_state_103_0;
				}
				return null;
			__obf_state_103_0:
				{
					System.Type[] array = new System.Type[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
					s_rect = ((GameObject)(new GameObject("GuideSpecialTargetRect", array))).GetComponent<RectTransform>();
					((Transform)(s_rect)).SetParent((Transform)(((UnityEngine.Component)(canvas)).transform), (((byte)(0))) != 0);
					((RectTransform)(s_rect)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(s_rect)).anchorMax = (new Vector2(1671585825, 1671585825));
					((RectTransform)(s_rect)).pivot = (new Vector2(1671585825, 1671585825));
					return s_rect;
				}


		}
	}
}
