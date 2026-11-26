using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattlePetCatchBonus : UIModule
{
	private const string BIND_MODULE_BONUS_TIP = "moduleBattlePetCatchBonusTip";

	private const string BIND_MODULE_BONUS_DETAIL_TIP = "moduleBattlePetCatchBonusDetailTip";

	private const string BIND_PAD_KEY_LOC_TIP = "padKeyLocTip";

	private const string BIND_PAD_KEY_LOC_DETAIL_TIP = "padKeyLocDetailTip";

	private ModuleBattlePetCatchBonusTip m_tipModule;

	private ModuleBattlePetCatchBonusTipDetail m_detailModule;

	private GameObject m_padKeyLocTip;

	private GameObject m_padKeyLocDetailTip;

	private List<CatchPetInfo> m_petInfo;

	private bool m_isShowDetails;

	private bool m_isShow;

	public bool IsCatchEvent { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		UIBinding uIBinding = bind.Get<UIBinding>("moduleBattlePetCatchBonusTip");
		if (uIBinding != null)
		{
			m_tipModule = AddModule<ModuleBattlePetCatchBonusTip, GameObject>(this, uIBinding.gameObject);
		}
		UIBinding uIBinding2 = bind.Get<UIBinding>("moduleBattlePetCatchBonusDetailTip");
		if (uIBinding2 != null)
		{
			m_detailModule = AddModule<ModuleBattlePetCatchBonusTipDetail, GameObject>(this, uIBinding2.gameObject);
		}
		m_padKeyLocTip = bind.Get<GameObject>("padKeyLocTip");
		m_padKeyLocDetailTip = bind.Get<GameObject>("padKeyLocDetailTip");
	}

	public override void Created()
	{
		if (m_tipModule != null)
		{
			m_tipModule.onClick = () =>
			{
				SwitchTip(isShowDetails: true);
			};
		}
		if (m_detailModule != null)
		{
			m_detailModule.onClick = () =>
			{
				SwitchTip(isShowDetails: false);
			};
		}
		m_isShowDetails = false;
		IsCatchEvent = false;
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPetCatchHistoryInfos, OnMonsterHistoryCatchInfoUpdate);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.CatchBallChange, OnPetCatchEvent);
		InputManager.AddKeyListener(EInputKeyType.EBattleGeneTipSwitch, OnSwitchPress);
		RefreshTips();
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EBattleGeneTipSwitch, OnSwitchPress);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPetCatchHistoryInfos, OnMonsterHistoryCatchInfoUpdate);
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.CatchBallChange, OnPetCatchEvent);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_petInfo = null;
		m_isShow = false;
		IsCatchEvent = false;
		base.OnClose();
	}

	private void OnSwitchPress(bool isPress)
	{
		if (isPress)
		{
			SwitchTip(!m_isShowDetails);
		}
	}

	public void ShowTip()
	{
		m_isShow = true;
		SwitchTip(isShowDetails: false);
	}

	public void HideTip()
	{
		m_isShow = false;
		m_tipModule?.Hide();
		m_detailModule?.Hide();
	}

	public void SetPetData(List<CatchPetInfo> data)
	{
		m_petInfo = data;
		m_tipModule?.SetPetData(data);
		m_detailModule?.SetPetData(data, details: true);
	}

	public void SetCatchEventState(bool state)
	{
		IsCatchEvent = state;
	}

	public void OnFoodBuffChanged()
	{
		RefreshTips();
	}

	public void OnPlayScanAnim()
	{
		m_tipModule.PlayScanAnim();
		m_detailModule.PlayScanAnim();
	}

	private void SwitchTip(bool isShowDetails)
	{
		if (m_isShow && m_petInfo != null && m_petInfo.Count != 0)
		{
			m_isShowDetails = isShowDetails;
			RefreshTips();
		}
	}

	private void RefreshTips()
	{
		if (!m_isShow || m_petInfo == null || m_petInfo.Count == 0)
		{
			return;
		}
		if (m_isShowDetails)
		{
			float? num = m_detailModule?.SetSelectMonster();
			if (num.HasValue)
			{
				m_tipModule?.SetModuleRateTitle(num.Value);
			}
			m_tipModule?.Hide();
			m_detailModule?.ShowTip();
		}
		else
		{
			float? num2 = m_tipModule?.SetSelectMonster();
			if (num2.HasValue)
			{
				m_detailModule?.SetModuleRateTitle(num2.Value);
			}
			m_detailModule?.Hide();
			m_tipModule?.ShowTip();
		}
		GameObject gameObject = (m_isShowDetails ? m_padKeyLocDetailTip : m_padKeyLocTip);
		if ((bool)gameObject)
		{
			string value = "";
			GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EBattleGeneTipSwitch, out value);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value ?? "", 5, gameObject.transform as RectTransform, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	private void OnMonsterHistoryCatchInfoUpdate(EPetStoreEvent id, VarList args)
	{
		if (id == EPetStoreEvent.refreshPetCatchHistoryInfos)
		{
			IsCatchEvent = true;
			RefreshTips();
		}
	}

	private void OnPetCatchEvent(EPetCatchEvent id, VarList args)
	{
		if (id == EPetCatchEvent.CatchBallChange)
		{
			RefreshTips();
		}
	}
}
