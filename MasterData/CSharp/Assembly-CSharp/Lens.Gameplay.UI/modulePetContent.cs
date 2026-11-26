using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class modulePetContent : UIModule
{
	private const string IMG_PET_ICON = "img_petIcon";

	private const string ACTIVE_PET_ELEMENT = "active_petElement";

	private const string ACTIVE_PET_ELEMENT_SINGLE = "active_petElementSingle";

	private const string ACTIVE_PET_ELEMENT_DUAL = "active_petElementDual";

	private const string IMG_PET_ELEMENT_SINGLE = "img_petElementSingle";

	private const string IMG_PET_ELEMENT_MAIN = "img_petElementMain";

	private const string IMG_PET_ELEMENT_SUB = "img_petElementSub";

	private const string ACTIVE_PET_CROWN = "active_petCrown";

	private const string IMG_PET_CROWN = "img_petCrown";

	private const string CELLICONPETCARDEFFECTS = "cellconPetCardEffects";

	private LImageBinderWrap<string> m_imgPetIcon;

	private LImage m_imgPetIconRaw;

	private GameObjectBinderWrapBool m_activePetElement;

	private GameObjectBinderWrapBool m_activePetElementSingle;

	private GameObjectBinderWrapBool m_activePetElementDual;

	private LImageBinderWrap<string> m_imgPetElementSingle;

	private LImageBinderWrap<string> m_imgPetElementMain;

	private LImageBinderWrap<string> m_imgPetElementSub;

	private GameObjectBinderWrapBool m_activePetCrown;

	private LImageBinderWrap<string> m_imgPetCrown;

	private GameObjectBinderWrapBool m_activePetFlash;

	private GameObjectBinderWrapBool m_activePetStarColor;

	private GameObjectBinderWrapBool m_activePetFlashStar;

	private UIBindingBinderWrap<CellconPetCardEffects> m_cellconPetCardEffects;

	public int PetConfigId { get; private set; }

	public int IsSpecial { get; private set; }

	public int IsStarColor { get; private set; }

	public int IsFlash { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPetIcon = new LImageBinderWrap<string>("img_petIcon", bind);
		m_imgPetIconRaw = bind.GetComponent<LImage>("img_petIcon");
		m_activePetElement = new GameObjectBinderWrapBool("active_petElement", bind);
		m_activePetElementSingle = new GameObjectBinderWrapBool("active_petElementSingle", bind);
		m_activePetElementDual = new GameObjectBinderWrapBool("active_petElementDual", bind);
		m_imgPetElementSingle = new LImageBinderWrap<string>("img_petElementSingle", bind);
		m_imgPetElementMain = new LImageBinderWrap<string>("img_petElementMain", bind);
		m_imgPetElementSub = new LImageBinderWrap<string>("img_petElementSub", bind);
		m_activePetCrown = new GameObjectBinderWrapBool("active_petCrown", bind);
		m_imgPetCrown = new LImageBinderWrap<string>("img_petCrown", bind);
		m_cellconPetCardEffects = new UIBindingBinderWrap<CellconPetCardEffects>("cellconPetCardEffects", bind, this);
	}

	public override void Created()
	{
	}

	public void refreshView(string icon)
	{
		m_imgPetIcon.Value = "";
		m_imgPetIcon.Value = icon;
		m_cellconPetCardEffects.Value.SetEffects(isFlash: false, isStarColor: false);
		m_activePetStarColor.Value = false;
		m_activePetFlashStar.Value = false;
		PetConfigId = 0;
		IsSpecial = 0;
		IsStarColor = 0;
		IsFlash = 0;
	}

	public void RefreshView(int itemType, int itemId)
	{
		PetConfigId = itemId;
		IsSpecial = 0;
		IsStarColor = 0;
		IsFlash = 0;
		if (itemType == 30)
		{
			TDPetCustomized data = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(itemId);
			if (data.rowOffset != 0)
			{
				PetConfigId = data.petId;
				(int, int, int) tuple = TDPetCustomizedTable.ResolvePetCustomizedVariant(itemId);
				(IsSpecial, IsStarColor, IsFlash) = tuple;
			}
		}
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(PetConfigId);
		if (data2.rowOffset != 0)
		{
			m_imgPetIcon.Value = data2.GetPetIcon(IsSpecial);
		}
		SetSpecialDec(IsFlash > 0, IsStarColor > 0);
		SetPetElement(PetConfigId);
		if (itemType == 30)
		{
			SetPetCrown(itemId);
		}
		else
		{
			m_activePetCrown.Value = false;
		}
	}

	public void SetIconColor(Color color)
	{
		if (m_imgPetIconRaw != null)
		{
			m_imgPetIconRaw.color = color;
		}
	}

	private void SetSpecialDec(bool flash, bool star)
	{
		m_cellconPetCardEffects.Value.SetEffects(flash, star);
	}

	private void SetPetElement(int petConfigId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		if (data.rowOffset == 0)
		{
			m_activePetElement.Value = false;
			return;
		}
		List<int> element = data.GetElement();
		if (element == null || element.Count == 0)
		{
			m_activePetElement.Value = false;
			return;
		}
		m_activePetElement.Value = true;
		int key = element.get_Item(0);
		int num = ((element.Count > 1) ? element.get_Item(1) : 0);
		if (num > 0)
		{
			m_activePetElementSingle.Value = false;
			m_activePetElementDual.Value = true;
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(key);
			TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(num);
			m_imgPetElementMain.Value = ((data2.petElem.Length != 0) ? data2.elementIcon[0] : "");
			m_imgPetElementSub.Value = ((data3.petElem.Length != 0) ? data3.elementIcon[1] : "");
		}
		else
		{
			m_activePetElementSingle.Value = true;
			m_activePetElementDual.Value = false;
			TDElementType data4 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(key);
			m_imgPetElementSingle.Value = ((data4.petElem.Length != 0) ? data4.petElem[0] : "");
		}
	}

	private void SetPetCrown(int petCustomizedId)
	{
		string value = LuaShitManager.L_PetStore.DoFunc<int, string>("getPetCustomizedCrownPixelIcon", petCustomizedId);
		m_activePetCrown.Value = !string.IsNullOrEmpty(value);
		if (m_activePetCrown.Value)
		{
			m_imgPetCrown.Value = value;
		}
	}
}
