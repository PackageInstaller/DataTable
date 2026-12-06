using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;

namespace App.Framework.Source.Resource;

public class BlinkModel : MonoBehaviour
{
	private static readonly string INLUCDE_TALK_KEYWORD = "blendShape.Z";

	private static readonly int TALK_NUM_PERSECOND = 8;

	private string actorName;

	private SkinnedMeshRenderer _skinRender;

	private List<int> EXPropertyIndexs = new List<int>();

	private List<int> DoTransPropertyIndexs = new List<int>();

	private List<TalkContent> talkDic = new List<TalkContent>();

	private List<int> zTalkIndexs = new List<int>();

	private bool _isLock;

	private float _countNum = 10f;

	private int _speed = 10;

	private float _allProgress;

	private string _blinkName = "Yzhayan";

	private int _blinkIndex;

	private bool _startTalk;

	private float _talkTime;

	private float _talkLimitTime;

	private float _talkCountTime;

	private CommonModel _model;

	private static string[] _arrayAllPropertyName = new string[0];

	private static string[] _arrayEXPropertyName = new string[0];

	private static string[] _arrayDoTransPropertyName = new string[0];

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__changeCharacterEmotion>(sig_changeCharacterEmotion);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__talkEmotion>(sig_playTalkContent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__talkTimeChange>(sig_talkTimeChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__stopTalk>(sig_stopTalk);
		_model = transform.parent.parent.GetComponent<CommonModel>();
		_skinRender = GetComponent<SkinnedMeshRenderer>();
		if (!(_skinRender != null) || !(_skinRender.sharedMesh != null))
		{
			return;
		}
		int blendShapeCount = _skinRender.sharedMesh.blendShapeCount;
		if (blendShapeCount <= 0)
		{
			return;
		}
		_arrayAllPropertyName = new string[blendShapeCount];
		for (int i = 0; i < blendShapeCount; i++)
		{
			if (_skinRender.sharedMesh.GetBlendShapeName(i) == _blinkName)
			{
				_blinkIndex = i;
			}
			_arrayAllPropertyName[i] = "blendShape." + _skinRender.sharedMesh.GetBlendShapeName(i);
		}
		for (int j = 0; j < _arrayEXPropertyName.Length; j++)
		{
			int num = LinqUtils.IndexOf(_arrayAllPropertyName, _arrayEXPropertyName[j]);
			if (num != -1)
			{
				EXPropertyIndexs.Add(num);
			}
		}
		for (int k = 0; k < _arrayDoTransPropertyName.Length; k++)
		{
			int num2 = LinqUtils.IndexOf(_arrayAllPropertyName, _arrayDoTransPropertyName[k]);
			if (num2 != -1)
			{
				DoTransPropertyIndexs.Add(num2);
			}
		}
		talkDic = MonoSingleton<ModelImageMgr>.Get().GetAnimCache(_arrayAllPropertyName);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__changeCharacterEmotion>(sig_changeCharacterEmotion);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__talkEmotion>(sig_playTalkContent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__talkTimeChange>(sig_talkTimeChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__stopTalk>(sig_stopTalk);
		_model = null;
	}

	private void Update()
	{
		if (_model != null && _model.InAction(_model.DefaultActionNameNow))
		{
			DoUpdateBlink();
		}
	}

	private void LateUpdate()
	{
		DoUpdateTalk();
	}

	public void InitActor(string actorName)
	{
		this.actorName = actorName;
	}

	private void DoUpdateBlink()
	{
		_countNum -= Time.deltaTime;
		if (!(_countNum <= 0f))
		{
			return;
		}
		_allProgress += _speed;
		if (_allProgress > 100f)
		{
			_allProgress = 100f;
			_speed = -Math.Abs(_speed);
		}
		if (_allProgress < 0f)
		{
			_allProgress = 0f;
			_speed = Math.Abs(_speed);
			_countNum = 5f;
		}
		if (!(_skinRender != null) || !(_skinRender.sharedMesh != null) || _blinkIndex >= _skinRender.sharedMesh.blendShapeCount)
		{
			return;
		}
		_skinRender.SetBlendShapeWeight(_blinkIndex, Mathf.Max(_allProgress, 0f));
		for (int i = 0; i < DoTransPropertyIndexs.Count; i++)
		{
			if (DoTransPropertyIndexs.get_Item(i) < _skinRender.sharedMesh.blendShapeCount)
			{
				float blendShapeWeight = _skinRender.GetBlendShapeWeight(DoTransPropertyIndexs.get_Item(i));
				if (blendShapeWeight != 0f)
				{
					_skinRender.SetBlendShapeWeight(DoTransPropertyIndexs.get_Item(i), Mathf.Max(blendShapeWeight - _allProgress * blendShapeWeight / 100f, 0f));
				}
			}
		}
	}

	private void DoUpdateTalk()
	{
		if (_startTalk)
		{
			if (_skinRender == null || _skinRender.sharedMesh == null)
			{
				return;
			}
			for (int i = 0; i < talkDic.Count; i++)
			{
				TalkContent talkContent = talkDic.get_Item(i);
				PlayTalkAnim(talkContent);
			}
			for (int j = 0; j < zTalkIndexs.Count; j++)
			{
				if (zTalkIndexs.get_Item(j) < _skinRender.sharedMesh.blendShapeCount)
				{
					_skinRender.SetBlendShapeWeight(zTalkIndexs.get_Item(j), 0f);
				}
			}
			_talkTime += Time.deltaTime;
			_talkCountTime += Time.deltaTime;
			if (_talkCountTime >= _talkLimitTime)
			{
				_talkCountTime = 0f;
				_startTalk = false;
			}
		}
		else
		{
			if (!(_talkTime > 0f) || _skinRender == null || _skinRender.sharedMesh == null)
			{
				return;
			}
			_talkTime = 0f;
			for (int k = 0; k < talkDic.Count; k++)
			{
				if (talkDic.get_Item(k).ClipIndex < _skinRender.sharedMesh.blendShapeCount)
				{
					_skinRender.SetBlendShapeWeight(talkDic.get_Item(k).ClipIndex, 0f);
				}
			}
		}
	}

	private void PlayTalkAnim(TalkContent talkContent)
	{
		if (talkContent.ClipKeys == null || talkContent.CopyKeys == null)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if (talkContent.ClipKeys.Count == 1)
		{
			talkContent.ClipKeys = new List<Vector2>(talkContent.CopyKeys);
			_talkTime = 0f;
		}
		else if (talkContent.ClipKeys.Count > 1 && _skinRender.sharedMesh.blendShapeCount > talkContent.ClipIndex && talkContent.ClipKeys.get_Item(1).x != talkContent.ClipKeys.get_Item(0).x)
		{
			num = ((talkContent.ClipKeys.get_Item(0).x != 0f) ? talkContent.ClipKeys.get_Item(0).y : _skinRender.GetBlendShapeWeight(talkContent.ClipIndex));
			num2 = talkContent.ClipKeys.get_Item(1).y;
			float t = (_talkTime - talkContent.ClipKeys.get_Item(0).x) / (talkContent.ClipKeys.get_Item(1).x - talkContent.ClipKeys.get_Item(0).x);
			float a = Mathf.Lerp(num, num2, t);
			_skinRender.SetBlendShapeWeight(talkContent.ClipIndex, Mathf.Max(a, 0f));
			if ((double)(talkContent.ClipKeys.get_Item(1).x - _talkTime) <= 0.05)
			{
				talkContent.ClipKeys.RemoveAt(0);
			}
		}
	}

	private void sig_changeCharacterEmotion(string in_charName, string in_emotionName, bool in_loop, float in_cross)
	{
		if (in_charName == actorName && _skinRender != null && _skinRender.sharedMesh != null && _blinkIndex < _skinRender.sharedMesh.blendShapeCount)
		{
			_skinRender.SetBlendShapeWeight(_blinkIndex, 0f);
			Invoke("DoBlink", 0.5f);
		}
	}

	private void DoBlink()
	{
		if (!CanBlink())
		{
			_isLock = false;
			return;
		}
		_isLock = true;
		_countNum = 10f;
		_allProgress = 0f;
		_speed = Math.Abs(_speed);
	}

	private bool CanBlink()
	{
		for (int i = 0; i < EXPropertyIndexs.Count; i++)
		{
			if (_skinRender != null && _skinRender.sharedMesh != null && EXPropertyIndexs.get_Item(i) < _skinRender.sharedMesh.blendShapeCount && _skinRender.GetBlendShapeWeight(EXPropertyIndexs.get_Item(i)) != 0f)
			{
				return false;
			}
		}
		return true;
	}

	private void sig_stopTalk(string actorName)
	{
		if (actorName.IsNullOrEmpty() || actorName != this.actorName)
		{
			_startTalk = false;
		}
	}

	private void sig_playTalkContent(string in_name, string in_content, float in_relateVoiceLength)
	{
		if (talkDic != null && in_name == actorName)
		{
			_startTalk = true;
			_talkTime = 0f;
			_talkCountTime = 0f;
			_talkLimitTime = getTimeValueFromContent(in_content);
			if (in_relateVoiceLength > 0f)
			{
				_talkLimitTime = in_relateVoiceLength;
			}
			setZTalkIndexList();
			for (int i = 0; i < talkDic.Count; i++)
			{
				talkDic.get_Item(i).ClipKeys = new List<Vector2>(talkDic.get_Item(i).CopyKeys);
			}
		}
	}

	private void sig_talkTimeChange(float in_time)
	{
		_talkLimitTime = in_time;
	}

	private void setZTalkIndexList()
	{
		zTalkIndexs = new List<int>();
		for (int i = 0; i < _arrayAllPropertyName.Length; i++)
		{
			if (_arrayAllPropertyName[i].IndexOf(INLUCDE_TALK_KEYWORD, StringComparison.Ordinal) > -1 && _skinRender != null && _skinRender.sharedMesh != null && i < _skinRender.sharedMesh.blendShapeCount && _skinRender.GetBlendShapeWeight(i) != 0f)
			{
				zTalkIndexs.Add(i);
			}
		}
		for (int j = 0; j < talkDic.Count; j++)
		{
			for (int num = zTalkIndexs.Count - 1; num >= 0; num--)
			{
				if (zTalkIndexs.get_Item(num) == talkDic.get_Item(j).ClipIndex)
				{
					zTalkIndexs.RemoveAt(num);
					break;
				}
			}
		}
	}

	private float getTimeValueFromContent(string in_content)
	{
		int chineseStringLength = GLMisc.GetChineseStringLength(in_content);
		if (chineseStringLength == 0)
		{
			return 0f;
		}
		return (float)chineseStringLength / (float)TALK_NUM_PERSECOND + 1f;
	}
}
