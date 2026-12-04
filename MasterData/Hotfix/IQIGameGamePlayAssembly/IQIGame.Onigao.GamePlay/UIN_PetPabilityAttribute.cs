using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetPabilityAttribute : UIBaseNode
{
	protected class UIB_UIN_PetPabilityAttribute
	{
		public ExImage imgIcon { get; protected set; }

		public ExText textValue { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textBaseValue { get; protected set; }

		public RectTransform indexTransform { get; protected set; }

		public GameObject bar { get; protected set; }

		public ExText updateTextValue { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgIcon", out var value);
			imgIcon = value;
			__binding.TryGetVariableValue<ExText>("textValue", out var value2);
			textValue = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textBaseValue", out var value4);
			textBaseValue = value4;
			__binding.TryGetVariableValue<RectTransform>("indexTransform", out var value5);
			indexTransform = value5;
			__binding.TryGetVariableValue<GameObject>("bar", out var value6);
			bar = value6;
			if (__binding.GetVariableByName("updateTextValue") != null)
			{
				__binding.TryGetVariableValue<ExText>("updateTextValue", out var value7);
				updateTextValue = value7;
			}
		}
	}

	private PetAttribute _petAttr;

	private int _index;

	private UIN_PetColorBar _colorBar;

	protected UIB_UIN_PetPabilityAttribute ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetPabilityAttribute();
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

	public void Show(PetAttribute petAttr, int index, int previewLevel = -1)
	{
		_petAttr = petAttr;
		_index = index;
		RefreshView(previewLevel);
		Show();
	}

	private void RefreshView(int previewLevel)
	{
		if (_petAttr == null)
		{
			return;
		}
		for (int i = 0; i < ui.indexTransform.childCount; i++)
		{
			ui.indexTransform.GetChild(i).gameObject.SetActive(i <= _index);
		}
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(_petAttr.attrId);
		SetImageSprite(ui.imgIcon, cfgAttribute.Icon_fullPath);
		ui.textName.text = cfgAttribute.Name;
		ui.textValue.text = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, _petAttr.attrValue);
		ui.textBaseValue.text = $"({APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, _petAttr.attrBaseValue)})";
		float petAttributeBarPercent = _petAttr.GetPetAttributeBarPercent(out var tier);
		_colorBar.Show(petAttributeBarPercent, tier);
		if (ui.updateTextValue != null)
		{
			bool flag = previewLevel > 0;
			ui.updateTextValue.transform.parent.gameObject.SetActive(flag);
			if (flag)
			{
				CfgPetLevel cfgPetLevel = TableCenter.petLevel.Get(previewLevel);
				int num = _petAttr.attrBaseValue + Mathf.RoundToInt((float)(cfgPetLevel.attrPercentUp * _petAttr.attrBaseValue) / 10000f);
				ui.updateTextValue.text = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, num);
			}
		}
	}
}
