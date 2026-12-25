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

	public ActorMorphFadeHandler GetFadeHandler(int p1, bool p2)
	{
		for (int i = 0; i < m_fadeList.Count; i++)
		{
			ActorMorphFadeHandler actorMorphFadeHandler = m_fadeList.get_Item(i);
			if (actorMorphFadeHandler.index == p1)
			{
				return actorMorphFadeHandler;
			}
		}
		if (p2)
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

	private void OnFadeFinish(int p1, float p2)
	{
		if (actionOnFinish != null)
		{
			actionOnFinish(p1, p2);
		}
	}

	private void OnFadeSetValue(int p1, float p2)
	{
		if (actionOnSetValue != null)
		{
			actionOnSetValue(p1, p2);
		}
	}

	private float OnFadeGetEndValue(int p1)
	{
		if (funcOnGetEndValue != null)
		{
			return funcOnGetEndValue(p1);
		}
		return 0f;
	}

	public void Update(float p1)
	{
		for (int i = 0; i < m_fadeList.Count; i++)
		{
			m_fadeList.get_Item(i).Update(p1);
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
