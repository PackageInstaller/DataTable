using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterFiltrateSimpleUIController : UIControllerBase
{
	private List<CharacterFiltrateTypeItemUIController> m_typeItemList = new List<CharacterFiltrateTypeItemUIController>();

	private CharFiltrateInfo m_filtrateInfo = new CharFiltrateInfo();

	private List<Type> m_filtrateTypeList = new List<Type>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/SortList/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filtrateTypeItemRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_backButton;

	public event Action EventOnSelectChange;

	public static CharacterFiltrateSimpleUIController Get(GameObject p1, Action p2 = null)
	{
		CharacterFiltrateSimpleUIController characterFiltrateSimpleUIController = GameObjectUtility.AddControllerToGameObject<CharacterFiltrateSimpleUIController>(p1);
		characterFiltrateSimpleUIController.EventOnSelectChange = p2;
		return characterFiltrateSimpleUIController;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void PlayUIState(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void GetFilterResult(List<int> p1, List<int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		p2.Clear();
		for (int i = 0; i < p1.Count; i++)
		{
			if (m_filtrateInfo.FiltrateChar(p1.get_Item(i)))
			{
				p2.Add(p1.get_Item(i));
			}
		}
	}

	public void SetPanelInfo(CharFiltrateInfo p1 = null, params Type[] p2)
	{
		if (p1 != null)
		{
			m_filtrateInfo.Copy(p1);
		}
		m_filtrateTypeList.Clear();
		m_filtrateTypeList.AddRange(p2);
		InitItemControllersByType(m_filtrateTypeList);
		UpdatePanel();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_backButton != null)
		{
			m_backButton.onClick.AddListener(() =>
			{
				PlayUIState(p1: false);
			});
		}
	}

	private void OnEnumButtonClick(Type p1, int p2)
	{
		if (m_filtrateInfo.IsFiltrateTypeSingleChoose(p1))
		{
			if (!m_filtrateInfo.ContainsValue(p1, p2))
			{
				m_filtrateInfo.RemoveValue(p1);
				m_filtrateInfo.AddValue(p1, p2);
			}
		}
		else if (m_filtrateInfo.ContainsValue(p1, p2))
		{
			m_filtrateInfo.RemoveValue(p1, p2);
		}
		else
		{
			m_filtrateInfo.AddValue(p1, p2);
		}
		UpdatePanel();
		if (EventOnSelectChange != null)
		{
			EventOnSelectChange();
		}
	}

	private void OnTypeClearButtonClick(Type p1)
	{
		m_filtrateInfo.RemoveValue(p1);
		UpdatePanel();
		if (EventOnSelectChange != null)
		{
			EventOnSelectChange();
		}
	}

	private void InitItemControllersByType(List<Type> p1)
	{
		m_typeItemList.Clear();
		int num = 0;
		foreach (GameObject child in m_filtrateTypeItemRoot.GetChildren())
		{
			if (num < p1.Count)
			{
				CharacterFiltrateTypeItemUIController characterFiltrateTypeItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterFiltrateTypeItemUIController>(child);
				characterFiltrateTypeItemUIController.InitItem(p1.get_Item(num));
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

	private void UpdatePanel()
	{
		foreach (CharacterFiltrateTypeItemUIController typeItem in m_typeItemList)
		{
			typeItem.UpdateItem(m_filtrateInfo, m_filtrateTypeList.Contains(typeItem.FiltrateType));
		}
	}
}
