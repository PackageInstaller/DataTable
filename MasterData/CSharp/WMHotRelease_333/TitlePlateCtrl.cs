using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TitlePlateCtrl : WMBaseDialog
{
	public Text TitleName;

	private static TitlePlateCtrl _instance;

	private CanvasGroup canvasGroup;

	public static TitlePlateCtrl GetInstance(GameObject parent)
	{
		if (_instance == null)
		{
			_instance = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Plates/TitlePlate", -1, string.Empty).GetHotComponent<TitlePlateCtrl>();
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
