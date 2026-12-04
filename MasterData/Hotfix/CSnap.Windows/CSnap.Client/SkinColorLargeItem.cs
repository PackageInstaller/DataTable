using CSnap.UIFramework;
using UnityEngine.UI;

namespace CSnap.Client;

public class SkinColorLargeItem : AUIItemView
{
	public MonoSkinColorLargeItem _monoLargeData;

	public MonoSkinColorBaseItem _monoData;

	public Button _itemButton;

	private WeaponVariantData data;

	private int _curIndex;

	private bool _isInit;

	public void InitItem()
	{
		if (_isInit)
		{
			return;
		}
		if (_monoLargeData == null)
		{
			_monoLargeData = gameObject.transform.GetComponent<MonoSkinColorLargeItem>();
			if (_monoLargeData != null)
			{
				_monoData = _monoLargeData.goSkinColorBaseItem.GetComponent<MonoSkinColorBaseItem>();
			}
		}
		if (_monoData == null)
		{
			_monoData = gameObject.transform.GetComponent<MonoSkinColorBaseItem>();
		}
		_itemButton = gameObject.GetComponent<Button>();
		_itemButton.onClick.AddListener(OnItemClick);
		Signals.Get<WeaponSkinColorListOnClick>().AddListener(OnOtherItemClick);
		_isInit = true;
	}

	public void ClearItem()
	{
		_itemButton.onClick.RemoveListener(OnItemClick);
		Signals.Get<WeaponSkinColorListOnClick>().RemoveListener(OnOtherItemClick);
		_isInit = false;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_isInit)
		{
			ClearItem();
		}
	}

	public void RefreshItem(WeaponVariantData variantData, int index)
	{
		if (!_isInit)
		{
			InitItem();
		}
		data = variantData;
		_curIndex = index;
		UIUtils.SetImageAsync(data.tbVariant.Icon, _monoData.imgColor);
		bool bUnlock = data.bUnlock;
		UIUtils.SetActive(_monoData.transLock.gameObject, !bUnlock);
		OnOtherItemClick(-1);
	}

	public void OnItemClick()
	{
		if (_monoLargeData == null)
		{
			UIUtils.SetActive(_monoData.imgSel.gameObject, flag: true);
		}
		else
		{
			UIUtils.SetActive(_monoData.imgSel.gameObject, flag: false);
			UIUtils.SetActive(_monoLargeData.goGrpSel.gameObject, flag: true);
		}
		RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(data);
		Signals.Get<WeaponSkinColorListOnClick>().Dispatch(_curIndex);
	}

	private void OnOtherItemClick(int index)
	{
		if (index != _curIndex)
		{
			if (_monoLargeData == null)
			{
				UIUtils.SetActive(_monoData.imgSel.gameObject, flag: false);
				return;
			}
			UIUtils.SetActive(_monoData.imgSel.gameObject, flag: false);
			UIUtils.SetActive(_monoLargeData.goGrpSel.gameObject, flag: false);
		}
	}
}
