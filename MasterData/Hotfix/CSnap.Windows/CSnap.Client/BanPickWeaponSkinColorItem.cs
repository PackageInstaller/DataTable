using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class BanPickWeaponSkinColorItem : AUISelectLoopCell
{
	[SerializeField]
	private MonoSkinColorBaseItem monoData;

	private uint _trialTimer;

	private WeaponSkinVariantData _variantData;

	private ModelSkin _modelSkin;

	private int _variantIndex;

	public override void OnInitCell()
	{
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
	}

	public override void OnReleaseCell()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
		_variantData = null;
		_variantIndex = 0;
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (dataList.Count == 0)
		{
			return;
		}
		_variantIndex = index;
		WeaponVariantData weaponVariantData = (WeaponVariantData)dataList.get_Item(index);
		int weaponId = weaponVariantData.weaponId;
		int variantId = weaponVariantData.variantId;
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbWeaponSkinVariant.Get(variantId).Icon, monoData.imgColor);
		_variantData = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(weaponId)?.GetWeaponVariantData(variantId);
		UIUtils.SetActive(monoData.imgSel.gameObject, IsSelect);
		bool num = _variantData?.IsInTrial() ?? false;
		RefreshAvailable();
		if (num)
		{
			if (_trialTimer != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			}
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshAvailable, 0f, -1, 0.2f);
		}
	}

	public void RefreshAvailable()
	{
		if (_variantData != null && _variantData.IsInTrial())
		{
			UIUtils.SetActive(monoData.goTrialCard, flag: true);
			monoData.txtExpiredTime.SetText(_modelSkin.GetWeaponSkinTrialTime(_variantData.weaponId, _variantData.variantId));
		}
		else
		{
			UIUtils.SetActive(monoData.goTrialCard, flag: false);
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
		}
		WeaponSkinVariantData variantData = _variantData;
		bool flag = variantData == null || !variantData.IsAvailable();
		UIUtils.SetActive(monoData.transLock.gameObject, flag);
	}

	public override void OnClick()
	{
		WeaponSkinVariantData variantData = _variantData;
		if (variantData != null && variantData.IsAvailable())
		{
			_modelSkin.On_CS_UseVariantWeaponSkin(_variantData.weaponId, _variantIndex, 0);
		}
	}
}
