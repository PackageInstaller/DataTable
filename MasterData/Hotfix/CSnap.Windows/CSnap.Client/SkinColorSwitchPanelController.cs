using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class SkinColorSwitchPanelController : APanelController
{
	private MonoSkinColorSwitchPanelController monoData;

	private MonoSkinColorBaseItem _colorMonoData;

	private UIWeaponForceTransData _variantTempData;

	private ComItem _item;

	private ModelSkin _modelSkin;

	protected override void OnOpen()
	{
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_variantTempData = Data as UIWeaponForceTransData;
		MonoSkinColorLargeItem component = monoData.goSkinColorLargeItem.GetComponent<MonoSkinColorLargeItem>();
		if (component != null)
		{
			_colorMonoData = component.goSkinColorBaseItem.GetComponent<MonoSkinColorBaseItem>();
		}
		_item = monoData.transComItem.GetComponent<ComItem>();
		Refresh();
	}

	protected override void OnClose()
	{
	}

	private void Refresh()
	{
		RefreshReplaceColor();
		RewardData data = new RewardData
		{
			id = (uint)_variantTempData.transItemId,
			count = _variantTempData.transItemNum
		};
		_item.ShowItemView(data, hideName: true);
	}

	private void RefreshReplaceColor()
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_variantTempData.itemId);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbWeaponSkinVariant.Get(itemsBase.Param2).Icon, _colorMonoData.imgColor);
		UIUtils.SetActive(_colorMonoData.transLock.gameObject, flag: false);
		UIUtils.SetActive(_colorMonoData.imgSel.gameObject, flag: false);
	}

	private void OnBtnCheckClick()
	{
	}

	private void OnBtnOKClick()
	{
		CloseUI();
		_modelSkin.PopCheckWeaponVariantTempList();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSkinColorSwitchPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCheck.onClick.AddListener(OnBtnCheckClick);
		monoData.btnOK.onClick.AddListener(OnBtnOKClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCheck.onClick.RemoveListener(OnBtnCheckClick);
		monoData.btnOK.onClick.RemoveListener(OnBtnOKClick);
	}
}
