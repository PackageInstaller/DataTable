using System.Collections.Generic;
using Cinemachine;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryExporterData : MonoBehaviour, ISerializationCallbackReceiver
{
	public string artPath = "";

	public Vector3 rawPos;

	public string[] scenePaths;

	[SerializeField]
	private MonoBehaviour[] m_TimelineRetargetsMono;

	public bool timelineRetargetsSet;

	private List<ITImelineRetarget> m_TimelineRetargetList;

	public FollowTargetList[] followTargetLists;

	public FollowTarget[] followTargets;

	public CharacterBiologyDataBlend[] characterBiologyDataBlends;

	public bool assistBasesIsSet;

	public BiologyAvatar[] biologyDatas;

	public bool biologyDatasIsSet;

	public CharacterColorAdjust[] colorAdjusts;

	public bool colorAdjustsIsSet;

	public EffectMaterialHelper[] effectMaterials;

	public bool effectMaterialsIsSet;

	public ImmuneBuffHelper[] immuneBuffs;

	public bool immuneBuffsIsSet;

	public CinemachineVirtualCamera[] virtualCameras;

	public bool virtualCamerasIsSet;

	public List<ITImelineRetarget> timelineRetargetList => m_TimelineRetargetList;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (m_TimelineRetargetsMono == null)
		{
			m_TimelineRetargetList = new List<ITImelineRetarget>(0);
			return;
		}
		m_TimelineRetargetList = new List<ITImelineRetarget>(m_TimelineRetargetsMono.Length);
		for (int i = 0; i < m_TimelineRetargetsMono.Length; i++)
		{
			MonoBehaviour monoBehaviour = m_TimelineRetargetsMono[i];
			if (!(monoBehaviour == null) && monoBehaviour is ITImelineRetarget item)
			{
				m_TimelineRetargetList.Add(item);
			}
		}
	}
}
