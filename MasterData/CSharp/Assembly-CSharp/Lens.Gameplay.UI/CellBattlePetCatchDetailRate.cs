using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattlePetCatchDetailRate : CellBattlePetCatchRate
{
	private const string BIND_TXT_BONUS_NAME = "txt_bonusName";

	private const string BIND_TXT_BONUS_NUM = "txt_bonusNum";

	private const string BIND_IMG_BONUS_ICON = "img_bonusIcon";

	private const string BIND_COLOR_ICON = "color_icon";

	private const string BIND_COLOR_BONUS_NAME = "color_bonusName";

	private const string BIND_COLOR_BONUS_NUM = "color_bonusNum";

	private const string BIND_RECTSIZE_LINE = "rectSize_line";

	private const string BIND_ACTIVE_RECOMMAND = "active_recommand";

	private bool m_isInit;

	protected override void OnRefreshEmpty()
	{
		PlayCellAnim("anim_bonus_tips_init_hide");
	}

	protected override void OnEmptyToShow()
	{
		ShowCell(isAnim: false);
	}

	protected override void OnUpdateTextInfo(BattleCatchRateInfo data)
	{
		int petCatchRateIndex = data.petCatchRateIndex;
		CellBattlePetCatchRate.ColorMap.TryGetValue(petCatchRateIndex, out var _);
		float alpha = (CellBattlePetCatchRate.AlphaMap.TryGetValue(petCatchRateIndex, out var value2) ? value2 : 1f);
		string text = (CellBattlePetCatchRate.TxtKeyMap.TryGetValue(petCatchRateIndex, out var value3) ? value3 : string.Empty);
		string text2 = (string.IsNullOrEmpty(text) ? string.Empty : TDWordsTable.GetValue(text));
		bind.SetString("txt_bonusName", text2 ?? "");
		bind.SetColor("color_bonusName", CellBattlePetCatchRate.GetBonusNameColor(petCatchRateIndex, alpha));
		bind.SetBool("active_recommand", val: false);
		bind.SetVector2("rectSize_line", new Vector2(420f, 1.0112f));
	}

	protected override void OnRefreshContent(BattleCatchRateInfo data)
	{
		ShowCell(isAnim: false);
	}

	private void ShowCell(bool isAnim)
	{
		if (!isAnim)
		{
			PlayCellAnim("anim_bonus_tips_init_show");
			return;
		}
		PlayCellAnim("anim_bonus_tips_init_hide");
		NewOrResetTimer("anim_bonus_tips_show", (float _) =>
		{
			PlayCellAnim("anim_bonus_tips_show");
		}, 0.2f);
	}

	private bool PlayCellAnim(string animName)
	{
		Animation component = bind.GetComponent<Animation>("cellAnim");
		if (component == null)
		{
			return false;
		}
		component.Stop();
		component.Play(animName);
		return true;
	}
}
