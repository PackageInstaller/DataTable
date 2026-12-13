using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Scene;

public class ActorMorphFadePool
{
	private List<ActorMorphFadeHandler> m_fadeList = new List<ActorMorphFadeHandler>();

	private static List<ActorMorphFadeHandler> m_tempFadeList = new List<ActorMorphFadeHandler>();

	public Func<int, float> funcOnGetEndValue;

	public Action<int, float> actionOnSetValue;

	public Action<int, float> actionOnFinish;

	public List<ActorMorphFadeHandler> fadeList => m_fadeList;

	public ActorMorphFadeHandler GetFadeHandler(int _1, bool _1)
	{
		for (int i = 0; i < m_fadeList.Count; i++)
		{
			ActorMorphFadeHandler actorMorphFadeHandler = m_fadeList.get_Item(i);
			if (actorMorphFadeHandler.index == _1)
			{
				return actorMorphFadeHandler;
			}
		}
		if (_1)
		{
			ActorMorphFadeHandler actorMorphFadeHandler = Singleton<ClassPoolManager>.Instance.Fetch<ActorMorphFadeHandler>();
			actorMorphFadeHandler.actionOnSetValue = OnFadeSetValue;
			actorMorphFadeHandler.funcOnGetEndValue = OnFadeGetEndValue;
			actorMorphFadeHandler.actionOnFinish = OnFadeFinish;
			m_fadeList.Add(actorMorphFadeHandler);
			return actorMorphFadeHandler;
		}
		return null;
	}

	public void Clear()
	{
		for (int i = 0; i < m_fadeList.Count; i++)
		{
			m_fadeList.get_Item(i).Release();
		}
		m_fadeList.Clear();
	}

	private void OnFadeFinish(int _1, float _1)
	{
		if (actionOnFinish != null)
		{
			actionOnFinish(_1, _1);
		}
	}

	private void OnFadeSetValue(int _1, float _1)
	{
		if (actionOnSetValue != null)
		{
			actionOnSetValue(_1, _1);
		}
	}

	private float OnFadeGetEndValue(int _1)
	{
		if (funcOnGetEndValue != null)
		{
			return funcOnGetEndValue(_1);
		}
		return 0f;
	}

	public void Update(float _1)
	{
		for (int i = 0; i < m_fadeList.Count; i++)
		{
			m_fadeList.get_Item(i).Update(_1);
			if (m_fadeList.get_Item(i).isFinished)
			{
				m_tempFadeList.Add(m_fadeList.get_Item(i));
			}
		}
		for (int j = 0; j < m_tempFadeList.Count; j++)
		{
			m_tempFadeList.get_Item(j).Release();
			m_fadeList.Remove(m_tempFadeList.get_Item(j));
		}
		m_tempFadeList.Clear();
	}
}
