using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EnchantmentFiltrateTypeItemUIController : UIControllerBase
{
	private List<EnchantmentFiltrateTypeEnumItemUIController> m_enumItemList = new List<EnchantmentFiltrateTypeEnumItemUIController>();

	private Type m_filtrateType;

	[AutoBind("./ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enumItemRoot;

	[AutoBind("./ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearButton;

	public Type FiltrateType => m_filtrateType;

	public event Action<Type, int> EventOnEnumButtonClick;

	public event Action<Type> EventOnClearButtonClick;

	public void InitItem(Type p1)
	{
		m_filtrateType = p1;
		m_clearButton.OnClick.AddListener(OnClearButtonClick);
		m_enumItemList.Clear();
		int num = 1;
		foreach (GameObject child in m_enumItemRoot.GetChildren())
		{
			int num2 = num;
			CharacterFiltrateTypeEnumValue component = child.GetComponent<CharacterFiltrateTypeEnumValue>();
			if (component != null && component.EnumValue != -1)
			{
				num2 = component.EnumValue;
			}
			if (Enum.IsDefined(FiltrateType, num2))
			{
				EnchantmentFiltrateTypeEnumItemUIController enchantmentFiltrateTypeEnumItemUIController = GameObjectUtility.AddControllerToGameObject<EnchantmentFiltrateTypeEnumItemUIController>(child);
				enchantmentFiltrateTypeEnumItemUIController.InitItem(p1, num2);
				enchantmentFiltrateTypeEnumItemUIController.EventOnButtonClick += OnEnumButtonClick;
				m_enumItemList.Add(enchantmentFiltrateTypeEnumItemUIController);
			}
			else
			{
				child.SetActiveSafely(p2: false);
			}
			num++;
		}
	}

	public void UpdateItem(EnchantmentFiltrateInfo p1, bool p2)
	{
		bool flag = EnchantmentFiltrateInfo.IsFiltrateTypeUnlock(m_filtrateType) && p1.ContainsType(m_filtrateType);
		gameObject.SetActiveSafely(flag & p2);
		if (!(flag & p2))
		{
			return;
		}
		List<int> value = p1.GetValue(m_filtrateType);
		m_clearButton.SetActiveSafely(value != null && value.Count > 0);
		foreach (EnchantmentFiltrateTypeEnumItemUIController enumItem in m_enumItemList)
		{
			enumItem.UpdateItem(value);
		}
	}

	private void OnEnumButtonClick(Type p1, int p2)
	{
		if (EnchantmentFiltrateInfo.IsFiltrateTypeUnlock(m_filtrateType) && EventOnEnumButtonClick != null)
		{
			EventOnEnumButtonClick(p1, p2);
		}
	}

	private void OnClearButtonClick()
	{
		if (EnchantmentFiltrateInfo.IsFiltrateTypeUnlock(m_filtrateType) && EventOnClearButtonClick != null)
		{
			EventOnClearButtonClick(m_filtrateType);
		}
	}
}
