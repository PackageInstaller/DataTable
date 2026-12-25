using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpMapBannerUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapState;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./MainRoot/TopInfo/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImg;

	[AutoBind("./MainRoot/TopInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.AddClickListener(OnBGBtnClick);
	}

	public void ShowMapBanner()
	{
		PeakArenaBanPickUIController.GetMapInfo(Singleton<PeakArenaManager>.Instance.currentProcess.battleSceneID, out var p, out var p2);
		m_mapImg.SetSpriteSafely(string.IsNullOrEmpty(p2) ? null : AssetUtility.GetSprite(p2));
		m_mapName.SetTextSafely(p);
		m_mapState.SetToUIStateExtra("Show");
	}

	private void OnBGBtnClick()
	{
		m_mapState.SetToUIStateExtra("Close");
	}
}
