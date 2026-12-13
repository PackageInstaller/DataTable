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

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetCardClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnBook", _1);
	}

	public void PlayShow(bool _1, float _1 = 0f)
	{
		if (!_1 || _1 <= 0f)
		{
			m_stateCtrl.SetToUIStateExtra(ShowStateName, true);
			gameObject.GetComponent<CanvasGroup>().SetAlpha(1f);
		}
		else
		{
			gameObject.GetComponent<CanvasGroup>().SetAlpha(0f);
			PlayShowDelay(_1);
		}
	}

	private void PlayShowDelay(float _1)
	{
		if (m_doPlayShowDelay != null)
		{
			StopCoroutine(m_doPlayShowDelay);
		}
		m_doPlayShowDelay = DoPlayShowDelay(Mathf.Max(0f, _1));
		StartCoroutine(m_doPlayShowDelay);
	}

	private IEnumerator DoPlayShowDelay(float _1)
	{
		yield return new WaitForSeconds(_1);
		m_stateCtrl.SetToUIStateExtra(ShowStateName);
	}
}
