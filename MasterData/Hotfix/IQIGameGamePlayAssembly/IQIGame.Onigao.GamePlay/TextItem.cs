using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class TextItem : IExText
{
	[SerializeField]
	private long _tid;

	[SerializeField]
	private string _strContent = "";

	[SerializeField]
	private Color _strColor = Color.black;

	public long tid
	{
		get
		{
			return _tid;
		}
		set
		{
			_tid = value;
		}
	}

	public string Content
	{
		get
		{
			_ = _tid;
			_ = 0;
			return _strContent;
		}
	}

	public Color TextColor
	{
		get
		{
			return _strColor;
		}
		set
		{
			_strColor = value;
		}
	}

	public string GetText()
	{
		return _strContent;
	}
}
