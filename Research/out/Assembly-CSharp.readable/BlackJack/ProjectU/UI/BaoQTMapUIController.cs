using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BaoQTMapUIController : UIControllerBase
{
	private CommonCurrencyItemsUIController m_currencyCtrl;

	[AutoBind("./MapRoot/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./MapRoot/BookStore", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bookStore;

	[AutoBind("./MapRoot/ChapterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chapterGroup;

	[AutoBind("./MapRoot/ChapterGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./MapRoot/ChapterGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./MapRoot/BookStore/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ShowCurrencyItem();
		ShowGroup();
		UpdateRedPoint();
	}

	public void CleanCache()
	{
	}

	public void UpdateEvents()
	{
		ShowGroup();
	}

	public void ShowGroup()
	{
		string text = null;
		foreach (KeyValuePair<int, ConfigDataBaoQingTianMapTitle> item in ConfigDataLoader.Instance.GetAllConfigDataBaoQingTianMapTitle())
		{
			_ = item.Key;
			if (WorldMapUtil.GetCurMapId() == item.Value.WorldMapId && !GameStaticVar.gamePlayer._0024cQD(item.Value.UnlockCond, out var _))
			{
				text = ConfigDataUtils._0024Shb(item.Value.TitleStrKey);
				break;
			}
		}
		m_chapterGroup.SetActiveSafely(!string.IsNullOrEmpty(text));
		m_text.text = text;
	}

	public void UpdateRedPoint()
	{
		bool flag = BaoQTUtilty.HasNoteUITaskRedPoint() && BaoQTUtilty.GetCurCase() > 0;
		bool flag2 = (BaoQTUtilty.HasNewClueRedPoint() || BaoQTUtilty.HasCaseCanJudge() || BaoQTUtilty.HasCaseCanOpenBattle()) && BaoQTUtilty.GetCurCase() > 0;
		m_redMark.SetActiveSafely(flag | flag2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyPanel.gameObject);
		m_currencyCtrl.Init(1, null);
	}

	private void ShowCurrencyItem()
	{
		List<int> p = new List<int> { 400020458 };
		m_currencyCtrl.RefreshItems(p);
	}
}
