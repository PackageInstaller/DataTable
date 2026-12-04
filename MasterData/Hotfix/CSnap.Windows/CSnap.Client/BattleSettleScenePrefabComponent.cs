#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleSettleScenePrefabComponent : LobbyScenePrefabComponent
{
	private const int MaxPlayerNum = 5;

	[SerializeField]
	private SpriteRenderer[] sprRender;

	protected override void OnChangeForceRendering(bool isOff)
	{
		if (isOff || sprRender.Length < 5)
		{
			return;
		}
		ModelBattleSettle model = ModelFacade4All.GetModel<ModelBattleSettle>();
		if (model == null)
		{
			return;
		}
		List<BattleUserData> userDatas = model.CurBattleData.userDatas;
		if (userDatas == null)
		{
			return;
		}
		int num = 1;
		for (int i = 0; i < userDatas.Count; i++)
		{
			BattleUserData battleUserData = userDatas.get_Item(i);
			TroopMemberInfo roleData = null;
			for (int j = 0; j < battleUserData.roles.Length; j++)
			{
				if (battleUserData.roles[j].id == battleUserData.mainRoleId)
				{
					roleData = battleUserData.roles[j];
				}
			}
			int num2;
			if (battleUserData.isOwner)
			{
				num2 = 0;
			}
			else
			{
				num2 = num;
				num++;
			}
			if (!(sprRender[i] == null))
			{
				int roleShadowIcon = GetRoleShadowIcon(roleData);
				if (roleShadowIcon > 0 && UIUtils.SetImageAsync(roleShadowIcon, sprRender[num2]))
				{
					UIUtils.SetActive(sprRender[num2].gameObject, flag: true);
				}
				else
				{
					UIUtils.SetActive(sprRender[num2].gameObject, flag: false);
				}
			}
		}
		if (userDatas.Count < 5)
		{
			for (int k = num; k < 5; k++)
			{
				UIUtils.SetActive(sprRender[k].gameObject, flag: false);
			}
		}
	}

	private int GetRoleShadowIcon(TroopMemberInfo roleData)
	{
		if (roleData == null)
		{
			return 0;
		}
		int num = 0;
		if (roleData.skinId != 0)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleData.skinId);
			if (roleSkin == null)
			{
				Log.Error($"[BattleSettle] tbRoleBase is null, {roleData.skinId} ！");
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
			if (roleAvatarConfig != null)
			{
				num = roleAvatarConfig.MatchCardBlack;
			}
		}
		if (num == 0)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleData.id);
			if (roleBaseConfig == null)
			{
				Log.Error($"[BattleSettle] tbRoleBase is null, {roleData.id} ！");
			}
			RoleAvatarConfig roleAvatarConfig2 = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig2 == null)
			{
				Log.Error($"[BattleSettle] tbRoleAvatar is null, {roleData.id} ！");
			}
			else
			{
				num = roleAvatarConfig2.MatchCardBlack;
			}
		}
		return num;
	}
}
