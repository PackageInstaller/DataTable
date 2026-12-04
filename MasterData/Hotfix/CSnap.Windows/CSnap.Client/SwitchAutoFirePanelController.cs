using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class SwitchAutoFirePanelController : LobbyBasePanelController
{
	private MonoSwitchAutoFirePanelController _monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	private EAutoFireType lastAutoFireType;

	private string txt_AutoFireHelpMode;

	private string txt_AutoAimHelpMode;

	private string txt_CustomHelpMode;

	private const string sprite_AutoFireHelpModePath = "Assets/GameRes/UI/Battle/Atlas/controllerUI/battle_icon_AutoFire.png";

	private const string sprite_AutoAimHelpModePath = "Assets/GameRes/UI/Battle/Atlas/controllerUI/battle_icon_AutoAim.png";

	private const string sprite_CustomHelpModeModePath = "Assets/GameRes/UI/Battle/Atlas/controllerUI/battle_icon_AssAim.png";

	[SerializeField]
	private Sprite sprite_AutoFireHelpMode;

	[SerializeField]
	private Sprite sprite_AutoAimHelpMode;

	[SerializeField]
	private Sprite sprite_CustomHelpMode;

	private int curHelpSrttingIndex;

	protected override void OnOpen()
	{
		base.OnOpen();
		LocalizationManager.Instance.TryGetLanguage(30094uL, out var value);
		txt_AutoFireHelpMode = value;
		LocalizationManager.Instance.TryGetLanguage(30095uL, out value);
		txt_AutoAimHelpMode = value;
		LocalizationManager.Instance.TryGetLanguage(30096uL, out value);
		txt_CustomHelpMode = value;
		sprite_AutoFireHelpMode = AssetFacade4Battle.LoadSprite("Assets/GameRes/UI/Battle/Atlas/controllerUI/battle_icon_AutoFire.png");
		sprite_AutoAimHelpMode = AssetFacade4Battle.LoadSprite("Assets/GameRes/UI/Battle/Atlas/controllerUI/battle_icon_AutoAim.png");
		sprite_CustomHelpMode = AssetFacade4Battle.LoadSprite("Assets/GameRes/UI/Battle/Atlas/controllerUI/battle_icon_AssAim.png");
		Signals.Get<SettingChangeSignal>().AddListener(OnSettingChangeSignal);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		sprite_AutoFireHelpMode = null;
		sprite_AutoAimHelpMode = null;
		sprite_CustomHelpMode = null;
		Signals.Get<SettingChangeSignal>().RemoveListener(OnSettingChangeSignal);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	private void SwitchAutoFire()
	{
	}

	private void OnSettingChangeSignal()
	{
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoSwitchAutoFirePanelController>();
		}
	}

	protected override void AddListeners()
	{
		_monoData.btnSwitchAutoFire.onClick.AddListener(SwitchAutoFire);
	}

	protected override void RemoveListeners()
	{
		_monoData.btnSwitchAutoFire.onClick.RemoveListener(SwitchAutoFire);
	}
}
