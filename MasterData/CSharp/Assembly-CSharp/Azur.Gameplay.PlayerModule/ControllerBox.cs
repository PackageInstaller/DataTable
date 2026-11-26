using System;
using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

public class ControllerBox
{
	private Dictionary<Type, IPlayerController> m_BaseCtrlDic = new Dictionary<Type, IPlayerController>();

	private List<IPlayerController> m_NeedRefreshList = new List<IPlayerController>();

	private List<IPlayerController> m_NotRefreshList = new List<IPlayerController>();

	public void OnCreate(PlayerDataCenter center)
	{
	}

	public void OnInit()
	{
		CreatePlayerController<MultiPlayerController>();
		CreatePlayerController<PlayerAdapterController>();
		CreatePlayerController<MyPlayerService>();
		CreatePlayerController<MultiPlayerService>();
	}

	public void OnUpdate(float deltaTime)
	{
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
		m_BaseCtrlDic.Clear();
		m_NeedRefreshList.Clear();
		m_NotRefreshList.Clear();
	}

	public T GetBaseController<T>() where T : BasePlayerController, new()
	{
		if (!m_BaseCtrlDic.ContainsKey(typeof(T)))
		{
			return null;
		}
		return m_BaseCtrlDic.get_Item(typeof(T)) as T;
	}

	private void CreatePlayerController<T>() where T : IPlayerController, new()
	{
		Type typeFromHandle = typeof(T);
		if (!m_BaseCtrlDic.ContainsKey(typeFromHandle))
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
			m_BaseCtrlDic.set_Item(typeFromHandle, (IPlayerController)val);
		}
	}
}
