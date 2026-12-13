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
		mDetailCtrl.SetActiveSafely(_1: false);
		m_fCollapseWidth = m_ItemCtrl.GetComponent<LayoutElement>().preferredWidth;
		m_fExpandWidth = m_ItemCtrl.GetComponent<LayoutElement>().preferredWidth + mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
	}

	public void SetRootControl(UnRealSeaUIController_OB39 _1)
	{
		rootCtrl = _1;
		mDetailCtrl.SetRootControl(_1);
	}

	public void SetExpand(bool _1)
	{
		if (_1)
		{
			m_uiState.SetToUIStateExtra("Show", false, false);
		}
		else
		{
			m_uiState.SetToUIStateExtra("Close", true, false);
		}
	}

	public void PlayShowState(float _1)
	{
		m_ItemCtrl.SetActiveSafely(_1: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(_1));
	}

	private IEnumerator DelayPlayState(float _1)
	{
		if (_1 > 0f)
		{
			yield return new WaitForSecondsRealtime(_1);
		}
		m_ItemCtrl.SetActiveSafely(_1: true);
		m_ItemCtrl.m_uiShowState.SetToUIStateExtra("Open");
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}
}
