using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadGotUnitUIController : UIControllerBase
{
	private MoziBossUnitType m_unitType;

	private int m_unitId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ItemImageButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_iconBtn;

	[AutoBind("./Detail/ItemImageButton", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/UnlockItemText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_iconBtn", OnIconBtnClick);
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(MoziBossUnitType _1, int _1)
	{
		m_unitType = _1;
		m_unitId = _1;
		switch (_1)
		{
		case MoziBossUnitType.MoziBossUnitType_Core:
		{
			ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(_1);
			if (configDataMoziCoreUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziCoreUnit.Icon);
				m_nameText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziUnlockTipsInfo), ConfigDataUtils._0024MGb(configDataMoziCoreUnit.NameStrKey));
				m_descText.text = ConfigDataUtils._0024MGb(configDataMoziCoreUnit.CoreTipsInfoStrKey);
			}
			break;
		}
		case MoziBossUnitType.MoziBossUnitType_Skill:
		{
			ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(_1);
			if (configDataMoziSkillUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziSkillUnit.Icon);
				m_nameText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziUnlockTipsInfo), ConfigDataUtils._0024MGb(configDataMoziSkillUnit.NameStrKey));
				m_descText.text = ConfigDataUtils._0024MGb(configDataMoziSkillUnit.SkillTipsInfoStrKey);
			}
			break;
		}
		}
	}

	private void OnIconBtnClick(UIControllerBase _1)
	{
		if (m_unitType != MoziBossUnitType.MoziBossUnitType_None && m_unitId != 0)
		{
			MoziRoadUnitDescUITask.StartTask(m_unitType, m_unitId);
		}
	}
}
