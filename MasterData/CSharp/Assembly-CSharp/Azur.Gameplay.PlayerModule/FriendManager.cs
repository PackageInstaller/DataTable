using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class FriendManager : BasePlay<EFriendStoreEvent>
{
	private Dictionary<uint, double> _cacheViewPlayerTime;

	private const int CommonTextBoxTypeRename = 1;

	private FriendStore store => StoreManager.GetStore<FriendStore>();

	protected override void OnCreate()
	{
	}

	public void RequestBaseInfo(uint[] infoTypes, uint[] playerIds, Action callback = null)
	{
		store.Req_PlayersBaseInfos(infoTypes, playerIds, (int errocode, object obj) =>
		{
			if (obj == null)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_friend_search_entercorrectid"));
			}
			if (errocode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void ViewPlayerInfo(ViewPlayerInfoParam param)
	{
		uint playerId = param.playerId;
		if (_GetNeedRequest(playerId))
		{
			RequestBaseInfo(new uint[1], new uint[1] { playerId }, reqCallBackFunc);
		}
		else
		{
			reqCallBackFunc();
		}
		void reqCallBackFunc()
		{
			param.callback?.Invoke();
			if (!param.isNotOpenPage)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("uid", playerId);
				luaOptions.table.Set("isTeam", (uint)param.teamType);
				luaOptions.table.Set("pos", param.pos);
				luaOptions.table.Set("onSelectCallBack", param.onSelectCallback);
				luaOptions.table.Set("clickBgClose", param.clickBgClose);
				luaOptions.table.Set("clickCloseByUpdate", param.clickCloseByUpdate);
				luaOptions.table.Set("isHideFriendBtn", param.isHideFriendBtn);
				if (param.inputData != null)
				{
					LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
					luaTable.Set("IsLeader", param.inputData.isLeader);
					luaTable.Set("kickOutCall", param.inputData.kickOutCall);
					luaTable.Set("pageCloseCall", param.inputData.pageCloseCall);
					luaOptions.table.Set("inputTeamData", luaTable);
				}
				UIManager.Open("pagePlayerDetailInfo", luaOptions);
			}
		}
	}

	public void ViewPlayerInfoWithMatTeamMatchBgClose(uint playerId, Action callback, EFriendTeamType teamType, Vector2 pos, ViewPlayerInputData inputTeamData)
	{
		ViewPlayerInfo(new ViewPlayerInfoParam
		{
			playerId = playerId,
			callback = callback,
			teamType = teamType,
			pos = pos,
			onSelectCallback = null,
			isNotOpenPage = false,
			clickBgClose = true,
			clickCloseByUpdate = false,
			inputData = inputTeamData,
			isHideFriendBtn = false
		});
	}

	public void ViewPlayerInfoWithOutFriendBtn(uint playerId, Action callback, EFriendTeamType teamType, Vector2 pos, ViewPlayerInputData inputTeamData)
	{
		ViewPlayerInfo(new ViewPlayerInfoParam
		{
			playerId = playerId,
			callback = callback,
			teamType = teamType,
			pos = pos,
			onSelectCallback = null,
			isNotOpenPage = false,
			clickBgClose = true,
			clickCloseByUpdate = false,
			inputData = inputTeamData,
			isHideFriendBtn = true
		});
	}

	public void ViewPlayerInfoWithBgClose(uint playerId, Action callback, EFriendTeamType teamType, Vector2 pos, Action<int> onSelectCallBack)
	{
		ViewPlayerInfo(new ViewPlayerInfoParam
		{
			playerId = playerId,
			callback = callback,
			teamType = teamType,
			pos = pos,
			onSelectCallback = onSelectCallBack,
			isNotOpenPage = false,
			clickBgClose = true,
			clickCloseByUpdate = false,
			inputData = null,
			isHideFriendBtn = false
		});
	}

	public void ViewPlayerInfoWithBgCloseNoConsume(uint playerId, Action callback, EFriendTeamType teamType, Vector2 pos, Action<int> onSelectCallBack)
	{
		ViewPlayerInfo(new ViewPlayerInfoParam
		{
			playerId = playerId,
			callback = callback,
			teamType = teamType,
			pos = pos,
			onSelectCallback = onSelectCallBack,
			isNotOpenPage = false,
			clickBgClose = false,
			clickCloseByUpdate = true,
			inputData = null,
			isHideFriendBtn = false
		});
	}

	public void OpenPlayerDetailInfo(uint playerId, EFriendTeamType teamType, Vector2 pos, Action<int> onSelectCallback = null, List<int> visibleButtons = null)
	{
		if (_GetNeedRequest(playerId))
		{
			RequestBaseInfo(new uint[1], new uint[1] { playerId }, reqCallBackFunc);
		}
		else
		{
			reqCallBackFunc();
		}
		void reqCallBackFunc()
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			if (visibleButtons != null)
			{
				for (int i = 0; i < visibleButtons.Count; i++)
				{
					luaTable.Set(i + 1, visibleButtons.get_Item(i));
				}
			}
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("uid", playerId);
			luaOptions.table.Set("isTeam", (uint)teamType);
			luaOptions.table.Set("pos", pos);
			luaOptions.table.Set("onSelectCallBack", onSelectCallback);
			luaOptions.table.Set("clickBgClose", value: true);
			luaOptions.table.Set("clickCloseByUpdate", value: true);
			luaOptions.table.Set("visibleButtons", luaTable);
			UIManager.Open("pagePlayerDetailInfo", luaOptions);
		}
	}

	public void AddFriend(int playerId, Action callback = null)
	{
		if (store.GetFriendInfoDict().Count >= TDGameTable.QueryList(ConstType.FRIEND_LIMITS).get_Item(0))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_list_limit"));
			return;
		}
		OperationPlayer(EFriendOpType.Application, EFriendOp.Add, playerId, () =>
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_sending_success"));
			callback?.Invoke();
		});
	}

	public void OperationPlayer(EFriendOpType opType, EFriendOp op, int playerId, Action callback)
	{
		store.Req_OperationPlayer(opType, op, playerId, (int erroCode) =>
		{
			switch (erroCode)
			{
			case 0:
				if ((opType == EFriendOpType.Friend && op == EFriendOp.Delete) || (opType == EFriendOpType.BlackList && op == EFriendOp.Add))
				{
					LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
					luaTable.Set("del", playerId);
					LuaShitManager.L_ChatStore.DoAction("rsp_unmarkChat", luaTable);
				}
				callback?.Invoke();
				break;
			case 10860:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_repeatapply"));
				break;
			case 10859:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_blacklist"));
				break;
			case 10858:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_blacklist_otherside"));
				break;
			case 10854:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_alreadybefriends"));
				break;
			case 10853:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_friend_applicationfull"));
				break;
			case 10855:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_list_limit_otherside"));
				OperationPlayer(EFriendOpType.Application, EFriendOp.Delete, playerId, null);
				break;
			case 10852:
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_friend_list_limit"));
				break;
			default:
			{
				string errorCodeName = TDErrorCodeTable.GetErrorCodeName(erroCode);
				AzurWorld.FlymsgManager.ShowNormalMsg(errorCodeName);
				break;
			}
			}
		});
	}

	public void ModifyFriendMark(int playerId)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1104))
		{
			return;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtTitle", TDWordsTable.GetValue("ui_modifyRemarks"));
		luaTable.Set("placeHolder", TDWordsTable.GetValue("ui_importRemarks"));
		luaTable.Set("limit", 5);
		luaTable.Set("textBoxType", 1);
		luaTable.Set<string, Action<string>>("confirmCallback", (string txt) =>
		{
			if (txt.Contains(" "))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_hintRemark_01"));
			}
			else
			{
				store.Req_ModifyFriendMark((uint)playerId, txt, (int errocode) =>
				{
					switch (errocode)
					{
					case 0:
						AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_hintRemark_01"));
						break;
					case 10008:
						AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_idcard_4"));
						break;
					}
				});
			}
		});
		LuaShitManager.L_GameUtil.DoAction("showNormalTextBox", luaTable, LuaCallMode.Direct);
	}

	public void ReqestRecommandFriend(Action<int> callback = null)
	{
		store.Req_RecommandFriend(callback);
	}

	public string GetFriendShowName(int playerId)
	{
		PlayerInfoData playerBaseInfo = store.GetPlayerBaseInfo(playerId);
		if (playerBaseInfo == null)
		{
			return string.Empty;
		}
		string friendMarkName = store.GetFriendMarkName(playerId);
		if (!(friendMarkName == string.Empty))
		{
			return friendMarkName;
		}
		return playerBaseInfo.playerName;
	}

	private bool _GetNeedRequest(uint playerId)
	{
		bool result;
		if (store.GetPlayerBaseInfo((int)playerId) != null)
		{
			double nowServer = TimeUtility.NowServer;
			result = _cacheViewPlayerTime == null || !_cacheViewPlayerTime.TryGetValue(playerId, out var value) || nowServer - value > 3.0;
			if (_cacheViewPlayerTime == null)
			{
				_cacheViewPlayerTime = new Dictionary<uint, double>();
			}
			_cacheViewPlayerTime.set_Item(playerId, nowServer);
		}
		else
		{
			result = true;
		}
		return result;
	}
}
