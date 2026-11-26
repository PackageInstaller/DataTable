using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class BattleStore : BaseStore
{
	public class EnterBattleInfo
	{
		public int enemyGroupConfigId = -1;

		public float staticRadius;

		public Vector3 mainPos = Vector3.zero;

		public EBattleType battleType = EBattleType.None;

		public int beginTime;
	}

	public class BattleStaticConfigInfo
	{
		public List<Vector3> posList = new List<Vector3>();
	}

	public EnterBattleInfo enterBattleInfo = new EnterBattleInfo();

	public BattleStaticConfigInfo staticConfigInfo = new BattleStaticConfigInfo();

	public void InitBattleStaticPosList()
	{
		staticConfigInfo.posList = WorldAdapter.GetBattleStaticPosList();
	}

	public void SetInitMainPos(Vector3 pos)
	{
		enterBattleInfo.mainPos = pos;
	}

	public void SetCurrentBattleType(EBattleType type)
	{
		enterBattleInfo.battleType = type;
	}

	private void SetEnterBattleInfo(EnterBattleInfo enterBattleInfo)
	{
		this.enterBattleInfo = enterBattleInfo;
	}

	public void EnterBattle(EnterBattleInfo enterBattleInfo)
	{
		SetEnterBattleInfo(enterBattleInfo);
	}

	public void SetEnemyGroupConfigId(int groupId)
	{
		enterBattleInfo.enemyGroupConfigId = groupId;
	}

	public void SetConfigRadius(float radius)
	{
		enterBattleInfo.staticRadius = radius;
	}

	public void SetBeginTime(int beginTime)
	{
		enterBattleInfo.beginTime = beginTime;
	}

	public void SendKiBoBattleFinish(EBattlerServerFinishType finishType, uint time, OnNetMsgCallback callback = null)
	{
	}

	public void SendCSProtoFightOutTime(OnNetMsgCallback callback)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoFightOutTime, null, callback, isMask: false);
	}

	public void SendPlayerFightState(bool isFight)
	{
	}

	public override void Initialize()
	{
		InitBattleStaticPosList();
	}

	public BattleStaticConfigInfo GetStaticConfigInfo()
	{
		return staticConfigInfo;
	}

	public float GetConfigRadius()
	{
		return enterBattleInfo.staticRadius;
	}

	public int GetBeginTime()
	{
		return enterBattleInfo.beginTime;
	}

	public EnterBattleInfo GetEnterBattleInfo()
	{
		return enterBattleInfo;
	}

	public Vector3 GetInitMainPos()
	{
		return enterBattleInfo.mainPos;
	}

	public override void Clear()
	{
	}
}
