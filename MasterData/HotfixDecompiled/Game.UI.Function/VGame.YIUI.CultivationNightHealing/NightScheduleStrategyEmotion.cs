namespace VGame.YIUI.CultivationNightHealing
{
	public class NightScheduleStrategyEmotion : NightScheduleStrategyBase
	{
		private List<(cfg.ip_character.IPCharacterEnum, bool, bool)> CharacterIPs = new List<(cfg.ip_character.IPCharacterEnum, bool, bool)>();

		private readonly PooledUIElementCollection<Item_ScheduleList_Head_Small> HeadSmallList;

		public NightScheduleStrategyEmotion(Item_NightScheduleTopOption owner, INightScheduleDetailData data, Action<INightScheduleDetailData, RectTransform> clickNightTopOptionCallback)
			: base(owner, data, clickNightTopOptionCallback)
		{
			HeadSmallList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_ScheduleList_Head_Small>((UIBase)(owner));
		}

		public override void ResetForReuse()
		{
			((NightScheduleStrategyBase)(this)).ResetForReuse();
			CharacterIPs.Clear();
			((PooledUIElementCollection<Item_ScheduleList_Head_Small>)(HeadSmallList)).Clear();
			((UIBase)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_UIItem_PressureValue)).SetActive((((byte)(0))) != 0);
		}

		public override void UpdateEntryState()
		{
			((NightScheduleStrategyBase)(this)).UpdateEntryState();
			((NightScheduleStrategyEmotion)(this)).UpdateEmotionPressureAvatars();
		}

		private void MatchHeadSmall()
		{
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(cfg.ip_character.IPCharacterEnum, bool, bool)>)(CharacterIPs), (PooledUIElementCollection<Item_ScheduleList_Head_Small>)(HeadSmallList), (Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>)(new Action<(cfg.ip_character.IPCharacterEnum, bool, bool), Item_ScheduleList_Head_Small, int>(SetAvatarInfo)), (RectTransform)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_ComSlot_Head_SmallYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
		}

		private void SetAvatarInfo((cfg.ip_character.IPCharacterEnum, bool, bool) data, Item_ScheduleList_Head_Small cmp, int arg3)
		{
			((Item_ScheduleList_Head_Small)(cmp)).Update((cfg.ip_character.IPCharacterEnum)((int)data.Item1), ((data.Item2 ? ((byte)1) : ((byte)0))) != 0, ((data.Item3 ? ((byte)1) : ((byte)0))) != 0);
		}

		public override void UpdatePressure()
		{
			int num = 0;
			CultivationComponent cultivationComponent = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			NightScheduleEmotionData nightScheduleEmotionData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					nightScheduleEmotionData = ((CultivationScheduleComponent)(((NightScheduleStrategyBase)(this)).ScheduleComponent)).GetCurrentNightArrange() as NightScheduleEmotionData;
					if (nightScheduleEmotionData == null)
					{
						return;
					}
					break;
				case 1:
				{
					CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByStoryID((nightScheduleEmotionData.StoryCharacterID));
					nightScheduleEmotionData.ChangePressure = ((CultivationSnapshotComponent)(((CultivationComponent)(cultivationComponent)).SnapshotComp())).GetNightEmotionPressureBonus((INightScheduleDetailData)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Data), (CultivationCharacterData)(cultivationCharacterData));
					((Item_PressureValue)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_UIItem_PressureValue)).SetData((nightScheduleEmotionData.BeforePressure), (((NightScheduleEmotionData)(nightScheduleEmotionData)).AfterPressure), (nightScheduleEmotionData.MaxPressure));
					return;
				}
				}
				num = 1;
			}
		}

		private void UpdateEmotionPressureAvatars()
		{
			int num = 2;
			NightScheduleEmotionData nightScheduleEmotionData = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				default:
					nightScheduleEmotionData = ((CultivationScheduleComponent)(((NightScheduleStrategyBase)(this)).ScheduleComponent)).GetCurrentNightArrange() as NightScheduleEmotionData;
					CharacterIPs.Clear();
					((UIBase)(((Item_NightScheduleTopOptionBase)(((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).Owner)).u_UIItem_PressureValue)).SetActive((((nightScheduleEmotionData != null) ? ((byte)1) : ((byte)0))) != 0);
					if (nightScheduleEmotionData != null)
					{
						num = 5;
						break;
					}
					goto IL_0084;
				case 1:
					Log.Error((string)(ZString.Format((string)("[CultivationNightHealing][Emotion] 情感安排角色不在队伍内，无法显示头像，文戏角色 ID：{0}"), (nightScheduleEmotionData.StoryCharacterID))));
					goto IL_0101;
				case 0:
					CharacterIPs.Add((cultivationCharacterData.IP, (byte)(0) != 0, (byte)(0) != 0));
					goto IL_0101;
				case 3:
					((ScheduleStrategyAbstract<Item_NightScheduleTopOption, INightScheduleDetailData, ENightScheduleType>)(this)).UpdatePressure();
					goto IL_0084;
				case 5:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetCharacterByStoryID((nightScheduleEmotionData.StoryCharacterID));
					num = ((cultivationCharacterData != null) ? 0 : 1);
					break;
				case 4:
					{
						((NightScheduleStrategyEmotion)(this)).MatchHeadSmall();
						return;
					}
					IL_0084:
					num = 4;
					break;
					IL_0101:
					num = 3;
					break;
				}
			}
		}
	}
}
