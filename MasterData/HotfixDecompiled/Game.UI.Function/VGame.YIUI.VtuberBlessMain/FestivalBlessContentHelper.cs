namespace VGame.YIUI.VtuberBlessMain
{
	public static class FestivalBlessContentHelper
	{
		[Event(SceneType.Client)]
		public class Evt_VtuberBlessTabRedDotRelay : AEvent<Evt_ActRedDotChanged>
		{
			protected override void Run(Scene scene, Evt_ActRedDotChanged a)
			{
				ActivityCenterComponent activityCenterComponent = default;
				ActivityData activityData = default;
								goto __obf_state_148_default;
				__obf_state_148_default:
					activityCenterComponent = ((Entity)(scene)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						return;
					}
					goto __obf_state_148_1;
				__obf_state_148_1:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).FindActivityByType((EActShowType)(3));
					if (activityData != null)
					{
						goto __obf_state_148_2;
					}
					return;
				__obf_state_148_2:
					if (activityData.ActId == a.ActId)
					{
						goto __obf_state_148_0;
					}
					return;
				__obf_state_148_0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_UI_VtuberBlessMissionRedDot
					{
						Count = a.Count
					}));
					return;


			}
		}

		public const string FoldIcon = "<link=\"0\"><sprite name=\"icon_content_fold\"></link>";

		public const int RuleContentTextId = 1500036;

		public const int SelectedBlessTabTextId = 1500038;

		public const int DailyBlessTabTextId = 1500039;

		public const int MyBlessTabTextId = 1500040;

		public const int BlessRankTitleTextId = 1500041;

		public const int DailyBlessTitleTextId = 1500042;

		public const int ChangeBatchBtnTextId = 1500043;

		public const int MyBlessEmptyTextId = 1500044;

		public const int SelectRoleTitleTextId = 1500047;

		public const int SelectRoleTipsTextId = 1500045;

		public const int SelectRoleHintTextId = 1500046;

		public const int SendBlessDescTextId = 1500048;

		public const int SendBlessConfirmTextId = 1500049;

		public const int NotEnoughItemTextId = 1500098;

		public const int SelectRoleFirstTextId = 1500099;

		public const int InputBlessTextId = 1500100;

		public const int UnlockOnStarMapTextId = 1500101;

		public const int TaskEndedTextId = 1500102;

		public const int ClaimRewardTextId = 1500103;

		public const int ExpiredTextId = 1500104;

		public const int GoTextId = 1500105;

		public const int StockCountTextId = 1500106;

		public const int RuleSectionTitleTextId = 1500107;

		private static readonly Dictionary<long, bool> expandMap = new Dictionary<long, bool>();

		public static void HideListContentRoot<TData, TItem>(YIUILoopScroll<TData, TItem> scroll) where TItem : UIBase
		{
			if ((UnityEngine.Object)(scroll?.Content) != (UnityEngine.Object)(null))
			{
				((GameObject)(((UnityEngine.Component)(scroll.Content)).gameObject)).SetActive((((byte)(0))) != 0);
			}
		}

		public static void ShowListContentRoot<TData, TItem>(YIUILoopScroll<TData, TItem> scroll) where TItem : UIBase
		{
			if ((UnityEngine.Object)(scroll?.Content) != (UnityEngine.Object)(null) && !((GameObject)(((UnityEngine.Component)(scroll.Content)).gameObject)).activeSelf)
			{
				((GameObject)(((UnityEngine.Component)(scroll.Content)).gameObject)).SetActive((((byte)(1))) != 0);
			}
		}

		public static Sprite GetPortraitSprite(cfg.ip_character.IPCharacterEnum ip, EVtuberBlessPortraitState state)
		{
			int num = 8;
			string text3 = default;
			CVtuberBlessCharacterIcon cVtuberBlessCharacterIcon = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!string.IsNullOrEmpty(text3))
					{
						num = 0;
						break;
					}
					return null;
				default:
					cVtuberBlessCharacterIcon = ((TbVtuberBlessCharacterIcon)(((Tables)(CfgManager.tables)).TbVtuberBlessCharacterIcon)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cVtuberBlessCharacterIcon != null)
					{
						num = 6;
						break;
					}
					return null;
				case 2:
					if (string.IsNullOrEmpty(text2))
					{
						goto IL_0154;
					}
					num = 4;
					break;
				case 1:
					text3 = ((CVtuberBlessCharacterIcon)(cVtuberBlessCharacterIcon)).LockIcon;
					goto IL_00c4;
				case 3:
					text3 = ((CVtuberBlessCharacterIcon)(cVtuberBlessCharacterIcon)).SelectedIcon;
					goto IL_00c4;
				case 6:
					text3 = string.Empty;
					switch (state)
					{
					case EVtuberBlessPortraitState.Normal:
						num = 7;
						goto end_IL_0009;
					case EVtuberBlessPortraitState.Lock:
						num = 1;
						goto end_IL_0009;
					case EVtuberBlessPortraitState.Selected:
						num = 3;
						goto end_IL_0009;
					}
					goto IL_00c4;
				case 0:
					(text, text2) = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(text3));
					if (!string.IsNullOrEmpty(text))
					{
						num = 2;
						break;
					}
					goto IL_0154;
				case 7:
					text3 = ((CVtuberBlessCharacterIcon)(cVtuberBlessCharacterIcon)).NormalIcon;
					goto IL_00c4;
				case 4:
					{
						return SpriteLoader.LoadSpriteByAtlas((string)(text), (string)(text2), (string)(null));
					}
					IL_00c4:
					num = 5;
					break;
					IL_0154:
					return null;
					end_IL_0009:
					break;
				}
			}
		}

		public static bool IsBlessRoleUnlocked(int ipId)
		{
			int num = 0;
			CharacterComponent characterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					num = ((ipId != ExprUtility.Xor((2145438344), (2145438343))) ? 4 : 2);
					break;
				case 4:
					characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					num = ((characterComponent == null) ? 1 : 3);
					break;
				case 3:
					return ((CharacterComponent)(characterComponent)).IsIPCharacterUnlocked((cfg.ip_character.IPCharacterEnum)(ipId));
				}
			}
		}

		public static int GetBlessActId()
		{
			int num = 5;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return activityCenterComponent.SelectedActId;
				case 1:
					num = ((activityCenterComponent.SelectedActId > 0) ? 2 : 6);
					break;
				case 0:
					return 0;
				default:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((activityCenterComponent != null) ? 1 : 3);
					break;
				case 6:
				{
					ActivityData activityData2 = ((ActivityCenterComponent)(activityCenterComponent)).FindActivityByType((EActShowType)(3));
					if (activityData2 == null)
					{
						activityData = activityData2;
						num = 0;
					}
					else
					{
						activityData = activityData2;
						num = 4;
					}
					break;
				}
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return activityData.ActId;
				}
			}
		}

		public static int GetBlessItemId()
		{
			int num = 1;
			CActBlessInfo cActBlessInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 2:
					return ((CActBlessInfo)(cActBlessInfo)).ItemID;
				}
				cActBlessInfo = FestivalBlessContentHelper.GetBlessCfg();
				num = ((cActBlessInfo == null) ? 0 : 2);
			}
		}

		public static int GetSendBlessCost()
		{
			int num = 0;
			CActBlessInfo cActBlessInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((CActBlessInfo)(cActBlessInfo)).CostSendBlessNum;
				}
				cActBlessInfo = FestivalBlessContentHelper.GetBlessCfg();
				num = ((cActBlessInfo == null) ? 2 : 1);
			}
		}

		public static int GetLikeBlessCost()
		{
			int num = 2;
			CActBlessInfo cActBlessInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return ((CActBlessInfo)(cActBlessInfo)).CostLikeBlessNum;
				}
				cActBlessInfo = FestivalBlessContentHelper.GetBlessCfg();
				num = ((cActBlessInfo != null) ? 1 : 0);
			}
		}

		public static int GetMaxBlessTextLen()
		{
			int num = 0;
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail == null)
					{
						goto IL_00a2;
					}
					num = 2;
					break;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return 0;
				case 5:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData != null)
					{
						num = 4;
						break;
					}
					goto IL_00a2;
				case 4:
					if (activityData.Detail != null)
					{
						num = 6;
						break;
					}
					goto IL_00a2;
				default:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					num = ((activityCenterComponent == null) ? 1 : 5);
					break;
				case 2:
					{
						return ((ZoneAct3Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail)).MaxTextLen;
					}
					IL_00a2:
					num = 3;
					break;
				}
			}
		}

		private static CActBlessInfo GetBlessCfg()
		{
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
						goto __obf_state_149_default;
			__obf_state_149_3:
				if (((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail == null)
				{
					goto IL_0079;
				}
				goto __obf_state_149_0;
			__obf_state_149_2:
				activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
				if (activityData != null)
				{
					goto __obf_state_149_4;
				}
				goto IL_0079;
			__obf_state_149_4:
				if (activityData.Detail != null)
				{
					goto __obf_state_149_3;
				}
				goto IL_0079;
			__obf_state_149_default:
				activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
				if (activityCenterComponent != null)
				{
					goto __obf_state_149_2;
				}
				return null;
			__obf_state_149_0:
				{
					return ((ZoneAct3Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail)).BlessCfg;
				}
			IL_0079:
				return null;


		}

		public static void GetBlessTaskList(List<ZoneActTaskDataItemMsg> taskList)
		{
			int num = 2;
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (activityData.Detail == null)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					taskList.AddRange(((IEnumerable<ZoneActTaskDataItemMsg>)(((ZoneActClientDetailInfo)(activityData.Detail)).TaskList)).ToList());
					FestivalBlessContentHelper.SortBlessTaskList((List<ZoneActTaskDataItemMsg>)(taskList));
					return;
				}
				taskList.Clear();
				activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
				if (activityCenterComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static void SortBlessTaskList(List<ZoneActTaskDataItemMsg> taskList)
		{
			int num = 5;
			List<ZoneActTaskDataItemMsg> list = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			List<ZoneActTaskDataItemMsg> list2 = default;
			int num2 = default;
			List<ZoneActTaskDataItemMsg> list3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					list.Add(zoneActTaskDataItemMsg);
					goto IL_0060;
				case 3:
					list2.Add(zoneActTaskDataItemMsg);
					goto IL_0060;
				case 2:
					num = ((num2 >= taskList.Count) ? 6 : 7);
					break;
				case 7:
					zoneActTaskDataItemMsg = taskList[num2];
					if (zoneActTaskDataItemMsg != null)
					{
						num = 0;
						break;
					}
					goto IL_007e;
				case 8:
					if (((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).Status == 2)
					{
						num = 9;
						break;
					}
					goto IL_00d6;
				case 9:
					list3.Add(zoneActTaskDataItemMsg);
					goto IL_0060;
				case 0:
					if (((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).Status == (1))
					{
						num = 4;
						break;
					}
					goto IL_007e;
				default:
					list = new List<ZoneActTaskDataItemMsg>();
					list2 = new List<ZoneActTaskDataItemMsg>();
					list3 = new List<ZoneActTaskDataItemMsg>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0044;
				case 1:
					num2 += 1;
					goto IL_0044;
				case 6:
					{
						list.Sort(CompareBlessTaskId);
						list2.Sort(CompareBlessTaskId);
						list3.Sort(CompareBlessTaskId);
						taskList.Clear();
						taskList.AddRange(list);
						taskList.AddRange(list2);
						taskList.AddRange(list3);
						return;
					}
					IL_0044:
					num = 2;
					break;
					IL_0060:
					num = 1;
					break;
					IL_007e:
					if (zoneActTaskDataItemMsg != null)
					{
						num = 8;
						break;
					}
					goto IL_00d6;
					IL_00d6:
					num = 3;
					break;
				}
			}
		}

		private static int CompareBlessTaskId(ZoneActTaskDataItemMsg left, ZoneActTaskDataItemMsg right)
		{
			int num = ((left == null) ? 2 : 0);
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				int num6;
				int num4;
				switch (num)
				{
				default:
					num6 = ((ZoneActTaskDataItemMsg)(left)).TaskId;
					goto IL_0088;
				case 2:
					num6 = 0;
					goto IL_0088;
				case 3:
					num3 = num5;
					num = ((right != null) ? 5 : 4);
					break;
				case 5:
					num4 = ((ZoneActTaskDataItemMsg)(right)).TaskId;
					goto IL_0094;
				case 4:
					num4 = 0;
					goto IL_0094;
				case 1:
					{
						int value = num2;
						return num3.CompareTo(value);
					}
					IL_0094:
					num2 = num4;
					num = 1;
					break;
					IL_0088:
					num5 = num6;
					num = 3;
					break;
				}
			}
		}

		public static void GetMyBlessBarrageList(List<ZoneActVtuberBlessSendItem> barrageList)
		{
			int num = 6;
			ActivityData activityData = default;
			int num2 = default;
			ZoneActVtuberBlessSendItem zoneActVtuberBlessSendItem = default;
			ZoneActVtuberBlessSendInfo zoneActVtuberBlessSendInfo = default;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (activityData.Detail == null)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012e;
				case 9:
					zoneActVtuberBlessSendItem = ((RepeatedField<ZoneActVtuberBlessSendItem>)(((ZoneActVtuberBlessSendInfo)(zoneActVtuberBlessSendInfo)).ItemList))[(num2)];
					if (zoneActVtuberBlessSendItem != null)
					{
						num = 0;
						continue;
					}
					goto IL_00b4;
				case 3:
					if (((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail == null)
					{
						return;
					}
					num = 7;
					continue;
				case 8:
					if (num2 < ((RepeatedField<ZoneActVtuberBlessSendItem>)(((ZoneActVtuberBlessSendInfo)(zoneActVtuberBlessSendInfo)).ItemList)).Count)
					{
						num = 9;
						continue;
					}
					return;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012e;
				case 7:
					zoneActVtuberBlessSendInfo = ((ZoneAct3Detail)(((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail)).SendInfo;
					if (zoneActVtuberBlessSendInfo != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData == null)
					{
						return;
					}
					num = 5;
					continue;
				case 0:
					{
						barrageList.Add(zoneActVtuberBlessSendItem);
						goto IL_00b4;
					}
					IL_00b4:
					num = 4;
					continue;
					IL_012e:
					num = 8;
					continue;
				}
				barrageList.Clear();
				activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
				if (activityCenterComponent != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public static void AppendMyBlessSendItem(ZoneActVtuberBlessSendItem item)
		{
			if (item == null)
			{
				return;
			}
			int num = 4;
			ZoneActVtuberBlessSendItem zoneActVtuberBlessSendItem = default;
			int num2 = default;
			ActivityData activityData = default;
			ActivityCenterComponent activityCenterComponent = default;
			ZoneAct3Detail zoneAct3Detail = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ZoneActVtuberBlessSendItem)(zoneActVtuberBlessSendItem)).UniqueId == ((ZoneActVtuberBlessSendItem)(item)).UniqueId)
					{
						return;
					}
					goto IL_012e;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0050;
				case 9:
					if (((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail == null)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						return;
					}
					num = 3;
					break;
				case 12:
					((ZoneAct3Detail)(zoneAct3Detail)).SendInfo = (ZoneActVtuberBlessSendInfo)(new ZoneActVtuberBlessSendInfo());
					goto IL_013a;
				case 8:
					if (((ZoneActVtuberBlessSendItem)(item)).UniqueId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_012e;
				case 11:
					num = ((num2 >= ((RepeatedField<ZoneActVtuberBlessSendItem>)(((ZoneActVtuberBlessSendInfo)(((ZoneAct3Detail)(zoneAct3Detail)).SendInfo)).ItemList)).Count) ? 13 : 1);
					break;
				default:
					if (string.IsNullOrEmpty(((ZoneActVtuberBlessSendItem)(item)).Text))
					{
						return;
					}
					num = 7;
					break;
				case 10:
					if (activityData.Detail == null)
					{
						return;
					}
					num = 9;
					break;
				case 6:
					num2 += 1;
					goto IL_0050;
				case 3:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((activityCenterComponent.SelectedActId));
					if (activityData == null)
					{
						return;
					}
					num = 10;
					break;
				case 5:
					zoneAct3Detail = ((ZoneActClientDetailInfo)(activityData.Detail)).Act3Detail;
					if (((ZoneAct3Detail)(zoneAct3Detail)).SendInfo == null)
					{
						num = 12;
						break;
					}
					goto IL_013a;
				case 1:
					zoneActVtuberBlessSendItem = ((RepeatedField<ZoneActVtuberBlessSendItem>)(((ZoneActVtuberBlessSendInfo)(((ZoneAct3Detail)(zoneAct3Detail)).SendInfo)).ItemList))[(num2)];
					if (zoneActVtuberBlessSendItem != null)
					{
						num = 8;
						break;
					}
					goto IL_012e;
				case 13:
					{
						((RepeatedField<ZoneActVtuberBlessSendItem>)(((ZoneActVtuberBlessSendInfo)(((ZoneAct3Detail)(zoneAct3Detail)).SendInfo)).ItemList)).Add((ZoneActVtuberBlessSendItem)(item));
						return;
					}
					IL_013a:
					num = 0;
					break;
					IL_012e:
					num = 6;
					break;
					IL_0050:
					num = 11;
					break;
				}
			}
		}

		public static long GetItemKey(long uniqueId, int index)
		{
			if (uniqueId == 0L)
			{
				return 0 switch
				{
					_ => (long)index, 
				};
			}
			return uniqueId;
		}

		public static bool IsExpanded(long itemKey)
		{
			bool value = (byte)(0) != 0;
			expandMap.TryGetValue(itemKey, out value);
			return value;
		}

		public static void SetExpanded(long itemKey, bool expanded)
		{
			expandMap[itemKey] = expanded;
		}

		public static void ClearExpanded()
		{
			expandMap.Clear();
		}

		public unsafe static float GetOneLineHeight(TMP_Text contentText)
		{
			FaceInfo faceInfo = ((TMP_FontAsset)(((TMP_Text)(contentText)).font)).faceInfo;
			float num = ((FaceInfo*)((nint)(&faceInfo)))->pointSize;
			faceInfo = ((TMP_FontAsset)(((TMP_Text)(contentText)).font)).faceInfo;
			return ((FaceInfo*)((nint)(&faceInfo)))->lineHeight * ((TMP_Text)(contentText)).fontSize / num;
		}

		public static void ShowFold(TMP_Text contentText, string fullText, float oneLineHeight, float fullHeight, RectTransform expandBtn, Action<float> setHeight, System.Action rebuild, long itemKey)
		{
			if (fullText == null)
			{
				fullText = string.Empty;
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					setHeight(fullHeight);
					FestivalBlessContentHelper.SetExpanded((itemKey), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00da;
				case 1:
					setHeight(oneLineHeight);
					goto IL_00da;
				case 0:
					{
						rebuild();
						return;
					}
					IL_00da:
					num = 0;
					continue;
				}
				bool flag = FestivalBlessContentHelper.IsOverOneLine((fullHeight), (oneLineHeight));
				((TMP_Text)(contentText)).overflowMode = (TextOverflowModes)(ExprUtility.Xor((-2097817526), (-2097817525)));
				((TMP_Text)(contentText)).text = (string)(fullText);
				((GameObject)(((UnityEngine.Component)(expandBtn)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				num = ((!flag) ? 2 : 1);
			}
		}

		public static bool IsOverOneLine(float fullHeight, float oneLineHeight)
		{
			return fullHeight > ExprUtility.Add((oneLineHeight), (1908845755));
		}

		public static void ShowExpand(TMP_Text contentText, string fullText, float measureWidth, RectTransform expandBtn, Action<float> setHeight, System.Action rebuild)
		{
			if (fullText == null)
			{
				fullText = string.Empty;
			}
			switch (0)
			{
			}
			((GameObject)(((UnityEngine.Component)(expandBtn)).gameObject)).SetActive((((byte)(0))) != 0);
			((TMP_Text)(contentText)).overflowMode = (TextOverflowModes)(0);
			string text = fullText + "<link=\"0\"><sprite name=\"icon_content_fold\"></link>";
			((TMP_Text)(contentText)).text = (string)(text);
			setHeight(FestivalBlessContentHelper.GetTextHeight((TMP_Text)(contentText), (string)(text), (measureWidth)));
			((TMP_Text)(contentText)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			rebuild();
			((TMP_Text)(contentText)).RefreshLinkTriggersPart((1913848805));
		}

		public static float GetTextHeight(TMP_Text contentText, string text, float measureWidth)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					measureWidth = ((RectTransform)(((TMP_Text)(contentText)).rectTransform)).sizeDelta.x;
					goto IL_0052;
				default:
					if (measureWidth <= 1913848805)
					{
						num = 2;
						break;
					}
					goto IL_0052;
				case 0:
					{
						Vector4 vector = ((TMP_Text)(contentText)).margin;
						Vector4 vector2 = vector;
						vector2.y = 1913848805;
						vector2.w = 1913848805;
						((TMP_Text)(contentText)).margin = (vector2);
						try
						{
							switch (0)
							{
							default:
								((TMP_Text)(contentText)).overflowMode = (TextOverflowModes)(0);
								return ((TMP_Text)(contentText)).GetPreferredValues((string)(text), (measureWidth), (-606114301)).y;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((TMP_Text)(contentText)).margin = (vector);
								break;
							}
						}
					}
					IL_0052:
					num = 0;
					break;
				}
			}
		}
	}
}
