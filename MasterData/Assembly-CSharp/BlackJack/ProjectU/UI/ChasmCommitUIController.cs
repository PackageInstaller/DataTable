using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Client;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmCommitUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmBtnCtrl;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/CurrencyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currecyCtrl;

	[AutoBind("./Detail/CurrencyGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./Detail/CurrencyGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Detail/ScrollView/Viewport/Content/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./Detail/PathGroup/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pathTxt;

	public event Action EventOnConfirmBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClick);
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		int itemCount = GetItemCount();
		m_confirmBtnCtrl.SetToUIStateExtra((itemCount > 0) ? "Normal" : "Grey");
		m_numTxt.text = itemCount.ToString();
		m_descTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmExchange);
		ConfigDataItemInfo itemConfig = ChasmUIUtil.GetItemConfig();
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		m_icon.sprite = ((itemConfig != null) ? AssetUtility.GetSprite(itemConfig.ItemIcon) : m_icon.sprite);
		m_currecyCtrl.SetToUIStateExtra((chasm != null && chasm.IsShowDoubleSubmitPoint() && chasm._0024BId() < 100) ? "DoubleGet" : "Normal");
		m_pathTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmDonate);
	}

	private void OnConfirmBtnClick()
	{
		if (GetItemCount() > 0 && EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick();
		}
	}

	private void OnCloseBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	private int GetItemCount()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataItemInfo itemConfig = ChasmUIUtil.GetItemConfig();
		if (projectUPlayerContext == null || itemConfig == null)
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024Sud(itemConfig.ID, itemConfig.ItemType);
	}
}
