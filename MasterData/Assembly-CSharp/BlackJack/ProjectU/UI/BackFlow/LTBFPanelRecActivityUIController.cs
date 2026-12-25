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
		m_activityRecItemProto.SetActiveSafely(p2: false);
	}

	public void InitRecInfo(int[] p1, RecActivityPreviewUIController p2)
	{
		m_recItemInfoIds = p1;
		m_previewUICtrl = p2;
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		if (m_previewUICtrl == null)
		{
			Debug.LogError("m_previewUICtrl is null！");
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		float verticalNormalizedPosition = m_recScrollRect.verticalNormalizedPosition;
		m_activityRecItems.Deactive();
		int[] recItemInfoIds = m_recItemInfoIds;
		foreach (int p3 in recItemInfoIds)
		{
			RecActivityItemUIController recActivityItemUIController = m_activityRecItems.Allocate();
			recActivityItemUIController.SetPreviewClickReward(p1, p3);
			recActivityItemUIController.ActionOnRecActivityPreview = OnRecActivityPreview;
			recActivityItemUIController.ActionOnRecActivityPreviewReward = OnRecActivityPreview;
		}
		if (p2)
		{
			m_previewUICtrl.HidePreview();
		}
		else if (m_previewUICtrl.isActiveAndEnabled)
		{
			m_previewUICtrl.ShowPreview(p1, m_previewUICtrl.RecPreviewInfoId);
		}
		m_recScrollRect.verticalNormalizedPosition = (p2 ? 1f : verticalNormalizedPosition);
	}

	private void OnRecActivityPreview(ConfigDataBackFlowActivity p1, int p2)
	{
		m_previewUICtrl.ShowPreview(p1, p2);
	}
}
