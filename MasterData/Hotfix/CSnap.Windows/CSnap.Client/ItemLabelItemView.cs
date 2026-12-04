using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ItemLabelItemView : AUIItemView
{
	private LobbyItemLabelInfo labelInfo;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
		RecycleLabel();
	}

	public void RefreshLabel(int tagId, EItemLabelType type)
	{
		gameObject.SetActive(value: false);
		RecycleLabel();
		labelInfo = new LobbyItemLabelInfo(tagId, type, transform);
		labelInfo.RefreshTagGO();
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.GetComponent<RectTransform>());
	}

	public void RecycleLabel()
	{
		if (labelInfo != null)
		{
			labelInfo.RecycleTagGO();
			labelInfo = null;
		}
	}
}
