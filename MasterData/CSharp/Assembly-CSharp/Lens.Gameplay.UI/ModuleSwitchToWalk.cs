using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleSwitchToWalk : UIModule
{
	protected class Const
	{
		public static string onClick_walk = "onClick_walk";
	}

	private const string GO_RUN = "GO_RUN";

	private const string GO_WALK = "GO_WALK";

	private const string TOGGLE_TEXT = "toggle_txt";

	private GameObjectBinderWrapBool m_goRun;

	private GameObjectBinderWrapBool m_goWalk;

	private BinderWrap<bool> m_ToggleText;

	public override void BindComponent()
	{
		m_goRun = new GameObjectBinderWrapBool("GO_RUN", bind);
		m_goWalk = new GameObjectBinderWrapBool("GO_WALK", bind);
		m_ToggleText = new BinderWrap<bool>("toggle_txt", bind);
	}

	public override void Created()
	{
		bind.GetComponent<LButton>("onClick_walk").onClick.AddListener(OnClick_walk);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshState(null);
	}

	public override void OnOpen()
	{
		RegisterListeners();
	}

	public override void OnClose()
	{
		RemoveListeners();
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.PlayerWalkRunStatusChange, RefreshState);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.PlayerWalkRunStatusChange, RefreshState);
	}

	private void RefreshState(BaseEventArgs args)
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.GetEntity<PlayerEntity>()?.data != null && !mainPlayer.GetEntity<PlayerEntity>().data.playerWalkMoveLock)
		{
			if (mainPlayer.GetEntity<PlayerEntity>().data.onWalk)
			{
				m_goRun.Value = false;
				m_goWalk.Value = true;
				m_ToggleText.value = true;
			}
			else
			{
				m_goRun.Value = true;
				m_goWalk.Value = false;
				m_ToggleText.value = false;
			}
		}
	}

	private void OnClick_walk()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_FunctionPanel_Click_Mobile");
		}
		InputManager.OnUITriggerKey(EInputKeyType.EMainSwitchWalkMove, isPress: true);
	}
}
