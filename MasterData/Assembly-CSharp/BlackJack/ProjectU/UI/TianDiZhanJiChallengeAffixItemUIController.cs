using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeAffixItemUIController : UIControllerBase
{
	private int m_affixId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./MinusSign", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unselectBtn;

	[AutoBind("./ImageGroup/SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImg;

	[AutoBind("./ImageGroup/UnselectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_unselectedImg;

	[AutoBind("./ImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	private const string SelectedStateName = "Selected";

	private const string UnselectedStateName = "Unselected";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int _1)
	{
		ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(_1);
		m_affixId = _1;
		m_selectedImg.sprite = AssetUtility.GetSprite(configDataAffixInfo.SelectedIcon);
		m_unselectedImg.sprite = AssetUtility.GetSprite(configDataAffixInfo.Icon);
	}

	public void SetSelected(bool _1)
	{
		m_unselectBtn.SetActiveSafely(_1: false);
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Selected" : "Unselected");
	}

	public int GetAffixId()
	{
		return m_affixId;
	}
}
