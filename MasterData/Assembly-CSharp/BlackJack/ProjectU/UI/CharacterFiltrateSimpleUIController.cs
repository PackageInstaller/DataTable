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

	public static CharacterFiltrateSimpleUIController Get(GameObject _1, Action _1 = null)
	{
		CharacterFiltrateSimpleUIController characterFiltrateSimpleUIController = GameObjectUtility.AddControllerToGameObject<CharacterFiltrateSimpleUIController>(_1);
		characterFiltrateSimpleUIController.EventOnSelectChange = _1;
		return characterFiltrateSimpleUIController;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void PlayUIState(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void GetFilterResult(List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			if (m_filtrateInfo.FiltrateChar(_1.get_Item(i)))
			{
				_1.Add(_1.get_Item(i));
			}
		}
	}

	public void SetPanelInfo(CharFiltrateInfo _1 = null, params Type[] _1)
	{
		if (_1 != null)
		{
			m_filtrateInfo.Copy(_1);
		}
		m_filtrateTypeList.Clear();
		m_filtrateTypeList.AddRange(_1);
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
				PlayUIState(_1: false);
			});
		}
	}

	private void OnEnumButtonClick(Type _1, int _1)
	{
		if (m_filtrateInfo.IsFiltrateTypeSingleChoose(_1))
		{
			if (!m_filtrateInfo.ContainsValue(_1, _1))
			{
				m_filtrateInfo.RemoveValue(_1);
				m_filtrateInfo.AddValue(_1, _1);
			}
		}
		else if (m_filtrateInfo.ContainsValue(_1, _1))
		{
			m_filtrateInfo.RemoveValue(_1, _1);
		}
		else
		{
			m_filtrateInfo.AddValue(_1, _1);
		}
		UpdatePanel();
		if (EventOnSelectChange != null)
		{
			EventOnSelectChange();
		}
	}

	private void OnTypeClearButtonClick(Type _1)
	{
		m_filtrateInfo.RemoveValue(_1);
		UpdatePanel();
		if (EventOnSelectChange != null)
		{
			EventOnSelectChange();
		}
	}

	private void InitItemControllersByType(List<Type> _1)
	{
		m_typeItemList.Clear();
		int num = 0;
		foreach (GameObject child in m_filtrateTypeItemRoot.GetChildren())
		{
			if (num < _1.Count)
			{
				CharacterFiltrateTypeItemUIController characterFiltrateTypeItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterFiltrateTypeItemUIController>(child);
				characterFiltrateTypeItemUIController.InitItem(_1.get_Item(num));
				characterFiltrateTypeItemUIController.EventOnEnumButtonClick += OnEnumButtonClick;
				characterFiltrateTypeItemUIController.EventOnClearButtonClick += OnTypeClearButtonClick;
				m_typeItemList.Add(characterFiltrateTypeItemUIController);
			}
			else
			{
				child.SetActiveSafely(_1: false);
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
