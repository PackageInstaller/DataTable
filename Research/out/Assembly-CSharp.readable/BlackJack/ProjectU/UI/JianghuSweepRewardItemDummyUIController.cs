using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuSweepRewardItemDummyUIController : MonoBehaviour
{
	private bool m_isRare;

	private JianghuSweepRewardItemUIController m_blueCtrl;

	private JianghuSweepRewardItemUIController m_goldCtrl;

	public bool IsRare => m_isRare;

	public int ItemId
	{
		get
		{
			if (!m_isRare)
			{
				return m_blueCtrl.ItemId;
			}
			return m_goldCtrl.ItemId;
		}
	}

	public JianghuSweepRewardItemUIController SweepRewardItemCtrl
	{
		get
		{
			if (!m_isRare)
			{
				return m_blueCtrl;
			}
			return m_goldCtrl;
		}
	}

	public void Init(GameObject p1, GameObject p2, Action<UIControllerBase> p3)
	{
		m_blueCtrl = GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(GameObjectInstanteUtil.Instantiate(p1, gameObject.transform));
		m_goldCtrl = GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(GameObjectInstanteUtil.Instantiate(p2, gameObject.transform));
		m_blueCtrl.Init(p3);
		m_goldCtrl.Init(p3);
	}

	public void UpdateItem(int p1, int p2, int p3, bool p4)
	{
		m_isRare = p4;
		m_blueCtrl.gameObject.SetActiveSafely(!m_isRare);
		m_goldCtrl.gameObject.SetActiveSafely(m_isRare);
		(m_isRare ? m_goldCtrl : m_blueCtrl).UpdateItem(p1, p2, p3);
	}

	public void AddSweepInfo(int p1, int p2, int p3)
	{
	}

	public void RefreshItem()
	{
		(m_isRare ? m_goldCtrl : m_blueCtrl).RefreshItem();
	}

	public void SetItemSelected(int p1)
	{
		(m_isRare ? m_goldCtrl : m_blueCtrl).SetItemSelected(p1);
	}
}
