using System;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMACSHeroItemCtrl : ScrollItemBaseUIController
{
	public Action<int, bool> EventOnSelectClick;

	private int m_id;

	private bool m_isSelected;

	[AutoBind("./Select", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_select;

	[AutoBind("./text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_idTxt;

	[AutoBind("./text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_selectButton;

	[AutoBind("./DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_deleteButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_selectButton.onClick.AddListener(OnSelectClick);
		m_deleteButton.onClick.AddListener(OnDeleteClick);
	}

	public void UpdateInfo(GMAutoCaskSkillInfo _1)
	{
		m_id = _1.id;
		m_isSelected = _1.state;
		m_idTxt.text = m_id.ToString();
		m_nameTxt.text = _1.name;
		UpdateSelectState();
	}

	private void OnSelectClick()
	{
		if (!m_isSelected)
		{
			if (EventOnSelectClick != null)
			{
				EventOnSelectClick(m_id, arg2: false);
			}
			m_isSelected = true;
			UpdateSelectState();
		}
	}

	private void OnDeleteClick()
	{
		if (m_isSelected)
		{
			if (EventOnSelectClick != null)
			{
				EventOnSelectClick(m_id, arg2: true);
			}
			m_isSelected = false;
			UpdateSelectState();
		}
	}

	private void UpdateSelectState()
	{
		m_select.SetActiveSafely(m_isSelected);
	}
}
