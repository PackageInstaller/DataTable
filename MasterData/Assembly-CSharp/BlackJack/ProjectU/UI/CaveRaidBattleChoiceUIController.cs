using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidBattleChoiceUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Box", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_boxStateCtrl;

	[AutoBind("./OptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_itemStateCtrl;

	[AutoBind("./OptionGroup/Export", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_exportBtn;

	[AutoBind("./OptionGroup/Free", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_freeBtn;

	[AutoBind("./OptionGroup/Free/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_freeCostText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	public Action actionOnExportBtnClicked;

	public Action actionOnFreeBtnClicked;

	public Action actionOnReturnBtnClicked;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_exportBtn.onClick.AddListener(OnExportBtnClicked);
		m_freeBtn.onClick.AddListener(OnFreeBtnClicked);
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
	}

	public void PlayShow(CaveRaidBattleNodeInfo p1)
	{
		m_canClick = true;
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_boxStateCtrl.SetToUIStateExtra("Show");
		m_itemStateCtrl.SetToUIStateExtra("Show");
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(p1.info.BattleId);
		if (configDataMountainBattleInfo != null)
		{
			m_freeCostText.text = $"-{configDataMountainBattleInfo.EnergySuccess}";
		}
	}

	public void PlayClose(Action p1)
	{
		m_canClick = false;
		m_boxStateCtrl.SetToUIStateExtra("Close");
		m_itemStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnExportBtnClicked()
	{
		if (m_canClick && actionOnExportBtnClicked != null)
		{
			actionOnExportBtnClicked();
		}
	}

	private void OnFreeBtnClicked()
	{
		if (m_canClick && actionOnFreeBtnClicked != null)
		{
			actionOnFreeBtnClicked();
		}
	}

	private void OnReturnBtnClicked()
	{
		if (m_canClick && actionOnReturnBtnClicked != null)
		{
			actionOnReturnBtnClicked();
		}
	}
}
