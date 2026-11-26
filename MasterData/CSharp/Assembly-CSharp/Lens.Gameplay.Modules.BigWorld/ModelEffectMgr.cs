using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ModelEffectMgr : Singleton<ModelEffectMgr>
{
	private int m_globalId;

	private Dictionary<ModelEffectType, IModelEffectFactory> m_effectDict = new Dictionary<ModelEffectType, IModelEffectFactory>();

	private List<ModelEffectItem> m_runningList = new List<ModelEffectItem>();

	private ModelEffectDb m_db;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		if (Singleton<ModelEffectMgr>.p_instance != null)
		{
			Singleton<ModelEffectMgr>.p_instance.m_effectDict.Add(ModelEffectType.Alpha, new GameObjAlphaFactory());
		}
	}

	public static int Play(GameObject go, ModelEffectType type, string paramName, Action<int> endCb = null, float duration = 1f, float startOverride = float.NaN, bool updateImmediately = false)
	{
		int result = -1;
		if (Singleton<ModelEffectMgr>.p_instance == null)
		{
			return result;
		}
		if (!Singleton<ModelEffectMgr>.p_instance.m_effectDict.TryGetValue(type, out var value))
		{
			return result;
		}
		if (null == Singleton<ModelEffectMgr>.p_instance.m_db)
		{
			Singleton<ModelEffectMgr>.p_instance.m_db = AssetManager.Instance.LoadAssetSync<ModelEffectDb>("Config/World/ModelEffectDb/model_effect_db.asset", EAssetOperationModule.Effect).GetAsset<ModelEffectDb>();
		}
		result = ++Singleton<ModelEffectMgr>.p_instance.m_globalId;
		ModelEffectItem modelEffectItem = value.Create();
		ModelEffectInfo info = Singleton<ModelEffectMgr>.p_instance.m_db.FindEffect(paramName);
		modelEffectItem.Init(result, go, duration, info, endCb);
		if (!float.IsNaN(startOverride))
		{
			modelEffectItem.SetStartValue(startOverride);
		}
		Singleton<ModelEffectMgr>.p_instance.m_runningList.Add(modelEffectItem);
		if (updateImmediately)
		{
			modelEffectItem.OnUpdateDeltaTime(0f);
		}
		return result;
	}

	public static bool TryGetCurrentValue(int sID, out float value)
	{
		value = 0f;
		if (Singleton<ModelEffectMgr>.p_instance == null)
		{
			return false;
		}
		List<ModelEffectItem> runningList = Singleton<ModelEffectMgr>.p_instance.m_runningList;
		for (int i = 0; i < runningList.Count; i++)
		{
			if (runningList.get_Item(i).sID == sID)
			{
				return runningList.get_Item(i).TryGetProgressValue(out value);
			}
		}
		return false;
	}

	public static bool Remove(int sID, bool runCb = false)
	{
		if (Singleton<ModelEffectMgr>.p_instance == null)
		{
			return false;
		}
		for (int i = 0; i < Singleton<ModelEffectMgr>.p_instance.m_runningList.Count; i++)
		{
			ModelEffectItem modelEffectItem = Singleton<ModelEffectMgr>.p_instance.m_runningList.get_Item(i);
			if (modelEffectItem.sID == sID)
			{
				modelEffectItem.Stop(runCb);
				Singleton<ModelEffectMgr>.p_instance.m_runningList.RemoveAt(i);
				ClassManager.Free(modelEffectItem);
				return true;
			}
		}
		return false;
	}

	private static ModelEffectItem FindItem(int sId)
	{
		return null;
	}

	public static void Play(GameObject go, string effectName)
	{
	}

	public override void Update()
	{
		base.Update();
		if (Singleton<ModelEffectMgr>.p_instance == null)
		{
			return;
		}
		for (int num = Singleton<ModelEffectMgr>.p_instance.m_runningList.Count - 1; num >= 0; num--)
		{
			ModelEffectItem modelEffectItem = Singleton<ModelEffectMgr>.p_instance.m_runningList.SafeGetDataSlient(num);
			if (modelEffectItem != null)
			{
				modelEffectItem.OnUpdateDeltaTime(0f);
				if (modelEffectItem.isFinish)
				{
					Singleton<ModelEffectMgr>.p_instance.m_runningList.RemoveAt(num);
					ClassManager.Free(modelEffectItem);
				}
			}
		}
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		for (int num = Singleton<ModelEffectMgr>.p_instance.m_runningList.Count - 1; num >= 0; num--)
		{
			Singleton<ModelEffectMgr>.p_instance.m_runningList.SafeGetDataSlient(num)?.OnLateUpdate();
		}
	}
}
