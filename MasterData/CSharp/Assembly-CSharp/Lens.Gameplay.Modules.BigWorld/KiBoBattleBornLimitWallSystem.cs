using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBattleBornLimitWallSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	private List<GameObject> boradWallGoList;

	private AssetOperation wallHandel;

	private TDKiboDuelMap kiboDuelMapConfig;

	private bool isStartCheck;

	private float startTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "KiBoBattleBornLimitWallSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		ReleaseWall();
		m_entity = null;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
	}

	private void ReleaseWall()
	{
		isStartCheck = false;
		if (boradWallGoList != null)
		{
			for (int i = 0; i < boradWallGoList.Count; i++)
			{
				boradWallGoList.get_Item(i).SetActive(value: false);
				Object.DestroyImmediate(boradWallGoList.get_Item(i));
			}
			boradWallGoList.Clear();
			wallHandel.Dispose();
			wallHandel = default;
			boradWallGoList = null;
		}
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
	}

	private void OnNeutralAreaChanged(EBattleEvents id, VarList args)
	{
		ReleaseWall();
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (boradWallGoList != null && isStartCheck && TimeManager.globalTime - startTime > 600f)
		{
			ReleaseWall();
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.StartKiBoBattleBornLimitWall:
			kiboDuelMapConfig = KiboDuelAPI.GetMapData().tdKiboDuelMap;
			if (boradWallGoList == null)
			{
				CreateWall();
				isStartCheck = true;
				startTime = TimeManager.globalTime;
			}
			else
			{
				MJLog.LogError("不可重复通知生成空气墙");
			}
			break;
		case ETransmitType.StartCheckLeaveWall:
			isStartCheck = true;
			startTime = TimeManager.globalTime;
			break;
		case ETransmitType.ReleaseKiBoBattleBornLimitWall:
			ReleaseWall();
			break;
		}
	}

	private void CreateWall()
	{
		boradWallGoList = new List<GameObject>();
		if (TDMediaPackTable.TryGetVfxPrefab("pre_level_qibobattle_range_01_blue", out var vfxPrefab))
		{
			ExternalManager.LoadAssetSyncNew<GameObject>(vfxPrefab, OnLoadEnd);
		}
	}

	private void OnLoadEnd(Object o, AssetOperation h)
	{
		wallHandel = h;
		boradWallGoList = new List<GameObject>();
		GameObject gameObject = Object.Instantiate(o as GameObject);
		gameObject.name = "KiBoBattleBornLimitWall";
		gameObject.transform.localScale = new Vector3(1f, 1f, kiboDuelMapConfig.movePointWidth);
		AzurWorld.Instance.SetGameObjectAttachToNode(gameObject, "[Node-BattleField]");
		boradWallGoList.Add(gameObject);
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
		Quaternion quaternion = Quaternion.LookRotation(KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red) - endPos);
		boradWallGoList.get_Item(0).transform.SetLocalPositionAndRotation(kiboDuelMapConfig.GetPointBlue(), quaternion * Quaternion.Euler(0f, 90f, 0f));
	}
}
