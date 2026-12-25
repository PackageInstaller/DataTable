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

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(MoziBossUnitType p1, int p2)
	{
		switch (p1)
		{
		case MoziBossUnitType.MoziBossUnitType_Core:
		{
			ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(p2);
			if (configDataMoziCoreUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziCoreUnit.Icon);
				m_nameText.text = ConfigDataUtils._0024Shb(configDataMoziCoreUnit.NameStrKey);
				string text2 = ConfigDataUtils._0024Shb(configDataMoziCoreUnit.CoreItemTipsInfoStrKey);
				m_descText.text = (string.IsNullOrEmpty(text2) ? string.Empty : text2.Replace("\\n", "\n"));
			}
			break;
		}
		case MoziBossUnitType.MoziBossUnitType_Skill:
		{
			ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(p2);
			if (configDataMoziSkillUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziSkillUnit.Icon);
				m_nameText.text = ConfigDataUtils._0024Shb(configDataMoziSkillUnit.NameStrKey);
				string text = ConfigDataUtils._0024Shb(configDataMoziSkillUnit.SkillItemTipsInfoStrKey);
				m_descText.text = (string.IsNullOrEmpty(text) ? string.Empty : text.Replace("\\n", "\n"));
			}
			break;
		}
		}
	}
}
