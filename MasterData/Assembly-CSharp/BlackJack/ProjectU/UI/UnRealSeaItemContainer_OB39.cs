using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaItemContainer_OB39 : UIControllerBase
{
	public UnRealSeaUIController_OB39 rootCtrl;

	public UnRealSeaBookCoverUICtrl_OB39 m_ItemCtrl;

	public UnRealSeaDetailUICtrl_OB39 mDetailCtrl;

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
		mDetailCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDetailUICtrl_OB39>(m_DetailObj);
		m_ItemCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBookCoverUICtrl_OB39>(m_ItemObj);
		mDetailCtrl.SetActiveSafely(p2: false);
		m_fCollapseWidth = m_ItemCtrl.GetComponent<LayoutElement>().preferredWidth;
		m_fExpandWidth = m_ItemCtrl.GetComponent<LayoutElement>().preferredWidth + mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
	}

	public void SetRootControl(UnRealSeaUIController_OB39 p1)
	{
		rootCtrl = p1;
		mDetailCtrl.SetRootControl(p1);
	}

	public void SetExpand(bool p1)
	{
		if (p1)
		{
			m_uiState.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Close", p2: true, p3: false);
		}
	}

	public void PlayShowState(float p1)
	{
		m_ItemCtrl.SetActiveSafely(p2: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(p1));
	}

	private IEnumerator DelayPlayState(float p1)
	{
		if (p1 > 0f)
		{
			yield return new WaitForSecondsRealtime(p1);
		}
		m_ItemCtrl.SetActiveSafely(p2: true);
		m_ItemCtrl.m_uiShowState.SetToUIStateExtra("Open");
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}
}
