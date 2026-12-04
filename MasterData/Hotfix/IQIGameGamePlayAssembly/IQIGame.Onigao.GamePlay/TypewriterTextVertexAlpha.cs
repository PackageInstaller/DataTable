using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class TypewriterTextVertexAlpha : TypewriterText
{
	private int _visibleCharacterCount;

	private int _totalCharacterCount;

	private bool _hasTargetText;

	private float fontTime
	{
		get
		{
			if (!(speed <= 0f))
			{
				return 1f / speed;
			}
			return float.PositiveInfinity;
		}
	}

	public override string targetText
	{
		get
		{
			return _targetText;
		}
		set
		{
			_stepLength.Clear();
			string value2 = this.FormationPunctuationInLine(value ?? string.Empty);
			_stepLength.Add(GetVisibleCharacterCount(value2));
			SetTargetText(value2);
		}
	}

	public override bool isPlaying
	{
		get
		{
			if (_uniTaskCompletionSource == null)
			{
				return _visibleCharacterCount < _totalCharacterCount;
			}
			return true;
		}
	}

	public override void SetTargetTextList(string[] list)
	{
		_stepLength.Clear();
		_tempSb.Clear();
		int num = 0;
		if (list != null)
		{
			for (int i = 0; i < list.Length; i++)
			{
				string value = this.FormationPunctuationInLine(list[i] ?? string.Empty);
				_tempSb.Append(value);
				num += GetVisibleCharacterCount(value);
				_stepLength.Add(num);
			}
		}
		SetTargetText(_tempSb.ToString());
	}

	public override void SetAuto(bool auto)
	{
		_auto = auto;
	}

	public override UniTask ToUniTask()
	{
		if (_uniTaskCompletionSource != null)
		{
			return _uniTaskCompletionSource.Task;
		}
		_uniTaskCompletionSource = AutoResetUniTaskCompletionSource.Create();
		return _uniTaskCompletionSource.Task;
	}

	public override bool NextStep(bool bAutoNextStep = true)
	{
		_time = 0f;
		if (isPlaying && _stepLength.Count > 0)
		{
			int currentStepLength = GetCurrentStepLength();
			if (_visibleCharacterCount < currentStepLength)
			{
				SetVisibleCharacterCount(currentStepLength);
				if (_visibleCharacterCount < _totalCharacterCount)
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

	public override void Skip()
	{
		if (isPlaying)
		{
			SetVisibleCharacterCount(_totalCharacterCount);
			_onContentComplete?.Invoke();
		}
		CompleteTask();
	}

	public override void RegisterOnContentComplete(Action onContentComplete)
	{
		_onContentComplete = onContentComplete;
		if (!isPlaying)
		{
			_onContentComplete?.Invoke();
		}
	}

	public override void UnRegisterOnContentComplete()
	{
		_onContentComplete = null;
	}

	public override void OnUpdate(float deltaTime)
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
		else if (!(_time < fontTime))
		{
			_time -= fontTime;
			int currentStepLength = GetCurrentStepLength();
			if (_visibleCharacterCount < currentStepLength - 1)
			{
				SetVisibleCharacterCount(_visibleCharacterCount + 1);
			}
			else
			{
				NextStep(bAutoNextStep: false);
			}
		}
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		base.OnPopulateMesh(toFill);
		if (!_hasTargetText || _visibleCharacterCount >= _totalCharacterCount)
		{
			return;
		}
		int num = toFill.currentVertCount / 4;
		UIVertex vertex = default;
		for (int i = _visibleCharacterCount; i < num; i++)
		{
			int num2 = i * 4;
			for (int j = 0; j < 4; j++)
			{
				toFill.PopulateUIVertex(ref vertex, num2 + j);
				Color32 color = vertex.color;
				color.a = 0;
				vertex.color = color;
				toFill.SetUIVertex(vertex, num2 + j);
			}
		}
	}

	private void SetTargetText(string value)
	{
		_waitNext = false;
		_playIndex = 0;
		string text = value ?? string.Empty;
		if (!isPlaying || text != _targetText)
		{
			_time = 0f;
			_targetText = text;
			_totalCharacterCount = GetVisibleCharacterCount(text);
			SetVisibleCharacterCount(0);
			_hasTargetText = true;
			if (useAutoSize)
			{
				int totalCharacterCount = _totalCharacterCount;
				int num = Math.Min(totalCharacterCount, lineFontNum) * fontWidth;
				int num2 = (totalCharacterCount / lineFontNum + 1) * fontHeight;
				rectTransform.sizeDelta = new Vector2(num, num2);
			}
			this.text = _targetText;
			SetVerticesDirty();
		}
		CompleteTask();
		_waitNext = false;
	}

	private int GetCurrentStepLength()
	{
		if (_stepLength.Count == 0)
		{
			return _totalCharacterCount;
		}
		if (_playIndex < _stepLength.Count)
		{
			return _stepLength.get_Item(_playIndex);
		}
		return _stepLength.get_Item(_stepLength.Count - 1);
	}

	private void SetVisibleCharacterCount(int value)
	{
		int num = Mathf.Clamp(value, 0, _totalCharacterCount);
		if (_visibleCharacterCount != num)
		{
			_visibleCharacterCount = num;
			SetVerticesDirty();
		}
	}

	private void CompleteTask()
	{
		if (_uniTaskCompletionSource != null)
		{
			AutoResetUniTaskCompletionSource uniTaskCompletionSource = _uniTaskCompletionSource;
			_uniTaskCompletionSource = null;
			uniTaskCompletionSource.TrySetResult();
		}
	}

	private static int GetVisibleCharacterCount(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < value.Length; i++)
		{
			char c = value.get_Chars(i);
			if (c == '<')
			{
				flag = true;
			}
			else if ((c == '>') & flag)
			{
				flag = false;
			}
			else if (!flag)
			{
				num++;
			}
		}
		return num;
	}
}
