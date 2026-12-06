using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Growup : UIController<GrowupModel>
{
	private int _defaultId = 1;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SwitchBuddy>(CallBack_RefreshModel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__BuddyAwaken>(CallBack_RefreshBuddyList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__BuddyUpgrade>(CallBack_RefreshBuddyList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_SetSortType>(CallBack_SetBuddyListSortType);
		Singleton<SignalManager>.Get().Subscribe<Signal_Like_Upgrade>(CallBack_RefreshAttr);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SwitchBuddy>(CallBack_RefreshModel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__BuddyAwaken>(CallBack_RefreshBuddyList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__BuddyUpgrade>(CallBack_RefreshBuddyList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_SetSortType>(CallBack_SetBuddyListSortType);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Like_Upgrade>(CallBack_RefreshAttr);
	}

	public void RP_InitModel(int initId)
	{
		Model.Current = initId;
	}

	public void RP_RequestData()
	{
		Model.UpdateListData();
		FlushData_InitModel();
	}

	public void RP_Reset()
	{
		Model.Reset();
	}

	public void RP_PlayStageAction()
	{
		GrowupModel bindModel = GetBindModel();
		GameData_CharacterPlayer buddyData = bindModel.GetBuddyData(bindModel.Current);
		if (buddyData != null)
		{
			GameData_Model defaultModelOfBuddy = DataMisc.GetDefaultModelOfBuddy(buddyData.ID);
			if (defaultModelOfBuddy != null && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyData.ID) != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_PlayStageAction>()?.Invoke(defaultModelOfBuddy.growupAction);
			}
		}
	}

	public void RP_OpenLike()
	{
		Singleton<DataModelManager>.Get().GetModel<LikeModel>().CurrentBuddy = Model.CurrentBuddy;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Like });
	}

	private void FlushData_InitModel()
	{
		GameData_Model gameData_Model = null;
		AnimDir dir = AnimDir.R2L;
		string s = "0";
		GameData_CharacterPlayer buddyData = Model.GetBuddyData(Model.Current);
		_defaultId = Model.Current;
		if (buddyData != null)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(buddyData.weapon);
			GameData_Equip data2 = Singleton<DataHub>.Get().GetData<GameData_Equip>(buddyData.weapon);
			bool own = false;
			Buddy buddy = Model.GetOptionBuddy(buddyData.ID);
			if (buddy == null)
			{
				buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyData.ID);
			}
			if (buddy != null && !buddy.IsVirtual)
			{
				own = true;
			}
			if (buddy != null)
			{
				gameData_Model = ((buddy.Avatar?.ModelData == null) ? DataMisc.GetDefaultModelOfBuddy(buddy.ID) : buddy.Avatar.ModelData);
				GameData_Character data3 = buddy.BindChar.Data;
				_ = data3.attackType;
				s = data3.element_type;
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_InitModel>()?.Invoke(gameData_Model, data, data2, dir, own, unlock: true);
				FlushData_RefreshTitle(data3, buddyData, dir);
			}
			else
			{
				gameData_Model = DataMisc.GetDefaultModelOfBuddy(buddyData.ID);
				GameData_Character data4 = Singleton<DataHub>.Get().GetData<GameData_Character>(buddyData.ID);
				_ = data4.attackType;
				s = data4.element_type;
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_InitModel>()?.Invoke(gameData_Model, data, data2, dir, own, unlock: false);
				FlushData_RefreshTitle(data4, buddyData, dir);
			}
			Singleton<SignalManager>.Get().Find<Signal_UI__RefreshBuddy>()?.Invoke(buddyData, dir);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshAwaken>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_InitTrait>()?.Invoke(int.Parse(s));
	}

	private void CallBack_RefreshModel(GameData_CharacterPlayer buddyData)
	{
		if (Model.Ori == Model.Current)
		{
			return;
		}
		GameData_Model gameData_Model = null;
		AnimDir dir = AnimDir.R2L;
		string s = "0";
		int buddyIndex = Model.GetBuddyIndex(Model.Ori);
		int buddyIndex2 = Model.GetBuddyIndex(Model.Current);
		_defaultId = Model.Current;
		if (buddyIndex > 0)
		{
			dir = ((buddyIndex >= buddyIndex2) ? AnimDir.L2R : AnimDir.R2L);
		}
		if (buddyData != null)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(buddyData.weapon);
			GameData_Equip data2 = Singleton<DataHub>.Get().GetData<GameData_Equip>(buddyData.weapon);
			bool own = false;
			Buddy buddy = Model.GetOptionBuddy(buddyData.ID);
			if (buddy == null)
			{
				buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyData.ID);
			}
			if (buddy != null && !buddy.IsVirtual)
			{
				own = true;
			}
			if (buddy != null)
			{
				gameData_Model = ((buddy.Avatar?.ModelData == null) ? DataMisc.GetDefaultModelOfBuddy(buddy.ID) : buddy.Avatar.ModelData);
				GameData_Character data3 = buddy.BindChar.Data;
				_ = data3.attackType;
				s = data3.element_type;
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshModel>()?.Invoke(gameData_Model, data, data2, dir, own, unlock: true);
				FlushData_RefreshTitle(data3, buddyData, dir);
			}
			else
			{
				gameData_Model = DataMisc.GetDefaultModelOfBuddy(buddyData.ID);
				GameData_Character data4 = Singleton<DataHub>.Get().GetData<GameData_Character>(buddyData.ID);
				_ = data4.attackType;
				s = data4.element_type;
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshModel>()?.Invoke(gameData_Model, data, data2, dir, own, unlock: false);
				FlushData_RefreshTitle(data4, buddyData, dir);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshAwaken>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_UI__RefreshBuddy>()?.Invoke(buddyData, dir);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_InitTrait>()?.Invoke(int.Parse(s));
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().MemoryLess4G)
		{
			MonoSingleton<VGMain>.Get().Purge(unloadUnusedResources: true, null);
		}
	}

	private void CallBack_SetBuddyListSortType(SortType sortType, SortOrder order)
	{
		GetBindModel().SetSortType(sortType, order);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
	}

	private void CallBack_RefreshBuddyList(Buddy buddy)
	{
		Model.UpdateListData();
		Model.SortData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
	}

	private void CallBack_RefreshAttr(Buddy buddy)
	{
		if (Model.CurrentBuddy != null && Model.CurrentBuddy == buddy)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageCharacter_RefreshAttr>()?.Invoke();
		}
	}

	private void FlushData_RefreshTitle(GameData_Character charData, GameData_CharacterPlayer buddyData, AnimDir dir)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshTitle>()?.Invoke();
	}

	public (int, Buddy) GetCurrentBuddy()
	{
		Buddy buddy = Model.GetOptionBuddy(_defaultId);
		if (buddy == null)
		{
			buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_defaultId);
		}
		return (_defaultId, buddy);
	}

	public bool IsBuddyOwned(int buddyId)
	{
		return Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId) != null;
	}

	public void RP_Proto__breakBuddylv(int in_buddyId)
	{
		if (in_buddyId < 0)
		{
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
								break;
							}
						}
					}
				}
				cacheNowBuddyData(in_beforeUpgrade: false);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_buddyId);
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
								break;
							}
						}
					}
				}
				cacheNowBuddyData(in_beforeUpgrade: false);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_buddyId, in_itemUsed);
	}

	private void cacheNowBuddyData(bool in_beforeUpgrade)
	{
		GrowupModel bindModel = GetBindModel();
		if (bindModel.CurrentBuddy == null || bindModel.CurrentBuddy.BindChar == null || bindModel.CurrentBuddy.BindChar.Data == null)
		{
			return;
		}
		Buddy currentBuddy = bindModel.CurrentBuddy;
		bindModel.BuddyUpgradeDataCache.BuddyId = currentBuddy.ID;
		bindModel.BuddyUpgradeDataCache.CharName = currentBuddy.BindChar.Data.name;
		CharacterAttribute attributes = currentBuddy.BindChar.GetAttributes(currentBuddy.Level, currentBuddy.Awaken, currentBuddy.LevelBreak);
		if (in_beforeUpgrade)
		{
			bindModel.BuddyUpgradeDataCache.LvBefore = currentBuddy.Level;
			bindModel.BuddyUpgradeDataCache.LvEdgeBefore = DataMisc.GetBuddyLvEdge(currentBuddy.ID, currentBuddy.LevelBreak);
			bindModel.BuddyUpgradeDataCache.AwakenBefore = currentBuddy.Awaken;
			bindModel.BuddyUpgradeDataCache.AddAttrListBefore(attributes);
			return;
		}
		bindModel.BuddyUpgradeDataCache.LvAfter = currentBuddy.Level;
		bindModel.BuddyUpgradeDataCache.LvEdgeAfter = DataMisc.GetBuddyLvEdge(currentBuddy.ID, currentBuddy.LevelBreak);
		bindModel.BuddyUpgradeDataCache.AwakenAfter = currentBuddy.Awaken;
		bindModel.BuddyUpgradeDataCache.AddAttrListAfter(attributes);
		if (bindModel.BuddyUpgradeDataCache.LvBefore != bindModel.BuddyUpgradeDataCache.LvAfter || bindModel.BuddyUpgradeDataCache.LvEdgeBefore != bindModel.BuddyUpgradeDataCache.LvEdgeAfter)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CharacterUpgradeResult });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character__upgradeData>()?.Invoke(bindModel.BuddyUpgradeDataCache);
		}
	}
}
