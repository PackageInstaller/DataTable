using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetGeneralPassive : UIBaseNode
{
	protected class UIB_UIN_PetGeneralPassive
	{
		public GameObject pabilityAttribute { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("pabilityAttribute", out var value);
			pabilityAttribute = value;
		}
	}

	private ListScrollAdapter<UIN_PetPabilityAttribute> _pabilityAttributes;

	private Pet _pet;

	private int _previewLevel = -1;

	protected UIB_UIN_PetGeneralPassive ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetGeneralPassive();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_pabilityAttributes = InitListScroll<UIN_PetPabilityAttribute>(ui.pabilityAttribute, OnAttributeChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_pet = null;
	}

	public void Show(Pet pet, int previewLevel = -1)
	{
		_pet = pet;
		_previewLevel = previewLevel;
		_pabilityAttributes.RefillCells(_pet.randomAttr.Count);
		Show();
	}

	private void OnAttributeChanged(UIN_PetPabilityAttribute item, int index)
	{
		PetAttribute petAttr = _pet.randomAttr.get_Item(index);
		item.Show(petAttr, index, _previewLevel);
	}
}
