using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterEvaluateWeaponTipItem : UIControllerBase
{
	[AutoBind("./SelfWeaponGroup/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQualityCur;

	[AutoBind("./SelfWeaponGroup/WeaponText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCur;

	[AutoBind("./SelfWeaponGroup/WeaponTextRed", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurRed;

	[AutoBind("./Self", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCur;

	[AutoBind("./RecommendWeaponGroup/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQualityNext;

	[AutoBind("./RecommendWeaponGroup/WeaponText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNext;

	[AutoBind("./Recommend", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateRec;

	public void Show(CharacterUtil.EvaluateLv p1, Rarity p2, int p3, ConfigDataCharacterEvaluateInfo p4, IStaticActor p5)
	{
		CharacterUtil.EvaluateLv p6 = p1;
		int p7 = p3;
		if (p4 != null && p4.WeaponQuality.Count > 0)
		{
			p7 = ((p5._0024aGC() != Rarity.Rarity_R) ? p4.WeaponQuality.get_Item(0) : p4.WeaponQualityR.get_Item(0));
			p6 = CharacterUtil.EvaluateLv.A;
		}
		string text = ConfigDataUtils._0024Shb(p5._0024ojC().NameStrKey);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p5._0024OjC(p7);
		string text2 = text;
		if (configDataWeaponGradeInfo != null)
		{
			text2 = ConfigDataUtils._0024Shb(configDataWeaponGradeInfo.NameStrKey);
		}
		UIUtility.SetRareImg(m_imgQualityCur, p2);
		Text txtCur = m_txtCur;
		string text3 = (m_txtCurRed.text = text);
		txtCur.text = text3;
		CharacterEvaluateTipUIController.SetELvState(m_stateCur, p1);
		if (configDataWeaponGradeInfo != null)
		{
			UIUtility.SetRareImg(m_imgQualityNext, configDataWeaponGradeInfo.Rarity);
		}
		else
		{
			UIUtility.SetRareImg(m_imgQualityNext, p2);
		}
		m_txtNext.text = text2;
		CharacterEvaluateTipUIController.SetELvState(m_stateRec, p6);
	}
}
