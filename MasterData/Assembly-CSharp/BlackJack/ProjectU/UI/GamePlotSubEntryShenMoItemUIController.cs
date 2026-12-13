using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntryShenMoItemUIController : UIControllerBase
{
	private GameObject m_itemUpPrefab;

	private GameObject m_itemDownPrefab;

	private GamePlotSubEntryShenMoDetailItemBase m_detailCtrl;

	private bool m_detailIsUp;

	[AutoBind("./ItemDummyup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upDummy;

	[AutoBind("./ItemDummyDown", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downDummy;

	[AutoBind("./ImageUp", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upArrow;

	[AutoBind("./ImageDown", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downArrow;

	public int ItemInfoId
	{
		get
		{
			if (m_detailCtrl == null)
			{
				return 0;
			}
			return m_detailCtrl.ItemInfoId;
		}
	}

	public Action<int, int> ActionOnItemClick { get; set; }

	public void Init(GameObject _1, GameObject _1)
	{
		m_itemUpPrefab = _1;
		m_itemDownPrefab = _1;
	}

	public void UpdateView(GamePlotSubEntryShenMoDisplayItem _1)
	{
		if (_1 == null || _1.ItemInfo == null)
		{
			ClearDetail();
			SetArrowState(false, false);
			return;
		}
		SetArrowState(_1.IsUp, !_1.IsUp);
		EnsureDetailItem(_1.IsUp);
		if (m_detailCtrl != null)
		{
			m_detailCtrl.UpdateView(_1.ItemInfo, _1.TabId, _1.CatalogInfoId);
			int _2 = 0;
			int _3 = 0;
			GameStaticVar.gamePlayer._0024MXd(_1.CatalogInfoId, out _2, out _3);
			float num = ((_2 == 0) ? 0f : ((float)_3 / (float)_2));
			m_detailCtrl.UpdateProgress(num);
		}
	}

	private void EnsureDetailItem(bool _1)
	{
		Transform transform = (_1 ? m_upDummy : m_downDummy);
		GameObject gameObject = (_1 ? m_itemUpPrefab : m_itemDownPrefab);
		if (!(transform == null) && !(gameObject == null) && (!(m_detailCtrl != null) || m_detailIsUp != _1))
		{
			ClearDetail();
			Transform transform2 = GameObjectInstanteUtil.Instantiate(gameObject.transform);
			transform2.SetParent(transform, worldPositionStays: false);
			transform2.gameObject.SetActiveSafely(_1: true);
			transform.SetActiveSafely(_1: true);
			if (_1)
			{
				m_detailCtrl = GameObjectUtility.AddControllerToGameObject<GamePlotSubEntryShenMoItemUpUIController>(transform2.gameObject);
			}
			else
			{
				m_detailCtrl = GameObjectUtility.AddControllerToGameObject<GamePlotSubEntryShenMoItemDownUIController>(transform2.gameObject);
			}
			m_detailCtrl.ActionOnItemClick = OnItemClick;
			m_detailIsUp = _1;
		}
	}

	private void ClearDetail()
	{
		if (m_upDummy != null)
		{
			for (int num = m_upDummy.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(m_upDummy.GetChild(num).gameObject);
			}
		}
		if (m_downDummy != null)
		{
			for (int num2 = m_downDummy.childCount - 1; num2 >= 0; num2--)
			{
				UnityEngine.Object.Destroy(m_downDummy.GetChild(num2).gameObject);
			}
		}
		m_detailCtrl = null;
	}

	private void SetArrowState(bool _1, bool _1)
	{
		if (m_upArrow != null)
		{
			m_upArrow.gameObject.SetActiveSafely(_1);
		}
		if (m_downArrow != null)
		{
			m_downArrow.gameObject.SetActiveSafely(_1);
		}
	}

	private void OnItemClick(int _1, int _1)
	{
		ActionOnItemClick?.Invoke(_1, _1);
	}
}
