using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Mathematics;

namespace Lens.Gameplay.UI;

public class DungeonEntrustStore : BaseStore
{
	private const int STAR_BIT_LEN = 3;

	private Dictionary<int, EntrustInfo> m_serverEntrustInfoDict;

	private int m_lastCompleteDungeonEntrustId;

	private EDungeonEntrustChallengeType m_curChallengeType;

	private int m_curChallengeId;

	private Dictionary<int, DungeonMaterialInfo> m_serverMaterialInfoDict;

	private Dictionary<int, int> m_materialStarNum;

	private Dictionary<int, MultiCampaignInfo> m_MultiCampaignDict;

	public void req_CSProtoEnterEntrust(int dungeonEntrustId, Action callback = null)
	{
		CSEnterEntrust cSEnterEntrust = ProtoFactory.Get<CSEnterEntrust>();
		cSEnterEntrust.entrustId = (uint)dungeonEntrustId;
		NetManager.SendMessage(CSProtoIDType.CSProtoEnterEntrust, cSEnterEntrust, (int errorCode, object obj) =>
		{
			if (errorCode <= 0)
			{
				callback?.Invoke();
			}
		}, isMask: false);
	}

	public override void Initialize()
	{
		if (m_serverEntrustInfoDict == null)
		{
			m_serverEntrustInfoDict = new Dictionary<int, EntrustInfo>();
		}
		if (m_serverMaterialInfoDict == null)
		{
			m_serverMaterialInfoDict = new Dictionary<int, DungeonMaterialInfo>();
		}
		if (m_materialStarNum == null)
		{
			m_materialStarNum = new Dictionary<int, int>();
		}
	}

	public override void Clear()
	{
		m_lastCompleteDungeonEntrustId = 0;
		m_serverEntrustInfoDict = null;
		m_serverMaterialInfoDict = null;
		m_materialStarNum = null;
		m_MultiCampaignDict = null;
	}

	public int GetLastCompleteDungeonEntrustId()
	{
		return m_lastCompleteDungeonEntrustId;
	}

	public int GetDungeonEntrustStarNum(int dungeonEntrustId)
	{
		if (m_serverEntrustInfoDict == null || !m_serverEntrustInfoDict.TryGetValue(dungeonEntrustId, out var value))
		{
			return 0;
		}
		return (int)value.entrustStar;
	}

	public EDungeonEntrustChallengeType GetCurChallengeType()
	{
		return m_curChallengeType;
	}

	public int GetCurChallengeId()
	{
		return m_curChallengeId;
	}

	public bool IsCurChallengeFirst()
	{
		switch (m_curChallengeType)
		{
		case EDungeonEntrustChallengeType.MainEntrust:
		{
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_curChallengeId);
			if (data != null)
			{
				return AzurWorld.DungeonEntrustManager.IsDungeonFirstRewardFree(data.dungeonId);
			}
			return false;
		}
		case EDungeonEntrustChallengeType.SingleMaterial:
			return AzurWorld.DungeonEntrustManager.IsDungeonMaterialFirstRewardFree(m_curChallengeId);
		case EDungeonEntrustChallengeType.MultiMaterial:
			return AzurWorld.DungeonEntrustManager.IsDungeonMaterialFirstRewardFree(m_curChallengeId, StaminaBoxSystemType.SbstMultiCampaign);
		default:
			return false;
		}
	}

	public DungeonMaterialInfo GetServerMaterialInfo(int dungeonEntrustId)
	{
		return m_serverMaterialInfoDict.GetValueOrDefault(dungeonEntrustId, null);
	}

	public int GetDungeonMaterialStarNum(int dungeonEntrustId)
	{
		return m_materialStarNum.GetValueOrDefault(dungeonEntrustId, -1);
	}

	private int _GetStarNumByBit(uint starBit)
	{
		if ((float)starBit > math.pow(2f, 3f) - 1f)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			uint num2 = starBit % 2;
			num += ((num2 != 0) ? 1 : 0);
			starBit /= 2;
		}
		return num;
	}

	public void rsp_CSProtoEntrustInfoSync(EntrustInfo info)
	{
		int entrustId = (int)info.entrustId;
		m_serverEntrustInfoDict.set_Item(entrustId, info);
		TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(entrustId);
		if (data == null)
		{
			return;
		}
		AzurWorld.DungeonEntrustManager.DoTryTrigger((uint)data.dungeonId, isWin: true);
		if (m_lastCompleteDungeonEntrustId <= 0)
		{
			m_lastCompleteDungeonEntrustId = data.id;
		}
		else
		{
			TDDungeonEntrust data2 = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_lastCompleteDungeonEntrustId);
			if (data.groupId > data2.groupId)
			{
				m_lastCompleteDungeonEntrustId = data.id;
			}
			else if (data.groupId == data2.groupId)
			{
				m_lastCompleteDungeonEntrustId = ((data.sortId > data2.sortId) ? data.id : m_lastCompleteDungeonEntrustId);
			}
		}
		AzurWorld.DungeonEntrustManager.OnDungeonEntrustInfoSync(data.groupId);
	}

	public void SetCurChallenge(EDungeonEntrustChallengeType challengeType, int dungeonEntrustId)
	{
		m_curChallengeType = challengeType;
		m_curChallengeId = dungeonEntrustId;
	}

	public void ClearCurChallenge()
	{
		m_curChallengeType = EDungeonEntrustChallengeType.None;
		m_curChallengeId = 0;
	}

	public void rsp_SCDungeonMaterialInfoSync(List<DungeonMaterialInfo> infos)
	{
		for (int i = 0; i < infos.Count; i++)
		{
			int materialId = (int)infos.get_Item(i).materialId;
			m_serverMaterialInfoDict.set_Item(materialId, infos.get_Item(i));
			m_materialStarNum.set_Item(materialId, _GetStarNumByBit(infos.get_Item(i).materialStar));
			VarList varList = VarList.Get();
			varList.AddInt(materialId);
			AzurWorld.DungeonEntrustManager.Dispatch(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, varList);
		}
	}

	public void rsp_DungeonMultiCampaignInfoSync(object data)
	{
		if (data is SCMultiCampaignInfoSync sCMultiCampaignInfoSync)
		{
			for (int i = 0; i < sCMultiCampaignInfoSync.camps.Count; i++)
			{
				_ConvertMultiCampaignData(sCMultiCampaignInfoSync.camps.get_Item(i));
			}
		}
		else if (data is MultiCampaignInfo info)
		{
			_ConvertMultiCampaignData(info);
		}
	}

	private void _ConvertMultiCampaignData(MultiCampaignInfo info)
	{
		if (m_MultiCampaignDict == null)
		{
			m_MultiCampaignDict = new Dictionary<int, MultiCampaignInfo>();
		}
		m_MultiCampaignDict.set_Item((int)info.dungeonId, info);
	}

	public int GetMultiCampaignStarInfo(int dungeonId)
	{
		if (m_MultiCampaignDict != null && m_MultiCampaignDict.TryGetValue(dungeonId, out var value))
		{
			return (int)value.star;
		}
		return 0;
	}
}
