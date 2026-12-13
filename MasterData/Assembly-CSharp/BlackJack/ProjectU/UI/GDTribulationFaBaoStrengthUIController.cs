using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoStrengthUIController : UIControllerBase
{
	private ConfigDataGDTribulationFabaoStrengthInfo m_fabaoStrengthConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/PanelGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Root/PanelGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelBeforeText;

	[AutoBind("./Root/PanelGroup/Detail/InfoGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelAfterText;

	[AutoBind("./Root/PanelGroup/Detail/FulGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelFullText;

	[AutoBind("./Root/PanelGroup/Detail/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/PanelGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_upgradeBtn;

	[AutoBind("./Root/PanelGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeBtnState;

	[AutoBind("./Root/PanelGroup/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGo;

	[AutoBind("./Root/PanelGroup/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costIcon;

	[AutoBind("./Root/PanelGroup/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	public Action<int, int, int> OnUpgradeBtnClickAction { get; set; }

	public Action OnBgBtnClickAction { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_upgradeBtn.AddClickListener(OnUpgradeBtnClick);
		m_bgBtn.AddClickListener(OnBgBtnClick);
	}

	public void ShowUI(int _1, int _1, int _1, int _1, bool _1 = true)
	{
		if (_1)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
		else
		{
			m_upgradeStateCtrl.SetToUIStateExtra("UpGrade");
		}
		m_fabaoStrengthConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(_1);
		if (m_fabaoStrengthConf == null)
		{
			return;
		}
		m_titleText.SetTextSafely(m_fabaoStrengthConf.Name);
		RepeatedField<FaBaoStrengthLevelInfo> levelInfos = m_fabaoStrengthConf.LevelInfos;
		if (_1 + 1 < levelInfos.Count)
		{
			m_levelBeforeText.SetTextSafely(levelInfos.get_Item(_1).Level);
			m_levelAfterText.SetTextSafely(levelInfos.get_Item(_1 + 1).Level);
			int num = ((_1 < m_fabaoStrengthConf.DescEffects.Count) ? m_fabaoStrengthConf.DescEffects.get_Item(_1) : 0);
			int num2 = ((_1 + 1 < m_fabaoStrengthConf.DescEffects.Count) ? m_fabaoStrengthConf.DescEffects.get_Item(_1 + 1) : 0);
			m_descText.SetTextSafely(string.Format(m_fabaoStrengthConf.Desc, num, num2));
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
			{
				m_costIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			}
			int needPoints = levelInfos.get_Item(_1 + 1).NeedPoints;
			bool flag = needPoints <= GDTribulationMainUtil.GetRemainStrengthPointCount(_1);
			m_costText.SetTextSafely(needPoints);
			m_costGo.SetActiveSafely(_1: true);
			m_upgradeBtnState.SetToUIStateExtra(flag ? "Common" : "Grey");
		}
		else
		{
			m_levelFullText.SetTextSafely(levelInfos.get_Item(_1).Level);
			int num3 = ((_1 < m_fabaoStrengthConf.DescEffects.Count) ? m_fabaoStrengthConf.DescEffects.get_Item(_1) : 0);
			m_descText.SetTextSafely(string.Format(m_fabaoStrengthConf.DescFull, num3));
			m_costGo.SetActiveSafely(_1: false);
			m_upgradeBtnState.SetToUIStateExtra("Full");
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnUpgradeBtnClick()
	{
		OnUpgradeBtnClickAction?.Invoke((int)m_fabaoStrengthConf.SType, 0, m_fabaoStrengthConf.ID);
	}

	private void OnBgBtnClick()
	{
		OnBgBtnClickAction?.Invoke();
	}
}
