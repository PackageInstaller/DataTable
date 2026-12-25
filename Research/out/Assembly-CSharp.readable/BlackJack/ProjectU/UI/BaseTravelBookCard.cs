using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class BaseTravelBookCard : UIControllerBase
{
	private IEnumerator m_doPlayShowDelay;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Book", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBook;

	[AutoBind("./Book", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBook;

	public ConfigDataHomeTravelNoteInfo NoteVO { get; set; }

	protected abstract string ShowStateName { get; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetCardClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnBook", p1);
	}

	public void PlayShow(bool p1, float p2 = 0f)
	{
		if (!p1 || p2 <= 0f)
		{
			m_stateCtrl.SetToUIStateExtra(ShowStateName, p2: true);
			gameObject.GetComponent<CanvasGroup>().SetAlpha(1f);
		}
		else
		{
			gameObject.GetComponent<CanvasGroup>().SetAlpha(0f);
			PlayShowDelay(p2);
		}
	}

	private void PlayShowDelay(float p1)
	{
		if (m_doPlayShowDelay != null)
		{
			StopCoroutine(m_doPlayShowDelay);
		}
		m_doPlayShowDelay = DoPlayShowDelay(Mathf.Max(0f, p1));
		StartCoroutine(m_doPlayShowDelay);
	}

	private IEnumerator DoPlayShowDelay(float p1)
	{
		yield return new WaitForSeconds(p1);
		m_stateCtrl.SetToUIStateExtra(ShowStateName);
	}
}
