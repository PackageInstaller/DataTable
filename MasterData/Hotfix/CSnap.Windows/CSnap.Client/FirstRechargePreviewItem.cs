#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class FirstRechargePreviewItem : AUIItemView
{
	private MonoFirstRechargePreviewItem _monoData;

	private UIButton _btn;

	private int _itemId;

	private long _count;

	public void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoFirstRechargePreviewItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_btn.interactable = true;
		_btn?.onClick.AddListener(OnClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btn?.onClick.RemoveListener(OnClick);
	}

	public void SetData(int itemId, int count)
	{
		BindUI();
		_itemId = itemId;
		_count = count;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"当前传入id 不存在与配表中  id:{_itemId}");
			return;
		}
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgItem);
		GameObject goSkinTag = _monoData.goSkinTag;
		int type = itemsBase.Type;
		UIUtils.SetActive(goSkinTag, type == 105 || type == 106);
		bool flag = ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(_itemId);
		UIUtils.SetActive(_monoData.goReceived, flag);
	}

	private void OnClick()
	{
		_btn.interactable = false;
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, _count, transform, ResetClick);
	}

	public void ResetClick()
	{
		if (_btn != null)
		{
			_btn.interactable = true;
		}
	}
}
