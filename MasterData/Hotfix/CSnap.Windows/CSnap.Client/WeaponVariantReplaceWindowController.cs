using System.Collections.Generic;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class WeaponVariantReplaceWindowController : AWindowController
{
	private MonoWeaponVariantReplaceWindowController monoData;

	private MonoSkinColorBaseItem _colorMonoData;

	private UIWeaponVariantTransformData m_variantTempData;

	private WeaponVariantLoopCell m_lastSelectWeaponVariant;

	private int m_replaceIndex;

	private List<WeaponVariantData> m_listWeaponSkinVariant = new List<WeaponVariantData>();

	protected override void OnOpen()
	{
		m_variantTempData = Data as UIWeaponVariantTransformData;
		_colorMonoData = monoData.goSkinColorBaseItem.GetComponent<MonoSkinColorBaseItem>();
		Refresh();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void Refresh()
	{
		RefreshReplaceColor();
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		model.GetWeaponSkin(m_variantTempData.weaponSkinId);
		m_listWeaponSkinVariant.Clear();
		List<WeaponVariantData> list = new List<WeaponVariantData>();
		model.GetSkinVariantList(m_variantTempData.weaponSkinId, ref list);
		List<WeaponVariantData> list2 = new List<WeaponVariantData>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).tbVariant.Type == 1)
			{
				list2.Add(list.get_Item(i));
			}
		}
		m_listWeaponSkinVariant = list2;
		monoData.scrollVariant.Clear();
		monoData.scrollVariant.UpdateScrollView(m_listWeaponSkinVariant);
		monoData.scrollVariant.SetSelect(0);
		monoData.scrollVariant.SetSelectChangeCallback(scrollVariantSelectChangeCallback);
		scrollVariantSelectChangeCallback(-1, 0);
	}

	private void RefreshReplaceColor()
	{
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbWeaponSkinVariant.Get(m_variantTempData.id).Icon, _colorMonoData.imgColor);
		UIUtils.SetActive(_colorMonoData.transLock.gameObject, flag: false);
		UIUtils.SetActive(_colorMonoData.imgSel.gameObject, flag: false);
	}

	private void scrollVariantSelectChangeCallback(int OldIndex, int newIndex)
	{
		if (monoData.scrollVariant.selectIndex >= 0)
		{
			m_replaceIndex = m_listWeaponSkinVariant.get_Item(newIndex).variantId;
		}
	}

	private void OnBtnCancelClick()
	{
		ModelFacade4All.GetModel<ModelSkin>().On_CS_ChoiceVariantWeaponSkin(m_variantTempData.variantTempIndex, bReplace: false, m_replaceIndex, m_variantTempData.weaponSkinId, m_variantTempData.variantPlan.ToArray());
		CloseUI();
	}

	private void OnBtnConfirmClick()
	{
		ModelFacade4All.GetModel<ModelSkin>().On_CS_ChoiceVariantWeaponSkin(m_variantTempData.variantTempIndex, bReplace: true, m_replaceIndex, m_variantTempData.weaponSkinId, m_variantTempData.variantPlan.ToArray());
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWeaponVariantReplaceWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
