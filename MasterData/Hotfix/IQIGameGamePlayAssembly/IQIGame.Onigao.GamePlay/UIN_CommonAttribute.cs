using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonAttribute : UIBaseNode
{
	protected class UIB_UIN_CommonAttribute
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

	private CfgAttribute cfgAttribute;

	protected UIB_UIN_CommonAttribute ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonAttribute();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		SetChangeActive(isActive: false);
		SetCompareActive(isActive: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		cfgAttribute = null;
	}

	public void Show(int attrCid, float attrValue, float changeNum = 0f, bool isGrow = false, bool showValue = false)
	{
		Show(attrCid, attrValue, white: false, isGrow);
		ShowChange(changeNum, attrValue, isGrow, showValue);
	}

	public void ShowWhite(int attrCid, float attrValue, int changeNum = 0, bool isGrow = false, bool showValue = false)
	{
		Show(attrCid, attrValue, white: true);
		ShowChange(changeNum, attrValue, isGrow, showValue);
	}

	private void Show(int attrCid, float attrValue, bool white, bool isGrow = false)
	{
		Show();
		CfgAttribute cfgAttribute = (this.cfgAttribute = TableCenter.attribute.Get(attrCid));
		ui.textTitle.text = cfgAttribute.Name;
		if (isGrow)
		{
			ui.textValue.text = attrValue.ToString("0.0");
		}
		else
		{
			ui.textValue.text = APIAttributeUIUtils.GetStrAttributeValue(this.cfgAttribute.ShowType, attrValue);
		}
		ui.textValue.SetActive(isActive: true);
		string spriteAssetPath = (white ? cfgAttribute.IconWhite_fullPath : cfgAttribute.Icon_fullPath);
		SetImageSprite(ui.icon, spriteAssetPath);
	}

	private void SetChangeActive(bool isActive)
	{
		ui.change.SetActive(isActive);
	}

	private void ShowChange(float changeNum, float attrValue, bool isGrow, bool showValue)
	{
		bool flag = changeNum != 0f;
		ui.textValue.SetActive(!flag);
		SetChangeActive(flag);
		if (flag)
		{
			bool flag2 = changeNum > 0f;
			ShowChangeNum(attrValue, changeNum, flag2, isGrow, showValue);
			SetChangeImage(flag2);
		}
	}

	private void ShowChangeNum(float num, float changeNum, bool isUp, bool isGrow, bool showValue)
	{
		float num2 = (showValue ? num : changeNum);
		ui.textChange.text = ((num2 > 0f && !showValue) ? "+" : "") + (isGrow ? num2.ToString("0.0") : ((int)Mathf.Round(num2)).ToString());
		ui.textChange.color = (isUp ? APIAttributeUIUtils.upTxtColor : APIAttributeUIUtils.downTxtColor);
	}

	private void SetChangeImageActive(bool isActive)
	{
		ui.change.SetActive(isActive);
	}

	private void SetChangeImage(bool isUp)
	{
		ui.imageUp.SetActive(isUp);
		ui.imageDown.gameObject.SetActive(!isUp);
	}

	public void ShowCompare(float compareValue, int colorIndex = -1, bool isGrow = false)
	{
		SetCompareActive(isActive: true);
		ui.textCompare.text = compareValue.ToString(isGrow ? "0.0" : "0");
		SetCompareTextColor(colorIndex);
	}

	private void SetCompareActive(bool isActive)
	{
		ui.compare.SetActive(isActive);
	}

	private void SetCompareTextColor(int colorIndex)
	{
		if (colorIndex < 0)
		{
			ui.textCompare.color = ui.textValue.color;
		}
	}
}
