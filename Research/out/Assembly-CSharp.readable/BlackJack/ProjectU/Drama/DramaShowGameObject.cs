using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaShowGameObject : DramaBase
{
	private GameObject msGameObject1;

	private GameObject msGameObject2;

	private GameObject msGameObject3;

	private GameObject msGameObject4;

	private float msDuration;

	private List<GameObject> m_goList = new List<GameObject>();

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "Duration")
		{
			p2 = msDuration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "Duration")
		{
			msDuration = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("GameObject1", ref msGameObject1);
		TryGet("GameObject2", ref msGameObject2);
		TryGet("GameObject3", ref msGameObject3);
		TryGet("GameObject4", ref msGameObject4);
		base.ParseData();
		m_goList.Add(msGameObject1);
		m_goList.Add(msGameObject2);
		m_goList.Add(msGameObject3);
		m_goList.Add(msGameObject4);
		return true;
	}

	protected override void OnStart()
	{
		for (int i = 0; i < m_goList.Count; i++)
		{
			m_goList.get_Item(i).SetActiveSafely(p2: true);
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		if (IsEnd())
		{
			return;
		}
		msDuration -= p1;
		if (msDuration <= 0f)
		{
			mbCheckEnd = true;
			for (int i = 0; i < m_goList.Count; i++)
			{
				m_goList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}
}
