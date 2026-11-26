using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleQiBiWheel : UIModule
{
	protected const string QI_BO_BTN = "QiBoBtn";

	protected LButton m_qiBoBtn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_qiBoBtn = bind.GetComponent<LButton>("QiBoBtn");
	}

	public override void Created()
	{
		m_qiBoBtn.onClick.AddListener(OnClickOpenQiBoWheel);
		if (GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EMainPetSkillRouletteHold, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, 8, m_qiBoBtn.transform as RectTransform, new Vector2(0f, 25f), LuaCallMode.Self);
		}
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void OnMountStateChange(BaseEventArgs arg)
	{
		RefreshState();
	}

	private void RefreshState()
	{
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			gameObject.SetActive(value: true);
		}
	}

	private void OnClickOpenQiBoWheel()
	{
		UIManager.Open("pagePetDecryptRoulette");
	}
}
