using CSnap.UIFramework;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityCardCollectGiveListItem : AUIItemView
{
	private MonoLaunchActivityCardCollectGiveListItem monoData;

	private UIButton btn;

	public int cardID;

	private int _count;

	private int _parentIndex;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectGiveListItem>();
		}
		btn = monoData.btnRaycast.GetComponent<UIButton>();
		btn.onClick.AddListener(ClickEvent);
	}

	protected override void OnClose()
	{
		base.OnClose();
		btn.onClick.RemoveListener(ClickEvent);
	}

	public void SetData(int cardId, int count, int parentIndex)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityCardCollectGiveListItem>();
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(cardId);
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon);
		string path = icon.IconPath;
		if (string.IsNullOrEmpty(icon.IconPath))
		{
			path = icon.SpritePath;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(path);
		if (sprite != null)
		{
			monoData.imgIcon.sprite = sprite;
		}
		cardID = cardId;
		_count = count;
		_parentIndex = parentIndex;
		RefershColor();
	}

	private void RefershColor()
	{
		if (_count == 0)
		{
			monoData.imgIcon.color = new Color(0.54f, 0.54f, 0.54f);
		}
		else
		{
			monoData.imgIcon.color = new Color(1f, 1f, 1f);
		}
	}

	private void ClickEvent()
	{
	}

	public void SetSelect(bool isSelect)
	{
		monoData.goSelect.SetActive(isSelect);
	}
}
