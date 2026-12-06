using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class HoldUpManager : IDisposable
{
	private bool _nowLevelHoldUpBegin;

	private List<ProtoData_HoldUp_task> _holdUpTaskList = new List<ProtoData_HoldUp_task>();

	public List<ProtoData_HoldUp_task> HoldUpTaskList => _holdUpTaskList;

	private HoldUpManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_HoldUp_CheckTaskAppear>(CallBack_CheckTaskAppear);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_HoldUp_CheckTaskAppear>(CallBack_CheckTaskAppear);
	}

	private void CallBack_CheckTaskAppear()
	{
		proto_HoldUp_getList();
	}

	public bool IsNowDungeonIsHoldUp()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			int iD = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.ID;
			ProtoData_BountyEvent currentBountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>().CurrentBountyEvent;
			if (currentBountyEvent != null)
			{
				GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(currentBountyEvent.wantedId);
				if (data != null && iD == data.Dungeon)
				{
					return data.TalkId != 0;
				}
			}
		}
		return false;
	}

	public bool IsNowCharacterIsHoldUp(int characterId)
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			int iD = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.ID;
			GameData_HoldUpEvent data = Singleton<DataHub>.Get().GetData<GameData_HoldUpEvent>(iD);
			if (data != null)
			{
				return data.CharacterId == characterId;
			}
		}
		return false;
	}

	public bool IsDungeonIsHoldUp(int dungeonId)
	{
		for (int i = 0; i < _holdUpTaskList.Count; i++)
		{
			if (_holdUpTaskList.get_Item(i).dungeonId == dungeonId)
			{
				return true;
			}
		}
		return false;
	}

	public ProtoData_HoldUp_task GetHoldUpTaskInfo(int dungeonId)
	{
		for (int i = 0; i < _holdUpTaskList.Count; i++)
		{
			if (_holdUpTaskList.get_Item(i).dungeonId == dungeonId)
			{
				return _holdUpTaskList.get_Item(i);
			}
		}
		return null;
	}

	public void ResetHoldUpBegin()
	{
		_nowLevelHoldUpBegin = false;
	}

	public void BeginHoldUpDialog(int in_characterId)
	{
		if (_nowLevelHoldUpBegin)
		{
			return;
		}
		_nowLevelHoldUpBegin = true;
		if (MonoSingleton<GameMain>.Valid())
		{
			Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
			if (mainCamera != null)
			{
				mainCamera.SetRenderFeatureActive("PPAfterRenderingTransparentsSketch", active: true);
			}
		}
		doHoldEnterClean();
		if (MonoSingleton<EffectMgr>.Valid())
		{
			if (MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
			{
				MonoSingleton<EffectMgr>.Get().PlayEffect(Effect_HoldUp.HoldUpEffect1, MonoSingleton<GameMain>.Get().MainCamera.transform);
			}
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModel != null)
			{
				CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(Effect_HoldUp.HoldUpEffect2, null);
				if (commonEffect != null)
				{
					commonEffect.transform.position = validCombater.BindChar.Position;
					commonEffect.transform.rotation = validCombater.BindChar.Rotation;
				}
			}
		}
		GameTimer.CreateOnce("BeginHoldUpDialog", GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_HOLD_UP_ENTER_DELAY), null, () =>
		{
			if (MonoSingleton<EffectMgr>.Valid())
			{
				MonoSingleton<EffectMgr>.Get().HideEffects();
			}
			if (MonoSingleton<GameMain>.Valid())
			{
				Camera mainCamera2 = MonoSingleton<GameMain>.Get().MainCamera;
				if (mainCamera2 != null)
				{
					mainCamera2.SetRenderFeatureActive("PPAfterRenderingTransparentsSketch", active: false);
				}
			}
			if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
			{
				int iD = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.ID;
				ProtoData_BountyEvent currentBountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>().CurrentBountyEvent;
				if (currentBountyEvent != null)
				{
					GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(currentBountyEvent.wantedId);
					if (data != null && iD == data.Dungeon)
					{
						OpenHoldUpChoosePanel(currentBountyEvent);
					}
				}
			}
		});
	}

	public void OpenHoldUpChoosePanel(ProtoData_HoldUp_task taskInfo)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_HoldUpChoose });
		Singleton<SignalManager>.Get().Find<Signal_Flush_HolyUpChoose_RefreshPanel>()?.Invoke(taskInfo);
	}

	public void OpenHoldUpChoosePanel(ProtoData_BountyEvent bountyEvent)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_HoldUpChoose });
		Singleton<SignalManager>.Get().Find<Signal_Flush_HolyUpChoose_BountyEvent>()?.Invoke(bountyEvent);
	}

	public void proto_HoldUp_getList(bool isOpenAppearPanel = true, Action success = null)
	{
		success?.Invoke();
	}

	public void proto_HoldUp_getReward(ProtoData_BountyEvent bountyEvent, int star, Action<ProtoData_Item[]> action)
	{
		string url = Proto_BountyEvent_DungeonResult.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BountyEvent_DungeonResult proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				SSReport.DungeonEnd(proto.DATA);
				List<ProtoData_Item> list = new List<ProtoData_Item>();
				if (proto.DATA.gradeAddItemList != null)
				{
					list.AddRange(proto.DATA.gradeAddItemList.ToList());
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.gradeAddItemList);
				}
				if (proto.DATA.starAddItemlist != null)
				{
					list.AddRange(proto.DATA.starAddItemlist.ToList());
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.starAddItemlist);
				}
				BountyEventModel model = Singleton<DataModelManager>.Get().GetModel<BountyEventModel>();
				if (model != null)
				{
					model.UpdateBountyEventTimes(bountyEvent, proto.DATA.postCount_1, proto.DATA.postCount_2);
					Singleton<SignalManager>.Get()?.Find<RedUpdate_BountyEvent_TimesRed>()?.Invoke();
				}
				action?.Invoke(list.ToArray());
			}
		}, bountyEvent.pos, star);
	}

	public void OpenHoldUpTaskAppearPanel(List<ProtoData_HoldUp_task> taskList)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_HoldUpTaskAppear });
		Singleton<SignalManager>.Get().Find<Signal_Flush_HoldUpTaskAppear_RefreshPanel>()?.Invoke(taskList);
	}

	private void doHoldEnterClean()
	{
		List<DCombater> campCombaters = Singleton<DCombatManager>.Get().GetCampCombaters(Camp.Blue);
		for (int i = 0; i < campCombaters.Count; i++)
		{
			if (campCombaters.get_Item(i) == null || !(campCombaters.get_Item(i).BindChar != null))
			{
				continue;
			}
			campCombaters.get_Item(i).DestroyAllEffect();
			if (campCombaters.get_Item(i).IsHoldUpCharacter)
			{
				campCombaters.get_Item(i).Find<Combat_ComboAttack>()?.Invoke(null);
				if (MonoSingleton<DCombatFramePlayer>.Valid())
				{
					MonoSingleton<DCombatFramePlayer>.Get().SetMarkTarget(campCombaters.get_Item(i));
				}
				if (campCombaters.get_Item(i).BindChar.ActiveModel != null)
				{
					campCombaters.get_Item(i).BindChar.ActiveModel.DisableModelShake = true;
				}
			}
			else if (campCombaters.get_Item(i).BindChar.ActiveModel != null)
			{
				Misc.SetLayer(campCombaters.get_Item(i).BindChar.ActiveModel.ListNodeNeedChangelayer, 31);
			}
		}
		if (MonoSingleton<EffectMgr>.Valid())
		{
			MonoSingleton<EffectMgr>.Get().ClearEffects(new string[2]
			{
				Effect_HoldUp.HoldUpEffect1,
				Effect_HoldUp.HoldUpEffect2
			});
		}
		if (MonoSingleton<WorldCameraCradle>.Valid())
		{
			MonoSingleton<WorldCameraCradle>.Get().SkipMonsterOcclusionCheck = true;
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: false);
		Singleton<DCombatEffectManager>.Get().EnableShake(value: false);
	}
}
