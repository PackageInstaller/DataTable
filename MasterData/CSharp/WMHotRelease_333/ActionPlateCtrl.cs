using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ActionPlateCtrl : WMBaseDialog
{
	public Text TitleName;

	private static ActionPlateCtrl _instance;

	private CanvasGroup canvasGroup;

	public static ActionPlateCtrl GetInstance()
	{
		if (_instance == null)
		{
			_instance = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Plates/ActionPlate", -1, string.Empty).GetHotComponent<ActionPlateCtrl>();
			_instance.canvasGroup = _instance.GetComponent<CanvasGroup>();
		}
		return _instance;
	}

	public string Show(string title)
	{
		gameObject.transform.SetAsLastSibling();
		string result = Guid.NewGuid().ToString();
		TitleName.text = title;
		gameObject.SetActive(value: true);
		canvasGroup.alpha = 1f;
		canvasGroup.DOFade(0f, 1.5f).OnComplete(() =>
		{
			gameObject.SetActive(value: false);
		}).SetDelay(1.5f);
		return result;
	}
}
