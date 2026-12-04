using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class TypewriterText : ExText
{
	[SerializeField]
	public float speed = 10f;

	[SerializeField]
	public bool useAutoSize;

	[SerializeField]
	public int fontWidth = 36;

	[SerializeField]
	public int fontHeight = 45;

	[SerializeField]
	public int lineFontNum = 25;

	[SerializeField]
	public float stepWaitTime = 1f;

	protected string _targetText;

	protected List<int> _stepLength = new List<int>();

	protected int _playIndex;

	protected bool _waitNext;

	protected bool _auto;

	protected Action _onContentComplete;

	protected StringBuilder _tempSb = new StringBuilder();

	protected AutoResetUniTaskCompletionSource _uniTaskCompletionSource;

	protected float _time;

	private readonly List<(string, string)> _contentRichTextList = new List<(string, string)>();

	private StringBuilder _updateStringBuilder = new StringBuilder();

	public virtual string targetText
	{
		get
		{
			return _targetText;
		}
		set
		{
			_stepLength.Clear();
			string text = this.FormationPunctuationInLine(value);
			_stepLength.Add(text.Length);
			SetTargetText(text);
		}
	}

	public virtual bool isPlaying
	{
		get
		{
			if (_uniTaskCompletionSource == null)
			{
				return text != _targetText;
			}
			return true;
		}
	}

	private float fontTime => 1f / speed;

	public virtual void SetTargetTextList(string[] list)
	{
		_stepLength.Clear();
		_tempSb.Clear();
		int num = 0;
		for (int i = 0; i < list.Length; i++)
		{
			string text = this.FormationPunctuationInLine(list[i]);
			_tempSb.Append(text);
			num += text.Length;
			_stepLength.Add(num);
		}
		SetTargetText(_tempSb.ToString());
	}

	private void SetTargetText(string value)
	{
		_waitNext = false;
		_playIndex = 0;
		string text = value ?? "";
		if (!isPlaying || text != targetText)
		{
			this.text = "";
			_time = 0f;
			if (useAutoSize)
			{
				int length = text.Length;
				int num = Math.Min(length, lineFontNum) * fontWidth;
				int num2 = (length / lineFontNum + 1) * fontHeight;
				rectTransform.sizeDelta = new Vector2(num, num2);
			}
			_targetText = value;
			AnalyzeRichTextAndContent(targetText);
		}
		if (_uniTaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource uniTaskCompletionSource = _uniTaskCompletionSource;
			_uniTaskCompletionSource = null;
			uniTaskCompletionSource.TrySetResult();
		}
		_waitNext = false;
	}

	public virtual void SetAuto(bool auto)
	{
		_auto = auto;
	}

	public virtual UniTask ToUniTask()
	{
		if (_uniTaskCompletionSource != null)
		{
			return _uniTaskCompletionSource.Task;
		}
		_uniTaskCompletionSource = AutoResetUniTaskCompletionSource.Create();
		return _uniTaskCompletionSource.Task;
	}

	public virtual bool NextStep(bool bAutoNextStep = true)
	{
		_time = 0f;
		if (isPlaying && _stepLength.Count > 0)
		{
			int num = targetText.Length;
			if (_stepLength.Count > 0)
			{
				num = _stepLength.get_Item(_playIndex);
			}
			if (text.Length < num)
			{
				text = targetText.Substring(0, num);
				if (text.Length < targetText.Length)
				{
					_waitNext = true;
				}
				return true;
			}
			if (bAutoNextStep)
			{
				_playIndex++;
				if (_playIndex < _stepLength.Count)
				{
					_waitNext = false;
					return true;
				}
				Skip();
				return false;
			}
		}
		bool result = isPlaying;
		Skip();
		return result;
	}

	public virtual void Skip()
	{
		if (isPlaying)
		{
			text = _targetText;
			_onContentComplete?.Invoke();
		}
		if (_uniTaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource uniTaskCompletionSource = _uniTaskCompletionSource;
			_uniTaskCompletionSource = null;
			uniTaskCompletionSource.TrySetResult();
		}
	}

	public virtual void RegisterOnContentComplete(Action onContentComplete)
	{
		_onContentComplete = onContentComplete;
		if (!isPlaying)
		{
			_onContentComplete?.Invoke();
		}
	}

	public virtual void UnRegisterOnContentComplete()
	{
		_onContentComplete = null;
	}

	public virtual void OnUpdate(float deltaTime)
	{
		if (!isPlaying || string.IsNullOrEmpty(_targetText) || (_waitNext && !_auto))
		{
			return;
		}
		_time += deltaTime;
		if (_waitNext)
		{
			if (_time > stepWaitTime)
			{
				NextStep();
			}
		}
		else
		{
			if (_time < fontTime)
			{
				return;
			}
			_time -= fontTime;
			int num = targetText.Length;
			if (_stepLength.Count > 0)
			{
				if (_playIndex < _stepLength.Count)
				{
					num = _stepLength.get_Item(_playIndex);
				}
				else
				{
					List<int> stepLength = _stepLength;
					int index = stepLength.Count - 1;
					num = stepLength.get_Item(index);
				}
			}
			if (text.Length < num - 1)
			{
				int textCount = text.Length + 1;
				text = GetStrByTextCount(textCount);
			}
			else
			{
				NextStep(bAutoNextStep: false);
			}
		}
	}

	private string GetStrByTextCount(int textCount)
	{
		_updateStringBuilder.Clear();
		int num = 0;
		for (int i = 0; i < _contentRichTextList.Count; i++)
		{
			string item = _contentRichTextList.get_Item(i).Item1;
			string item2 = _contentRichTextList.get_Item(i).Item2;
			if (textCount > num + _contentRichTextList.get_Item(i).Item1.Length)
			{
				if (!string.IsNullOrEmpty(item2))
				{
					_updateStringBuilder.Append(string.Format(item2, item));
				}
				else
				{
					_updateStringBuilder.Append(item);
				}
				num += _contentRichTextList.get_Item(i).Item1.Length;
				continue;
			}
			string text = item.Substring(0, textCount - num);
			if (!string.IsNullOrEmpty(item2))
			{
				_updateStringBuilder.Append(string.Format(item2, text));
			}
			else
			{
				_updateStringBuilder.Append(text);
			}
			break;
		}
		return _updateStringBuilder.ToString();
	}

	private void AnalyzeRichTextAndContent(string text)
	{
		_contentRichTextList.Clear();
		int num = 0;
		int num2 = 0;
		while (num2 < text.Length)
		{
			if (text.get_Chars(num2) == '<')
			{
				int num3 = text.IndexOf('>', num2);
				if (num3 == -1)
				{
					break;
				}
				string text2 = text.Substring(num, num2 - num);
				if (!string.IsNullOrEmpty(text2))
				{
					_contentRichTextList.Add((text2, ""));
				}
				string text3 = text.Substring(num2, num3 - num2 + 1);
				int num4 = text.IndexOf("<", num3, StringComparison.Ordinal);
				int num5 = text.IndexOf('>', num4);
				string text4 = text.Substring(num4, num5 - num4 + 1);
				string text5 = text.Substring(num3 + 1, num4 - num3 - 1);
				if (!string.IsNullOrEmpty(text5))
				{
					string item = text3 + "{0}" + text4;
					_contentRichTextList.Add((text5, item));
				}
				num = num5 + 1;
				num2 = num;
			}
			else
			{
				num2++;
			}
		}
		string item2 = text.Substring(num);
		_contentRichTextList.Add((item2, ""));
	}
}
