using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonPetTipsBaseAttribute : UIBaseNode
{
	protected class UIB_UIN_CommonPetTipsBaseAttribute
	{
		public ExImage icon { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textValue { get; protected set; }

		public RectTransform indexTransform { get; protected set; }

		public GameObject bar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value2);
			textTitle = value2;
			__binding.TryGetVariableValue<ExText>("textValue", out var value3);
			textValue = value3;
			__binding.TryGetVariableValue<RectTransform>("indexTransform", out var value4);
			indexTransform = value4;
			if (__binding.GetVariableByName("bar") != null)
			{
				__binding.TryGetVariableValue<GameObject>("bar", out var value5);
				bar = value5;
			}
		}
	}

	private UIN_PetColorBar _colorBar;

	protected UIB_UIN_CommonPetTipsBaseAttribute ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonPetTipsBaseAttribute();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		if (ui.bar != null)
		{
			_colorBar = InitChildNode<UIN_PetColorBar>(ui.bar);
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(PetAttribute petAttribute, int index)
	{
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(petAttribute.attrId);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, petAttribute.attrValue);
		Show(cfgAttribute.Icon_fullPath, cfgAttribute.Name, strAttributeValue, index);
		if (_colorBar != null)
		{
			float petAttributeBarPercent = petAttribute.GetPetAttributeBarPercent(out var tier);
			_colorBar.Show(petAttributeBarPercent, tier);
		}
	}

	public void Show(string iconAssetPath, string title, string value, int index)
	{
		Show();
		for (int i = 0; i < ui.indexTransform.childCount; i++)
		{
			ui.indexTransform.GetChild(i).gameObject.SetActive(i <= index);
		}
		ui.textTitle.text = title;
		ui.textValue.text = value;
		SetImageSprite(ui.icon, iconAssetPath);
	}
}
