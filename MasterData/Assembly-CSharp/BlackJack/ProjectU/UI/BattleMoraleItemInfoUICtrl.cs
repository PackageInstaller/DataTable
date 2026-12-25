using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleMoraleItemInfoUICtrl : UIControllerBase
{
	private int m_points;

	private MoraleCondition m_moraleCondition;

	private int m_points2;

	private MoraleCondition m_moraleCondition2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImageBG/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./IconImageBGGrey/IconImage01", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_grayIconImage;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Desc/DescText01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void InitInfo(ConfigDataMoraleEffectItemInfo p1)
	{
		MonoExtension.SetTextSafely(p2: (p1.Condition2 != MoraleCondition.MoraleCondition_None) ? string.Format(p1.Title, p1.Point, p1.Point2) : string.Format(p1.Title, p1.Point), p1: m_titleText);
		m_descText.SetTextSafely(p1.DisplayInfo);
		m_points = p1.Point;
		m_points2 = p1.Point2;
		m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(p1.Icon));
		m_grayIconImage.SetSpriteSafely(AssetUtility.GetSprite(p1.Icon));
		m_moraleCondition = p1.Condition;
		m_moraleCondition2 = p1.Condition2;
	}

	public void RefreshInfo(int p1)
	{
		bool flag = CompareMoraleValue(m_moraleCondition, p1, m_points);
		if (flag && m_moraleCondition2 != MoraleCondition.MoraleCondition_None)
		{
			flag = CompareMoraleValue(m_moraleCondition2, p1, m_points2);
		}
		m_stateCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	private bool CompareMoraleValue(MoraleCondition p1, int p2, int p3)
	{
		bool result = false;
		switch (p1)
		{
		case MoraleCondition.MoraleCondition_High:
			result = p2 > p3;
			break;
		case MoraleCondition.MoraleCondition_HighEqual:
			result = p2 >= p3;
			break;
		case MoraleCondition.MoraleCondition_Low:
			result = p2 < p3;
			break;
		case MoraleCondition.MoraleCondition_LowEqual:
			result = p2 <= p3;
			break;
		case MoraleCondition.MoraleCondition_Equal:
			result = p2 == p3;
			break;
		}
		return result;
	}
}
