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
		m_DetailCtrl.SetActiveSafely(p2: false);
		m_BookCoverCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaBookCoverUICtrl_ZhongQiuOB33>(m_BookCoverObj);
		m_CollapseWidth = m_BookCoverCtrl.GetComponent<LayoutElement>().preferredWidth;
		m_ExpandWidth = m_BookCoverCtrl.GetComponent<LayoutElement>().preferredWidth + m_DetailCtrl.GetComponent<LayoutElement>().preferredWidth;
	}

	public void SetRootControl(UnRealSeaUICtrl_ZhongQiuOB33 p1)
	{
		m_RootCtrl = p1;
		if ((bool)m_DetailCtrl)
		{
			m_DetailCtrl.SetRootControl(p1);
		}
	}

	public void SetBookCoverOnSelectEvent(Action<ConfigDataUnrealSeaInfo> p1)
	{
		if ((bool)m_BookCoverCtrl)
		{
			m_BookCoverCtrl.OnSelect = p1;
		}
	}

	public void ShowBookCover(ConfigDataUnrealSeaInfo p1, int p2, bool p3, bool p4, bool p5, bool p6)
	{
		if ((bool)m_BookCoverCtrl)
		{
			m_BookCoverCtrl.Show(p1, p2, p3, p4, p5, p6);
		}
	}

	public void ShowDetail(ConfigDataUnrealSeaInfo p1, ConfigDataUnrealSeaSetting p2)
	{
		if ((bool)m_DetailCtrl)
		{
			m_DetailCtrl.Show(p1, p2);
		}
	}

	public void SetExpand(bool p1)
	{
		if (p1)
		{
			m_StateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		else
		{
			m_StateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
		}
	}

	public void PlayFadeInAnim(float p1)
	{
		if ((bool)m_BookCoverCtrl)
		{
			m_BookCoverCtrl.SetActiveSafely(p2: false);
			StopAllCoroutines();
			StartCoroutine(DelayPlayFadeInAnim(p1));
		}
	}

	private IEnumerator DelayPlayFadeInAnim(float p1)
	{
		if (p1 > 0f)
		{
			yield return new WaitForSecondsRealtime(p1);
		}
		m_BookCoverCtrl.SetActiveSafely(p2: true);
		m_BookCoverCtrl.PlayFadeInAnim();
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}
}
