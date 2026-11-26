using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetCatch : UIModule
{
	private const string TRANS_PET_CATCH_PC = "transPetCatchPC";

	private const string TRAN_PET_CATCH_MOBILE = "tranPetCatchMobile";

	private RectTransform m_transPetCatchPC;

	private RectTransform m_tranPetCatchMobile;

	private RectTransform m_transPetCatch;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transPetCatchPC = bind.GetComponent<RectTransform>("transPetCatchPC");
		m_tranPetCatchMobile = bind.GetComponent<RectTransform>("tranPetCatchMobile");
	}

	public override void Created()
	{
		m_transPetCatch = (AppConfigManager.IsPcPlatformForUI ? m_transPetCatchPC : m_tranPetCatchMobile);
		m_transPetCatchPC.ActiveTrans(isActive: false);
		m_tranPetCatchMobile.ActiveTrans(isActive: false);
		m_transPetCatch.ActiveTrans(isActive: true);
		AddModule<ModulePetCatchBtn, GameObject>(this, m_transPetCatch.gameObject);
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
	}

	public override void OnClose()
	{
	}
}
