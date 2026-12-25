using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BFMissionBottomScoreItemUIController : MonoBehaviour
{
	private List<BagItem> m_temBagItems = new List<BagItem>();

	private int m_score;

	private CommonItemIconUIController mItemCtrl;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_uiStateCanGet;

	public Transform m_redMark;

	public Transform m_itemRoot;

	private event Action<int> m_eventOnClick;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_redMark = transform.Find("RedMark");
		m_itemRoot = transform.Find("ItemDummy");
		m_uiStateCanGet = transform.Find("EffectGroup").GetComponent<CommonUIStateController>();
	}

	public void UpdateInfo(int p1, int p2, Action<int> p3)
	{
		m_score = p1;
		m_eventOnClick = p3;
		m_temBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(p2, m_temBagItems);
		if (m_temBagItems.Count > 0)
		{
			Transform transform = null;
			if (m_itemRoot.childCount > 0)
			{
				transform = m_itemRoot.GetChild(0);
			}
			if (transform == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
				PrefabControllerCreater.CreateAllControllers(gameObject);
				gameObject.transform.SetParent(m_itemRoot, worldPositionStays: false);
				mItemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
			}
			if (mItemCtrl != null)
			{
				mItemCtrl.SetItemInfo(m_temBagItems.get_Item(0));
				mItemCtrl.Init();
				mItemCtrl.RegisterItemClickEvent(OnGetReward);
			}
		}
		bool flag = OperateBackFlowUtil.CanGetScoreReward(m_score);
		bool flag2 = OperateBackFlowUtil.HaveGotScoreReward(m_score);
		m_redMark.SetActiveSafely(OperateBackFlowUtil.CanGetScoreReward(m_score));
		m_stateCtrl.SetToUIStateExtra(flag2 ? "Got" : "Normal");
		m_uiStateCanGet.SetToUIStateExtra(flag ? "Show" : "Close");
	}

	private void OnGetReward(UIControllerBase p1)
	{
		if (OperateBackFlowUtil.CanGetScoreReward(m_score))
		{
			if (m_eventOnClick != null)
			{
				m_eventOnClick(m_score);
			}
		}
		else if (m_temBagItems.Count > 0)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_temBagItems.get_Item(0).m_type, m_temBagItems.get_Item(0).m_itemId, gameObject);
		}
	}
}
