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

	public void Show(ConfigDataUnrealSeaStarRewardInfo _1, int _1, int _1, int _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			base.gameObject.SetActiveSafely(_1: false);
			return;
		}
		m_txtStarCount.SetTextSafely(_1.StarCount.ToString());
		RefreshTotalProgress(_1, _1, _1.StarCount);
		m_bCanGet = _1 && !_1;
		m_bHasGet = _1;
		m_Cfg = _1;
		m_activityID = _1;
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.Reward, out var _2);
		if (_2 != null && _2.Count > 0)
		{
			if (m_rwdItemCtrl == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_goItemRoot.transform);
				PrefabControllerCreater.CreateAllControllers(gameObject);
				m_rwdItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
				m_rwdItemCtrl.Init();
				RectTransform obj = m_rwdItemCtrl.transform as RectTransform;
				obj.anchorMin = Vector2.zero;
				obj.anchorMax = Vector2.one;
				Vector2 offsetMin = (obj.offsetMax = Vector2.zero);
				obj.offsetMin = offsetMin;
			}
			m_rwdItemCtrl.SetActiveSafely(_1: true);
			m_rwdItemCtrl.SetItemInfo(_2.get_Item(0));
			m_rwdItemCtrl.RegisterItemClickEvent(OnClick);
		}
		else if (m_rwdItemCtrl != null)
		{
			m_rwdItemCtrl.SetActiveSafely(_1: false);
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

	private void RefreshTotalProgress(int _1, int _1, int _1)
	{
		if (!(m_totalProgress == null))
		{
			int num = _1 - _1;
			if (num <= 0)
			{
				m_totalProgress.fillAmount = ((_1 >= _1) ? 1f : 0f);
			}
			else
			{
				m_totalProgress.fillAmount = Mathf.Clamp01((float)(_1 - _1) / (float)num);
			}
		}
	}

	public void OnClick(UIControllerBase _1)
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

	public void OnGetRwdAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		m_bCanGet = false;
		m_bHasGet = true;
		m_uiStateCtrl.SetToUIStateExtra("Got");
	}
}
