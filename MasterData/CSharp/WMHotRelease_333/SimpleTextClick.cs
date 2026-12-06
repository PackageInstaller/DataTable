using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleTextClick : HotBehaviour
{
	public TextMeshProUGUI text;

	private bool disableCompactBtn;

	private string _payUUID;

	private static Coroutine _waitingCoroutine;

	private void Start()
	{
		GetComponent<Button>().onClick.AddListener(OnClickShowCompactView);
	}

	private void OnDestroy()
	{
		GetComponent<Button>().onClick.RemoveListener(OnClickShowCompactView);
	}

	public void OnClickShowCompactView()
	{
		int num = TMP_TextUtilities.FindIntersectingLink(text, Input.mousePosition, UIRootCtrl.inst.uiCamera);
		if (num != -1)
		{
			Debug.LogWarning("暂无用户协议");
		}
	}

	private IEnumerator WaitForCheckOrderTimeOut()
	{
		_payUUID = AlertManager.ShowLoading();
		yield return new WaitForSeconds(10f);
		AlertManager.HideLoading(_payUUID);
	}

	public void CloseCoroutine()
	{
		if (_waitingCoroutine != null)
		{
			StopCoroutine(_waitingCoroutine);
			AlertManager.HideLoading(_payUUID);
		}
	}
}
