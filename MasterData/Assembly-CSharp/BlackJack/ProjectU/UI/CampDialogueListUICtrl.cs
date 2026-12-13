using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CampDialogueListUICtrl : UIControllerBase
{
	private List<CampDialogueListItem> DlgListItem = new List<CampDialogueListItem>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiControllerState;

	[AutoBind("./Dialogue/LeftImageRoot/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_ActorWraper;

	[AutoBind("./Dialogue/LeftImageRoot/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public ImageActor m_actorImg;

	[AutoBind("./Dialogue/LeftImageRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ActorCommonState;

	[AutoBind("./Dialogue/OptionGroup/Option1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_Option1;

	[AutoBind("./Dialogue/OptionGroup/Option2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_Option2;

	[AutoBind("./Dialogue/OptionGroup/Option3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_Option3;

	[AutoBind("./Dialogue/OptionGroup/Option4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_Option4;

	[AutoBind("./Quit", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnQuit;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_State;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		DlgListItem.Clear();
		DlgListItem.Add(GameObjectUtility.AddControllerToGameObject<CampDialogueListItem>(m_Option1.gameObject));
		DlgListItem.Add(GameObjectUtility.AddControllerToGameObject<CampDialogueListItem>(m_Option2.gameObject));
		DlgListItem.Add(GameObjectUtility.AddControllerToGameObject<CampDialogueListItem>(m_Option3.gameObject));
		DlgListItem.Add(GameObjectUtility.AddControllerToGameObject<CampDialogueListItem>(m_Option4.gameObject));
		m_ActorWraper.Init(m_actorImg);
	}

	public UIProcess CreateCloseUIProcess()
	{
		if (m_uiControllerState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiControllerState, "Close", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public void Show(CampCharacter _1)
	{
		m_uiControllerState.SetToUIStateExtra("Show");
		for (int i = 0; i < DlgListItem.Count; i++)
		{
			if (i >= _1.AvailableOpes.Count)
			{
				DlgListItem.get_Item(i).gameObject.SetActiveSafely(_1: false);
				continue;
			}
			DlgListItem.get_Item(i).gameObject.SetActiveSafely(_1: true);
			DlgListItem.get_Item(i).ShowDialogue(_1.AvailableOpes.get_Item(i));
		}
		m_ActorWraper.SetActor(_1.CharacterID, EFlatActorRootType.None);
		m_ActorCommonState.SetToUIStateExtra("Show");
		if (string.IsNullOrEmpty(_1.Config.DialogueQuitTitle))
		{
			m_btnQuit.SetActiveSafely(_1: false);
		}
		else
		{
			m_btnQuit.SetActiveSafely(_1: true);
		}
	}

	public void ShowActivity(ActivityCampCharacter _1)
	{
		m_uiControllerState.SetToUIStateExtra("Show");
		for (int i = 0; i < DlgListItem.Count; i++)
		{
			if (i >= _1.AvailableOpes.Count)
			{
				DlgListItem.get_Item(i).gameObject.SetActiveSafely(_1: false);
				continue;
			}
			DlgListItem.get_Item(i).gameObject.SetActiveSafely(_1: true);
			DlgListItem.get_Item(i).ShowActivityDialogue(_1.AvailableOpes.get_Item(i));
		}
		m_ActorWraper.SetActor(_1.CharacterID, EFlatActorRootType.None);
		m_ActorCommonState.SetToUIStateExtra("Show");
		if (string.IsNullOrEmpty(_1.Config.DialogueQuitTitle))
		{
			m_btnQuit.SetActiveSafely(_1: false);
		}
		else
		{
			m_btnQuit.SetActiveSafely(_1: true);
		}
	}
}
