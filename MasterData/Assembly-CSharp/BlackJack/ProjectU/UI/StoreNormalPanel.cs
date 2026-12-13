using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreNormalPanel<T, D> : UIControllerBase where T : StoreItem<D>
{
	public Action<IStore> OnStoreChange;

	public List<CurrencyType> useCurrency = new List<CurrencyType>();

	public UIItemList<T> m_ItemList = new UIItemList<T>();

	public UIItemList<ShevlesUI> m_ItemShelvesList = new UIItemList<ShevlesUI>();

	public int m_iItemColumnCount;

	public GameObject m_ItemShelvesRoot;

	public GameObject m_ItemShelvesProtype;

	public GameObject m_ItemRoot;

	public GameObject m_ItemProtype;

	public List<Animator> m_grigtweenAnimators = new List<Animator>();

	public float m_fgrigTimeScroll;

	public IScrollWheel m_contentscrollrc;

	private bool m_isGearScrollingSoundPlaying;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void Create(GameObject _1, GameObject _1, GameObject _1, GameObject _1, GameObject _1, int _1, int _1 = 32, Action<GameObject, bool> _1 = null)
	{
		m_iItemColumnCount = _1;
		m_ItemShelvesRoot = _1;
		m_ItemShelvesProtype = _1;
		m_ItemRoot = _1;
		m_ItemProtype = _1;
		m_ItemList.Create(_1, m_ItemRoot.transform, m_ItemProtype, _1, _1: false, _1);
		if (_1 != null)
		{
			m_ItemShelvesList.Create(_1, _1.transform, _1, _1 / _1 + 1);
		}
	}

	public void CreateeGeer(Animator[] _1, ScrollRect _1)
	{
		if (_1 != null)
		{
			m_grigtweenAnimators.Clear();
			for (int i = 0; i < _1.Length; i++)
			{
				m_grigtweenAnimators.Add(_1[i]);
			}
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.RemoveListener(OnScroll);
			}
			m_contentscrollrc = new ScrollDragByScrollRc
			{
				mRc = _1
			};
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.AddListener(OnScroll);
			}
			EnableWheel(false);
		}
	}

	public void CreateeGeer(Animator[] _1, LoopScrollRect _1)
	{
		if (_1 != null)
		{
			m_grigtweenAnimators.Clear();
			for (int i = 0; i < _1.Length; i++)
			{
				m_grigtweenAnimators.Add(_1[i]);
			}
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.RemoveListener(OnScroll);
			}
			m_contentscrollrc = new ScrollDragByLoopScrollRc
			{
				mRc = _1
			};
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.AddListener(OnScroll);
			}
			EnableWheel(false);
		}
	}

	public void Refresh()
	{
		if (gameObject.activeSelf)
		{
			OnRefresh();
		}
	}

	public void OnScroll(Vector2 _1)
	{
		EnableWheel(_1: true, m_contentscrollrc.velocity.y);
		m_fgrigTimeScroll = 0.2f;
	}

	public virtual void SelectGoods(int _1)
	{
	}

	public virtual void OnRefresh()
	{
	}

	public void FillContent(List<D> _1)
	{
		m_ItemList.ClearItem();
		for (int i = 0; i < _1.Count; i++)
		{
			m_ItemList.CreateItem().FillItem(_1.get_Item(i));
		}
		FillShelve(_1.Count);
	}

	public void FillShelve(int _1)
	{
		m_ItemShelvesList.ClearItem();
		int num = 0;
		if (m_ItemShelvesRoot != null && m_iItemColumnCount > 0)
		{
			num = (int)Math.Ceiling((float)_1 / (float)m_iItemColumnCount);
		}
		for (int i = 0; i < num; i++)
		{
			m_ItemShelvesList.CreateItem();
		}
	}

	public void EnableWheel(bool _1, float _1 = 0f)
	{
		if (m_grigtweenAnimators.Count == 0)
		{
			return;
		}
		foreach (Animator grigtweenAnimator in m_grigtweenAnimators)
		{
			if (!_1)
			{
				grigtweenAnimator.StopPlayback();
				grigtweenAnimator.enabled = false;
				AudioPlayUtility.Stop3DSound("", grigtweenAnimator.gameObject, 300);
				m_isGearScrollingSoundPlaying = false;
				AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", 0f, grigtweenAnimator.gameObject);
				continue;
			}
			grigtweenAnimator.enabled = true;
			grigtweenAnimator.StartPlayback();
			float f = (grigtweenAnimator.speed = Mathf.Clamp(_1 / 800f, -3f, 3f));
			if ((double)Mathf.Abs(f) < 0.1)
			{
				if (m_isGearScrollingSoundPlaying)
				{
					AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(f), grigtweenAnimator.gameObject);
					AudioPlayUtility.Stop3DSound("", grigtweenAnimator.gameObject, 300);
					m_isGearScrollingSoundPlaying = false;
				}
			}
			else
			{
				if (!m_isGearScrollingSoundPlaying)
				{
					AudioPlayUtility.Play3DSound("UI_Jiaoyi_GearWheel_Scroll", grigtweenAnimator.gameObject);
					m_isGearScrollingSoundPlaying = true;
				}
				AudioPlayUtility.SetRTPC("RTPC_StoreGearScrollSpeed", Mathf.Abs(f), grigtweenAnimator.gameObject);
			}
		}
	}

	public virtual void Update()
	{
		if (m_grigtweenAnimators.Count > 0 && m_fgrigTimeScroll > 0f)
		{
			m_fgrigTimeScroll -= Time.deltaTime;
			if (m_fgrigTimeScroll < 0f)
			{
				EnableWheel(false);
			}
		}
	}
}
