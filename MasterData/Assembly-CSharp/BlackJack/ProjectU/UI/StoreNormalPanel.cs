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

	public void Create(GameObject p1, GameObject p2, GameObject p3, GameObject p4, GameObject p5, int p6, int p7 = 32, Action<GameObject, bool> p8 = null)
	{
		m_iItemColumnCount = p6;
		m_ItemShelvesRoot = p1;
		m_ItemShelvesProtype = p2;
		m_ItemRoot = p4;
		m_ItemProtype = p5;
		m_ItemList.Create(p3, m_ItemRoot.transform, m_ItemProtype, p7, p5: false, p8);
		if (p1 != null)
		{
			m_ItemShelvesList.Create(p1, p1.transform, p2, p7 / p6 + 1);
		}
	}

	public void CreateeGeer(Animator[] p1, ScrollRect p2)
	{
		if (p1 != null)
		{
			m_grigtweenAnimators.Clear();
			for (int i = 0; i < p1.Length; i++)
			{
				m_grigtweenAnimators.Add(p1[i]);
			}
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.RemoveListener(OnScroll);
			}
			m_contentscrollrc = new ScrollDragByScrollRc
			{
				mRc = p2
			};
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.AddListener(OnScroll);
			}
			EnableWheel(p1: false);
		}
	}

	public void CreateeGeer(Animator[] p1, LoopScrollRect p2)
	{
		if (p1 != null)
		{
			m_grigtweenAnimators.Clear();
			for (int i = 0; i < p1.Length; i++)
			{
				m_grigtweenAnimators.Add(p1[i]);
			}
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.RemoveListener(OnScroll);
			}
			m_contentscrollrc = new ScrollDragByLoopScrollRc
			{
				mRc = p2
			};
			if (m_contentscrollrc != null)
			{
				m_contentscrollrc.evt.AddListener(OnScroll);
			}
			EnableWheel(p1: false);
		}
	}

	public void Refresh()
	{
		if (gameObject.activeSelf)
		{
			OnRefresh();
		}
	}

	public void OnScroll(Vector2 p1)
	{
		EnableWheel(p1: true, m_contentscrollrc.velocity.y);
		m_fgrigTimeScroll = 0.2f;
	}

	public virtual void SelectGoods(int p1)
	{
	}

	public virtual void OnRefresh()
	{
	}

	public void FillContent(List<D> p1)
	{
		m_ItemList.ClearItem();
		for (int i = 0; i < p1.Count; i++)
		{
			m_ItemList.CreateItem().FillItem(p1.get_Item(i));
		}
		FillShelve(p1.Count);
	}

	public void FillShelve(int p1)
	{
		m_ItemShelvesList.ClearItem();
		int num = 0;
		if (m_ItemShelvesRoot != null && m_iItemColumnCount > 0)
		{
			num = (int)Math.Ceiling((float)p1 / (float)m_iItemColumnCount);
		}
		for (int i = 0; i < num; i++)
		{
			m_ItemShelvesList.CreateItem();
		}
	}

	public void EnableWheel(bool p1, float p2 = 0f)
	{
		if (m_grigtweenAnimators.Count == 0)
		{
			return;
		}
		foreach (Animator grigtweenAnimator in m_grigtweenAnimators)
		{
			if (!p1)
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
			float f = (grigtweenAnimator.speed = Mathf.Clamp(p2 / 800f, -3f, 3f));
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
				EnableWheel(p1: false);
			}
		}
	}
}
