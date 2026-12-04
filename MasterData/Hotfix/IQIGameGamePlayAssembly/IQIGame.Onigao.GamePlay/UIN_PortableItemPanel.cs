using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PortableItemPanel : UIBaseNode
{
	protected class UIB_UIN_PortableItemPanel
	{
		public ExText itemName { get; protected set; }

		public ExText itemDesc { get; protected set; }

		public ExText itemType { get; protected set; }

		public ExText itemNum { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExText itemEffect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("itemName", out var value);
			itemName = value;
			__binding.TryGetVariableValue<ExText>("itemDesc", out var value2);
			itemDesc = value2;
			__binding.TryGetVariableValue<ExText>("itemType", out var value3);
			itemType = value3;
			__binding.TryGetVariableValue<ExText>("itemNum", out var value4);
			itemNum = value4;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value5);
			commonItem = value5;
			__binding.TryGetVariableValue<ExText>("itemEffect", out var value6);
			itemEffect = value6;
		}
	}

	private UIN_OneItem _item;

	protected UIB_UIN_PortableItemPanel ui { get; set; }

	public void Refresh(ItemPortableData itemData)
	{
		ui.itemType.text = itemData.cfgData.TypeDesc;
		ui.itemNum.text = itemData.num.ToString();
		ui.itemEffect.text = itemData.cfgData.EffectTxt;
		_item.Show(itemData.cid, itemData.num);
		int num = -1;
		foreach (int part in itemData.parts)
		{
			if (part > num)
			{
				num = part;
			}
		}
		if (num > 0)
		{
			CfgPortablePart cfgByItemIdAndPartId = TableCenter.portablePart.GetCfgByItemIdAndPartId(itemData.cid, num);
			ui.itemName.text = cfgByItemIdAndPartId.Name;
			ui.itemDesc.text = cfgByItemIdAndPartId.Describe;
			_item.SetIcon(cfgByItemIdAndPartId.Icon_fullPath);
		}
		else
		{
			CfgItem cfgItem = TableCenter.item.Get(itemData.cid);
			ui.itemName.text = cfgItem.Name;
			ui.itemDesc.text = cfgItem.Describe;
			_item.SetIcon(cfgItem.Icon_fullPath);
		}
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PortableItemPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_item = InitChildNode<UIN_OneItem>(ui.commonItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}
}
