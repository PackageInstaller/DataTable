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

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "Duration")
		{
			_1 = msDuration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "Duration")
		{
			msDuration = _1;
		}
		base.Set(_1, _1);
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
			m_goList.get_Item(i).SetActiveSafely(_1: true);
		}
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		if (IsEnd())
		{
			return;
		}
		msDuration -= _1;
		if (msDuration <= 0f)
		{
			mbCheckEnd = true;
			for (int i = 0; i < m_goList.Count; i++)
			{
				m_goList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}
}
