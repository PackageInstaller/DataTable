using System;
using System.Collections.Generic;

namespace Azur.Gameplay.WorldElapse;

public class ElapseBox
{
	private HashSet<Type> m_CheckTypes = new HashSet<Type>();

	private List<IElapseController> m_NeedRefreshList = new List<IElapseController>();

	private List<IElapseController> m_NotRefreshList = new List<IElapseController>();

	public void OnCreate()
	{
		CreatePlayerController<ElapseEntityController>();
		CreatePlayerController<ElapseEffectController>();
		CreatePlayerController<ElapseHeroController>();
		CreatePlayerController<ElapseNavMeshController>();
		CreatePlayerController<ElapseTaskController>();
	}

	public void Translate(EElapseTranslateEvent translate)
	{
		for (int i = 0; i < m_NeedRefreshList.Count; i++)
		{
			m_NeedRefreshList.get_Item(i).Translate(translate);
		}
		for (int j = 0; j < m_NotRefreshList.Count; j++)
		{
			m_NotRefreshList.get_Item(j).Translate(translate);
		}
	}

	public void OnDestroy()
	{
		for (int i = 0; i < m_NeedRefreshList.Count; i++)
		{
			m_NeedRefreshList.get_Item(i).Destroy();
		}
		for (int j = 0; j < m_NotRefreshList.Count; j++)
		{
			m_NotRefreshList.get_Item(j).Destroy();
		}
		m_NeedRefreshList.Clear();
		m_NotRefreshList.Clear();
	}

	private void CreatePlayerController<T>() where T : ElapseControllerBase, new()
	{
		if (!m_CheckTypes.Contains(typeof(T)))
		{
			T val = new T();
			val.Create(this);
			if (val.NeedUpdate())
			{
				m_NeedRefreshList.Add(val);
			}
			else
			{
				m_NotRefreshList.Add(val);
			}
		}
	}
}
