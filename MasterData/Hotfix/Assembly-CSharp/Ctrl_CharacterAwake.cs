using System;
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

public class Ctrl_CharacterAwake : UIController<CharacterAwakeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAwaken_SelectAwakenFlower>(CallBack_SelectAwakenFlower);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterAwaken_SelectAwakenNode>(CallBack_RefreshBottomPanel);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAwaken_SelectAwakenFlower>(CallBack_SelectAwakenFlower);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterAwaken_SelectAwakenNode>(CallBack_RefreshBottomPanel);
	}

	public void RequestData()
	{
		FlushData_UpdateStageLevel();
		FlushData_RefreshBaseInfo();
		FlushData_RefreshArrow();
		FlushData_RefreshAwakenNode();
		FlushData_RefreshAwakenFlower(waitAnim: true);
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
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(0);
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
			FlushData_UpdateStageLevel();
			FlushData_RefreshBaseInfo();
			FlushData_RefreshArrow();
			FlushData_RefreshAwakenNode(waitAnim: false);
			FlushData_RefreshAwakenFlower();
			FlushData_HideBottomPanel();
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(growupModel.CurrentBuddy.Data);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
		}
	}

	private void CallBack_SelectAwakenFlower(int index)
	{
		if (Model.SelectStageLevel != index)
		{
			Model.UpdateStageLevel(index);
			FlushData_RefreshAwakenNode(waitAnim: false);
			FlushData_RefreshAwakenFlower();
		}
	}

	private void CallBack_RefreshBottomPanel(GameData_CharacterAwaken characterAwaken)
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_ShowBottomPanel>()?.Invoke(show: true, currentBuddy, characterAwaken);
		}
	}

	private void FlushData_UpdateStageLevel()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null)
		{
			GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(currentBuddy.ID, currentBuddy.Awaken + 1);
			if (awakenData != null)
			{
				Model.UpdateStageLevel(awakenData.showlevel);
			}
		}
	}

	private void FlushData_HideBottomPanel()
	{
		Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_ShowBottomPanel>()?.Invoke(show: false, null, null);
	}

	private void FlushData_RefreshArrow()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		List<GameData_CharacterPlayer> buddyList = growupModel.GetBuddyList(isHave: true);
		int num = 0;
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == growupModel.CurrentBuddy.ID)
			{
				num = i;
				break;
			}
		}
		if (buddyList.Count == 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(-2);
		}
		else if (num == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(0);
		}
	}

	private void FlushData_RefreshAwakenFlower(bool waitAnim = false)
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null && !(currentBuddy.BindChar == null) && currentBuddy.BindChar.Data != null)
		{
			bool showRed = Singleton<RedManager>.Get().CheckCharacterCanAwaken(currentBuddy.ID);
			GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(currentBuddy.ID, currentBuddy.Awaken + 1);
			if (awakenData == null)
			{
				Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_RefreshFlower>()?.Invoke(currentBuddy.AwakenStageLv, Model.SelectStageLevel, showRed, waitAnim);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_RefreshFlower>()?.Invoke(awakenData.showlevel, Model.SelectStageLevel, showRed, waitAnim);
			}
		}
	}

	private void FlushData_RefreshAwakenNode(bool waitAnim = true)
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null && !(currentBuddy.BindChar == null) && currentBuddy.BindChar.Data != null)
		{
			List<GameData_CharacterAwaken> characterAwakenStageDataListByStageLv = DataMisc.GetCharacterAwakenStageDataListByStageLv(currentBuddy.ID, Model.SelectStageLevel);
			bool showRed = Singleton<RedManager>.Get().CheckCharacterCanAwaken(currentBuddy.ID);
			Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_RefreshAwakenNode>()?.Invoke(characterAwakenStageDataListByStageLv, currentBuddy.Awaken, showRed, waitAnim);
		}
	}

	private void FlushData_RefreshBaseInfo()
	{
		if (Model.CurrentBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_RefreshBaseInfo>()?.Invoke(Model.CurrentBuddy);
		}
	}

	private void FlushData_RefreshBottomPanel()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null)
		{
			GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(currentBuddy.ID, currentBuddy.Awaken);
			if (awakenData != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_UIPop_CharacterAwaken_ShowBottomPanel>()?.Invoke(show: true, currentBuddy, awakenData);
			}
		}
	}

	public void RP_Proto__buddyAwaken(Action success = null)
	{
		Buddy buddy = Model.CurrentBuddy;
		if (buddy == null)
		{
			return;
		}
		int in_buddyId = buddy.ID;
		string url = Proto_Character__awaken.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Character__awaken proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
				{
					Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
					if (collection != null)
					{
						foreach (Buddy buddy2 in collection)
						{
							if (buddy2 != null && buddy2.ID == in_buddyId && buddy2.BindChar != null)
							{
								buddy2.UpdateAwakenLevel(proto.DATA.awaken + 1);
								Singleton<RedManager>.Get().UpdateCharacterAwakenRed(buddy2);
								Singleton<SignalManager>.Get().Find<RedUpdate_Character_AwakenRed>()?.Invoke();
								_ = DataMisc.GetAwakenData(buddy2.ID, buddy2.Awaken).stageType;
								_ = 1;
								SSReport.CharacterAwake(buddy2.ID, buddy2.BindChar.Name, proto.DATA.awaken, proto.DATA.awaken + 1, proto.DATA.useItemList);
								break;
							}
						}
					}
				}
				success?.Invoke();
				GLMisc.PlayCharacterVoice(in_buddyId, CharacterVoiceType.GrowUpAwake);
				Singleton<SignalManager>.Get().Find<Signal_Player__BuddyAwaken>()?.Invoke(buddy);
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshAwaken>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_buddyId);
	}

	public void RP_SelectNextAwakenNode()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy == null)
		{
			return;
		}
		GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(currentBuddy.ID, currentBuddy.Awaken + 1);
		if (awakenData == null)
		{
			FlushData_RefreshBottomPanel();
			FlushData_RefreshAwakenFlower();
			FlushData_RefreshAwakenNode();
			return;
		}
		if (awakenData.showlevel != Model.SelectStageLevel)
		{
			Model.UpdateStageLevel(awakenData.showlevel);
		}
		FlushData_RefreshAwakenFlower();
		FlushData_RefreshAwakenNode();
		CallBack_RefreshBottomPanel(awakenData);
	}

	public void RP_ShowAwakenView()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AwakenDetail });
			Singleton<SignalManager>.Get().Find<Signal_UIPop_UIPop_AwakenDetail_InitPanel>()?.Invoke(currentBuddy);
		}
	}
}
