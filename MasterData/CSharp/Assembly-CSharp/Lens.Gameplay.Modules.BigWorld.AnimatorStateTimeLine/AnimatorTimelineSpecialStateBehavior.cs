using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineSpecialStateBehavior : IAnimatorTimelineBehavior, IClass
{
	private AnimatorTimelineSpecialStateBehaviorData m_data;

	private EntityHandle m_entity;

	private bool m_ignoreCollision;

	private bool m_hideModel;

	private bool m_hasSetPierce;

	private bool m_operateEffect;

	private List<EffectControl> m_effectControlList = new List<EffectControl>();

	private Dictionary<string, EffectControl> m_effectControlDict = new Dictionary<string, EffectControl>();

	private bool m_operateSkinMesh;

	private List<SkinnedMeshRenderer> m_skinnedMeshRendererList = new List<SkinnedMeshRenderer>();

	private Dictionary<string, SkinnedMeshRenderer> m_skinMeshDict = new Dictionary<string, SkinnedMeshRenderer>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => m_data.isLoop;

	public void OnReset()
	{
		m_ignoreCollision = false;
		m_hideModel = false;
		m_operateEffect = false;
		m_entity = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineSpecialStateBehaviorData;
		m_entity = entity;
		m_ignoreCollision = m_data.ignoreCollision;
		m_hideModel = m_data.hideModel;
		m_operateEffect = m_data.operateEffect;
		m_hasSetPierce = false;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if (m_operateEffect)
		{
			m_effectControlList.Clear();
			m_effectControlDict.Clear();
			entity2?.model.Gets(ref m_effectControlList);
			m_effectControlDict = m_effectControlList.ToDictionary((EffectControl ec) => ec.name, (EffectControl ec) => ec);
		}
		m_operateSkinMesh = m_data.operateSkinMesh;
		if (m_operateSkinMesh)
		{
			m_skinnedMeshRendererList.Clear();
			m_skinMeshDict.Clear();
			entity2?.model.Gets(ref m_skinnedMeshRendererList);
			m_skinMeshDict = m_skinnedMeshRendererList.ToDictionary((SkinnedMeshRenderer sm) => sm.name, (SkinnedMeshRenderer sm) => sm);
		}
	}

	public void Start()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_ignoreCollision && !m_hasSetPierce)
		{
			m_hasSetPierce = true;
			entity?.data.SetPierce(value: true);
		}
		if (m_hideModel)
		{
			entity?.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.AnimatorTimelineSpecialStateBehavior, EEffectHiddenType.ModelHidden);
		}
		string[] array;
		if (m_operateEffect)
		{
			array = m_data.effectName.Split('|');
			foreach (string text in array)
			{
				if (m_effectControlDict.TryGetValue(text, out var value))
				{
					if (m_data.active != value.gameObject.activeSelf)
					{
						value.gameObject.SetActive(m_data.active);
					}
				}
				else
				{
					MJLog.LogError("配置的特效{0}在{1}上找不到", text, entity?.data.configName);
				}
			}
		}
		if (!m_operateSkinMesh)
		{
			return;
		}
		array = m_data.skinMeshName.Split('|');
		foreach (string text2 in array)
		{
			if (m_skinMeshDict.TryGetValue(text2, out var value2))
			{
				if (m_data.skinMeshActive != value2.gameObject.activeSelf)
				{
					value2.gameObject.SetActive(m_data.skinMeshActive);
				}
			}
			else
			{
				MJLog.LogError("配置的skinMesh{0}在{1}上找不到", text2, entity?.data.configName);
			}
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_hideModel)
		{
			entity?.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.AnimatorTimelineSpecialStateBehavior, EEffectHiddenType.ModelHidden);
		}
		if (m_ignoreCollision && m_hasSetPierce)
		{
			m_hasSetPierce = false;
			entity?.data.SetPierce(value: false);
		}
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
		End();
	}

	public void PreStop()
	{
	}
}
