using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleReportUIController : UIControllerBase
{
	public GameObjectPool<CloudGalleryBattleReportItemUI> m_reportItemPool = new GameObjectPool<CloudGalleryBattleReportItemUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Detail/InfoScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_reportItemPrefab;

	[AutoBind("./Detail/PointsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalScoreText;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiReportUIPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reportItemPool.Setup(m_reportItemPrefab, m_content);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		m_totalScoreText.text = CloudGalleryHelper.CurrentLevelListTotalScore().ToString();
		m_scrollView.ScrollToTop();
		m_reportItemPool.Deactive();
		List<CloudGalleryLevelInfo> list = GameStaticVar.gamePlayer._0024fvd(CloudGalleryHelper.CurrentEntryId().Value).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			CloudGalleryLevelInfo cloudGalleryLevelInfo = list.get_Item(i);
			m_reportItemPool.Allocate().RefreshUI(cloudGalleryLevelInfo, i);
		}
	}
}
