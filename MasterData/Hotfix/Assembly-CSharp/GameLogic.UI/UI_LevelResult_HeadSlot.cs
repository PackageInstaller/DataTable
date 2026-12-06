using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_LevelResult_HeadSlot : MonoBehaviour
{
	public UI2DSprite uiSPrite_headIcon;

	public SliceSpriteSlider uiScript_bar;

	public UILabel uiLabel_lv;

	public UILabel uiLabel_exp;

	private int _buddyId;

	private int _lvNow;

	private int _expNow;

	private int _expAdd;

	private bool _headEffectPlayed;

	public void Init(Buddy in_buddy, int in_expAdd)
	{
		if (in_buddy == null || in_buddy.BindChar == null)
		{
			return;
		}
		string liPortraitBySkin = DataMisc.GetLiPortraitBySkin(in_buddy.BindChar);
		uiSPrite_headIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Portrait.GetSprite(liPortraitBySkin + GlobalConfig.PORTRAIT_SUFFIX__SQUARE);
		_buddyId = in_buddy.ID;
		_expNow = in_buddy.Exp - in_expAdd;
		_expAdd = in_expAdd;
		_lvNow = in_buddy.Level;
		_headEffectPlayed = false;
		uiLabel_exp.text = string.Empty;
		uiLabel_lv.text = in_buddy.Level.ToString();
		if (in_expAdd > 0 && in_buddy.Level < DataMisc.GetBuddyMaxLevel(in_buddy, in_buddy.Awaken))
		{
			uiLabel_exp.text = string.Empty;
			uiLabel_lv.text = string.Empty;
			string in_formatStr = "+{0}";
			IncreaseNumber increaseNumber = gameObject.SafeAddComponent<IncreaseNumber>();
			if (increaseNumber != null)
			{
				increaseNumber.SetNumber(uiLabel_exp, in_formatStr, 0L, in_expAdd, callBack_phaseChange);
			}
			Transform transform = uiScript_bar.transform;
			Misc.SetLayer(GLMisc.PlayUIEffect("eff_UI_shuzibianhua", transform).gameObject, transform.gameObject.layer);
		}
		else
		{
			callBack_phaseChange(1f);
			if (in_buddy.Level >= DataMisc.GetBuddyMaxLevel(in_buddy, in_buddy.Awaken))
			{
				uiScript_bar.SetPhase(1f);
			}
		}
	}

	private void callBack_phaseChange(float in_phase)
	{
		int num = (int)Mathf.Lerp(_expNow, _expNow + _expAdd, in_phase);
		int buddyLv = DataMisc.GetBuddyLv(_buddyId, _lvNow, num);
		int buddyLvExpNeed = DataMisc.GetBuddyLvExpNeed(_buddyId, buddyLv);
		int buddyLvExpNeed2 = DataMisc.GetBuddyLvExpNeed(_buddyId, buddyLv + 1);
		if (!string.IsNullOrEmpty(uiLabel_lv.text) && uiLabel_lv.text != buddyLv.ToString())
		{
			if (!_headEffectPlayed)
			{
				_headEffectPlayed = true;
			}
			Transform parent = uiSPrite_headIcon.transform.parent;
			CommonEffect commonEffect = GLMisc.PlayUIEffect("eff_UI_shengji02", parent);
			Misc.SetLayer(commonEffect.gameObject, parent.gameObject.layer);
			GLMisc.SetLocalXY(commonEffect.transform, uiSPrite_headIcon.transform.localPosition.x, uiSPrite_headIcon.transform.localPosition.y);
		}
		uiLabel_lv.text = buddyLv.ToString();
		if (buddyLvExpNeed == buddyLvExpNeed2)
		{
			uiScript_bar.SetPhase(1f);
			return;
		}
		float num2 = Mathf.Max(0, num - buddyLvExpNeed);
		float num3 = Mathf.Max(1, buddyLvExpNeed2 - buddyLvExpNeed);
		float phase = Mathf.Min(1f, num2 / num3);
		uiScript_bar.SetPhase(phase);
	}
}
