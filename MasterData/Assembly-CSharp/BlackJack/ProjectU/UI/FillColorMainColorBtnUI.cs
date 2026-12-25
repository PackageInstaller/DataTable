using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorMainColorBtnUI : UIControllerBase
{
	public int m_colorConfigId;

	public CommonUIStateController m_mainUIState;

	public ButtonEx m_colorBtn;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_colorIconImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_colornNametext;

	[AutoBind("./LockImage/LockText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockColorNameText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_colorBtn = GetComponent<ButtonEx>();
	}

	public void RefreshUI(int p1)
	{
		m_colorConfigId = p1;
		ConfigDataDunHuangMuralColorInfo configDataDunHuangMuralColorInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralColorInfo(p1);
		Text colornNametext = m_colornNametext;
		string text = (m_lockColorNameText.text = ConfigDataUtils._0024Shb(configDataDunHuangMuralColorInfo.ColorNameStrKey));
		colornNametext.text = text;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataDunHuangMuralColorInfo.UnlockItem);
		UIUtility.SetItemIcon(m_colorIconImage, configDataItemInfo.ID, configDataItemInfo.ItemType);
		m_bGImage.sprite = AssetUtility.GetSprite(configDataDunHuangMuralColorInfo.FrameIcon);
		bool flag = DunHuangHelper.IsColorUnlock(p1);
		m_mainUIState.SetToUIStateExtra(flag ? "UnSelected" : "Lock", p2: true);
	}
}
