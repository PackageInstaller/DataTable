using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleResultThreePlayerInfoPanelController : APanelController
{
	private MonoBattleResultThreePlayerInfoPanelController monoData;

	private ModelBattleSettle _modelBattleSettle;

	private const int MaxPlayerNum = 3;

	private int[] PlayerOrder = new int[3] { 1, 0, 2 };

	private int[] PlayerModelOrder = new int[3] { 31, 32, 33 };

	private BattleResultSimplePlayerInfoItem[] m_playerInfoArr;

	private List<LobbyMemberGObjInfo> modelList = new List<LobbyMemberGObjInfo>();

	protected override void OnInit()
	{
		base.OnInit();
		InitView();
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
		_modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
		RefreshView(_modelBattleSettle.CurBattleData);
	}

	protected override void OnHide()
	{
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
		ClearModel();
	}

	private void InitView()
	{
		m_playerInfoArr = new BattleResultSimplePlayerInfoItem[3];
		monoData.listRole.IdleAll();
		for (int i = 0; i < 3; i++)
		{
			BattleResultSimplePlayerInfoItem componentInChildren = monoData.listRole.AddListItem().GetComponentInChildren<BattleResultSimplePlayerInfoItem>();
			if (componentInChildren != null)
			{
				m_playerInfoArr[i] = componentInChildren;
			}
			else
			{
				Debug.LogError("[BattleResultThreePlayerInfoPanelController] BattleResultSimplePlayerInfoItem missing !");
			}
		}
	}

	private void RefreshView(BattleSettleData settleData)
	{
		bool isPve = GameModeUtils.IsPVEMode(_modelBattleSettle.CurGameMode);
		eLightMode eLightMode2 = eLightMode.Lobby;
		eLightMode2 = ((_modelBattleSettle.CurBattleData.battleResult != eBattleResult.Victory) ? eLightMode.BattleSettle_Complete : eLightMode.BattleSettle_Victory);
		Signals.Get<SceneLightChange>().Dispatch(eLightMode2);
		if (settleData.userDatas == null)
		{
			return;
		}
		int num = 1;
		for (int i = 0; i < settleData.userDatas.Count; i++)
		{
			BattleUserData battleUserData = settleData.userDatas.get_Item(i);
			TroopMemberInfo troopMemberInfo = null;
			for (int j = 0; j < battleUserData.roles.Length; j++)
			{
				if (battleUserData.roles[j].id == battleUserData.mainRoleId)
				{
					troopMemberInfo = battleUserData.roles[j];
				}
			}
			int num2;
			if (battleUserData.isOwner)
			{
				num2 = PlayerOrder[0];
			}
			else
			{
				num2 = PlayerOrder[num];
				num++;
			}
			UIUtils.SetActive(m_playerInfoArr[i].gameObject, flag: true);
			m_playerInfoArr[num2].SetData(battleUserData, isPve);
			CreateModel(battleUserData.mainRoleId, troopMemberInfo.skinId, troopMemberInfo.isBroken, troopMemberInfo.weaponSkinId_1, troopMemberInfo.weaponSkinId_2, troopMemberInfo.weaponData, num2, troopMemberInfo.avatar);
		}
		if (settleData.userDatas.Count < 3)
		{
			for (int k = num; k < 3; k++)
			{
				int num3 = PlayerOrder[k];
				m_playerInfoArr[num3].ClearData();
			}
		}
	}

	private void CreateModel(int roleId, int skinId, bool isBroken, int weaponSkinId_1, int weaponSkinId_2, WeaponSkinData weaponSkin, int index, Dictionary<int, int> avatar)
	{
		if (roleId == 0)
		{
			return;
		}
		LobbyMemberGObjInfo lobbyMemberGObjInfo = MonoSingleton<LobbyFactory>.Instance.PopRoleWithWeaponGobj(roleId, Vector3.zero, Vector3.zero, Vector3.one, skinId, isBroken, weaponSkinId_1, weaponSkinId_2);
		MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(lobbyMemberGObjInfo.weapon_1, weaponSkin);
		MonoSingleton<LobbyFactory>.Instance.PopRoleAD(lobbyMemberGObjInfo, avatar);
		lobbyMemberGObjInfo.role.animatorState.SetRandomIdleStatus(isRandom: false);
		if (lobbyMemberGObjInfo.role.gObj == null)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(lobbyMemberGObjInfo);
			return;
		}
		lobbyMemberGObjInfo.role.gObj.SetActive(value: true);
		Transform transform = lobbyMemberGObjInfo.role.gObj.transform;
		transform.localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
		int key = PlayerModelOrder[index];
		FormationCamera formationCamera = PbConfigManager.GetTables().TbFormationCamera.Get(key);
		if (formationCamera != null)
		{
			transform.localPosition = new Vector3(formationCamera.Position[0], formationCamera.Position[1], formationCamera.Position[2]);
			transform.localScale = new Vector3(formationCamera.Scale[0], formationCamera.Scale[1], formationCamera.Scale[2]);
		}
		modelList.Add(lobbyMemberGObjInfo);
	}

	private void ClearModel()
	{
		for (int i = 0; i < modelList.Count; i++)
		{
			LobbyMemberGObjInfo info = modelList.get_Item(i);
			MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(info);
		}
		modelList.Clear();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultThreePlayerInfoPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
