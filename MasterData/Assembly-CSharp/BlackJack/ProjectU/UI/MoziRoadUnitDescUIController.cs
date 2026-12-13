using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadUnitDescUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./InfoGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(MoziBossUnitType _1, int _1)
	{
		switch (_1)
		{
		case MoziBossUnitType.MoziBossUnitType_Core:
		{
			ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(_1);
			if (configDataMoziCoreUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziCoreUnit.Icon);
				m_nameText.text = ConfigDataUtils._0024kGb(configDataMoziCoreUnit.NameStrKey);
				string text2 = ConfigDataUtils._0024kGb(configDataMoziCoreUnit.CoreItemTipsInfoStrKey);
				m_descText.text = (string.IsNullOrEmpty(text2) ? string.Empty : text2.Replace("\\n", "\n"));
			}
			break;
		}
		case MoziBossUnitType.MoziBossUnitType_Skill:
		{
			ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(_1);
			if (configDataMoziSkillUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziSkillUnit.Icon);
				m_nameText.text = ConfigDataUtils._0024kGb(configDataMoziSkillUnit.NameStrKey);
				string text = ConfigDataUtils._0024kGb(configDataMoziSkillUnit.SkillItemTipsInfoStrKey);
				m_descText.text = (string.IsNullOrEmpty(text) ? string.Empty : text.Replace("\\n", "\n"));
			}
			break;
		}
		}
	}
}
