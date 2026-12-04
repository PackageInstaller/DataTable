using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetMergeMaterialToggle : UIBaseNode
{
	protected class UIB_UIN_PetMergeMaterialToggle
	{
		public ExToggle toggle { get; protected set; }

		public ExImage image { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textValue { get; protected set; }

		public ExText textBaseValue { get; protected set; }

		public RectTransform indexTransform { get; protected set; }

		public GameObject bar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
			__binding.TryGetVariableValue<ExImage>("image", out var value2);
			image = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textValue", out var value4);
			textValue = value4;
			__binding.TryGetVariableValue<ExText>("textBaseValue", out var value5);
			textBaseValue = value5;
			__binding.TryGetVariableValue<RectTransform>("indexTransform", out var value6);
			indexTransform = value6;
			__binding.TryGetVariableValue<GameObject>("bar", out var value7);
			bar = value7;
		}
	}

	private UIN_PetColorBar _colorBar;

	protected UIB_UIN_PetMergeMaterialToggle ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetMergeMaterialToggle();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_colorBar = InitChildNode<UIN_PetColorBar>(ui.bar);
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
		for (int i = 0; i < ui.indexTransform.childCount; i++)
		{
			ui.indexTransform.GetChild(i).gameObject.SetActive(i <= index);
		}
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(petAttribute.attrId);
		SetImageSprite(ui.image, cfgAttribute.Icon_fullPath);
		ui.textName.text = cfgAttribute.Name;
		ui.textValue.text = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, petAttribute.attrValue);
		ui.textBaseValue.text = $"({APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, petAttribute.attrBaseValue)})";
		float petAttributeBarPercent = petAttribute.GetPetAttributeBarPercent(out var tier);
		_colorBar.Show(petAttributeBarPercent, tier);
		Show();
	}
}
