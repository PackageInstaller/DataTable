#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class UITextMeshPro : TextMeshProUGUI
{
	public void SetText(string str)
	{
		if (ISNUM)
		{
			text = UIUtils.GetNumText(str);
		}
		else
		{
			text = str;
		}
	}

	public void SetTBText(int? tbStrId)
	{
		if (!tbStrId.HasValue)
		{
			SetText(string.Empty);
		}
		else
		{
			SetText((ulong)tbStrId.Value);
		}
	}

	public void SetTBText(int tbStrId)
	{
		SetText((ulong)tbStrId);
	}

	public void SetText(ulong strId)
	{
		LocalizationManager.Instance.TryGetLanguage(strId, out var value);
		SetText(value);
	}

	public void SetText(ulong strId, params object[] param)
	{
		LocalizationManager.Instance.TryGetLanguage(strId, out var value);
		SetText(string.Format(value, param));
	}

	public void SetText(ulong strId, params ulong[] param)
	{
		string[] array = new string[param.Length];
		LocalizationManager.Instance.TryGetLanguage(strId, out var value);
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			LocalizationManager.Instance.TryGetLanguage(param[i], out array[i]);
		}
		string format = value;
		object[] args = array;
		SetText(string.Format(format, args));
	}

	public void SetStopStrings(string stopString)
	{
		UITextTyping component = GetComponent<UITextTyping>();
		if (component == null)
		{
			CSnapLogInstance.Error("[UITextMeshPro] 预制上节点未挂 UITextTyping！请处理");
		}
		else
		{
			component.SetStopStrings(stopString);
		}
	}

	public void SetStopStrings(List<string> stopString)
	{
		UITextTyping component = GetComponent<UITextTyping>();
		if (component == null)
		{
			CSnapLogInstance.Error("[UITextMeshPro] 预制上节点未挂 UITextTyping！请处理");
		}
		else
		{
			component.SetStopStrings(stopString);
		}
	}

	public void SetStopAction(Action<int> action)
	{
		UITextTyping component = GetComponent<UITextTyping>();
		if (component == null)
		{
			CSnapLogInstance.Error("[UITextMeshPro] 预制上节点未挂 UITextTyping！请处理");
		}
		else
		{
			component.SetStopAction(action);
		}
	}

	public void QuickTyping()
	{
		UITextTyping component = GetComponent<UITextTyping>();
		if (component == null)
		{
			CSnapLogInstance.Error("[UITextMeshPro] 预制上节点未挂 UITextTyping！请处理");
		}
		else
		{
			component.QuickTyping();
		}
	}

	public void StartTyping()
	{
		UITextTyping component = GetComponent<UITextTyping>();
		if (component == null)
		{
			CSnapLogInstance.Error("[UITextMeshPro] 预制上节点未挂 UITextTyping！请处理");
		}
		else
		{
			component.ShowTyping();
		}
	}

	public void SetStopTyping()
	{
		UITextTyping component = GetComponent<UITextTyping>();
		if (component == null)
		{
			CSnapLogInstance.Error("[UITextMeshPro] 预制上节点未挂 UITextTyping！请处理，不需要stop");
		}
		else
		{
			component.StopTyping();
		}
	}

	public void SetUnderLayerColor(Color color)
	{
		m_UnderLayColor = color;
		GenerateTextMesh();
	}
}
