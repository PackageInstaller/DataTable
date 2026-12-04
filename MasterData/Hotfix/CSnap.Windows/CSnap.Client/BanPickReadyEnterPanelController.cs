using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BanPickReadyEnterPanelController : APanelController
{
	private MonoBanPickReadyEnterPanelController monoData;

	private Dictionary<int, LobbyMemberGObjInfo> roleModelDict;

	private static readonly int[] PosIndexDefine = new int[5] { 2, 1, 3, 0, 4 };

	protected override void OnClose()
	{
		monoData.listPlayerInfo.Clear();
		if (roleModelDict == null)
		{
			return;
		}
		foreach (LobbyMemberGObjInfo value in roleModelDict.Values)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(value);
		}
		roleModelDict.Clear();
		CollectionPool<Dictionary<int, LobbyMemberGObjInfo>, KeyValuePair<int, LobbyMemberGObjInfo>>.Release(roleModelDict);
		roleModelDict = null;
	}

	protected override void OnShow()
	{
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBanPickFinalPhaseCameraData(), isTween: false, 0f);
		roleModelDict = CollectionPool<Dictionary<int, LobbyMemberGObjInfo>, KeyValuePair<int, LobbyMemberGObjInfo>>.Get();
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		int finalPlayerCount = model.GetFinalPlayerCount();
		for (int i = 0; i < 5; i++)
		{
			monoData.listPlayerInfo.AddListItem();
			CanvasGroup component = monoData.listPlayerInfo.GetItemByIndex(i).GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}
		for (int j = 0; j < finalPlayerCount; j++)
		{
			int num = PosIndexDefine[j];
			GameObject itemByIndex = monoData.listPlayerInfo.GetItemByIndex(num);
			CanvasGroup component2 = itemByIndex.GetComponent<CanvasGroup>();
			if (component2 != null)
			{
				component2.alpha = 1f;
			}
			BanPickReadyEnterPlayerInfo playerInfo = model.GetFinalPlayerInfo(j);
			UITextMeshPro component3 = itemByIndex.transform.Find("Root/#txt_PlayerName").GetComponent<UITextMeshPro>();
			UITextMeshPro component4 = itemByIndex.transform.Find("Root/#txt_RoleName").GetComponent<UITextMeshPro>();
			UITextMeshPro component5 = itemByIndex.transform.Find("Root/#txt_SkinName").GetComponent<UITextMeshPro>();
			component3.SetText(UIUtils.ClientDisplayUserName(playerInfo.userInfo.UserName));
			component3.color = ((roleId == playerInfo.userInfo.UserId) ? ModelBanPick.SelfColor : ModelBanPick.DefaultColor);
			int cfgId = playerInfo.troopInfo.CfgId;
			int id = playerInfo.troopInfo.RoleSkin.Id;
			int id2 = playerInfo.troopInfo.WeaponSkin.Id;
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(id);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(cfgId);
			bool flag = roleBaseConfig.InitialSkin == id;
			component4.SetTBText(roleBaseConfig.Name);
			if (flag)
			{
				component5.SetText("");
			}
			else
			{
				component5.SetTBText(roleSkin?.Name);
			}
			FormationCamera banPickFinalPhaseCharacterPosData = TbFormationCamera.Instance.GetBanPickFinalPhaseCharacterPosData(num);
			LobbyMemberGObjInfo value = MonoSingleton<LobbyFactory>.Instance.PopRoleWithWeaponGobjAsync(cfgId, banPickFinalPhaseCharacterPosData.ToPosition(), banPickFinalPhaseCharacterPosData.ToLocalEuler(), banPickFinalPhaseCharacterPosData.ToLocalScale(), id, playerInfo.troopInfo.RoleSkin.IsBreaking, id2, 0, (LobbyMemberGObjInfo info) =>
			{
				OnRoleModelLoaded(info);
				MonoSingleton<LobbyFactory>.Instance.PopRoleAD(info, new Dictionary<int, int>(playerInfo.troopInfo.AvatarDecorationWear));
				if (info.IsWeaponLoaded())
				{
					MonoSingleton<LobbyFactory>.Instance.RefreshWeaponSkinVariant(info.weapon_1, ModelFacade4All.GetModel<ModelSkin>().WeaponSkinShow2WeaponSkinData(playerInfo.troopInfo.WeaponSkin));
				}
			}, loadRoleSubpackage: false);
			roleModelDict.Add(j, value);
			int key = roleSkin?.AvatarId ?? roleBaseConfig.AvatarId;
			_ = PbConfigManager.GetTables().TbRoleAvatar.Get(key).MatchCardBlack;
			LobbyScenePrefabComponent scenePrefab = ModelFacade4Lobby.GetModel<ModelLobby>().GetScenePrefab(E_LobbyScene_Type.BanPickReadyEnter);
			bool isPVE = model.GetIsPVE();
			(scenePrefab as LobbyScenePrefabComponent_BanPickReadyEnter)?.ChangeMode(isPVE);
		}
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.MatchRoom_BP);
	}

	private void OnRoleModelLoaded(LobbyMemberGObjInfo obj)
	{
		if (obj.IsRoleLoaded())
		{
			obj.role.animatorState.SetRandomIdleStatus(isRandom: false);
			PlanarShadowController fakeShadow = obj.role.fakeShadow;
			if (fakeShadow != null)
			{
				fakeShadow.transform.localScale = new Vector3(7f, 2f, 3.5f);
				fakeShadow.m_RadiusScale = 1.35f;
				fakeShadow.m_EnlightScale = 0.3f;
				fakeShadow.m_CustomLight.rotation = Quaternion.Euler(-195f, 0f, 180f);
			}
		}
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBanPickReadyEnterPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
