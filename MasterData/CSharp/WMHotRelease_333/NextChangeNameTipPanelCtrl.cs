using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class NextChangeNameTipPanelCtrl : WMBaseDialog
{
	public RawImage PlayerMsk;

	public Text NextCDText;

	private Coroutine _coroutine;

	public static NextChangeNameTipPanelCtrl GetItem()
	{
		NextChangeNameTipPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/MainScene/NextChangeNameTipPanel.prefab", -1, string.Empty).GetHotComponent<NextChangeNameTipPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Show()
	{
		EffectUtils.ShowBlurEffect(gameObject, PlayerMsk);
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_coroutine = StartCoroutine(ChangeNameCd());
	}

	private IEnumerator ChangeNameCd()
	{
		NextCDText.transform.parent.gameObject.SetActive(value: true);
		long serverTime = RpcClient.inst.ServerTime;
		for (int lastTime = (int)(2592000 - (serverTime - LocalPlayer.inst.model.last_change_name_time)); lastTime >= 0; lastTime--)
		{
			ShowCdText(lastTime);
			yield return new WaitForSeconds(1f);
		}
		ShowCdText(0);
	}

	private void ShowCdText(int lastTime)
	{
		int num = lastTime / 86400;
		int num2 = (lastTime - num * 86400) / 3600;
		int num3 = (lastTime - num * 86400 - num2 * 3600) / 60;
		int num4 = lastTime - num * 86400 - num2 * 3600 - num3 * 60;
		NextCDText.text = string.Format(HotBehaviour.LANG("1242"), num, num2.ToString("00"), num3.ToString("00"), num4.ToString("00"));
	}

	public void ClosePanel()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		HideDialog();
	}
}
