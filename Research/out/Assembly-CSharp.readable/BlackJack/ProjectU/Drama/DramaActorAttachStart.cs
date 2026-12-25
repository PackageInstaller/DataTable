using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaActorAttachStart : DramaActorAttachBase
{
	private GameObject m_attachRoot1;

	private GameObject m_attachRoot2;

	private GameObject m_attachRoot3;

	private GameObject m_attachRoot4;

	private GameObject m_attachRoot5;

	private List<GameObject> m_attachRootList = new List<GameObject>();

	public override bool ParseData()
	{
		bool result = TryGet("attachRoot1", ref m_attachRoot1);
		TryGet("attachRoot2", ref m_attachRoot2);
		TryGet("attachRoot3", ref m_attachRoot3);
		TryGet("attachRoot4", ref m_attachRoot4);
		TryGet("attachRoot5", ref m_attachRoot5);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_attachRootList.Clear();
		m_attachRootList.Add(m_attachRoot1);
		m_attachRootList.Add(m_attachRoot2);
		m_attachRootList.Add(m_attachRoot3);
		m_attachRootList.Add(m_attachRoot4);
		m_attachRootList.Add(m_attachRoot5);
		for (int i = 0; i < m_actorPosMap.Count; i++)
		{
			KeyValuePair<int, Grid2D> valueSafely = m_actorPosMap.GetValueSafely(i);
			if (i < m_attachRootList.Count)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(valueSafely.Key);
				if (!(m_attachRootList.get_Item(i) == null))
				{
					sceneActor.transform.SetParent(m_attachRootList.get_Item(i).transform);
					sceneActor.transform.localPosition = Vector3.zero;
					sceneActor.transform.localEulerAngles = Vector3.zero;
					sceneActor.SaveActorCurrentDir();
				}
			}
		}
		mbCheckEnd = true;
	}
}
