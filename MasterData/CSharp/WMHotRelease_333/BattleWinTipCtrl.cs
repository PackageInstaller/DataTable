using UnityEngine;
using UnityEngine.UI;

public class BattleWinTipCtrl : HotBehaviour
{
	public CanvasGroup FadeCtrl;

	public RawImage BG;

	public Text Tip;

	public float winTime;

	public float failTime;

	public GameObject Win;

	public GameObject Fill;

	public static BattleWinTipCtrl GetWinTip(Transform parent)
	{
		BattleWinTipCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Battle/BattleUI/BattleWinTip.prefab", -1, string.Empty).GetHotComponent<BattleWinTipCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void ShowInfo(bool isVectory, CallbackVoid onComplete)
	{
		EffectUtils.ShowBlurEffect(gameObject, BG, () =>
		{
			Animator component = GetComponent<Animator>();
			if (isVectory)
			{
				Win.SetActive(value: true);
				Fill.SetActive(value: false);
				WMTimer.Delay(winTime, () =>
				{
					onComplete?.Invoke();
				});
			}
			else
			{
				Win.SetActive(value: false);
				Fill.SetActive(value: true);
				WMTimer.Delay(failTime, () =>
				{
					onComplete?.Invoke();
				});
			}
		});
	}

	public void DestorySelf()
	{
		HotBehaviour.Destroy(gameObject);
	}
}
