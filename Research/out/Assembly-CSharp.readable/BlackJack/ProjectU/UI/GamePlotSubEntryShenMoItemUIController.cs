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

	public void Init(GameObject p1, GameObject p2)
	{
		m_itemUpPrefab = p1;
		m_itemDownPrefab = p2;
	}

	public void UpdateView(GamePlotSubEntryShenMoDisplayItem p1)
	{
		if (p1 == null || p1.ItemInfo == null)
		{
			ClearDetail();
			SetArrowState(p1: false, p2: false);
			return;
		}
		SetArrowState(p1.IsUp, !p1.IsUp);
		EnsureDetailItem(p1.IsUp);
		if (m_detailCtrl != null)
		{
			m_detailCtrl.UpdateView(p1.ItemInfo, p1.TabId, p1.CatalogInfoId);
			int p2 = 0;
			int p3 = 0;
			GameStaticVar.gamePlayer._0024YdD(p1.CatalogInfoId, out p2, out p3);
			float p4 = ((p2 == 0) ? 0f : ((float)p3 / (float)p2));
			m_detailCtrl.UpdateProgress(p4);
		}
	}

	private void EnsureDetailItem(bool p1)
	{
		Transform transform = (p1 ? m_upDummy : m_downDummy);
		GameObject gameObject = (p1 ? m_itemUpPrefab : m_itemDownPrefab);
		if (!(transform == null) && !(gameObject == null) && (!(m_detailCtrl != null) || m_detailIsUp != p1))
		{
			ClearDetail();
			Transform transform2 = GameObjectInstanteUtil.Instantiate(gameObject.transform);
			transform2.SetParent(transform, worldPositionStays: false);
			transform2.gameObject.SetActiveSafely(p2: true);
			transform.SetActiveSafely(p2: true);
			if (p1)
			{
				m_detailCtrl = GameObjectUtility.AddControllerToGameObject<GamePlotSubEntryShenMoItemUpUIController>(transform2.gameObject);
			}
			else
			{
				m_detailCtrl = GameObjectUtility.AddControllerToGameObject<GamePlotSubEntryShenMoItemDownUIController>(transform2.gameObject);
			}
			m_detailCtrl.ActionOnItemClick = OnItemClick;
			m_detailIsUp = p1;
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

	private void SetArrowState(bool p1, bool p2)
	{
		if (m_upArrow != null)
		{
			m_upArrow.gameObject.SetActiveSafely(p1);
		}
		if (m_downArrow != null)
		{
			m_downArrow.gameObject.SetActiveSafely(p2);
		}
	}

	private void OnItemClick(int p1, int p2)
	{
		ActionOnItemClick?.Invoke(p1, p2);
	}
}
