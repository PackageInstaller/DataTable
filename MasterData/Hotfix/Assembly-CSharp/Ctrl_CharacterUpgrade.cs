using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

public class Ctrl_CharacterUpgrade : UIController<EmptyModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel.CurrentBuddy != null && !(growupModel.CurrentBuddy.BindChar == null) && growupModel.CurrentBuddy.BindChar.Data != null)
		{
			InitArrow(growupModel.CurrentBuddy.ID);
			Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterUpgrade_InitPanel>()?.Invoke(growupModel.CurrentBuddy);
		}
	}

	public void RP_Proto__upgradeBuddylv(int in_buddyId, List<VecLongInt> in_itemUsed)
	{
		if (in_buddyId < 0 || in_itemUsed == null || in_itemUsed.Count == 0)
		{
			return;
		}
		cacheNowBuddyData(in_beforeUpgrade: true);
		string url = Proto_characterLvUp.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_characterLvUp proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Buddy__UseLevelUpgrade>()?.Invoke(in_buddyId);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
				{
					Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
					if (collection != null)
					{
						for (int i = 0; i < collection.Length; i++)
						{
							if (collection[i] != null && collection[i].ID == in_buddyId)
							{
								collection[i].Level = proto.DATA.level;
								collection[i].Exp = proto.DATA.exp;
								Singleton<RedManager>.Get().UpdateAllCharacterUpgradeLevelRed();
								Singleton<RedManager>.Get().UpdateAllCharacterTalentRed();
								Singleton<SignalManager>.Get().Find<RedUpdate_Character_TalentRed>()?.Invoke();
								Singleton<SignalManager>.Get().Find<RedUpdate_Character_LevelUpRed>()?.Invoke();
								Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterUpgrade_InitPanel>()?.Invoke(collection[i]);
								break;
							}
						}
					}
				}
				GLMisc.PlayCharacterVoice(in_buddyId, CharacterVoiceType.GrowUpLevelUp);
				GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
				if (growupModel.CurrentBuddy != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Player__BuddyUpgrade>()?.Invoke(growupModel.CurrentBuddy);
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshTitle>()?.Invoke();
				cacheNowBuddyData(in_beforeUpgrade: false);
				SSReport.CharacterUpgrade(growupModel.BuddyUpgradeDataCache.BuddyId, growupModel.BuddyUpgradeDataCache.CharName, growupModel.BuddyUpgradeDataCache.LvBefore, growupModel.BuddyUpgradeDataCache.LvAfter, proto.DATA.useItemList);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_buddyId, in_itemUsed);
	}

	public void RP_Proto__breakBuddylv(int in_buddyId)
	{
		if (in_buddyId < 0)
		{
			return;
		}
		Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(in_buddyId);
		if (buddy == null)
		{
			return;
		}
		GameData_CharacterLevelBreak characterLvBreak = DataMisc.GetCharacterLvBreak(in_buddyId, buddy.LevelBreak);
		if (Singleton<PlayerManager>.Get().Master.Level < characterLvBreak.playerLevel)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Break_PlayerLevel"), characterLvBreak.playerLevel));
			return;
		}
		cacheNowBuddyData(in_beforeUpgrade: true);
		string url = Proto_characterLvBreak.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_characterLvBreak proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
				{
					Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
					if (collection != null)
					{
						for (int i = 0; i < collection.Length; i++)
						{
							if (collection[i] != null && collection[i].ID == in_buddyId)
							{
								collection[i].LevelBreak = proto.DATA.levelBreak;
								collection[i].Level = proto.DATA.level;
								collection[i].Exp = proto.DATA.exp;
								Singleton<RedManager>.Get().UpdateAllCharacterUpgradeLevelRed();
								Singleton<SignalManager>.Get().Find<RedUpdate_Character_LevelUpRed>()?.Invoke();
								Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterUpgrade_InitPanel>()?.Invoke(collection[i]);
								break;
							}
						}
					}
				}
				GLMisc.PlayCharacterVoice(in_buddyId, CharacterVoiceType.GrowUpLevelBreak);
				GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
				if (growupModel.CurrentBuddy != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Player__BuddyUpgrade>()?.Invoke(growupModel.CurrentBuddy);
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshTitle>()?.Invoke();
				cacheNowBuddyData(in_beforeUpgrade: false);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_buddyId);
	}

	private void cacheNowBuddyData(bool in_beforeUpgrade)
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel.CurrentBuddy == null || growupModel.CurrentBuddy.BindChar == null || growupModel.CurrentBuddy.BindChar.Data == null)
		{
			return;
		}
		Buddy currentBuddy = growupModel.CurrentBuddy;
		growupModel.BuddyUpgradeDataCache.BuddyId = currentBuddy.ID;
		growupModel.BuddyUpgradeDataCache.CharName = currentBuddy.BindChar.Data.name;
		CharacterAttribute attributes = currentBuddy.BindChar.GetAttributes(currentBuddy.Level, currentBuddy.Awaken, currentBuddy.LevelBreak);
		if (in_beforeUpgrade)
		{
			growupModel.BuddyUpgradeDataCache.LvBefore = currentBuddy.Level;
			growupModel.BuddyUpgradeDataCache.LvEdgeBefore = DataMisc.GetBuddyLvEdge(currentBuddy.ID, currentBuddy.LevelBreak);
			growupModel.BuddyUpgradeDataCache.AwakenBefore = currentBuddy.Awaken;
			growupModel.BuddyUpgradeDataCache.AddAttrListBefore(attributes);
			return;
		}
		growupModel.BuddyUpgradeDataCache.LvAfter = currentBuddy.Level;
		growupModel.BuddyUpgradeDataCache.LvEdgeAfter = DataMisc.GetBuddyLvEdge(currentBuddy.ID, currentBuddy.LevelBreak);
		growupModel.BuddyUpgradeDataCache.AwakenAfter = currentBuddy.Awaken;
		growupModel.BuddyUpgradeDataCache.AddAttrListAfter(attributes);
		if (growupModel.BuddyUpgradeDataCache.LvAfter != growupModel.BuddyUpgradeDataCache.LvBefore)
		{
			int lvBefore = growupModel.BuddyUpgradeDataCache.LvBefore;
			int lvAfter = growupModel.BuddyUpgradeDataCache.LvAfter;
			List<VecInt2> attrListBefore = growupModel.BuddyUpgradeDataCache.AttrListBefore;
			List<VecInt2> attrListAfter = growupModel.BuddyUpgradeDataCache.AttrListAfter;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
			Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_RefreshPanel>()?.Invoke(GLMisc.StringText("UI_CoreText26"), GLMisc.StringText("UI_CoreText25"), lvBefore, lvAfter, attrListBefore, attrListAfter);
		}
		else if (growupModel.BuddyUpgradeDataCache.LvEdgeBefore != growupModel.BuddyUpgradeDataCache.LvEdgeAfter)
		{
			int lvEdgeBefore = growupModel.BuddyUpgradeDataCache.LvEdgeBefore;
			int lvEdgeAfter = growupModel.BuddyUpgradeDataCache.LvEdgeAfter;
			List<VecInt2> attrListBefore2 = growupModel.BuddyUpgradeDataCache.AttrListBefore;
			List<VecInt2> attrListAfter2 = growupModel.BuddyUpgradeDataCache.AttrListAfter;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
			Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_RefreshPanel>()?.Invoke(GLMisc.StringText("UI_CoreText24"), GLMisc.StringText("UI_CoreText4"), lvEdgeBefore, lvEdgeAfter, attrListBefore2, attrListAfter2);
		}
	}

	public void InitArrow(int currentModel)
	{
		List<GameData_CharacterPlayer> buddyList = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>().GetBuddyList(isHave: true);
		int num = 0;
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == currentModel)
			{
				num = i;
				break;
			}
		}
		if (num == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshUpgradeArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshUpgradeArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshUpgradeArrow>()?.Invoke(0);
		}
	}

	public void RP_SwitchBuddy(int dir)
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		int current = growupModel.Current;
		List<GameData_CharacterPlayer> buddyList = growupModel.GetBuddyList(isHave: true);
		int num = 0;
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == current)
			{
				num = i;
				break;
			}
		}
		num += dir;
		if (num == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshUpgradeArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshUpgradeArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshUpgradeArrow>()?.Invoke(0);
		}
		if (num < 0)
		{
			num = buddyList.Count - 1;
		}
		else if (num >= buddyList.Count)
		{
			num = 0;
		}
		growupModel.SwitchBuddy(buddyList.get_Item(num).ID);
		if (growupModel.CurrentBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(growupModel.CurrentBuddy.Data);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterUpgrade_InitPanel>()?.Invoke(growupModel.CurrentBuddy);
		}
	}
}
