using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class BattleHitCountPanelController : ABattlePanelController
{
	private enum EHitCountState
	{
		None,
		Refresh,
		Wait,
		Middle,
		High,
		Dispose
	}

	private bool _textRectNeedRefresh;

	private uint _curDelayRefreshFrame;

	[SerializeField]
	private uint delayRefreshRectFrame = 1u;

	public float lowDmgFontSize = 48f;

	public float midDmgFontSize = 54f;

	public float highDmgFontSize = 66f;

	private CanvasGroup _content;

	private MonoBattleHitCountPanelController monoData;

	[SerializeField]
	private Animation _uiAnimation;

	[SerializeField]
	private Animation _effectAnimation;

	private Dictionary<char, string> spriteText = new Dictionary<char, string>
	{
		{ '0', "<sprite=0>" },
		{ '1', "<sprite=1>" },
		{ '2', "<sprite=2>" },
		{ '3', "<sprite=3>" },
		{ '4', "<sprite=4>" },
		{ '5', "<sprite=5>" },
		{ '6', "<sprite=6>" },
		{ '7', "<sprite=7>" },
		{ '8', "<sprite=8>" },
		{ '9', "<sprite=9>" }
	};

	private const string EffectAni_1 = "Ani_BattleHitCountPanelController_Out";

	private const string EffectAni_2 = "Ani_BattleHitCountPanelController_Out";

	private const string EffectAni_3 = "Ani_BattleHitCountPanelController_Out";

	private const string EffectAni_4 = "Ani_BattleHitCountPanelController_Out";

	private const string EffectAni_5 = "Ani_BattleHitCountPanelController_Out";

	private const string EffectAni_6 = "Ani_BattleHitCountPanelController_Out";

	private const string Ani_Out = "Ani_BattleHitCountPanelController_Out";

	private const string Ani_Hight = "Ani_BattleHitCountPanelController_Hight";

	private const string Ani_Low = "Ani_BattleHitCountPanelController_Low";

	private const string Ani_Middle = "Ani_BattleHitCountPanelController_Middle";

	[Header("第一档重置从头播放动画的伤害变化阈值")]
	public int FirstReplayAnimDamageDelta = 1000;

	[Header("第二档动画的总伤害阈值")]
	public int SecondMinTotalDamage = 3000;

	[Header("第二档重置从头播放动画的伤害变化阈值")]
	public int SecondReplayAnimDamageDelta = 1000;

	[Header("第三档动画的总伤害阈值")]
	public int ThirdMinTotalDamage = 8000;

	[Header("第三档重置从头播放动画的伤害变化阈值")]
	public int ThirdReplayAnimDamageDelta = 2000;

	[Header("延迟消失时间")]
	public float DelayTime;

	[SerializeField]
	private long _lastDamage;

	[SerializeField]
	private long _curDamage;

	[SerializeField]
	private long _displayCurDamage;

	[SerializeField]
	private Animation fx_Group_Loop_Low;

	[SerializeField]
	private Animation fx_Group_Loop_Mid;

	[SerializeField]
	private Animation fx_Group_Loop_Hig;

	private float _curTime;

	[SerializeField]
	private EHitCountState _curHitCountState;

	[SerializeField]
	private string _curDamageStr;

	[SerializeField]
	private int _range;

	[SerializeField]
	private char[] _chars = new char[6];

	[SerializeField]
	private CanvasGroup[] _canvasGroups = new CanvasGroup[6];

	[SerializeField]
	private UILayoutGroup[] _uiLayoutGroups = new UILayoutGroup[6];

	[SerializeField]
	private UITextMeshPro[] _textMeshPros1 = new UITextMeshPro[6];

	[SerializeField]
	private UITextMeshPro[] _textMeshPros2 = new UITextMeshPro[6];

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<RefreshTotalDamageSignal>().AddListener(OnRefreshTotalDamage);
		_content = monoData.animationContent.GetComponent<CanvasGroup>();
		if (_content != null)
		{
			_content.alpha = 0f;
		}
		if (monoData != null)
		{
			_uiAnimation = monoData.animationContent;
		}
		AddLateUpdate(1);
		InitAllText();
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshTotalDamageSignal>().RemoveListener(OnRefreshTotalDamage);
		RemoveLateUpdate();
		_content = null;
		_uiAnimation = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private T GetFirstComponentInChild<T>() where T : Component
	{
		foreach (Transform item in transform)
		{
			T component = item.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
		}
		return null;
	}

	private void StopLoopEffectAnim(Animation animation)
	{
		animation.gameObject.SetActive(value: false);
	}

	private void PlayLoopEffectAnim(Animation animation)
	{
		animation.gameObject.SetActive(value: true);
		animation.Play();
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		if (Time.time >= _curTime + DelayTime && _curHitCountState == EHitCountState.Wait)
		{
			_curHitCountState = EHitCountState.Dispose;
			if (!AnimIsPlaying("Ani_BattleHitCountPanelController_Out"))
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Out");
			}
		}
		switch (_curHitCountState)
		{
		case EHitCountState.Refresh:
			if (!AnimIsPlaying("Ani_BattleHitCountPanelController_Low"))
			{
				_curHitCountState = EHitCountState.Wait;
			}
			break;
		case EHitCountState.Middle:
			if (!AnimIsPlaying("Ani_BattleHitCountPanelController_Middle"))
			{
				_curHitCountState = EHitCountState.Wait;
			}
			break;
		case EHitCountState.High:
			if (!AnimIsPlaying("Ani_BattleHitCountPanelController_Hight"))
			{
				_curHitCountState = EHitCountState.Wait;
			}
			break;
		case EHitCountState.Dispose:
			if (!AnimIsPlaying("Ani_BattleHitCountPanelController_Out"))
			{
				ClearFSM();
			}
			break;
		case EHitCountState.None:
		case EHitCountState.Wait:
			break;
		}
	}

	private void SetFontSize(uint level)
	{
		float fontSize = lowDmgFontSize;
		switch (level)
		{
		case 0u:
			fontSize = lowDmgFontSize;
			break;
		case 1u:
			fontSize = midDmgFontSize;
			break;
		case 2u:
			fontSize = highDmgFontSize;
			break;
		}
		for (int i = 0; i < _textMeshPros1.Length; i++)
		{
			_textMeshPros1[i].fontSize = fontSize;
			_textMeshPros1[i].spriteAsset.material.SetFloat("_RampIndexForColor", level);
		}
		for (int j = 0; j < _textMeshPros2.Length; j++)
		{
			_textMeshPros2[j].fontSize = fontSize;
			_textMeshPros2[j].spriteAsset.material.SetFloat("_RampIndexForColor", level);
		}
	}

	private void OnRefreshTotalDamage(long damage, bool bKillTarget)
	{
		if (!((damage > 0) | bKillTarget))
		{
			return;
		}
		if (_curHitCountState == EHitCountState.None)
		{
			AddUpdate();
		}
		_curDamage += damage;
		UpdateTotalDamageText();
		bool flag = false;
		bool flag2 = false;
		if (_curDamage >= ThirdMinTotalDamage)
		{
			if (_lastDamage < ThirdMinTotalDamage)
			{
				flag2 = true;
			}
			int num = (int)_lastDamage / ThirdReplayAnimDamageDelta;
			if ((int)_curDamage / ThirdReplayAnimDamageDelta - num == 1)
			{
				flag = true;
			}
			_curTime = Time.time + CurAnimTime("Ani_BattleHitCountPanelController_Hight");
			if (flag2)
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Hight");
				SetFontSize(2u);
			}
			else if (flag)
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Hight", flag);
			}
			PlayLoopEffectAnim(fx_Group_Loop_Hig);
			StopLoopEffectAnim(fx_Group_Loop_Mid);
			StopLoopEffectAnim(fx_Group_Loop_Low);
			_curHitCountState = EHitCountState.High;
		}
		else if (_curDamage >= SecondMinTotalDamage)
		{
			if (_lastDamage < SecondMinTotalDamage)
			{
				flag2 = true;
			}
			int num2 = (int)_lastDamage / SecondReplayAnimDamageDelta;
			if ((int)_curDamage / SecondReplayAnimDamageDelta - num2 == 1)
			{
				flag = true;
			}
			_curTime = Time.time + CurAnimTime("Ani_BattleHitCountPanelController_Middle");
			if (flag2)
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Middle");
				SetFontSize(1u);
			}
			else if (flag)
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Middle", flag);
			}
			PlayLoopEffectAnim(fx_Group_Loop_Mid);
			StopLoopEffectAnim(fx_Group_Loop_Low);
			StopLoopEffectAnim(fx_Group_Loop_Hig);
			_curHitCountState = EHitCountState.Middle;
		}
		else
		{
			if (_lastDamage <= 0)
			{
				flag2 = true;
			}
			int num3 = (int)_lastDamage / FirstReplayAnimDamageDelta;
			if ((int)_curDamage / FirstReplayAnimDamageDelta - num3 == 1)
			{
				flag = true;
			}
			_curTime = Time.time + CurAnimTime("Ani_BattleHitCountPanelController_Low");
			if (flag2)
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Low");
				SetFontSize(0u);
			}
			else if (flag)
			{
				PlayAnimation("Ani_BattleHitCountPanelController_Low", flag);
			}
			PlayLoopEffectAnim(fx_Group_Loop_Low);
			StopLoopEffectAnim(fx_Group_Loop_Mid);
			StopLoopEffectAnim(fx_Group_Loop_Hig);
			_curHitCountState = EHitCountState.Refresh;
		}
		_lastDamage = _curDamage;
	}

	private void InitAllText()
	{
		_textMeshPros1[0] = monoData.txtHitCount1;
		_textMeshPros1[1] = monoData.txtHitCount2;
		_textMeshPros1[2] = monoData.txtHitCount3;
		_textMeshPros1[3] = monoData.txtHitCount4;
		_textMeshPros1[4] = monoData.txtHitCount5;
		_textMeshPros1[5] = monoData.txtHitCount6;
		_textMeshPros2[0] = monoData.txtHitCount12;
		_textMeshPros2[1] = monoData.txtHitCount22;
		_textMeshPros2[2] = monoData.txtHitCount32;
		_textMeshPros2[3] = monoData.txtHitCount42;
		_textMeshPros2[4] = monoData.txtHitCount52;
		_textMeshPros2[5] = monoData.txtHitCount62;
		_canvasGroups[0] = monoData.grp1.GetComponent<CanvasGroup>();
		_canvasGroups[1] = monoData.grp2.GetComponent<CanvasGroup>();
		_canvasGroups[2] = monoData.grp3.GetComponent<CanvasGroup>();
		_canvasGroups[3] = monoData.grp4.GetComponent<CanvasGroup>();
		_canvasGroups[4] = monoData.grp5.GetComponent<CanvasGroup>();
		_canvasGroups[5] = monoData.grp6.GetComponent<CanvasGroup>();
		_uiLayoutGroups[0] = monoData.grp1.GetComponent<UILayoutGroup>();
		_uiLayoutGroups[1] = monoData.grp2.GetComponent<UILayoutGroup>();
		_uiLayoutGroups[2] = monoData.grp3.GetComponent<UILayoutGroup>();
		_uiLayoutGroups[3] = monoData.grp4.GetComponent<UILayoutGroup>();
		_uiLayoutGroups[4] = monoData.grp5.GetComponent<UILayoutGroup>();
		_uiLayoutGroups[5] = monoData.grp6.GetComponent<UILayoutGroup>();
	}

	private void UpdateTotalDamageText()
	{
		if (_canvasGroups == null || _canvasGroups.Length == 0)
		{
			return;
		}
		if (_curDamage > 999999)
		{
			_displayCurDamage = 999999L;
		}
		else
		{
			_displayCurDamage = _curDamage;
		}
		_curDamageStr = _displayCurDamage.ToString();
		int range = Mathf.Min(_curDamageStr.Length, _chars.Length);
		_range = range;
		for (int i = 0; i < _range; i++)
		{
			_chars[i] = _curDamageStr.get_Chars(i);
		}
		for (int j = 0; j < _range; j++)
		{
			if (!(_canvasGroups[j] == null))
			{
				_canvasGroups[j].alpha = 1f;
				if (spriteText.TryGetValue(_chars[_range - 1 - j], out var value))
				{
					UITextMeshPro obj = _textMeshPros1[j];
					string text = (_textMeshPros2[j].text = value);
					obj.text = text;
				}
			}
		}
		for (int k = _range; k < _textMeshPros1.Length; k++)
		{
			if (!(_canvasGroups[k] == null))
			{
				_canvasGroups[k].alpha = 0f;
			}
		}
		_textRectNeedRefresh = true;
		_curDelayRefreshFrame = 0u;
	}

	private void ResetTotalDamageText()
	{
		for (int i = 0; i < _textMeshPros1.Length; i++)
		{
			if (!(_canvasGroups[i] == null))
			{
				_canvasGroups[i].alpha = 0f;
			}
		}
	}

	protected override void OnBattleLateUpdate()
	{
		base.OnBattleLateUpdate();
		if (!_textRectNeedRefresh)
		{
			return;
		}
		_curDelayRefreshFrame++;
		if (_curDelayRefreshFrame > delayRefreshRectFrame)
		{
			for (int i = 0; i < _uiLayoutGroups.Length; i++)
			{
				_uiLayoutGroups[i].RefreshLayout();
			}
			monoData.layoutTxt.RefreshLayout();
			_textRectNeedRefresh = false;
			_curDelayRefreshFrame = 0u;
		}
	}

	private void ClearFSM()
	{
		StopAllAnimation();
		RemoveUpdate();
		_lastDamage = 0L;
		_curDamage = 0L;
		for (int i = 0; i < _chars.Length; i++)
		{
			_chars[i] = '\0';
		}
		_displayCurDamage = 0L;
		_curTime = 0f;
		_curHitCountState = EHitCountState.None;
		ResetTotalDamageText();
	}

	private void PlayRefreshState()
	{
		PlayAnimation("Ani_BattleHitCountPanelController_Low");
		_curHitCountState = EHitCountState.Refresh;
	}

	protected void PlayAnimation(string animationName, bool replay = false)
	{
		if (_uiAnimation != null && _uiAnimation.GetClip(animationName) != null)
		{
			if (replay)
			{
				_uiAnimation.Stop();
			}
			_uiAnimation.Play(animationName);
		}
	}

	protected void StopAnimation(string animationName)
	{
		if (_uiAnimation != null)
		{
			_uiAnimation.Stop(animationName);
		}
	}

	protected void StopEffectAnimation()
	{
		if (_effectAnimation != null)
		{
			_effectAnimation.Stop();
		}
	}

	protected void StopAllAnimation()
	{
		StopAnimation("Ani_BattleHitCountPanelController_Out");
		StopAnimation("Ani_BattleHitCountPanelController_Low");
		StopAnimation("Ani_BattleHitCountPanelController_Hight");
		StopEffectAnimation();
	}

	protected bool AnimIsPlaying(string animationName)
	{
		if (_uiAnimation != null)
		{
			return _uiAnimation.IsPlaying(animationName);
		}
		return false;
	}

	protected float CurAnimTime(string animationName)
	{
		if (_uiAnimation != null && _uiAnimation.GetClip(animationName) != null)
		{
			if (!AnimIsPlaying(animationName))
			{
				return _uiAnimation.get_Item(animationName).length;
			}
			AnimationState animationState = _uiAnimation.get_Item(animationName);
			float length = animationState.length;
			float time = animationState.time;
			return length - time;
		}
		return 0f;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleHitCountPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
