using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterFiltrateUIController : UIControllerBase
{
	private List<CharacterFiltrateTypeItemUIController> m_typeItemList = new List<CharacterFiltrateTypeItemUIController>();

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

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		List<Type> keys = CharFiltrateInfo.GetKeys();
		m_typeItemList.Clear();
		int num = 0;
		foreach (GameObject child in m_filtrateTypeItemRoot.GetChildren())
		{
			if (num < keys.Count)
			{
				CharacterFiltrateTypeItemUIController characterFiltrateTypeItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterFiltrateTypeItemUIController>(child);
				characterFiltrateTypeItemUIController.InitItem(keys.get_Item(num));
				characterFiltrateTypeItemUIController.EventOnEnumButtonClick += OnEnumButtonClick;
				characterFiltrateTypeItemUIController.EventOnClearButtonClick += OnTypeClearButtonClick;
				m_typeItemList.Add(characterFiltrateTypeItemUIController);
			}
			else
			{
				child.SetActiveSafely(p2: false);
			}
			num++;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel()
	{
		m_filtrateTypeItemRoot.transform.localPosition = Vector3.zero;
	}

	public void UpdatePanel(CharFiltrateInfo p1, List<Type> p2)
	{
		foreach (CharacterFiltrateTypeItemUIController typeItem in m_typeItemList)
		{
			typeItem.UpdateItem(p1, p2.Contains(typeItem.FiltrateType));
		}
	}

	private void OnEnumButtonClick(Type p1, int p2)
	{
		if (EventOnEnumButtonClick != null)
		{
			EventOnEnumButtonClick(p1, p2);
		}
	}

	private void OnTypeClearButtonClick(Type p1)
	{
		if (EventOnTypeClearButtonClick != null)
		{
			EventOnTypeClearButtonClick(p1);
		}
	}
}
