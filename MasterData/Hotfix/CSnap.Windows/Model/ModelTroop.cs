#define LOG_PUBLISH
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class ModelTroop : ModelBase
{
	private TroopUserData[] _aryTroops;

	private int _curTroopIndex;

	private int _curTroopOutIndex;

	private int _replaceTroopIndex;

	private int _replaceMemberIndex;

	private int _replaceRoleCfgId;

	private string _replaceTroopName;

	private int m_troopAudioId;

	private E_Battle_Room_Type m_eTroopOutType;

	private bool needCreateRoom;

	public int CurTroopIndex
	{
		get
		{
			return _curTroopIndex;
		}
		set
		{
			_curTroopIndex = value;
		}
	}

	public int CurTroopOutIndex
	{
		get
		{
			return _curTroopOutIndex;
		}
		set
		{
			_curTroopOutIndex = value;
		}
	}

	public int TroopCount
	{
		get
		{
			if (_aryTroops == null)
			{
				return 0;
			}
			return _aryTroops.Length;
		}
	}

	public int CurRoleId
	{
		get
		{
			if (_aryTroops != null && _aryTroops.Length != 0 && _aryTroops[0].aryTroopInfo != null && _aryTroops[0].aryTroopInfo.Length != 0)
			{
				return _aryTroops[0].aryTroopInfo[0].id;
			}
			return 0;
		}
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_TroopLoginDataNotify), On_SC_RefreshTroop);
		BindServerMessage(typeof(SC_ReplaceTroopMember), On_SC_ReplaceTroop);
		BindServerMessage(typeof(SC_UpdateTroopData), On_SC_UpdateTroop);
		BindServerMessage(typeof(SC_RenameTroop), On_SC_RenameTroop);
		BindServerMessage(typeof(SC_TroopOut), On_SC_TroopOut);
		Signals.Get<TroopOutSignal>().AddListener(OnTroopOutSignal);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_TroopLoginDataNotify), On_SC_RefreshTroop);
		UnbindServerMessage(typeof(SC_ReplaceTroopMember), On_SC_ReplaceTroop);
		UnbindServerMessage(typeof(SC_UpdateTroopData), On_SC_UpdateTroop);
		UnbindServerMessage(typeof(SC_RenameTroop), On_SC_RenameTroop);
		UnbindServerMessage(typeof(SC_TroopOut), On_SC_TroopOut);
		Signals.Get<TroopOutSignal>().RemoveListener(OnTroopOutSignal);
	}

	protected override void OnReset()
	{
		_aryTroops = null;
	}

	public TroopUserData GetTroop(int index = 0)
	{
		if (_aryTroops == null)
		{
			return TroopUserData.NULL;
		}
		if (index < 0 || index >= _aryTroops.Length || _aryTroops == null)
		{
			return TroopUserData.NULL;
		}
		return _aryTroops[index];
	}

	public TroopUserData GetCurTroopInEditTeam()
	{
		return GetTroop(_curTroopIndex);
	}

	public TroopUserData GetCurTroop()
	{
		return GetTroop(_curTroopOutIndex);
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		PbConfigManager.GetTables().TbNavigate.Get(tbId);
		TryTroopOut(E_Battle_Room_Type.PvP);
		return true;
	}

	public void ShowEditTeamWindow(UITroopData troopData = null, bool showTips = false)
	{
		if (CanEditTeam(showTips))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("EditTeamWindowController", troopData);
		}
	}

	public bool IsRoleInTroop(int roleId)
	{
		TroopUserData curTroop = GetCurTroop();
		for (int i = 0; i < curTroop.aryTroopInfo.Count(); i++)
		{
			if (curTroop.aryTroopInfo[i].id == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public void TryTroopOut(E_Battle_Room_Type eType, int troopIndex = -1, bool showTips = true, bool _needCreateRoom = false)
	{
		if (troopIndex == -1)
		{
			troopIndex = _curTroopOutIndex;
		}
		TroopUserData troop = GetTroop(troopIndex);
		if (_needCreateRoom)
		{
			if (troop.aryTroopInfo[0].id == 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9048uL);
			}
			else
			{
				On_CS_TroopOut(eType, troopIndex, _needCreateRoom);
			}
		}
		else
		{
			if (!CanEditTeam())
			{
				return;
			}
			if (troop.aryTroopInfo[0].id == 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9048uL);
			}
			else if ((!IsTroopFull(troopIndex) && IsTroopGuideFinished()) & showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(421uL, 104uL, 0, () =>
				{
					On_CS_TroopOut(eType, troopIndex, _needCreateRoom);
				}, null, null, null, 0uL);
			}
			else
			{
				On_CS_TroopOut(eType, troopIndex, _needCreateRoom);
			}
		}
	}

	public bool IsTroopGuideFinished()
	{
		return MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(1);
	}

	public bool IsTroopFull(int troopIndex)
	{
		TroopUserData troop = GetTroop(troopIndex);
		for (int i = 0; i < troop.aryTroopInfo.Length; i++)
		{
			if (troop.aryTroopInfo[i].id == 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTroopEmpty(int troopIndex)
	{
		TroopUserData troop = GetTroop(troopIndex);
		for (int i = 0; i < troop.aryTroopInfo.Length; i++)
		{
			if (troop.aryTroopInfo[i].id != 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanEditTeam(bool showTips = true)
	{
		if (ModelFacade4Lobby.GetModel<ModelBanPick>().IsInBattleBanPick)
		{
			return true;
		}
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model == null)
		{
			return false;
		}
		CGameBattleTeamData battleTeam = model.GetBattleTeam();
		RoomData curRoomData = model.GetCurRoomData();
		bool flag = false;
		_ = ModelFacade4All.GetModel<ModelPlayer>().UserData;
		flag = (battleTeam.isInTeam ? (battleTeam.teamState < E_Battle_Team_State.MatchedBattleWaitingStart) : (!model.IsInRoom() || curRoomData.state < E_Battle_Room_State.Fighting));
		if (showTips && !flag)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110207uL);
		}
		return flag;
	}

	public bool CanReplaceMember(int troopIndex, int memberIndex, int roleCfgId, bool showTips = true)
	{
		if (troopIndex != CurTroopOutIndex)
		{
			return true;
		}
		int[] array = GetTroop(troopIndex).aryTroopInfo.Select((TroopMemberInfo info) => info.id).ToArray();
		int num = -1;
		if (roleCfgId != 0)
		{
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				if (array[num2] == roleCfgId)
				{
					num = num2;
					break;
				}
			}
		}
		int num3 = array[memberIndex];
		array[memberIndex] = roleCfgId;
		if (num != -1)
		{
			array[num] = num3;
		}
		for (int num4 = 0; num4 < array.Length; num4++)
		{
			if (array[num4] != 0)
			{
				return true;
			}
		}
		if (showTips)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(174uL);
		}
		return false;
	}

	public void On_CS_ReplaceTroop(int troopIndex, int memberIndex, int roleCfgId, bool showTips = true)
	{
		if (!CanEditTeam(showTips) || !CanReplaceMember(troopIndex, memberIndex, roleCfgId, showTips))
		{
			return;
		}
		if (GetTroop(troopIndex).aryTroopInfo[memberIndex].id == roleCfgId)
		{
			Signals.Get<ReplaceTroopInvalidSignal>().Dispatch();
			return;
		}
		CS_ReplaceTroopMember cS_ReplaceTroopMember = GenericPool<CS_ReplaceTroopMember>.Get();
		cS_ReplaceTroopMember.TroopIndex = (_replaceTroopIndex = troopIndex);
		cS_ReplaceTroopMember.MemberIndex = (_replaceMemberIndex = memberIndex);
		cS_ReplaceTroopMember.ReplaceRoleCfgId = (_replaceRoleCfgId = roleCfgId);
		NetManager.Instance.Send(cS_ReplaceTroopMember);
		GenericPool<CS_ReplaceTroopMember>.Release(cS_ReplaceTroopMember, collectionCheck: false);
		if (m_troopAudioId == 0)
		{
			m_troopAudioId = roleCfgId;
		}
	}

	public void On_CS_RenameTroop(int troopIndex, string name)
	{
		CS_RenameTroop cS_RenameTroop = GenericPool<CS_RenameTroop>.Get();
		cS_RenameTroop.TroopIndex = troopIndex;
		cS_RenameTroop.Name = (_replaceTroopName = name);
		NetManager.Instance.Send(cS_RenameTroop);
		GenericPool<CS_RenameTroop>.Release(cS_RenameTroop, collectionCheck: false);
	}

	private void On_CS_TroopOut(E_Battle_Room_Type eType, int troopIndex = -1, bool _needCreateRoom = false)
	{
		needCreateRoom = _needCreateRoom;
		m_eTroopOutType = eType;
		CS_TroopOut cS_TroopOut = GenericPool<CS_TroopOut>.Get();
		if (troopIndex == -1)
		{
			troopIndex = _curTroopOutIndex;
		}
		cS_TroopOut.TroopIndex = troopIndex;
		NetManager.Instance.Send(cS_TroopOut);
		GenericPool<CS_TroopOut>.Release(cS_TroopOut, collectionCheck: false);
	}

	private void On_SC_RefreshTroop(IMessage iMsg)
	{
		if (!(iMsg is SC_TroopLoginDataNotify sC_TroopLoginDataNotify))
		{
			CSnapLogInstance.Error("ModelTroop Error");
			return;
		}
		_aryTroops = new TroopUserData[sC_TroopLoginDataNotify.TroopsBase.Count];
		int i = 0;
		for (int num = _aryTroops.Length; i < num; i++)
		{
			TroopUserData troopUserData = new TroopUserData
			{
				troopIndex = i
			};
			UserTroopShowBase userTroopShowBase = sC_TroopLoginDataNotify.TroopsBase.get_Item(i);
			troopUserData.aryTroopInfo = new TroopMemberInfo[userTroopShowBase.RolesShowBase.Count];
			int j = 0;
			for (int num2 = troopUserData.aryTroopInfo.Length; j < num2; j++)
			{
				TroopMemberInfo troopMemberInfo = new TroopMemberInfo(userTroopShowBase.RolesShowBase.get_Item(j));
				troopUserData.aryTroopInfo[j] = troopMemberInfo;
			}
			_aryTroops[i] = troopUserData;
		}
		Signals.Get<RefreshLobbyTroopSignal>().Dispatch();
		if (_curTroopOutIndex != sC_TroopLoginDataNotify.OutIndex)
		{
			_curTroopIndex = (_curTroopOutIndex = sC_TroopLoginDataNotify.OutIndex);
			Signals.Get<TroopOutSignal>().Dispatch((int)m_eTroopOutType);
		}
	}

	private void On_SC_ReplaceTroop(IMessage iMsg)
	{
		SC_ReplaceTroopMember sC_ReplaceTroopMember = iMsg as SC_ReplaceTroopMember;
		if (sC_ReplaceTroopMember.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ReplaceTroopMember.ErrorCode);
			Signals.Get<RefreshLobbyTroopMemberSignal>().Dispatch();
		}
		else if (!ModelFacade4Lobby.GetModel<ModelBanPick>().IsInBattleBanPick)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(578uL);
		}
	}

	private void On_SC_UpdateTroop(IMessage iMsg)
	{
		if (!(iMsg is SC_UpdateTroopData sC_UpdateTroopData))
		{
			CSnapLogInstance.Error("SC_UpdateTroopData Error");
			return;
		}
		TroopUserData troop = GetTroop(sC_UpdateTroopData.TroopIndex);
		troop.aryTroopInfo = new TroopMemberInfo[sC_UpdateTroopData.TroopsBase.RolesShowBase.Count];
		int i = 0;
		for (int num = troop.aryTroopInfo.Length; i < num; i++)
		{
			TroopMemberInfo troopMemberInfo = new TroopMemberInfo(sC_UpdateTroopData.TroopsBase.RolesShowBase.get_Item(i));
			troop.aryTroopInfo[i] = troopMemberInfo;
		}
		_aryTroops[sC_UpdateTroopData.TroopIndex] = troop;
		Signals.Get<RefreshLobbyTroopMemberSignal>().Dispatch();
		if (m_troopAudioId != 0)
		{
			Signals.Get<TroopAudioSignal>().Dispatch(m_troopAudioId);
		}
		m_troopAudioId = 0;
	}

	private void On_SC_RenameTroop(IMessage iMsg)
	{
		SC_RenameTroop sC_RenameTroop = iMsg as SC_RenameTroop;
		if (sC_RenameTroop.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RenameTroop.ErrorCode);
			return;
		}
		TroopUserData troop = GetTroop(sC_RenameTroop.TroopIndex);
		_aryTroops[sC_RenameTroop.TroopIndex] = troop;
		Signals.Get<RefreshTroopNameSignal>().Dispatch(sC_RenameTroop.TroopIndex);
	}

	private void On_SC_TroopOut(IMessage iMsg)
	{
		SC_TroopOut sC_TroopOut = iMsg as SC_TroopOut;
		if (sC_TroopOut.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_TroopOut.ErrorCode);
			needCreateRoom = false;
		}
		else
		{
			_curTroopIndex = (_curTroopOutIndex = sC_TroopOut.TroopIndex);
			Signals.Get<TroopOutSignal>().Dispatch((int)m_eTroopOutType);
		}
	}

	private void OnTroopOutSignal(int iType)
	{
		if (!needCreateRoom)
		{
			return;
		}
		needCreateRoom = false;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		switch ((E_Battle_Room_Type)iType)
		{
		case E_Battle_Room_Type.PvP:
			if (model.GetBattleTeam().teamId == 0L)
			{
				ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
				model.CS_CreateMatchTeam(E_Battle_Room_Type.PvP, model2.selectGameMode);
			}
			break;
		case E_Battle_Room_Type.PvE:
			if (model.GetBattleTeam().teamId == 0L)
			{
				ModelFacade4Lobby.GetModel<ModelTower>().ShowTowerEntranceWindow(1101);
			}
			break;
		}
	}
}
