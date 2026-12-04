using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class WeaponVariantTransformPanelController : APanelController
{
	private MonoWeaponVariantTransformPanelController monoData;

	private UIWeaponVariantTransformData m_variantTempData;

	private WeaponVariantLoopCell m_lastSelectWeaponVariant;

	private int m_replaceIndex;

	private List<WeaponSkinVariantData> m_listWeaponSkinVariant = new List<WeaponSkinVariantData>();

	protected override void OnOpen()
	{
		m_variantTempData = Data as UIWeaponVariantTransformData;
		Refresh();
	}

	protected override void OnClose()
	{
		m_lastSelectWeaponVariant = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		WeaponSkinData weaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(m_variantTempData.weaponSkinId);
		m_listWeaponSkinVariant.Clear();
		m_listWeaponSkinVariant.AddRange(weaponSkin.randomVariantList);
		monoData.scrollVariant.Clear();
		monoData.scrollVariant.SetUpdateFunc(UpdateVariantTransformCell);
		monoData.scrollVariant.UpdateScrollView(m_listWeaponSkinVariant);
	}

	private void UpdateVariantTransformCell(int index, AUILoopCell cell)
	{
		Tables tables = PbConfigManager.GetTables();
		ModelFacade4All.GetModel<ModelSkin>();
		WeaponVariantLoopCell loopCell = cell as WeaponVariantLoopCell;
		WeaponSkinVariantData weaponSkinVariantData = m_listWeaponSkinVariant.get_Item(index);
		WeaponSkinVariant weaponSkinVariant = tables.TbWeaponSkinVariant.Get(weaponSkinVariantData.variantId);
		UIUtils.SetImageAsync(weaponSkinVariant.Icon, loopCell.isOnIcon);
		UIUtils.SetImageAsync(weaponSkinVariant.Icon, loopCell.isOffIcon);
		bool isOn = false;
		if (m_lastSelectWeaponVariant == null)
		{
			m_lastSelectWeaponVariant = loopCell;
			m_lastSelectWeaponVariant.isOn = true;
		}
		loopCell.conent_lock.SetActive(value: false);
		loopCell.isOn = isOn;
		loopCell.button.onClick.RemoveAllListeners();
		loopCell.button.onClick.AddListener(() =>
		{
			if (!(m_lastSelectWeaponVariant == loopCell))
			{
				if (m_lastSelectWeaponVariant != null)
				{
					m_lastSelectWeaponVariant.isOn = false;
				}
				m_lastSelectWeaponVariant = loopCell;
				loopCell.isOn = true;
				m_replaceIndex = index;
			}
		});
	}

	private void OnBtnCancelClick()
	{
		ModelFacade4All.GetModel<ModelSkin>().On_CS_ChoiceVariantWeaponSkin(m_variantTempData.variantTempIndex, bReplace: false, m_replaceIndex, m_variantTempData.weaponSkinId, m_variantTempData.variantPlan.ToArray());
	}

	private void OnBtnConfirmClick()
	{
		ModelFacade4All.GetModel<ModelSkin>().On_CS_ChoiceVariantWeaponSkin(m_variantTempData.variantTempIndex, bReplace: true, m_replaceIndex, m_variantTempData.weaponSkinId, m_variantTempData.variantPlan.ToArray());
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWeaponVariantTransformPanelController>();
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
