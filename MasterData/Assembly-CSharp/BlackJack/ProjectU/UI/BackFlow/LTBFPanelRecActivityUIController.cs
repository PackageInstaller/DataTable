using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelRecActivityUIController : LTBFPanelBaseUIController
{
	private GameObjectPool<RecActivityItemUIController> m_activityRecItems = new GameObjectPool<RecActivityItemUIController>();

	private RecActivityPreviewUIController m_previewUICtrl;

	private int[] m_recItemInfoIds;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recItemsRoot;

	[AutoBind("./ScrollView/Viewport/Content/ActivityRecommendItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activityRecItemProto;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_recScrollRect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_activityRecItems.Setup(m_activityRecItemProto, m_recItemsRoot);
		m_activityRecItemProto.SetActiveSafely(_1: false);
	}

	public void InitRecInfo(int[] _1, RecActivityPreviewUIController _1)
	{
		m_recItemInfoIds = _1;
		m_previewUICtrl = _1;
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		if (m_previewUICtrl == null)
		{
			Debug.LogError("m_previewUICtrl is null！");
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		float verticalNormalizedPosition = m_recScrollRect.verticalNormalizedPosition;
		m_activityRecItems.Deactive();
		int[] recItemInfoIds = m_recItemInfoIds;
		foreach (int num in recItemInfoIds)
		{
			RecActivityItemUIController recActivityItemUIController = m_activityRecItems.Allocate();
			recActivityItemUIController.SetPreviewClickReward(_1, num);
			recActivityItemUIController.ActionOnRecActivityPreview = OnRecActivityPreview;
			recActivityItemUIController.ActionOnRecActivityPreviewReward = OnRecActivityPreview;
		}
		if (_1)
		{
			m_previewUICtrl.HidePreview();
		}
		else if (m_previewUICtrl.isActiveAndEnabled)
		{
			m_previewUICtrl.ShowPreview(_1, m_previewUICtrl.RecPreviewInfoId);
		}
		m_recScrollRect.verticalNormalizedPosition = (_1 ? 1f : verticalNormalizedPosition);
	}

	private void OnRecActivityPreview(ConfigDataBackFlowActivity _1, int _1)
	{
		m_previewUICtrl.ShowPreview(_1, _1);
	}
}
