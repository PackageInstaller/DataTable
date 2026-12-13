using System;
using System.Collections;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaItemContainer_ZhongQiuOB33 : UIControllerBase
{
	public float m_CollapseWidth;

	public float m_ExpandWidth;

	public UnRealSeaUICtrl_ZhongQiuOB33 m_RootCtrl;

	public UnRealSeaBookCoverUICtrl_ZhongQiuOB33 m_BookCoverCtrl;

	public UnRealSeaDetailUICtrl_ZhongQiuOB33 m_DetailCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_StateCtrl;

	[AutoBind("./BookFrontImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_BookCoverObj;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailGroupObj;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_DetailCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDetailUICtrl_ZhongQiuOB33>(m_DetailGroupObj);
		m_DetailCtrl.SetActiveSafely(_1: false);
		m_BookCoverCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBookCoverUICtrl_ZhongQiuOB33>(m_BookCoverObj);
		m_CollapseWidth = m_BookCoverCtrl.GetComponent<LayoutElement>().preferredWidth;
		m_ExpandWidth = m_BookCoverCtrl.GetComponent<LayoutElement>().preferredWidth + m_DetailCtrl.GetComponent<LayoutElement>().preferredWidth;
	}

	public void SetRootControl(UnRealSeaUICtrl_ZhongQiuOB33 _1)
	{
		m_RootCtrl = _1;
		if ((bool)m_DetailCtrl)
		{
			m_DetailCtrl.SetRootControl(_1);
		}
	}

	public void SetBookCoverOnSelectEvent(Action<ConfigDataUnrealSeaInfo> _1)
	{
		if ((bool)m_BookCoverCtrl)
		{
			m_BookCoverCtrl.OnSelect = _1;
		}
	}

	public void ShowBookCover(ConfigDataUnrealSeaInfo _1, int _1, bool _1, bool _1, bool _1, bool _1)
	{
		if ((bool)m_BookCoverCtrl)
		{
			m_BookCoverCtrl.Show(_1, _1, _1, _1, _1, _1);
		}
	}

	public void ShowDetail(ConfigDataUnrealSeaInfo _1, ConfigDataUnrealSeaSetting _1)
	{
		if ((bool)m_DetailCtrl)
		{
			m_DetailCtrl.Show(_1, _1);
		}
	}

	public void SetExpand(bool _1)
	{
		if (_1)
		{
			m_StateCtrl.SetToUIStateExtra("Show", false, false);
		}
		else
		{
			m_StateCtrl.SetToUIStateExtra("Close", true, false);
		}
	}

	public void PlayFadeInAnim(float _1)
	{
		if ((bool)m_BookCoverCtrl)
		{
			m_BookCoverCtrl.SetActiveSafely(_1: false);
			StopAllCoroutines();
			StartCoroutine(DelayPlayFadeInAnim(_1));
		}
	}

	private IEnumerator DelayPlayFadeInAnim(float _1)
	{
		if (_1 > 0f)
		{
			yield return new WaitForSecondsRealtime(_1);
		}
		m_BookCoverCtrl.SetActiveSafely(_1: true);
		m_BookCoverCtrl.PlayFadeInAnim();
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}
}
