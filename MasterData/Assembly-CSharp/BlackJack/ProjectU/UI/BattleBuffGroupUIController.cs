using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBuffGroupUIController : UIControllerBase
{
	private enum EWidget
	{
		Pool,
		ClickableImage
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectInventory m_inventory;

	private bool m_bufColorIsNormal;

	private List<Buf> m_sortBuffList = new List<Buf>();

	private List<Buf> m_showBuffList = new List<Buf>();

	private List<BattleBuffItemUIController> m_buffCtrlList = new List<BattleBuffItemUIController>();

	private GameObjectPool m_pool;

	private Image m_clickableImage;

	private int m_actorId;

	private int m_limitCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool = m_inventory.GetComponent<GameObjectPool>(0);
		m_pool.Init(OnHolderInit);
		m_clickableImage = m_inventory.GetComponent<Image>(1);
		if (m_clickableImage != null)
		{
			EventTriggerListener.Get(m_clickableImage.gameObject).onClick = OnClick;
		}
	}

	protected override void OnDestroy()
	{
		UnRegisterEvent();
		base.OnDestroy();
	}

	public void PreInit(bool _1, int _1)
	{
		if (m_clickableImage != null)
		{
			m_clickableImage.raycastTarget = _1;
		}
		m_limitCount = _1;
	}

	public void Init(int _1)
	{
		m_actorId = _1;
		UpdateBuffGroup(_1);
		RegisterEvent();
	}

	public void UnInit()
	{
		m_actorId = 0;
		UnRegisterEvent();
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.UIAttachActorBuf, OnAttachBuf);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.UIDetachActorBuf, OnDetachBuf);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.UIAttachActorBuf, OnAttachBuf);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.UIDetachActorBuf, OnDetachBuf);
	}

	private void OnAttachBuf(int _1)
	{
		UpdateBuffGroup(_1);
	}

	private void OnDetachBuf(int _1)
	{
		UpdateBuffGroup(_1);
	}

	private void OnHolderInit(GameObjectPool.PoolObjHolder _1)
	{
		BattleBuffItemUIController battleBuffItemUIController = GameObjectUtility.AddControllerToGameObject<BattleBuffItemUIController>(_1.obj);
		_1.AddComponent(battleBuffItemUIController);
	}

	private void OnClick(GameObject _1)
	{
		if (m_showBuffList.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_showBuffList);
		}
	}

	public void UpdateBuffGroup(int _1)
	{
		if (!Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn && _1 == m_actorId)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
			UpdateBuffGroup(actor);
		}
	}

	private void UpdateBuffGroup(BattleActorInfo _1)
	{
		if (_1 == null || _1.Bufs == null)
		{
			RefreshBuffGroup(null);
		}
		else
		{
			RefreshBuffGroup(_1.Bufs);
		}
	}

	private void ReleaseUnUseBuffCtrl()
	{
		for (int num = m_buffCtrlList.Count - 1; num >= m_showBuffList.Count; num--)
		{
			m_pool.Release(m_buffCtrlList.get_Item(num).gameObject);
			m_buffCtrlList.RemoveAt(num);
		}
	}

	public void RefreshBuffGroup(List<Buf> _1)
	{
		if (_1 == null)
		{
			m_showBuffList.Clear();
			ReleaseUnUseBuffCtrl();
			return;
		}
		UpdateShowBuffList(_1);
		ReleaseUnUseBuffCtrl();
		for (int i = m_buffCtrlList.Count; i < m_showBuffList.Count; i++)
		{
			BattleBuffItemUIController item = m_pool.FetchComponent<BattleBuffItemUIController>();
			m_buffCtrlList.Add(item);
		}
		for (int j = 0; j < m_buffCtrlList.Count; j++)
		{
			m_buffCtrlList.get_Item(j).SetInfo(m_showBuffList.get_Item(j));
			m_buffCtrlList.get_Item(j).UpdateBuffUIState(m_bufColorIsNormal);
		}
	}

	public void UpdateBuffUIState(bool _1)
	{
		m_bufColorIsNormal = _1;
		foreach (BattleBuffItemUIController buffCtrl in m_buffCtrlList)
		{
			buffCtrl.UpdateBuffUIState(m_bufColorIsNormal);
		}
	}

	private void UpdateShowBuffList(List<Buf> _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_showBuffList.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			Buf buf = _1.get_Item(i);
			if (buf != null)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.get_Item(i).BufId);
				if (configDataActorBufInfo != null && configDataActorBufInfo.Visible == BuffShowType.BuffShowType_Normal)
				{
					m_showBuffList.Add(buf);
				}
			}
		}
		SortShowBuffList();
		if (m_limitCount >= 0)
		{
			for (int num = m_showBuffList.Count - 1; num >= m_limitCount; num--)
			{
				m_showBuffList.RemoveAt(num);
			}
		}
	}

	private void SortShowBuffList()
	{
		for (int i = 0; i < m_showBuffList.Count; i++)
		{
			Buf buf = m_showBuffList.get_Item(i);
			if (ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId).IconBackgroundType == IconBackgroundType.IconBackgroundType_Special)
			{
				m_sortBuffList.Add(buf);
			}
		}
		for (int j = 0; j < m_sortBuffList.Count; j++)
		{
			m_showBuffList.Remove(m_sortBuffList.get_Item(j));
		}
		m_showBuffList.InsertRange(0, m_sortBuffList);
		m_sortBuffList.Clear();
		for (int k = 0; k < m_showBuffList.Count; k++)
		{
			Buf buf2 = m_showBuffList.get_Item(k);
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf2.BufId);
			if (configDataActorBufInfo.IconBackgroundType != IconBackgroundType.IconBackgroundType_Special && BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime))
			{
				m_sortBuffList.Add(buf2);
			}
		}
		for (int l = 0; l < m_sortBuffList.Count; l++)
		{
			m_showBuffList.Remove(m_sortBuffList.get_Item(l));
		}
		m_showBuffList.AddRange(m_sortBuffList);
		m_sortBuffList.Clear();
	}
}
