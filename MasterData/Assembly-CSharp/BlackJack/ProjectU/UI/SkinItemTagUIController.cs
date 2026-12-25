using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkinItemTagUIController : UIControllerBase
{
	public Action<string> ActionOnTagSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tagBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagName;

	[AutoBind("./TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_grayTagName;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectGroup;

	[AutoBind("./SelectGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectCount;

	public string TagName
	{
		get
		{
			if (!(m_tagName != null))
			{
				return string.Empty;
			}
			return m_tagName.text;
		}
	}

	public bool IsSelect { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tagBtn.AddClickListener(OnTagBtnClick);
	}

	public void UpdateTag(int p1, bool p2, string p3)
	{
		m_selectState.SetToUIStateExtra(p2 ? "Select" : "Unselect");
		m_selectCount.SetTextSafely(p1);
		m_selectGroup.SetActive(p1 > 0);
		m_tagName.SetTextSafely(p3);
		m_grayTagName.SetTextSafely(p3);
		IsSelect = p2;
	}

	public void UpdateSelectCount(int p1)
	{
		m_selectCount.SetTextSafely(p1);
		m_selectGroup.SetActive(p1 > 0);
	}

	public void UpdateSelectState(bool p1)
	{
		m_selectState.SetToUIStateExtra(p1 ? "Select" : "Unselect");
		IsSelect = p1;
	}

	private void OnTagBtnClick()
	{
		if (ActionOnTagSelect != null)
		{
			ActionOnTagSelect(m_tagName.text);
		}
	}
}
