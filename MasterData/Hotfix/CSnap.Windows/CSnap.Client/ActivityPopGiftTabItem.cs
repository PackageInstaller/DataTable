using System.Collections;
using CSnap.Core;
using Model;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ActivityPopGiftTabItem : AUISelectLoopCell
{
	private MonoActivityPopGiftTabItem _monoData;

	public uint leftTime;

	private Button _btn;

	private int _curPopId;

	protected override void OnShow()
	{
		base.OnShow();
		_btn = GetComponent<Button>();
	}

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityPopGiftTabItem>();
		}
	}

	public void SetTimeText(string text)
	{
		_monoData.txtTime.text = text;
	}

	protected override void OnClose()
	{
		if (leftTime != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(leftTime);
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		int num = (_curPopId = (int)dataList.get_Item(index));
		PopUpPackage popUpPackage = PbConfigManager.GetTables().TbPopUpPackage.Get(num);
		_monoData.txtName.SetTBText(popUpPackage.ProductName);
		string imagePath = UIUtils.GetImagePath(popUpPackage.Icon);
		if (!string.IsNullOrEmpty(imagePath))
		{
			UIUtils.SetImageAsync(imagePath, _monoData.rawimgTab);
		}
		if (ModelFacade4Lobby.GetModel<ModelPopupGift>().IsTimeout(num))
		{
			_monoData.goTime.SetActive(value: false);
		}
		else
		{
			_monoData.goTime.SetActive(value: true);
		}
		if (ModelFacade4Lobby.GetModel<ModelPopupGift>().GetPopupIsNew(num))
		{
			_monoData.goNew.SetActive(value: true);
		}
		else
		{
			_monoData.goNew.SetActive(value: false);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		_monoData.imgSelect.gameObject.SetActive(isSelect);
		GetComponent<Button>().interactable = !IsSelect;
		if (isSelect)
		{
			ModelFacade4Lobby.GetModel<ModelPopupGift>().Req_LookPopupRedPoint(_curPopId);
			_monoData.goNew.SetActive(value: false);
		}
	}
}
