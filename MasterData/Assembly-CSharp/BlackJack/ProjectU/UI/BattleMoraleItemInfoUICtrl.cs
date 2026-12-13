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

	public void InitInfo(ConfigDataMoraleEffectItemInfo _1)
	{
		string text = ((_1.Condition2 != MoraleCondition.MoraleCondition_None) ? string.Format(_1.Title, _1.Point, _1.Point2) : string.Format(_1.Title, _1.Point));
		m_titleText.SetTextSafely(text);
		m_descText.SetTextSafely(_1.DisplayInfo);
		m_points = _1.Point;
		m_points2 = _1.Point2;
		m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(_1.Icon));
		m_grayIconImage.SetSpriteSafely(AssetUtility.GetSprite(_1.Icon));
		m_moraleCondition = _1.Condition;
		m_moraleCondition2 = _1.Condition2;
	}

	public void RefreshInfo(int _1)
	{
		bool flag = CompareMoraleValue(m_moraleCondition, _1, m_points);
		if (flag && m_moraleCondition2 != MoraleCondition.MoraleCondition_None)
		{
			flag = CompareMoraleValue(m_moraleCondition2, _1, m_points2);
		}
		m_stateCtrl.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	private bool CompareMoraleValue(MoraleCondition _1, int _1, int _1)
	{
		bool result = false;
		switch (_1)
		{
		case MoraleCondition.MoraleCondition_High:
			result = _1 > _1;
			break;
		case MoraleCondition.MoraleCondition_HighEqual:
			result = _1 >= _1;
			break;
		case MoraleCondition.MoraleCondition_Low:
			result = _1 < _1;
			break;
		case MoraleCondition.MoraleCondition_LowEqual:
			result = _1 <= _1;
			break;
		case MoraleCondition.MoraleCondition_Equal:
			result = _1 == _1;
			break;
		}
		return result;
	}
}
