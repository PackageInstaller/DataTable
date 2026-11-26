using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleManagedBattleSwitch : UIModule
{
	private const string GO_AUTO = "go_auto";

	private const string GO_SETTING = "go_setting";

	private const string BTN_SWITCH = "btn_switch";

	private const string BTN_SETTING = "btn_setting";

	private const string GO_OPEN = "go_open";

	private GameObjectBinderWrapBool m_goAuto;

	private GameObjectBinderWrapBool m_goSetting;

	private LButtonBinderWrap<UnityAction> m_btnSwitch;

	private LButtonBinderWrap<UnityAction> m_btnSetting;

	private GameObjectBinderWrapBool m_goOpen;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goAuto = new GameObjectBinderWrapBool("go_auto", bind);
		m_goSetting = new GameObjectBinderWrapBool("go_setting", bind);
		m_btnSwitch = new LButtonBinderWrap<UnityAction>("btn_switch", bind);
		m_btnSetting = new LButtonBinderWrap<UnityAction>("btn_setting", bind);
		m_goOpen = new GameObjectBinderWrapBool("go_open", bind);
	}

	public override void Created()
	{
		InputManager.AddKeyListener(EInputKeyType.EMainNumberF1, OnMainF1Input);
	}

	public override void OnOpen()
	{
		bool flag = IsShow();
		SetSwitch(flag);
		bool isOpen = IsOpen();
		RefreshSwitch(isOpen);
		m_btnSwitch.Add = Switch;
		m_btnSetting.Add = OpenSettingUI;
	}

	public override void OnClose()
	{
		m_btnSwitch.Remove = Switch;
		m_btnSetting.Remove = OpenSettingUI;
	}

	public override void Destroy()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMainTab, OnMainF1Input);
		base.Destroy();
	}

	private void Switch()
	{
		bool flag = IsOpen();
		AzurWorld.ManagedBattleMgr.SetDungeonAutoBattle(AzurWorld.proxyCenter.curProxy.worldId, !flag);
		RefreshSwitch(!flag);
	}

	private void OpenSettingUI()
	{
		UIManager.Open<PageMangedBattleAutoReceive>();
	}

	private void OnMainF1Input(bool isPress)
	{
		if (IsShow())
		{
			Switch();
		}
	}

	private bool IsShow()
	{
		int num = 0;
		num = ((AzurWorld.DungeonMgr.DungeonID == 0) ? AzurWorld.MultipleDungeonMgr.GetDungeonID() : AzurWorld.DungeonMgr.DungeonID);
		EMultiTeamType teamType = AzurWorld.MultiTeamMgr.GetTeamType();
		bool flag = AzurWorld.MultiTeamMgr.GetCurrentTeamCount(teamType) > 1;
		if (AzurWorld.ManagedBattleMgr.IsUnLockAutoBattle(num))
		{
			return !flag;
		}
		return false;
	}

	private bool IsOpen()
	{
		int num = 0;
		num = ((AzurWorld.DungeonMgr.DungeonID == 0) ? AzurWorld.MultipleDungeonMgr.GetDungeonID() : AzurWorld.DungeonMgr.DungeonID);
		return AzurWorld.ManagedBattleMgr.IsOpenAutoBattle(num);
	}

	private void RefreshSwitch(bool isOpen)
	{
		m_goOpen.Value = isOpen;
	}

	private void SetSwitch(bool isAuto)
	{
		m_goAuto.Value = isAuto;
		m_goSetting.Value = isAuto;
	}
}
