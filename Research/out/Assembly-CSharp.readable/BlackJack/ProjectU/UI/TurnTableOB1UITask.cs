using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TurnTableOB1UITask(string p1) : TurnTableOB0UITask(typeof(TurnTableOB1UITask).Name)
{
	private TurnTableOB1UIController m_uiHeadIconCtrl;

	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TurnTableOB1DetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/CatWishUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TurnTableOB1DetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TurnTableOB0UIController"),
			m_ctrlName = "TurnTableOB0UIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public new static void StartTask(ulong p1, UIIntent p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(TurnTableOB1UITask).Name);
		uIIntentReturnable.SetParam("keyInstance", p1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitOtherCtrls()
	{
		m_uiTimelineCtrl = MainLayer.LayerPrefabRoot.gameObject.AddComponent<TurnTableOB1TimelineUIController>();
		m_uiAllrewardsCtrl = MainLayer.LayerPrefabRoot.gameObject.AddComponent<TurnTableAllRewardUIController>();
		m_uiHeadIconCtrl = GameObjectUtility.AddControllerToGameObject<TurnTableOB1UIController>(MainLayer.LayerPrefabRoot.gameObject);
	}

	protected override void UpdateView()
	{
		base.UpdateView();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_uiHeadIconCtrl.UpdateHeadImage(m_instanceId);
		}
	}
}
