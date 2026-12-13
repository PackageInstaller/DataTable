using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorPaintColorBtnUI : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public int m_colorConfigId;

	public ButtonEx m_colorBtn;

	public bool m_isUnlock;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_colorBtn = GetComponent<ButtonEx>();
	}

	public void SetColor(int _1)
	{
		m_colorConfigId = _1;
		ConfigDataDunHuangMuralColorInfo configDataDunHuangMuralColorInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralColorInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataDunHuangMuralColorInfo.UnlockItem);
		UIUtility.SetItemIcon(m_iconImage, configDataItemInfo.ID, configDataItemInfo.ItemType);
		m_isUnlock = GameStaticVar.gamePlayer._0024KQD(_1);
		if (!m_isUnlock)
		{
			SetLock();
		}
	}

	public void SetSelect(bool _1)
	{
		if (m_colorConfigId != 0 && m_isUnlock)
		{
			m_mainUIState.SetToUIStateExtra(_1 ? "Selected" : "UnSelected", true, false);
		}
	}

	public void SetLock()
	{
		m_mainUIState.SetToUIStateExtra("Lock", true, false);
	}
}
