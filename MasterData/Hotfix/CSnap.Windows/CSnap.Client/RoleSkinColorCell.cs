using System.Collections;
using CSnap.Core;
using Model;

namespace CSnap.Client;

public class RoleSkinColorCell : AUISelectLoopCell
{
	public MonoSkinColorLargeItem _monoLargeData;

	public MonoSkinColorBaseItem _monoData;

	private ModelSkin _modelSkin;

	private WeaponSkinVariantData variantData;

	private uint _trialTimer;

	private WeaponVariantData data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoLargeData == null)
		{
			_monoLargeData = gameObject.transform.GetChild(0).GetComponent<MonoSkinColorLargeItem>();
			if (_monoLargeData != null)
			{
				_monoData = _monoLargeData.goSkinColorBaseItem.GetComponent<MonoSkinColorBaseItem>();
			}
		}
		if (_monoData == null)
		{
			_monoData = gameObject.transform.GetChild(0).GetComponent<MonoSkinColorBaseItem>();
		}
		if (_modelSkin == null)
		{
			_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		DestroyTrialTimer();
		base.OnUpdateCell(dataList, index);
		data = (WeaponVariantData)dataList.get_Item(index);
		UIUtils.SetImageAsync(data.tbVariant.Icon, _monoData.imgColor);
		bool bUnlock = data.bUnlock;
		UIUtils.SetActive(_monoData.transLock.gameObject, !bUnlock);
		if (_monoLargeData == null)
		{
			UIUtils.SetActive(_monoData.imgSel.gameObject, IsSelect);
		}
		else
		{
			UIUtils.SetActive(_monoData.imgSel.gameObject, flag: false);
			UIUtils.SetActive(_monoLargeData.goGrpSel.gameObject, IsSelect);
		}
		OnSelected(IsSelect);
		variantData = _modelSkin.GetWeaponSkin(data.weaponId)?.GetWeaponVariantData(data.variantId);
		bool flag = variantData != null && variantData.IsInTrial();
		UIUtils.SetActive(_monoData.imgDeadline.gameObject, flag);
		UIUtils.SetActive(_monoData.goTrialCard, (IsSelect && data.showTrial) & flag);
		if (flag)
		{
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		DestroyTrialTimer();
	}

	public override void OnSelected(bool selected)
	{
		base.OnSelected(selected);
		if (_monoLargeData == null)
		{
			UIUtils.SetActive(_monoData.imgSel.gameObject, IsSelect);
		}
		else
		{
			UIUtils.SetActive(_monoData.imgSel.gameObject, flag: false);
			UIUtils.SetActive(_monoLargeData.goGrpSel.gameObject, IsSelect);
		}
		if (selected)
		{
			RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(data);
		}
	}

	public void RefreshTrialTime()
	{
		if (variantData != null && variantData.IsInTrial())
		{
			UIUtils.SetActive(_monoData.imgDeadline.gameObject, flag: true);
			UIUtils.SetActive(_monoData.goTrialCard, IsSelect && data.showTrial);
			if (data.showTrial && IsSelect)
			{
				_monoData.txtExpiredTime.SetText(_modelSkin.GetWeaponSkinTrialTime(data.weaponId, data.variantId) ?? "");
			}
		}
		else
		{
			UIUtils.SetActive(_monoData.imgDeadline.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goTrialCard, flag: false);
			DestroyTrialTimer();
		}
	}

	public void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}
}
