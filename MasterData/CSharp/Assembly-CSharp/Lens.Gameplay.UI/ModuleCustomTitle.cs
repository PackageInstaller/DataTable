using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCustomTitle : UIModule
{
	private int m_type;

	private int m_regionIndex;

	private string m_colorString;

	private Action<int, string> m_customClickCb;

	public override void Created()
	{
		bind.GetComponent<LButton>("BtnCustom").onClick.AddListener(onClickCustom);
	}

	public void InitTitleConfig(string txt, int type, int regionIndex, string colorString, Action<int, string> customCb = null)
	{
		m_regionIndex = regionIndex;
		m_type = type;
		m_colorString = colorString;
		if (m_colorString.StartsWith("#"))
		{
			m_colorString = colorString.Substring(1, colorString.Length - 1);
		}
		bind.GetComponent<LTextMeshProUGUI>("TxtTitle").text = txt;
		bind.GetComponent<LTextMeshProUGUI>("TxtValue").text = m_colorString;
		UpdateCurColorString(m_colorString);
		m_customClickCb = customCb;
	}

	public void UpdateCurColorString(string colorString)
	{
		m_colorString = colorString;
		if (m_colorString.StartsWith("#"))
		{
			m_colorString = colorString.Substring(1, colorString.Length - 1);
		}
		if (m_colorString != "")
		{
			ColorUtility.TryParseHtmlString("#" + m_colorString, out var color);
			bind.GetComponent<LImage>("Color").color = color;
		}
		bind.GetComponent<LTextMeshProUGUI>("TxtValue").text = m_colorString;
	}

	public void onClickCustom()
	{
		m_customClickCb?.Invoke(m_regionIndex, m_colorString);
	}
}
