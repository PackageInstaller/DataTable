using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableJigsawPuzzle")]
public class PagePlayableJigsawPuzzle : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string MODULE_PLAYABLE_JIGSAW_PUZZLE_MAIN = "modulePlayableJigsawPuzzleMain";

	private RectTransform m_modulePlayableJigsawPuzzleMain;

	private ModulePlayableJigsawPuzzleMain m_JigsawModule;

	private EInputMapType m_RestoredInputMap;

	public bool m_RestoredUIStatus { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_modulePlayableJigsawPuzzleMain = bind.GetComponent<RectTransform>("modulePlayableJigsawPuzzleMain");
	}

	public override void Created()
	{
		m_JigsawModule = AddModule<ModulePlayableJigsawPuzzleMain, GameObject>(this, m_modulePlayableJigsawPuzzleMain.gameObject);
		PlayableJigsawPuzzleUIOptions playableJigsawPuzzleUIOptions = options as PlayableJigsawPuzzleUIOptions;
		m_JigsawModule.playableID = playableJigsawPuzzleUIOptions.playableIdOverride;
		m_JigsawModule.Init(playableJigsawPuzzleUIOptions.dataString);
	}

	private void OnClickCancel()
	{
		UIManager.Close("pagePlayableJigsawPuzzle");
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnClickHelp()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		UIManager.GetPage(name).overrideInputMap = EInputMapType.PlayableJigsawPuzzle;
		m_RestoredInputMap = InputManager.currentInputMapType;
		m_RestoredUIStatus = InputManager.GetUIActionEnabled();
	}

	private void OnClickEdit()
	{
	}

	public void OnEsc()
	{
		OnExitShortCut();
	}

	private void OnExitShortCut()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_title_hint");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("puzzle_jenga_common_exit");
		pageCommonTipParams.confirmCallback = OnClickCancel;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnExitShortCut);
	}
}
