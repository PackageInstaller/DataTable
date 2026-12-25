using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoResetUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgCloseBtn;

	[AutoBind("./Detail/ButtonGroup/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_slotPointResetToggle;

	[AutoBind("./Detail/ButtonGroup/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotPointItemIcon;

	[AutoBind("./Detail/ButtonGroup/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_slotPointAddCount;

	[AutoBind("./Detail/ButtonGroup/Toggle1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_strengthPointResetToggle;

	[AutoBind("./Detail/ButtonGroup/Currency2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_strengthPointItemIcon;

	[AutoBind("./Detail/ButtonGroup/Currency2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_strengthPointAddCount;

	[AutoBind("./Detail/ButtonGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetBtn;

	[AutoBind("./Detail/ButtonGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_resetBtnState;

	public Action<int> ActionOnResetBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotPointResetToggle.onValueChanged.RemoveListener(OnToggleValueChanged);
		m_slotPointResetToggle.onValueChanged.AddListener(OnToggleValueChanged);
		m_strengthPointResetToggle.onValueChanged.RemoveListener(OnToggleValueChanged);
		m_strengthPointResetToggle.onValueChanged.AddListener(OnToggleValueChanged);
		m_resetBtn.AddClickListener(OnResetBtnClick);
		m_bgCloseBtn.AddClickListener(OnBgCloseBtnClick);
	}

	public void ShowUI(int p1, int p2, int p3, int p4)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_slotPointResetToggle.isOn = false;
		m_strengthPointResetToggle.isOn = false;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			m_slotPointItemIcon.SetSpriteSafely(configDataItemInfo.ItemIcon);
			m_slotPointAddCount.SetTextSafely("+" + p2);
		}
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo2 != null)
		{
			m_strengthPointItemIcon.SetSpriteSafely(configDataItemInfo2.ItemIcon);
			m_strengthPointAddCount.SetTextSafely("+" + p4);
		}
		OnToggleValueChanged();
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	private void OnResetBtnClick()
	{
		if (!m_slotPointResetToggle.isOn && !m_strengthPointResetToggle.isOn)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GDFabaoResetNotChooseTip.GetString());
			return;
		}
		int num = 0;
		if (m_slotPointResetToggle.isOn)
		{
			num |= 1;
		}
		if (m_strengthPointResetToggle.isOn)
		{
			num |= 2;
		}
		ActionOnResetBtnClick?.Invoke(num);
	}

	private void OnBgCloseBtnClick()
	{
		CloseUI();
	}

	private void OnToggleValueChanged(bool p1 = false)
	{
		bool flag = m_slotPointResetToggle.isOn || m_strengthPointResetToggle.isOn;
		m_resetBtnState.SetToUIStateExtra(flag ? "Common" : "Grey");
	}
}
