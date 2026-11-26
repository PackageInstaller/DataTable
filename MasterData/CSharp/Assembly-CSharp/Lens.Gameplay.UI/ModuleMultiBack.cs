using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultiBack : UIModule
{
	private const string BUTTON = "Button";

	private const string GO = "go";

	private const string RECT_BTN_Back = "rect_btnBack";

	private LButton m_button;

	private RectTransform m_go;

	private RectTransform m_rectBtnBack;

	private LButton m_backButton;

	public override void BindComponent()
	{
		base.BindComponent();
		m_button = bind.GetComponent<LButton>("Button");
		m_go = bind.GetComponent<RectTransform>("go");
		m_rectBtnBack = bind.GetComponent<RectTransform>("rect_btnBack");
	}

	public override void Created()
	{
		Init();
		m_backButton?.onClick.AddListener(Back);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "GamepadUI_Option", 6, m_backButton.transform as RectTransform, new Vector3(10f, 0f), 1f, LuaCallMode.Self);
	}

	public override void OnOpen()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			bind.GetComponent<RectTransform>("go").anchoredPosition = new Vector2(34.5f, -27.1f);
		}
	}

	public override void Destroy()
	{
		m_backButton = null;
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void Init()
	{
		m_backButton = bind.GetComponent<LButton>("Button");
	}

	private void Back()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			AzurWorld.MultipleDungeonMgr.QuitDungeon();
		}
		else if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon)
		{
			AzurWorld.DungeonMgr.EscExitDungeon();
		}
	}
}
