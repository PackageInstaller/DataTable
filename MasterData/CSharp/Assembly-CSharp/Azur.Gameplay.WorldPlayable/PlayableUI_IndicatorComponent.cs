using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableUI_IndicatorComponent : PlayableUnitComponent
{
	private PlayableIndicatorData m_IndicatorData;

	private List<IPlayableObject> m_TempPlayableObjects = new List<IPlayableObject>();

	private readonly List<int> m_ShowEntityIds = new List<int>();

	private readonly Dictionary<PlayableObjectBase, bool> m_OriginalIgnoreAoiByObject = new Dictionary<PlayableObjectBase, bool>();

	private readonly List<PlayableObjectBase> m_CreateCallbackObjects = new List<PlayableObjectBase>();

	private readonly List<PlayableObject> m_LegacyCreateCallbackObjects = new List<PlayableObject>();

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		HideIndicator();
	}

	public override void OnPlayableStop()
	{
		HideIndicator();
		base.OnPlayableStop();
	}

	public override void OnPlayableReset()
	{
		HideIndicator();
		base.OnPlayableReset();
	}

	public PlayableUI_IndicatorComponent SetData(PlayableIndicatorData data)
	{
		m_IndicatorData = data;
		return this;
	}

	public void ShowIndicator()
	{
		HideIndicator();
		if (string.IsNullOrEmpty(m_IndicatorData.tagName))
		{
			MJLog.LogError("[PlayableUI_Indicator] tag name is empty, playableUnitId={0}", playableUnit.id, ELogModule.Playable);
		}
		else
		{
			if (m_IndicatorData.iconCfgId <= 0)
			{
				return;
			}
			m_TempPlayableObjects.Clear();
			playableUnit.FindIPlayableObjects(m_IndicatorData.tagName, ref m_TempPlayableObjects);
			if (m_TempPlayableObjects.Count == 0)
			{
				return;
			}
			for (int i = 0; i < m_TempPlayableObjects.Count; i++)
			{
				IPlayableObject playableObject = m_TempPlayableObjects.get_Item(i);
				if (playableObject != null)
				{
					if (playableObject is PlayableObjectBase objectBase)
					{
						KeepTargetObjectAlive(objectBase);
					}
					if (playableObject.TryGetWorldEntity(out var entityHandle))
					{
						ShowEntityIndicator(entityHandle);
					}
					else
					{
						RegisterCreateCallbackAndCreate(playableObject);
					}
				}
			}
		}
	}

	public void HideIndicator()
	{
		UnregisterCreateCallbacks();
		for (int i = 0; i < m_ShowEntityIds.Count; i++)
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_ShowEntityIds.get_Item(i));
		}
		m_ShowEntityIds.Clear();
		RestoreTargetObjectAoi();
	}

	private void KeepTargetObjectAlive(PlayableObjectBase objectBase)
	{
		if (!m_OriginalIgnoreAoiByObject.ContainsKey(objectBase))
		{
			m_OriginalIgnoreAoiByObject.Add(objectBase, objectBase.ignoreAOI);
			objectBase.SetIgnoreAoi(ignore: true);
		}
	}

	private void RestoreTargetObjectAoi()
	{
		foreach (KeyValuePair<PlayableObjectBase, bool> item in m_OriginalIgnoreAoiByObject)
		{
			PlayableObjectBase key = item.Key;
			if (key != null)
			{
				bool ignoreAoi = item.Value || (key.belongUnit?.isRunning ?? false);
				key.SetIgnoreAoi(ignoreAoi);
			}
		}
		m_OriginalIgnoreAoiByObject.Clear();
	}

	private void RegisterCreateCallbackAndCreate(IPlayableObject playableObject)
	{
		if (playableObject is PlayableObjectBase playableObjectBase)
		{
			playableObjectBase.UnregisterInstanceCreateCallback(OnInstanceCreated);
			playableObjectBase.RegisterInstanceCreateCallback(OnInstanceCreated);
			m_CreateCallbackObjects.Add(playableObjectBase);
			playableObjectBase.CreateInstance();
		}
		else if (playableObject is PlayableObject playableObject2)
		{
			playableObject2.OnEntityCreated -= OnLegacyEntityCreated;
			playableObject2.OnEntityCreated += OnLegacyEntityCreated;
			m_LegacyCreateCallbackObjects.Add(playableObject2);
			playableObject2.CreateInstance();
		}
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComponent)
	{
		if (instanceComponent != null)
		{
			instanceComponent.EventOnInstanceCreated -= OnInstanceCreated;
			if (instanceComponent is WorldUnitInstanceComponent worldUnitInstanceComponent)
			{
				ShowEntityIndicator(worldUnitInstanceComponent.entityHandle);
			}
		}
	}

	private void OnLegacyEntityCreated(PlayableObject playableObject)
	{
		if (playableObject != null)
		{
			playableObject.OnEntityCreated -= OnLegacyEntityCreated;
			ShowEntityIndicator(playableObject.entityHandle);
		}
	}

	private void ShowEntityIndicator(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid() && entityHandle.entity != null)
		{
			int entityId = entityHandle.entity.data.entityId;
			if (entityId != 0 && !m_ShowEntityIds.Contains(entityId))
			{
				AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, 9999999f, m_IndicatorData.iconCfgId);
				m_ShowEntityIds.Add(entityId);
			}
		}
	}

	private void UnregisterCreateCallbacks()
	{
		for (int i = 0; i < m_CreateCallbackObjects.Count; i++)
		{
			if (m_CreateCallbackObjects.get_Item(i) != null)
			{
				m_CreateCallbackObjects.get_Item(i).UnregisterInstanceCreateCallback(OnInstanceCreated);
			}
		}
		m_CreateCallbackObjects.Clear();
		for (int j = 0; j < m_LegacyCreateCallbackObjects.Count; j++)
		{
			if (m_LegacyCreateCallbackObjects.get_Item(j) != null)
			{
				m_LegacyCreateCallbackObjects.get_Item(j).OnEntityCreated -= OnLegacyEntityCreated;
			}
		}
		m_LegacyCreateCallbackObjects.Clear();
	}
}
