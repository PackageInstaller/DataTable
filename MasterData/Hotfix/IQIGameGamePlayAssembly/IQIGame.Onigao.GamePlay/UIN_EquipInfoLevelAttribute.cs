using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoLevelAttribute : UIBaseNode
{
	protected class UIB_UIN_EquipInfoLevelAttribute
	{
		public ExImage icon { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textValue { get; protected set; }

		public GameObject change { get; protected set; }

		public ExText textChange { get; protected set; }

		public RectTransform imageDown { get; protected set; }

		public GameObject compare { get; protected set; }

		public ExText textCompare { get; protected set; }

		public GameObject imageUp { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value2);
			textTitle = value2;
			__binding.TryGetVariableValue<ExText>("textValue", out var value3);
			textValue = value3;
			__binding.TryGetVariableValue<GameObject>("change", out var value4);
			change = value4;
			__binding.TryGetVariableValue<ExText>("textChange", out var value5);
			textChange = value5;
			__binding.TryGetVariableValue<RectTransform>("imageDown", out var value6);
			imageDown = value6;
			__binding.TryGetVariableValue<GameObject>("compare", out var value7);
			compare = value7;
			__binding.TryGetVariableValue<ExText>("textCompare", out var value8);
			textCompare = value8;
			__binding.TryGetVariableValue<GameObject>("imageUp", out var value9);
			imageUp = value9;
		}
	}

	protected UIB_UIN_EquipInfoLevelAttribute ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoLevelAttribute();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.textValue.SetActive(isActive: true);
		ui.change.SetActive(value: false);
		ui.imageUp.SetActive(value: false);
		ui.imageDown.gameObject.SetActive(value: false);
		ui.compare.SetActive(value: false);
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

	public void Show(int attrCid, float initialValue, float previewValue)
	{
		Show();
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(attrCid);
		ui.textTitle.text = cfgAttribute.Name;
		SetImageSprite(ui.icon, cfgAttribute.Icon_fullPath);
		ui.textValue.text = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, initialValue);
		bool flag = previewValue != initialValue;
		ui.change.SetActive(flag);
		if (flag)
		{
			ui.textChange.text = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, previewValue);
			if (previewValue > initialValue)
			{
				ui.textChange.color = APIAttributeUIUtils.upTxtColor;
			}
			else if (previewValue < initialValue)
			{
				ui.textChange.color = APIAttributeUIUtils.downTxtColor;
			}
			else
			{
				ui.textChange.color = ui.textValue.color;
			}
		}
	}
}
