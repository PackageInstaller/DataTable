using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaItemContainer_V3 : UIControllerBase
{
	public UnRealSeaItemUICtrl_V3 m_ItemCtrl;

	public UnRealSeaDetailUICtrl_V3 mDetailCtrl;

	public float m_fCollapseWidth;

	public float m_fExpandWidth;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BookFrontImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemObj;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj;

	[AutoBind("./PaperImageBack", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCatalogueBk;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mDetailCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDetailUICtrl_V3>(m_DetailObj);
		m_ItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_V3>(m_ItemObj);
		mDetailCtrl.SetActiveSafely(p2: false);
		m_fCollapseWidth = m_ItemCtrl.GetComponent<LayoutElement>().preferredWidth;
		m_fExpandWidth = m_ItemCtrl.GetComponent<LayoutElement>().preferredWidth + mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
	}

	public void SetExpand(bool p1)
	{
		if (p1)
		{
			m_uiState.SetToUIStateExtra("Show", p2: true);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Close", p2: true);
		}
		m_goCatalogueBk.SetActiveSafely(p1);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}
}
