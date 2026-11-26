using AK.Wwise;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudRescueBarComponent : HudSubBaseComponent
{
	public RescueBarText m_TextLine;

	public RescueBarElement m_Element;

	public GameObject m_hurtWarning;

	public GameObject[] effectBoom;

	public GameObject[] effectLoop;

	public GameObject[] icon;

	public Animation animator;

	private const string PROGRESS_ANIMATION = "anim_multi_succour_progress_rescue";

	private const string OUT_ANIMATION = "anim_multi_succour_progress_out";

	private bool[] activeState = new bool[3];

	private bool playOutAnim;

	private bool hasPlayAudio;

	private bool hasPlayAudioMiddle;

	private bool isRescueSelf;

	public override void Reset2Cache()
	{
		base.Reset2Cache();
		GameObject[] array = effectBoom;
		foreach (GameObject gameObject in array)
		{
			if (gameObject.gameObject.activeSelf)
			{
				gameObject.gameObject.SetActive(value: false);
			}
		}
		array = effectLoop;
		foreach (GameObject gameObject2 in array)
		{
			if (gameObject2.gameObject.activeSelf)
			{
				gameObject2.gameObject.SetActive(value: false);
			}
		}
		array = icon;
		foreach (GameObject gameObject3 in array)
		{
			if (gameObject3.gameObject.activeSelf)
			{
				gameObject3.gameObject.SetActive(value: false);
			}
		}
		animator.Stop();
		m_Element.Fill(0f);
		activeState = new bool[3];
		playOutAnim = false;
		AnimationState animationState = animator.get_Item("anim_multi_succour_progress_rescue");
		AnimationState animationState2 = animator.get_Item("anim_multi_succour_progress_out");
		animationState.normalizedTime = 0f;
		animationState2.normalizedTime = 0f;
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		bool flag = (((FloatBarToken)m_UserToken).owner?.GetEntity<AliveEntity>())?.data.isMainControl ?? false;
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			m_TextLine.FillText(flag);
			m_TextLine.gameObject.SetActive(value: true);
			I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		}
		else
		{
			m_TextLine.gameObject.SetActive(value: false);
		}
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_TextLine.gameObject.SetActive(InputManager.IsEnableGamePad);
		}
		if (flag)
		{
			m_hurtWarning.gameObject.SetActive(value: true);
			AudioManager.Play("Play_System_ScreenFX_Radiablur_Start");
		}
		else
		{
			m_hurtWarning.gameObject.SetActive(value: false);
		}
		isRescueSelf = flag;
	}

	private void OnLanguageChanged(EI18NEvent evt, object param)
	{
		bool isMainControl = (((FloatBarToken)m_UserToken).owner?.GetEntity<AliveEntity>())?.data.isMainControl ?? false;
		m_TextLine.FillText(isMainControl);
	}

	public override void Refresh()
	{
		FloatBarToken floatBarToken = (FloatBarToken)m_UserToken;
		float num = floatBarToken.current / 10000f;
		bool flag = (floatBarToken.owner?.GetEntity<AliveEntity>())?.data.isMainControl ?? false;
		if (num < 0.3f)
		{
			activeState = new bool[3] { true, false, false };
		}
		else if (num < 0.6f)
		{
			activeState = new bool[3] { false, true, false };
			if (!hasPlayAudioMiddle)
			{
				hasPlayAudioMiddle = true;
				if (flag)
				{
					PlayAudio();
				}
			}
		}
		else
		{
			activeState = new bool[3] { false, false, true };
			if (!hasPlayAudio)
			{
				hasPlayAudio = true;
				if (flag)
				{
					PlayAudio();
				}
			}
		}
		m_Element.Fill(num);
		for (int i = 0; i < effectBoom.Length; i++)
		{
			GameObject gameObject = effectBoom[i];
			bool flag2 = activeState[i];
			if (gameObject.gameObject.activeSelf != flag2)
			{
				gameObject.gameObject.SetActive(flag2);
			}
		}
		for (int j = 0; j < effectLoop.Length; j++)
		{
			GameObject gameObject2 = effectLoop[j];
			bool flag3 = activeState[j];
			if (gameObject2.gameObject.activeSelf != flag3)
			{
				gameObject2.gameObject.SetActive(flag3);
			}
		}
		for (int k = 0; k < icon.Length; k++)
		{
			GameObject gameObject3 = icon[k];
			bool flag4 = activeState[k];
			if (gameObject3.gameObject.activeSelf != flag4)
			{
				gameObject3.gameObject.SetActive(flag4);
			}
		}
		AnimationState animationState = animator.get_Item("anim_multi_succour_progress_rescue");
		AnimationState animationState2 = animator.get_Item("anim_multi_succour_progress_out");
		animationState.wrapMode = WrapMode.ClampForever;
		animationState2.wrapMode = WrapMode.ClampForever;
		if (num < 0.94f)
		{
			if (animationState.normalizedTime >= num)
			{
				animationState.speed = 0f;
			}
			else
			{
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.speed = 1f;
			}
		}
		else if (!playOutAnim)
		{
			playOutAnim = true;
			AudioManager.Play("Play_System_ScreenFX_Radiablur_End");
			animator.CrossFade("anim_multi_succour_progress_out", 1f);
		}
		m_TextLine.UpdateControlScheme(isRescueSelf);
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_TextLine.gameObject.SetActive(InputManager.IsEnableGamePad);
		}
	}

	private void PlayAudio()
	{
		AudioManager.Play("Play_SFX_System_FB_PamiAdventure_Rebirth_Node");
	}

	private void OnEnable()
	{
		if (m_View != null && m_TextLine != null && m_TextLine.gameObject.activeSelf)
		{
			m_TextLine.FillText(isRescueSelf);
		}
	}

	private void OnDisable()
	{
		AudioManager.Play("Play_System_ScreenFX_Radiablur_End");
		m_TextLine.OnClear(isRescueSelf);
	}
}
