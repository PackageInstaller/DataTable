using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaStarItemUICtrl : UIControllerBase
{
	private CommonItemIconUIController m_rwdItemCtrl;

	private ConfigDataUnrealSeaStarRewardInfo m_Cfg;

	private int m_activityID;

	private bool m_bCanGet;

	private bool m_bHasGet;

	[AutoBind("./CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtStarCount;

	[AutoBind("./ProgressBar", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_totalProgress;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(ConfigDataUnrealSeaStarRewardInfo p1, int p2, int p3, int p4, bool p5, bool p6)
	{
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_txtStarCount.SetTextSafely(p1.StarCount.ToString());
		RefreshTotalProgress(p3, p4, p1.StarCount);
		m_bCanGet = p5 && !p6;
		m_bHasGet = p6;
		m_Cfg = p1;
		m_activityID = p2;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.Reward, out var p7);
		if (p7 != null && p7.Count > 0)
		{
			if (m_rwdItemCtrl == null)
			{
				GameObject p8 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_goItemRoot.transform);
				PrefabControllerCreater.CreateAllControllers(p8);
				m_rwdItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p8);
				m_rwdItemCtrl.Init();
				RectTransform obj = m_rwdItemCtrl.transform as RectTransform;
				obj.anchorMin = Vector2.zero;
				obj.anchorMax = Vector2.one;
				Vector2 offsetMin = (obj.offsetMax = Vector2.zero);
				obj.offsetMin = offsetMin;
			}
			m_rwdItemCtrl.SetActiveSafely(p2: true);
			m_rwdItemCtrl.SetItemInfo(p7.get_Item(0));
			m_rwdItemCtrl.RegisterItemClickEvent(OnClick);
		}
		else if (m_rwdItemCtrl != null)
		{
			m_rwdItemCtrl.SetActiveSafely(p2: false);
		}
		if (m_bCanGet)
		{
			m_uiStateCtrl.SetToUIStateExtra("CanGet");
		}
		else if (m_bHasGet)
		{
			m_uiStateCtrl.SetToUIStateExtra("Got");
		}
		else
		{
			m_uiStateCtrl.SetToUIStateExtra("Normal");
		}
	}

	private void RefreshTotalProgress(int p1, int p2, int p3)
	{
		if (!(m_totalProgress == null))
		{
			int num = p3 - p2;
			if (num <= 0)
			{
				m_totalProgress.fillAmount = ((p1 >= p3) ? 1f : 0f);
			}
			else
			{
				m_totalProgress.fillAmount = Mathf.Clamp01((float)(p1 - p2) / (float)num);
			}
		}
	}

	public void OnClick(UIControllerBase p1)
	{
		if (m_Cfg != null)
		{
			if (m_bCanGet && !m_bHasGet)
			{
				UnRealSeaPickStarRwdNetTask unRealSeaPickStarRwdNetTask = new UnRealSeaPickStarRwdNetTask(m_activityID, m_Cfg.ID);
				unRealSeaPickStarRwdNetTask.EventOnUnrealSeaReceiveStarRewardAck = OnGetRwdAck;
				unRealSeaPickStarRwdNetTask.Start();
			}
			else if (m_rwdItemCtrl != null)
			{
				m_rwdItemCtrl.OnDefaultItemIconClickEvent(m_rwdItemCtrl);
			}
		}
	}

	public void OnGetRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (p3 != null && p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		m_bCanGet = false;
		m_bHasGet = true;
		m_uiStateCtrl.SetToUIStateExtra("Got");
	}
}
