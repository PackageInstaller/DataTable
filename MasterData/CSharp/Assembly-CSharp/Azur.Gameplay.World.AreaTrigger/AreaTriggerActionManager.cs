using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.AreaTrigger;

public class AreaTriggerActionManager : BasePlay, IAreaTriggerSoundRef
{
	public const string BlackBoardKey_DiffState = "areaTriggerDiffState";

	public const string BlackBoardKey_SoundRef = "areaTriggerSoundRef";

	private Dictionary<int, AreaTriggerAssetInfo> m_areaTriggerAssetInfoMap = new Dictionary<int, AreaTriggerAssetInfo>();

	private Dictionary<int, AreaTriggerInfo> m_areaTriggerInfoMap = new Dictionary<int, AreaTriggerInfo>();

	private List<CommonActionDataBase> m_tmpFilterMainPlayerChange = new List<CommonActionDataBase>();

	private Dictionary<AreaTriggerRefType, IAreaTriggerRefCounter> m_refCounters = new Dictionary<AreaTriggerRefType, IAreaTriggerRefCounter>();

	private string LogTag => "AreaTriggerActionManager";

	public void AddAreaTrigger(int worldMapId, int ownerEntityId)
	{
		if (m_areaTriggerInfoMap.ContainsKey(worldMapId))
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			int expandId = data.expandId;
			TDWorldAreaTrigger data2 = TDBaseTable<TDWorldAreaTriggerTable, TDWorldAreaTrigger, int>.GetData(expandId);
			if (!(data2 == null) && CheckNeedCreateAsset(expandId, data2.assetPath))
			{
				AreaTriggerInfo areaTriggerInfo = PoolManager.Instance.FastGet<AreaTriggerInfo>();
				areaTriggerInfo.worldMapId = worldMapId;
				areaTriggerInfo.ownerEntityId = ownerEntityId;
				areaTriggerInfo.targetEntityId = -1;
				areaTriggerInfo.areaTriggerCfgId = expandId;
				m_areaTriggerInfoMap.Add(worldMapId, areaTriggerInfo);
			}
		}
	}

	private bool CheckNeedCreateAsset(int areaTriggerCfgId, string assetPath)
	{
		if (m_areaTriggerAssetInfoMap.ContainsKey(areaTriggerCfgId))
		{
			return true;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<AreaTriggerSetting>(assetPath, EAssetOperationModule.World);
		AreaTriggerSetting asset = assetOperation.GetAsset<AreaTriggerSetting>();
		if (asset == null)
		{
			assetOperation.Dispose();
			return false;
		}
		AreaTriggerAssetInfo areaTriggerAssetInfo = PoolManager.Instance.FastGet<AreaTriggerAssetInfo>();
		areaTriggerAssetInfo.areaTriggerCfgId = areaTriggerCfgId;
		if (asset.InActionList != null && asset.InActionList.Count > 0)
		{
			areaTriggerAssetInfo.InActionList = AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Get();
			areaTriggerAssetInfo.InActionList.AddRange(asset.InActionList);
			_ = asset.InActionList.Count;
		}
		if (asset.StayActionList != null && asset.StayActionList.Count > 0)
		{
			areaTriggerAssetInfo.StayActionList = AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Get();
			areaTriggerAssetInfo.StayActionList.AddRange(asset.StayActionList);
			_ = asset.StayActionList.Count;
		}
		if (asset.OutActionList != null && asset.OutActionList.Count > 0)
		{
			areaTriggerAssetInfo.OutActionList = AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Get();
			areaTriggerAssetInfo.OutActionList.AddRange(asset.OutActionList);
			_ = areaTriggerAssetInfo.OutActionList.Count;
		}
		if (asset.playerChangeInFire != null && asset.playerChangeInFire.Count > 0)
		{
			areaTriggerAssetInfo.inActionMainPlayerChangeFireIdx = AzurCollectionPool<List<int>, int>.Get();
			areaTriggerAssetInfo.inActionMainPlayerChangeFireIdx.AddRange(asset.playerChangeInFire);
			_ = areaTriggerAssetInfo.inActionMainPlayerChangeFireIdx.Count;
		}
		if (asset.playerChangeOutFire != null && asset.playerChangeOutFire.Count > 0)
		{
			areaTriggerAssetInfo.outActionMainPlayerChangeFireIdx = AzurCollectionPool<List<int>, int>.Get();
			areaTriggerAssetInfo.outActionMainPlayerChangeFireIdx.AddRange(asset.playerChangeOutFire);
			_ = areaTriggerAssetInfo.outActionMainPlayerChangeFireIdx.Count;
		}
		assetOperation.Dispose();
		return m_areaTriggerAssetInfoMap.TryAdd(areaTriggerCfgId, areaTriggerAssetInfo);
	}

	public void RemoveAreaTrigger(int worldMapId)
	{
		if (m_areaTriggerInfoMap.TryGetValue(worldMapId, out var value))
		{
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
			m_areaTriggerInfoMap.Remove(worldMapId);
		}
	}

	public void UpdateAreaTrigger(int worldMapId, int targetEntityId, AreaUnitDiffState diffState, bool isPlayerChangeFire)
	{
		if (m_areaTriggerInfoMap.TryGetValue(worldMapId, out var value))
		{
			List<CommonActionDataBase> actionList = GetActionList(value.areaTriggerCfgId, diffState, isPlayerChangeFire);
			value.CreateExecutor(targetEntityId, actionList, diffState, isPlayerChangeFire, this);
		}
	}

	protected override void OnCreate()
	{
		m_refCounters.set_Item(AreaTriggerRefType.Sound, (IAreaTriggerRefCounter)new SoundRefCounter());
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	protected override void OnUpdate(float deltaTime)
	{
		foreach (KeyValuePair<int, AreaTriggerInfo> item in m_areaTriggerInfoMap)
		{
			item.Value.CheckUpdate(deltaTime);
		}
	}

	public List<CommonActionDataBase> GetActionList(int cfgId, AreaUnitDiffState diffState, bool isMainPlayerChangeFire)
	{
		if (!m_areaTriggerAssetInfoMap.TryGetValue(cfgId, out var value))
		{
			return null;
		}
		List<CommonActionDataBase> list = diffState switch
		{
			AreaUnitDiffState.Out => value.OutActionList, 
			AreaUnitDiffState.In => value.InActionList, 
			_ => value.StayActionList, 
		};
		if (isMainPlayerChangeFire)
		{
			m_tmpFilterMainPlayerChange.Clear();
			switch (diffState)
			{
			case AreaUnitDiffState.In:
				if (value.inActionMainPlayerChangeFireIdx != null)
				{
					for (int j = 0; j < value.inActionMainPlayerChangeFireIdx.Count; j++)
					{
						int num2 = value.inActionMainPlayerChangeFireIdx.get_Item(j) - 1;
						if (num2 >= 0 && num2 < list.Count)
						{
							m_tmpFilterMainPlayerChange.Add(list.get_Item(num2));
						}
						else
						{
							MJLog.LogError("配置的 角色切换 进入区域idx 超出原本的长度: {0}  idx：{1} oriLen: {2}", cfgId, num2, list.Count, ELogModule.AreaTriggerAct);
						}
					}
				}
				return m_tmpFilterMainPlayerChange;
			case AreaUnitDiffState.Out:
				if (value.outActionMainPlayerChangeFireIdx != null)
				{
					for (int i = 0; i < value.outActionMainPlayerChangeFireIdx.Count; i++)
					{
						int num = value.outActionMainPlayerChangeFireIdx.get_Item(i) - 1;
						if (num >= 0 && num < list.Count)
						{
							m_tmpFilterMainPlayerChange.Add(list.get_Item(num));
						}
						else
						{
							MJLog.LogError("配置的 角色切换 出区域idx 超出原本的长度: {0}  idx：{1} oriLen: {2}", cfgId, num, list.Count, ELogModule.AreaTriggerAct);
						}
					}
				}
				return m_tmpFilterMainPlayerChange;
			}
		}
		return list;
	}

	private void ClearData()
	{
		foreach (KeyValuePair<int, AreaTriggerInfo> item in m_areaTriggerInfoMap)
		{
			AreaTriggerInfo value = item.Value;
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
		}
		m_areaTriggerInfoMap.Clear();
		foreach (KeyValuePair<int, AreaTriggerAssetInfo> item2 in m_areaTriggerAssetInfoMap)
		{
			AreaTriggerAssetInfo value2 = item2.Value;
			value2.OnReset();
			PoolManager.Instance.FastRecycle(value2);
		}
		m_areaTriggerAssetInfoMap.Clear();
		m_tmpFilterMainPlayerChange.Clear();
		foreach (IAreaTriggerRefCounter value3 in m_refCounters.Values)
		{
			(value3 as SoundRefCounter)?.Clear();
		}
	}

	void IAreaTriggerSoundRef.HandleSoundRef(int worldMapId, int triggerEntityId, int targetEntityId, SoundRefContext context)
	{
		if (context != null && m_refCounters.TryGetValue(AreaTriggerRefType.Sound, out var value))
		{
			value.HandleRef(worldMapId, triggerEntityId, targetEntityId, context);
		}
	}

	public void OnExitMap(int worldMapId)
	{
		foreach (IAreaTriggerRefCounter value in m_refCounters.Values)
		{
			value.OnExitMap(worldMapId);
		}
	}

	public void EnSureAssestCreate(int cfgId)
	{
		TDWorldAreaTrigger data = TDBaseTable<TDWorldAreaTriggerTable, TDWorldAreaTrigger, int>.GetData(cfgId);
		if (!(data == null))
		{
			CheckNeedCreateAsset(cfgId, data.assetPath);
		}
	}
}
