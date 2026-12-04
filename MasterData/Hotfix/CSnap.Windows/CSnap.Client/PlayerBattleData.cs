using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Model;
using ProtoObject;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class PlayerBattleData : IRecycle
{
	private bool _bInit;

	public string playerName;

	public bool bSelf;

	public uint groupId;

	public int killNum;

	public int deadNum;

	public int assistNum;

	public int goldNum;

	public bool isPayloadMode;

	public int pushDuration;

	public int bounty;

	public float RespawnTime;

	public int headIcon;

	public int bdBulletId;

	public List<uint> listRoleCfgId = new List<uint>(3);

	public List<int> listBD = new List<int>(8);

	public void OnGet()
	{
		listRoleCfgId.Clear();
		listBD.Clear();
		_bInit = true;
	}

	public void OnRelease()
	{
		playerName = string.Empty;
		bSelf = false;
		groupId = 0u;
		killNum = (deadNum = (assistNum = (goldNum = (bounty = 0))));
		RespawnTime = 0f;
		headIcon = 0;
		bdBulletId = 0;
		listRoleCfgId.Clear();
		listBD.Clear();
		_bInit = false;
	}

	public void OnDestroy()
	{
		listRoleCfgId.Clear();
		listBD.Clear();
		_bInit = false;
	}

	public void InGameRefresh(World world, Entity playerEntity)
	{
		if (world == null || playerEntity == null)
		{
			return;
		}
		Tables tables = MonoSingleton<UIViewManager>.Instance.GetPbConfigService().GetTables();
		ModelFacade4Battle.GetModel<ModelBattleStore>();
		PlayerPropertyAvartarComponent component = playerEntity.GetComponent<PlayerPropertyAvartarComponent, Game>();
		PlayerRoleComponent component2 = playerEntity.GetComponent<PlayerRoleComponent, Game>();
		if (component == null || component2 == null)
		{
			return;
		}
		groupId = component.GroupId;
		playerName = component.PlayerName;
		bSelf = PawnUtil.LocalPlayerEntity(world)?.ID == playerEntity.ID;
		listRoleCfgId.Clear();
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntity);
		if (playerControlRole == null || playerControlRole.GetComponent<RoleAvatarInfoComponent, Game>() == null)
		{
			return;
		}
		foreach (uint roleID in component.m_RoleIDs)
		{
			if (headIcon == 0)
			{
				RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get((int)roleID);
				headIcon = tables.TbRoleAvatar.Get((roleBaseConfig?.AvatarId).Value)?.SIcon ?? 0;
			}
			if (!listRoleCfgId.Contains(roleID))
			{
				listRoleCfgId.Add(roleID);
			}
		}
		listBD.Clear();
		PlayerBDDataComponent component3 = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		VersionList<int> versionList = component3?.BDGrooveList;
		if (versionList != null)
		{
			listBD.AddRange(versionList);
		}
		VersionList<int> roleBDGrooveList = component3.RoleBDGrooveList;
		if (roleBDGrooveList != null && roleBDGrooveList.Count > 0)
		{
			bdBulletId = roleBDGrooveList.get_Item(0);
		}
		killNum = (deadNum = (assistNum = (goldNum = 0)));
		pushDuration = 0;
		foreach (uint roleEntityId in component2.RoleEntityIds)
		{
			GameStatisticDataComponent gameStatisticDataComponent = world.GetEntity(roleEntityId)?.GetComponent<GameStatisticDataComponent, Game>();
			if (gameStatisticDataComponent != null)
			{
				killNum += gameStatisticDataComponent.StatisList.get_Item(0);
				deadNum += gameStatisticDataComponent.StatisList.get_Item(1);
				assistNum += gameStatisticDataComponent.StatisList.get_Item(2);
				if (GameModeUtils.IsTDMMode(world) || GameModeUtils.IsOccupyMode(world))
				{
					bounty = 0;
					continue;
				}
				PawnUtil.GetCombatActor(playerControlRole).GetKillCoinScore();
				int killRewardMoneyExtra = PawnUtil.GetKillRewardMoneyExtra(world, playerEntity.ID);
				bounty = ((killRewardMoneyExtra > 0) ? (PawnUtil.GetCombatActor(playerControlRole).GetKillCoinScore() + killRewardMoneyExtra) : 0);
			}
		}
		PlayerGameStatisticDataComponent component4 = playerEntity.GetComponent<PlayerGameStatisticDataComponent, Game>();
		if (component4 != null)
		{
			goldNum = component4.StatisList.get_Item(1);
			isPayloadMode = GameModeUtils.IsPayloadMode(world);
			if (isPayloadMode)
			{
				pushDuration += component4.StatisList.get_Item(2);
				if (component4.StatisList.get_Item(3) > 0)
				{
					int num = (int)(world.CommandFrameTime * 1000f) - component4.StatisList.get_Item(3);
					if (num > 0)
					{
						pushDuration += num;
					}
				}
			}
		}
		PendingRespawnComponent component5 = playerControlRole.GetComponent<PendingRespawnComponent, Game>();
		if (component5 != null && component5.RespawnAtFrame > world.CommandFrame)
		{
			RespawnTime = (float)(component5.RespawnAtFrame - world.CommandFrame) * world.ConstantCommandFrameInterval;
		}
		else
		{
			RespawnTime = 0f;
		}
	}

	public void LobbyRefresh(UserSettleShowInfo showInfo)
	{
		if (!_bInit || showInfo == null)
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		playerName = UIUtils.ClientDisplayUserName(showInfo.UserBaseSimpleShow.UserName);
		bSelf = ModelFacade4All.GetModel<ModelPlayer>()?.UserData.userId == showInfo.UserBaseSimpleShow.UserId;
		groupId = (uint)showInfo.Camp;
		listRoleCfgId.Clear();
		listBD.Clear();
		foreach (UserTroopRoleShowInfo item in showInfo.Troop.RolesShowInfo)
		{
			if (headIcon == 0)
			{
				RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(item.CfgId);
				headIcon = tables.TbRoleAvatar.Get((roleBaseConfig?.AvatarId).Value)?.SIcon ?? 0;
			}
			listRoleCfgId.Add((uint)item.CfgId);
			listBD.AddRange(item.BdIdList);
		}
		showInfo.UserSettlement.UserStatistic.TryGetValue(0, out var value);
		showInfo.UserSettlement.UserStatistic.TryGetValue(1, out var value2);
		showInfo.UserSettlement.UserStatistic.TryGetValue(2, out var value3);
		showInfo.UserSettlement.UserStatistic.TryGetValue(3, out var value4);
		killNum = (int)value;
		deadNum = (int)value2;
		assistNum = (int)value3;
		goldNum = (int)value4;
		bounty = 0;
		RespawnTime = 0f;
	}
}
