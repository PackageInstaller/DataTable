using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class SkinColorDetailWindowController : AWindowController
{
	private MonoSkinColorDetailWindowController monoData;

	private SkinColorLargeItem _monoColorItem;

	private ModelSkin _modelSkin;

	private UIWeaponVariantTransformData _variantTempData;

	private List<WeaponVariantData> m_listWeaponSkinVariant = new List<WeaponVariantData>();

	private const int NEWCOLORINDEX = -1;

	private int _curSelectIndex;

	protected override void OnOpen()
	{
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_variantTempData = Data as UIWeaponVariantTransformData;
		_monoColorItem = monoData.goSkinColorLargeItem.GetComponent<SkinColorLargeItem>();
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		FormationCamera newWeaponSkinCameraData = TbFormationCamera.Instance.GetNewWeaponSkinCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(newWeaponSkinCameraData, 0f);
		RoleDetailsGoController.Instance.UpdateWeaponPos(5);
		RoleDetailsGoController.Instance.SetWeaponOffsetPointType(6);
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_variantTempData.weaponSkinId);
		RoleDetailsGoController.Instance.RefreshWeaponInfo(weaponSkin.WeaponId, _variantTempData.weaponSkinId, isShowEffect: false, playKillEffect: false);
		Signals.Get<WeaponSkinColorListOnClick>().AddListener(SetSelectIndex);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<WeaponSkinColorListOnClick>().RemoveListener(SetSelectIndex);
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_variantTempData.weaponSkinId);
		monoData.txtSkinTitle.SetText((ulong)weaponSkin.Name.Value);
		monoData.txtSkinName.SetText(_modelSkin.GetRoleNameByWeaponId(weaponSkin.Id));
		UIUtils.SetActive(monoData.goTrialInfo, _variantTempData.isInTrial);
		if (_variantTempData.isInTrial)
		{
			monoData.txtTrialTime.SetText(_variantTempData.addedTimeString);
		}
		WeaponSkinVariant tbVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(_variantTempData.id);
		WeaponVariantData weaponVariantData = new WeaponVariantData();
		weaponVariantData.tbVariant = tbVariant;
		weaponVariantData.variantPlan = _variantTempData.variantPlan;
		weaponVariantData.bUnlock = true;
		_monoColorItem.RefreshItem(weaponVariantData, -1);
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		m_listWeaponSkinVariant.Clear();
		List<WeaponVariantData> list = new List<WeaponVariantData>();
		model.GetSkinVariantList(_variantTempData.weaponSkinId, ref list);
		List<WeaponVariantData> list2 = new List<WeaponVariantData>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).tbVariant.Type == 1)
			{
				list2.Add(list.get_Item(i));
			}
		}
		m_listWeaponSkinVariant = list2;
		monoData.scrollView.Clear();
		monoData.scrollView.UpdateScrollView(m_listWeaponSkinVariant);
		_monoColorItem.OnItemClick();
	}

	private void SetSelectIndex(int index)
	{
		_curSelectIndex = index;
		int num = 0;
		num = ((!_variantTempData.isInTrial) ? _modelSkin.GetWeaponSkinVariantToItemId(_variantTempData.weaponSkinId, _variantTempData.id) : _modelSkin.GetWeaponSkinVariantToItemId(_variantTempData.weaponSkinId, _variantTempData.id));
		RewardData rewardData = default;
		if (num != 0)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
			float num2 = (float)PbConfigManager.GetTables().TbWeaponSkinVariant.Get(_variantTempData.id).Discount / 10000f;
			rewardData.id = (uint)itemsBase.Transform.get_Item(0);
			UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Transform.get_Item(0)).Icon, monoData.imgConsumeIcon);
			bool flag = _curSelectIndex == -1;
			UIUtils.SetActive(monoData.btnConfirm.gameObject, flag);
			UIUtils.SetActive(monoData.btnEquip.gameObject, !flag);
			if (flag)
			{
				monoData.txtNumber.SetText(IntToStringCache.ToStringCached(itemsBase.Transform.get_Item(1)));
				monoData.txtReplaceDec.SetText(820uL);
			}
			else
			{
				int num3 = (int)math.ceil((float)itemsBase.Transform.get_Item(1) * num2);
				monoData.txtNumber.SetText($"+{num3}");
				monoData.txtReplaceDec.SetText(821uL);
			}
		}
	}

	private void OnBtnbtnOK()
	{
		bool isReplace = _curSelectIndex > -1;
		if (isReplace)
		{
			_modelSkin.On_CS_ChoiceVariantWeaponSkin(_variantTempData.variantTempIndex, isReplace, _curSelectIndex, _variantTempData.weaponSkinId, _variantTempData.variantPlan.ToArray());
			CloseUI();
			return;
		}
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(763uL), LocalizationManager.Instance.GetLanguage(104uL), 0, () =>
		{
			_modelSkin.On_CS_ChoiceVariantWeaponSkin(_variantTempData.variantTempIndex, isReplace, 0, _variantTempData.weaponSkinId, _variantTempData.variantPlan.ToArray());
			CloseUI();
		});
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSkinColorDetailWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnbtnOK);
		monoData.btnEquip.onClick.AddListener(OnBtnbtnOK);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnbtnOK);
		monoData.btnEquip.onClick.RemoveListener(OnBtnbtnOK);
	}
}
