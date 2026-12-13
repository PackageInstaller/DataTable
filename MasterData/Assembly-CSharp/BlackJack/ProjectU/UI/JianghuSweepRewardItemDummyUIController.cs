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

	public void Init(GameObject _1, GameObject _1, Action<UIControllerBase> _1)
	{
		m_blueCtrl = GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(GameObjectInstanteUtil.Instantiate(_1, gameObject.transform));
		m_goldCtrl = GameObjectUtility.AddControllerToGameObject<JianghuSweepRewardItemUIController>(GameObjectInstanteUtil.Instantiate(_1, gameObject.transform));
		m_blueCtrl.Init(_1);
		m_goldCtrl.Init(_1);
	}

	public void UpdateItem(int _1, int _1, int _1, bool _1)
	{
		m_isRare = _1;
		m_blueCtrl.gameObject.SetActiveSafely(!m_isRare);
		m_goldCtrl.gameObject.SetActiveSafely(m_isRare);
		(m_isRare ? m_goldCtrl : m_blueCtrl).UpdateItem(_1, _1, _1);
	}

	public void AddSweepInfo(int _1, int _1, int _1)
	{
	}

	public void RefreshItem()
	{
		(m_isRare ? m_goldCtrl : m_blueCtrl).RefreshItem();
	}

	public void SetItemSelected(int _1)
	{
		(m_isRare ? m_goldCtrl : m_blueCtrl).SetItemSelected(_1);
	}
}
