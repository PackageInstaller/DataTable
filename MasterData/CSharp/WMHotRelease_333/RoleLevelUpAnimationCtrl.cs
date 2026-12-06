using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RoleLevelUpAnimationCtrl : WMBaseDialog
{
	public RawImage Bg;

	public GameObject ExpUpPanel;

	public GameObject LvUpPanel;

	public Transform EffectAnchor;

	public Text LV;

	public Text LevelText;

	public Text StrengthMaxText;

	public Text OldMaxStrengthText;

	public Text NewMaxStrengthText;

	public Text StrengthText;

	public Text OldStrengthText;

	public Text NewStrengthText;

	public Text OldLv;

	public Text NewLv;

	public RectTransform NameBgRectTrans;

	public Text NickNameText;

	public Text UserIdText;

	public RawImage Arrow;

	public RawImage Arrow2;

	public Image FillImg;

	public Image FillProgressImg;

	public Text CloseTips;

	public GameObject AutoFadeGridAnchor;

	public Transform ExpUpEffectAnchor;

	private bool _isReallyLvUp;

	private bool _disableClose = true;

	private CallBackVoid _onFinishedCb;

	private CallBackVoid _onClosedCb;

	public const float ExpAnimDuration = 1f;

	public const float LvUpAnimDuration = 1f;

	public static RoleLevelUpAnimationCtrl Show(PlayerModel player, int originalLv, int originalExp, int originalNextNeedExp, int originalMaxStrength, CallBackVoid onFinishedCb = null, CallBackVoid onClosedCb = null)
	{
		RoleLevelUpAnimationCtrl roleLevelUpAnimationCtrl = LogicUtils.AddChild<RoleLevelUpAnimationCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/RoleLevelUp/RoleLevelUpAnimation", -1, string.Empty);
		roleLevelUpAnimationCtrl.Init(player, originalLv, originalExp, originalNextNeedExp, originalMaxStrength, onFinishedCb, onClosedCb);
		return roleLevelUpAnimationCtrl;
	}

	private void Init(PlayerModel player, int originalLv, int originalExp, int originalNextNeedExp, int originalMaxStrength, CallBackVoid onFinishedCb, CallBackVoid onClosedCb)
	{
		_onFinishedCb = onFinishedCb;
		_onClosedCb = onClosedCb;
		_isReallyLvUp = player.level > originalLv;
		StrengthMaxText.text = HotBehaviour.LANG("451");
		StrengthText.text = HotBehaviour.LANG("630");
		CloseTips.text = HotBehaviour.LANG("631");
		CloseTips.gameObject.SetActive(value: false);
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/RoleLevelUp/ui-slgdj-bj" + ((player.sex != 1) ? "1" : "2") + ".jpg");
		LevelText.color = new Color(LevelText.color.r, LevelText.color.g, LevelText.color.b, 0f);
		if (_isReallyLvUp)
		{
			LevelText.transform.localScale = new Vector2(8f, 8f);
		}
		LV.color = new Color(LV.color.r, LV.color.g, LV.color.b, 0f);
		FillImg.color = new Color(FillImg.color.r, FillImg.color.g, FillImg.color.b, 0f);
		BeforePlay(player, originalLv, originalExp, originalNextNeedExp, originalMaxStrength);
	}

	private void BeforePlay(PlayerModel player, int originalLv, int originalExp, int originalNextNeedExp, int originalMaxStrength)
	{
		LevelText.text = originalLv.ToString("00");
		FillImg.fillAmount = (float)originalExp / (float)originalNextNeedExp;
		ExpUpAnim(player, originalLv, originalMaxStrength);
	}

	private void ExpUpAnim(PlayerModel player, int originalLv, int originalMaxStrength)
	{
		Common.AddChild(ExpUpEffectAnchor, "Effect/UIEffect/RoleLevelUp/effect_RoleLevelUpAnimation");
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, LevelText.DOFade(1f, 0.3f));
		if (_isReallyLvUp)
		{
			sequence.Insert(0f, LevelText.transform.DOScale(1f, 0.11f).SetEase(Ease.Linear));
		}
		sequence.Insert(0.2f, LV.DOFade(1f, 0.5f));
		sequence.Insert(0.3f, FillImg.DOFade(1f, 0.5f));
		float num = 0.8f;
		float atPosition;
		if (_isReallyLvUp)
		{
			int num2 = player.level - originalLv;
			float num3 = 1f / (float)num2;
			for (int i = 0; i < num2; i++)
			{
				int index = i;
				Tweener t = FillImg.DOFillAmount(1f, num3);
				t.OnComplete(() =>
				{
					FillImg.fillAmount = 0f;
					LevelText.text = (originalLv + index + 1).ToString("00");
				});
				sequence.Insert(num + (float)index * num3, t);
			}
			atPosition = num + 1f;
		}
		else
		{
			atPosition = num;
		}
		sequence.Insert(atPosition, FillImg.DOFillAmount((float)player.now_exp / (float)player.next_need_exp, 1f));
		sequence.OnComplete(Finish);
		if (_isReallyLvUp)
		{
			OldMaxStrengthText.text = originalMaxStrength.ToString();
			NewMaxStrengthText.text = player.max_strength.ToString();
			int num4 = 0;
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicPlayerInfos = LogicCache.DicPlayerInfos;
			for (int num5 = originalLv; num5 < player.level; num5++)
			{
				num4 += int.Parse(dicPlayerInfos.get_Item(num5.ToString()).get_Item("max_strength"));
			}
			OldStrengthText.text = LocalPlayer.inst.model.last_level_strength.ToString();
			NewStrengthText.text = LocalPlayer.inst.model.asyn_strength.ToString();
			OldLv.text = "LV." + originalLv.ToString("00");
			NewLv.text = "LV." + player.level.ToString("00");
			string commander_clothes = player.commander_clothes;
			if (player.sex == 1)
			{
				commander_clothes += "_f";
			}
			FillProgressImg.fillAmount = (float)player.now_exp / (float)player.next_need_exp;
			NickNameText.text = player.nickname;
			NameBgRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NickNameText.preferredWidth + 98f);
			UserIdText.text = "UID: " + player.userID;
		}
	}

	private void Finish()
	{
		if (_onFinishedCb != null)
		{
			_onFinishedCb();
		}
		CloseTips.gameObject.SetActive(value: true);
		_disableClose = false;
	}

	public void OnClickClose()
	{
		if (!_disableClose)
		{
			if (_onClosedCb != null)
			{
				_onClosedCb();
			}
			HideDialog();
		}
	}
}
