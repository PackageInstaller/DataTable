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

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(MoziBossUnitType p1, int p2)
	{
		m_unitType = p1;
		m_unitId = p2;
		switch (p1)
		{
		case MoziBossUnitType.MoziBossUnitType_Core:
		{
			ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(p2);
			if (configDataMoziCoreUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziCoreUnit.Icon);
				m_nameText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTipsInfo), ConfigDataUtils._0024Shb(configDataMoziCoreUnit.NameStrKey));
				m_descText.text = ConfigDataUtils._0024Shb(configDataMoziCoreUnit.CoreTipsInfoStrKey);
			}
			break;
		}
		case MoziBossUnitType.MoziBossUnitType_Skill:
		{
			ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(p2);
			if (configDataMoziSkillUnit != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataMoziSkillUnit.Icon);
				m_nameText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTipsInfo), ConfigDataUtils._0024Shb(configDataMoziSkillUnit.NameStrKey));
				m_descText.text = ConfigDataUtils._0024Shb(configDataMoziSkillUnit.SkillTipsInfoStrKey);
			}
			break;
		}
		}
	}

	private void OnIconBtnClick(UIControllerBase p1)
	{
		if (m_unitType != MoziBossUnitType.MoziBossUnitType_None && m_unitId != 0)
		{
			MoziRoadUnitDescUITask.StartTask(m_unitType, m_unitId);
		}
	}
}
