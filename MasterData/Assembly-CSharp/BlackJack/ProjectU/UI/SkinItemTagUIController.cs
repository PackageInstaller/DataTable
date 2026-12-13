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

	public void UpdateTag(int _1, bool _1, string _1)
	{
		m_selectState.SetToUIStateExtra(_1 ? "Select" : "Unselect");
		m_selectCount.SetTextSafely(_1);
		m_selectGroup.SetActive(_1 > 0);
		m_tagName.SetTextSafely(_1);
		m_grayTagName.SetTextSafely(_1);
		IsSelect = _1;
	}

	public void UpdateSelectCount(int _1)
	{
		m_selectCount.SetTextSafely(_1);
		m_selectGroup.SetActive(_1 > 0);
	}

	public void UpdateSelectState(bool _1)
	{
		m_selectState.SetToUIStateExtra(_1 ? "Select" : "Unselect");
		IsSelect = _1;
	}

	private void OnTagBtnClick()
	{
		if (ActionOnTagSelect != null)
		{
			ActionOnTagSelect(m_tagName.text);
		}
	}
}
