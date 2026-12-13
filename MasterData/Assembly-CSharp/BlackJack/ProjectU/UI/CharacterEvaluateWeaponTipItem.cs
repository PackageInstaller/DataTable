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

	public void Show(CharacterUtil.EvaluateLv _1, Rarity _1, int _1, ConfigDataCharacterEvaluateInfo _1, IStaticActor _1)
	{
		CharacterUtil.EvaluateLv evaluateLv = _1;
		int num = _1;
		if (_1 != null && _1.WeaponQuality.Count > 0)
		{
			num = ((_1._0024EFC() != Rarity.Rarity_R) ? _1.WeaponQuality.get_Item(0) : _1.WeaponQualityR.get_Item(0));
			evaluateLv = CharacterUtil.EvaluateLv.A;
		}
		string text = ConfigDataUtils._0024MGb(_1._0024siC().NameStrKey);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024SiC(num);
		string text2 = text;
		if (configDataWeaponGradeInfo != null)
		{
			text2 = ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey);
		}
		UIUtility.SetRareImg(m_imgQualityCur, _1);
		Text txtCur = m_txtCur;
		string text3 = (m_txtCurRed.text = text);
		txtCur.text = text3;
		CharacterEvaluateTipUIController.SetELvState(m_stateCur, _1);
		if (configDataWeaponGradeInfo != null)
		{
			UIUtility.SetRareImg(m_imgQualityNext, configDataWeaponGradeInfo.Rarity);
		}
		else
		{
			UIUtility.SetRareImg(m_imgQualityNext, _1);
		}
		m_txtNext.text = text2;
		CharacterEvaluateTipUIController.SetELvState(m_stateRec, evaluateLv);
	}
}
