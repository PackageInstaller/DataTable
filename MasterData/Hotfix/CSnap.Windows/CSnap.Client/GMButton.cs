using System;
using TMPro;
using UnityEngine.UI;

namespace CSnap.Client;

public class GMButton : AUILoopCell
{
	public Button btn;

	public TextMeshProUGUI txt;

	private Action Callback;

	public override void OnInitCell()
	{
		btn.onClick.AddListener(OnClickBtn);
	}

	public void SetCallBack(Action callback)
	{
		Callback = callback;
	}

	private void OnClickBtn()
	{
		Callback?.Invoke();
	}
}
