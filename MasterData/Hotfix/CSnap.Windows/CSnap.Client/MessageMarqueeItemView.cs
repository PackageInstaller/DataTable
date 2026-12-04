using System;
using System.Collections;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MessageMarqueeItemView : AUIItemView
{
	[SerializeField]
	private RectTransform maskTrans;

	[SerializeField]
	private UITextMeshPro tipsText;

	public bool isPlay;

	private Action PlayEnd;

	private const float Padding_H = -10f;

	[SerializeField]
	private float Speed = 500f;

	private uint _moveTimerId;

	public void TipsIn(string tips, Action callback)
	{
		UIUtils.SetActive(gameObject, flag: false);
		tipsText.SetText(tips);
		PlayEnd = callback;
		if (!isPlay)
		{
			_moveTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(coMove());
		}
	}

	public void TipsOut()
	{
		UIUtils.SetActive(gameObject, flag: false);
	}

	public void ClearData()
	{
		isPlay = false;
		if (_moveTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_moveTimerId);
			_moveTimerId = 0u;
		}
	}

	private IEnumerator coMove()
	{
		isPlay = true;
		UIUtils.SetActive(gameObject, flag: true);
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(tipsText.rectTransform);
		yield return null;
		float width = maskTrans.rect.width;
		float width2 = tipsText.rectTransform.rect.width;
		float posX = width - -10f - width / 2f;
		float offsetX = Time.deltaTime * Speed;
		float endX = -10f - width2 - width / 2f;
		Transform trans = tipsText.transform;
		trans.localPosition = new Vector3(posX, 0f);
		yield return null;
		while (posX > endX)
		{
			posX -= offsetX;
			trans.localPosition = new Vector3(posX, 0f, 0f);
			yield return null;
		}
		trans.localPosition = new Vector3(endX, 0f, 0f);
		yield return null;
		isPlay = false;
		PlayEnd?.Invoke();
	}
}
