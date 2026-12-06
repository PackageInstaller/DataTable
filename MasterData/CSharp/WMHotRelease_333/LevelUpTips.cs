using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpTips : WMBaseDialog
{
	public Text tips;

	public GameObject EffectParent;

	private CallbackVoid _destoryBack;

	protected static LevelUpTips _levelUpTips;

	public static LevelUpTips GetDialog()
	{
		return LogicUtils.AddChild<LevelUpTips>(UIRootCtrl.inst.canvas_top.transform, "ScenePrefabs/CardLevelUp/LevelUpTips", -1, string.Empty);
	}

	public static void ShowMini(string msg, CallbackVoid destoryBack = null)
	{
		if (!string.IsNullOrEmpty(msg) && _levelUpTips == null)
		{
			_levelUpTips = GetDialog();
			_levelUpTips.EffectParent.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 120f);
			_levelUpTips.tips.text = msg;
			_levelUpTips._destoryBack = destoryBack;
			_levelUpTips.StartAnimShow();
		}
	}

	private void StartAnimShow()
	{
		EffectParent.transform.localScale = new Vector3(1f, 0.5f, 1f);
		float duration = 0.3f;
		EffectParent.transform.DOScaleY(1f, duration);
		WMAnimFade.ShowFadeOut(_levelUpTips.gameObject, EndAnimDestroy, 2f, Ease.InBack);
	}

	private void EndAnimDestroy()
	{
		_levelUpTips._destoryBack?.Invoke();
		Object.Destroy(_levelUpTips.gameObject);
		_levelUpTips = null;
	}
}
