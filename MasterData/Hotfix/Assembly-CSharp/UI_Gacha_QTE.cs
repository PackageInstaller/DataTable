using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

public class UI_Gacha_QTE : MonoBehaviour
{
	private enum GachaQTEState
	{
		Start,
		Stand,
		Press,
		End
	}

	private bool _pressQTE;

	private float _allTime = 1.5f;

	private float _nowTime;

	public Animation _anim;

	public EventDelegate longPressAction;

	public Transform trans_kuo;

	public Transform trans_module;

	public UITexture texture_scroll;

	public GameObject uiObj_effctAround;

	private UIEventTrigger _uieventTrigger;

	private GachaQTEState qTEState;

	private void Awake()
	{
		_uieventTrigger = gameObject.SafeAddComponent<UIEventTrigger>();
		_uieventTrigger.onClick.Add(new EventDelegate(OnRelease));
		_uieventTrigger.onPress.Add(new EventDelegate(OnPress));
		_uieventTrigger.onHoverOut.Add(new EventDelegate(OnRelease));
		_uieventTrigger.onHoverOver.Add(new EventDelegate(OnRelease));
		_uieventTrigger.onRelease.Add(new EventDelegate(OnRelease));
		GLMisc.SetActive(trans_kuo, in_enable: false);
		GLMisc.SetActive(uiObj_effctAround, in_enable: false);
	}

	private void Update()
	{
		if (_pressQTE)
		{
			_nowTime += Time.deltaTime;
			if (_nowTime > _allTime)
			{
				_pressQTE = false;
				_nowTime = 0f;
				DoLongPress();
			}
		}
		else
		{
			if (_nowTime == 0f)
			{
				return;
			}
			_nowTime -= Time.deltaTime * 3f;
			if (_nowTime < 0f)
			{
				_nowTime = 0f;
			}
		}
		texture_scroll.fillAmount = _nowTime / _allTime;
	}

	private void DoLongPress()
	{
		if (qTEState != GachaQTEState.End)
		{
			PlayEndAnim();
		}
	}

	private void DoRelease()
	{
		PlayStandAnim();
	}

	public void OnPress()
	{
		_pressQTE = true;
		PlayPressAnim();
	}

	public void OnRelease()
	{
		DoRelease();
		_pressQTE = false;
	}

	public void PlayStartAnim()
	{
		qTEState = GachaQTEState.Start;
		_anim.Play("UI_Gacha_QTE_Appear");
		_anim.PlayQueued("UI_Gacha_QTE_Prompt");
	}

	private void PlayStandAnim()
	{
		if (qTEState != GachaQTEState.End)
		{
			qTEState = GachaQTEState.Stand;
			_anim.Play("UI_Gacha_QTE_Prompt");
			GLMisc.SetActive(trans_kuo, in_enable: false);
			GLMisc.SetActive(uiObj_effctAround, in_enable: false);
		}
	}

	private void PlayPressAnim()
	{
		if (qTEState != GachaQTEState.End && qTEState != GachaQTEState.Press)
		{
			qTEState = GachaQTEState.Press;
			_anim.Play("UI_Gacha_QTE_Press");
			_anim.PlayQueued("UI_Gacha_QTE_Press_Circulate");
			GLMisc.SetActive(trans_kuo, in_enable: true);
			GLMisc.SetActive(uiObj_effctAround, in_enable: true);
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().PlayVoice("Sound_UI/UI_Card_OpenShow");
			}
		}
	}

	private void PlayEndAnim()
	{
		qTEState = GachaQTEState.End;
		_anim.Play("UI_Gacha_QTE_Disappear");
	}

	public void CallBack_QTEEnd()
	{
		GLMisc.SetActive(trans_kuo, in_enable: false);
		GLMisc.SetActive(trans_module, in_enable: false);
		GLMisc.SetActive(uiObj_effctAround, in_enable: false);
		longPressAction?.Execute();
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayVoice("Sound_UI/UI_Card_PointTran");
		}
	}
}
