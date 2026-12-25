using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenConfirmInitHeroUIController : UIControllerBase
{
	public CharacterDialogUIController m_dialogUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./HeroState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_taskButton;

	[AutoBind("./TaskButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_taskRedMark;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Panel/CharDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap1;

	[AutoBind("./Panel/CharDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap2;

	[AutoBind("./Panel/Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialog;

	[AutoBind("./Panel/CharNameGroup1/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftHeroDetailBtn;

	[AutoBind("./Panel/CharNameGroup2/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightHeroDetailBtn;

	public int CharacterId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap1.InitSpine(m_heroWrap1.GetComponentInChildren<SpineActor>(includeInactive: true));
		m_heroWrap1.actionOnClick = OnActorClick;
		m_heroWrap2.InitSpine(m_heroWrap2.GetComponentInChildren<SpineActor>(includeInactive: true));
		m_heroWrap2.actionOnClick = OnActorClick;
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialog);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, bool p2)
	{
		CharacterId = p1;
		m_dialogUICtrl.StopPerformace();
		m_panelStateCtrl.SetToUIStateExtra(p2 ? "NeZha" : "YangJian");
		UpdateRedMark();
	}

	public void PlayerActorDialog()
	{
		UpdateDialog(CharacterId);
		OnActorClick(null);
	}

	public void UpdateRedMark()
	{
		m_taskRedMark.SetActiveSafely(FengShenGameUtil.HaveMissionRedMark());
	}

	private void UpdateDialog(int p1)
	{
		m_dialogUICtrl.StopPerformace();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		m_dialogUICtrl.InitDialog(configDataCharacterInfo.CharacterShowId, CharacterDialogUIController.DialogShowState.OverView, m_heroWrap1);
	}

	private void OnActorClick(FlatActorWrap p1)
	{
		m_dialogUICtrl.PlayOneRandomPerformance();
	}
}
