using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.USDK;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LoadPlayerModule : Singleton<LoadPlayerModule>, CNetLoadPlayer, INetClientModule
{
	public static CNetLoadPlayer NetCore => Singleton<LoadPlayerModule>.Instance;

	private LoadPlayerModule()
	{
	}

	public UniTask<CNetLoadPlayer.LoadPlayerResultData> CS_loadPlayer()
	{
		return NetCore._CS_loadPlayer();
	}

	public void SC_loadPlayerResult(ISession session, ref CNetLoadPlayer.LoadPlayerResultData data)
	{
		if (data.IsSuccess)
		{
			BuglyAgent.SetUserId(data.player.pid.ToString() ?? "");
		}
		NetCore._SC_loadPlayerResult(session, ref data);
	}

	public async UniTaskVoid RequestRoleList(string uid, string serverId)
	{
		CNetLoadPlayer.GetRoleListResultData getRoleListResultData = await NetCore.CS_getRoleList();
		if (getRoleListResultData.IsSuccess)
		{
			if (getRoleListResultData.roleList == null || getRoleListResultData.roleList.Count == 0)
			{
				await Singleton<CreateRoleModule>.Instance.StartNoRoleCreateStep();
			}
			else
			{
				ChooseRoleAsync(getRoleListResultData.roleList.get_Item(0).pid).Forget();
			}
		}
		else
		{
			LogGame.LogError($"SC_getRoleListResult error code = {getRoleListResultData.code}");
		}
	}

	public async UniTaskVoid CreateRoleAsync(RoleGender roleSex, string rndName)
	{
		CfgRole roleInfo = GetRoleInfo(roleSex);
		CNetLoadPlayer.CreateRoleResultData createRoleResultData = await NetCore.CS_createRole(roleInfo.Id, rndName);
		if (createRoleResultData.IsSuccess)
		{
			if (Singleton<SDKModule>.Instance.IsSDKMode())
			{
				IQIUSDK.Instance.createNewRole(Singleton<SDKModule>.Instance.GetNewRoleInfo(createRoleResultData.role));
			}
			ChooseRoleAsync(createRoleResultData.role.pid).Forget();
		}
		else
		{
			if (createRoleResultData.code == 11005)
			{
				NoticeModule.ShowNoticeNoCall(20190);
			}
			LogGame.LogWarning($"Player_CreateRoleResult error code = {createRoleResultData.code}");
		}
	}

	private async UniTaskVoid ChooseRoleAsync(long pid)
	{
		CNetLoadPlayer.ChooseRoleResultData chooseRoleResultData = await NetCore.CS_chooseRole(pid);
		if (chooseRoleResultData.IsSuccess)
		{
			CNetLoadPlayer.LoadPlayerResultData loadPlayerResultData = await NetCore.CS_loadPlayer();
			if (loadPlayerResultData.IsSuccess)
			{
				GameDataCenter.Init(loadPlayerResultData.player);
				Singleton<GameCmdModule>.Instance.ShowPlayerGUID();
				if (Singleton<SDKModule>.Instance.IsSDKMode())
				{
					IQIUSDK.Instance.enterGame(Singleton<SDKModule>.Instance.GetRoleInfo());
				}
				Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureGame>();
			}
			else if (loadPlayerResultData.IsFail)
			{
				LogGame.LogError($"Player_LoadPlayerResult error code = {loadPlayerResultData.code}");
			}
			else if (loadPlayerResultData.IsCanceled)
			{
				LogGame.LogWarning("Player_LoadPlayerResult is Canceled");
			}
		}
		else
		{
			LogGame.LogError($"Player_ChooseRoleResult error code = {chooseRoleResultData.code}");
		}
	}

	public CfgRole GetRoleInfo(RoleGender roleSex)
	{
		return TableCenter.role.Get((roleSex == RoleGender.Male) ? TableCenter.role.MaleRoleCid : TableCenter.role.FemaleRoleCid);
	}

	public string GetRandRoleName()
	{
		IReadOnlyList<CfgRoleRandomName> dataList = TableCenter.roleRandomName.DataList;
		int count = dataList.Count;
		if (count > 0)
		{
			int index = UnityEngine.Random.Range(0, count);
			int index2 = UnityEngine.Random.Range(0, count);
			int index3 = UnityEngine.Random.Range(0, count);
			CfgRoleRandomName cfgRoleRandomName = dataList.get_Item(index);
			CfgRoleRandomName cfgRoleRandomName2 = dataList.get_Item(index2);
			CfgRoleRandomName cfgRoleRandomName3 = dataList.get_Item(index3);
			return cfgRoleRandomName.Name1 + cfgRoleRandomName2.Name2 + cfgRoleRandomName3.Name3;
		}
		return "RoleRnd_" + DateTimeOffset.Now.ToUnixTimeMilliseconds();
	}

	ISession CNetLoadPlayer.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
