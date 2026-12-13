using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EnchantmentFiltrateUIController : UIControllerBase
{
	private List<EnchantmentFiltrateTypeItemUIController> m_typeItemList = new List<EnchantmentFiltrateTypeItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filtrateTypeItemRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	public event Action<Type, int> EventOnEnumButtonClick;

	public event Action<Type> EventOnTypeClearButtonClick;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel()
	{
		m_filtrateTypeItemRoot.transform.localPosition = Vector3.zero;
	}

	public void UpdatePanel(EnchantmentFiltrateInfo _1, List<Type> _1)
	{
		foreach (EnchantmentFiltrateTypeItemUIController typeItem in m_typeItemList)
		{
			typeItem.UpdateItem(_1, _1.Contains(typeItem.FiltrateType));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		List<Type> keys = EnchantmentFiltrateInfo.GetKeys();
		m_typeItemList.Clear();
		int num = 0;
		foreach (GameObject child in m_filtrateTypeItemRoot.GetChildren())
		{
			if (num < keys.Count)
			{
				EnchantmentFiltrateTypeItemUIController enchantmentFiltrateTypeItemUIController = GameObjectUtility.AddControllerToGameObject<EnchantmentFiltrateTypeItemUIController>(child);
				enchantmentFiltrateTypeItemUIController.InitItem(keys.get_Item(num));
				enchantmentFiltrateTypeItemUIController.EventOnEnumButtonClick += OnEnumButtonClick;
				enchantmentFiltrateTypeItemUIController.EventOnClearButtonClick += OnTypeClearButtonClick;
				m_typeItemList.Add(enchantmentFiltrateTypeItemUIController);
			}
			else
			{
				child.SetActiveSafely(_1: false);
			}
			num++;
		}
	}

	private void OnEnumButtonClick(Type _1, int _1)
	{
		if (EventOnEnumButtonClick != null)
		{
			EventOnEnumButtonClick(_1, _1);
		}
	}

	private void OnTypeClearButtonClick(Type _1)
	{
		if (EventOnTypeClearButtonClick != null)
		{
			EventOnTypeClearButtonClick(_1);
		}
	}
}
