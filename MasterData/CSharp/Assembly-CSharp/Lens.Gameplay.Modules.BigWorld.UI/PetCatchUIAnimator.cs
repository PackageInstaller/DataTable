using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class PetCatchUIAnimator : MonoBehaviour
{
	public enum EColorState
	{
		Red,
		Yellow,
		Green
	}

	private EntityHandle m_catchMaster;

	private int m_curPer;

	private int m_curMaskPer;

	private int m_targetPer;

	private Tween currentPerTextTween;

	private Tween currentMaskTween;

	private Tween grassScaleTween;

	private bool m_FailAddTwiceFlag;

	[Rename("四叶草动画控制器")]
	public Animator animator_grass;

	[Rename("四叶草出现动画")]
	public string anim_getpet_in;

	[Rename("四叶草重置")]
	public string anim_get_rest;

	[Rename("四叶草增长动画")]
	public string anim_getpet_big;

	[Rename("四叶草缓慢增长动画")]
	public string anim_getpet_up_little;

	[Rename("四叶草成功动画")]
	public string anim_getpet_up_succeed;

	[Rename("四叶草失败动画")]
	public string anim_getpet_up_fail;

	[Rename("红色变黄色动画")]
	public string anim_capture_number_red2yellow;

	[Rename("黄色变绿色动画")]
	public string anim_capture_number_yellow2green;

	[Rename("文本颜色动画控制器")]
	public Animator textColorAnimator;

	[Rename("界面打开动画")]
	public string anim_capture_show = "anim_capture_show";

	[Rename("开始捕捉动画")]
	public string anim_capture_play = "anim_capture_play";

	[Rename("退出捕捉动画")]
	public string anim_capture_hide = "anim_capture_hide";

	[Rename("界面动画控制器")]
	public Animation pageAnimation;

	[Rename("抓捕进度")]
	public TextMeshProUGUI perText;

	[Rename("抓捕进度快速增长时间")]
	public float textTime = 0.4f;

	[Rename("抓捕进度缓慢增长时间")]
	public float slowTime = 0.73f;

	[Rename("抓捕进度三次成功增长时间")]
	public float thirdTime = 1f;

	[Rename("抓捕进度百分号")]
	public TextMeshProUGUI perTextChar;

	[Rename("第三次成功开始百分比范围(小)")]
	public int thirdSuccessCoundMin = 80;

	[Rename("第三次成功开始百分比范围(大)")]
	public int thirdSuccessCoundMax = 97;

	[Rename("失败最终值")]
	public int failCoundMax = 95;

	[Rename("每次增长最小值")]
	public int addMinValue = 10;

	[Rename("缓慢增长最小值")]
	public int slowAddMinValue;

	[Rename("缓慢增长最大值")]
	public int slowAddMaxValue = 5;

	[Rename("Mask")]
	public MeshRenderer mask;

	[Rename("Mask1")]
	public MeshRenderer mask1;

	public float[] oneScale;

	public float[] twoScale;

	public float[] thirdScale;

	public GameObject grass;

	public float grassScaleTime;

	private const int s_maxPer = 99;

	private MaterialPropertyBlock m_materialProperty;

	private static int s_wave_progress = Shader.PropertyToID("_wave_progress");

	private EColorState m_colorState;

	private float m_sclae;

	public void OnEnable()
	{
		OnReset();
		if (!gameObject.activeSelf)
		{
			return;
		}
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
		m_materialProperty = new MaterialPropertyBlock();
		Entity entity = EntityManager.ControllingEntity.entity;
		if (entity != null)
		{
			if (entity is HeroEntity)
			{
				m_catchMaster = EntityManager.ControllingEntity;
			}
			m_curPer = 0;
			m_curMaskPer = 0;
			pageAnimation.Play(anim_capture_show);
			m_colorState = EColorState.Red;
		}
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_TimelineEvent:
		{
			PetCatchResultInfo petCatchResultInfo = AzurWorld.PetCatchManagerMgr.GetPetCatchResultInfo();
			switch (catchtTimelineEvent)
			{
			case EPetCatchTimelineEventType.Timeline_UIGrassShow:
				animator_grass.gameObject.SetActive(value: true);
				animator_grass.Play(anim_getpet_in);
				perText.gameObject.SetActive(value: false);
				perTextChar.gameObject.SetActive(value: false);
				grass.transform.localScale = new Vector3(oneScale[0], oneScale[0], oneScale[0]);
				SetMaskPer(0);
				break;
			case EPetCatchTimelineEventType.Timeline_UIGrassPerChangeFirst:
				if (petCatchResultInfo != null)
				{
					PetCatchResultEffectInfo petCatchResultEffectInfo3 = petCatchResultInfo.resultEffectInfos.get_Item(0);
					int tweenValue2 = GetTweenValue(petCatchResultEffectInfo3.resultEffectType);
					OnNormalGrassPerChange(tweenValue2);
					m_FailAddTwiceFlag = false;
					switch (petCatchResultInfo.catchResultType)
					{
					case EPetCatchResultType.Second_Sucess:
						OnGrassScaleTween(twoScale[0], twoScale[1]);
						break;
					case EPetCatchResultType.Third_Sucess:
						OnGrassScaleTween(thirdScale[0], thirdScale[1]);
						break;
					case EPetCatchResultType.Second_Faild:
						OnGrassScaleTween(twoScale[0], twoScale[1]);
						break;
					case EPetCatchResultType.Third_Faild:
						OnGrassScaleTween(thirdScale[0], thirdScale[1]);
						break;
					case EPetCatchResultType.First_Sucess:
					case EPetCatchResultType.First_Faild:
						break;
					}
				}
				break;
			case EPetCatchTimelineEventType.Timeline_UIGrassPerChangeSecond:
				if (petCatchResultInfo != null)
				{
					PetCatchResultEffectInfo petCatchResultEffectInfo2 = petCatchResultInfo.resultEffectInfos.get_Item(1);
					int addValue4 = GetTweenValue(petCatchResultEffectInfo2.resultEffectType);
					if (petCatchResultInfo.catchResultType == EPetCatchResultType.Third_Sucess)
					{
						addValue4 = Random.Range(thirdSuccessCoundMin, thirdSuccessCoundMax) - m_curPer;
					}
					else if (petCatchResultInfo.catchResultType == EPetCatchResultType.Third_Faild)
					{
						int num2 = failCoundMax;
						addValue4 = Random.Range((num2 - m_curPer > addMinValue) ? (m_curPer + addMinValue) : m_curPer, num2) - m_curPer;
					}
					OnNormalGrassPerChange(addValue4);
					switch (petCatchResultInfo.catchResultType)
					{
					case EPetCatchResultType.Second_Sucess:
						OnGrassScaleTween(twoScale[1], twoScale[2]);
						break;
					case EPetCatchResultType.Third_Sucess:
						OnGrassScaleTween(thirdScale[1], thirdScale[2]);
						break;
					case EPetCatchResultType.Second_Faild:
						OnGrassScaleTween(twoScale[1], twoScale[2]);
						break;
					case EPetCatchResultType.Third_Faild:
						OnGrassScaleTween(thirdScale[1], thirdScale[2]);
						break;
					case EPetCatchResultType.First_Sucess:
					case EPetCatchResultType.First_Faild:
						break;
					}
				}
				break;
			case EPetCatchTimelineEventType.Timeline_UIGrassPerChangeSuccess:
				animator_grass.Play(anim_getpet_up_succeed);
				break;
			case EPetCatchTimelineEventType.Timeline_UIGrassPerChangeThird:
				if (petCatchResultInfo == null)
				{
					break;
				}
				if (petCatchResultInfo.catchResultType == EPetCatchResultType.Third_Sucess)
				{
					OnThirdGrassPerChange();
				}
				else if (petCatchResultInfo.catchResultType == EPetCatchResultType.Second_Sucess)
				{
					int addValue = 99 - m_curPer;
					OnNormalGrassPerChange(addValue);
				}
				else if (petCatchResultInfo.catchResultType == EPetCatchResultType.First_Sucess)
				{
					int addValue2 = 99 - m_curPer;
					OnNormalGrassPerChange(addValue2);
				}
				else if ((float)m_curPer <= 0.001f)
				{
					PetCatchResultEffectInfo petCatchResultEffectInfo = petCatchResultInfo.resultEffectInfos.get_Item(2);
					int tweenValue = GetTweenValue(petCatchResultEffectInfo.resultEffectType);
					OnNormalGrassPerChange(tweenValue);
					m_FailAddTwiceFlag = false;
				}
				else
				{
					int num = failCoundMax;
					if (!m_FailAddTwiceFlag)
					{
						m_FailAddTwiceFlag = true;
						if (petCatchResultInfo.catchResultType == EPetCatchResultType.Third_Faild)
						{
							num = failCoundMax - addMinValue - slowAddMaxValue;
						}
					}
					int addValue3 = Random.Range((num - m_curPer > addMinValue) ? (m_curPer + addMinValue) : m_curPer, num) - m_curPer;
					OnNormalGrassPerChange(addValue3);
				}
				switch (petCatchResultInfo.catchResultType)
				{
				case EPetCatchResultType.First_Sucess:
					OnGrassScaleTween(oneScale[0], oneScale[1]);
					break;
				case EPetCatchResultType.Third_Sucess:
					OnGrassScaleTween(thirdScale[2], thirdScale[3]);
					break;
				case EPetCatchResultType.First_Faild:
					OnGrassScaleTween(oneScale[0], oneScale[1]);
					break;
				case EPetCatchResultType.Third_Faild:
					OnGrassScaleTween(thirdScale[2], thirdScale[3]);
					break;
				case EPetCatchResultType.Second_Sucess:
				case EPetCatchResultType.Second_Faild:
					break;
				}
				break;
			case EPetCatchTimelineEventType.Timeline_UIGrassPerChangeFail:
			{
				OnGrassAnimationFail();
				Entity entity2 = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.entity;
				if (entity2 == null)
				{
					break;
				}
				HeroEntity heroEntity = null;
				if (entity2 is HeroEntity heroEntity2)
				{
					heroEntity = heroEntity2;
				}
				if (heroEntity != null)
				{
					MonsterEntity entity3 = heroEntity.data.catchProperty.curCatchMonster.GetEntity<MonsterEntity>();
					if (entity3 != null)
					{
						WorldAdapter.playPetCaptureFailedSound(entity3.data.config.GetBasePetId());
					}
				}
				break;
			}
			case EPetCatchTimelineEventType.Timeline_UIGrassPerChangeSlow:
			{
				int value = 2;
				value = Mathf.Clamp(value, slowAddMinValue, slowAddMaxValue);
				OnLittleGrassPerChange(value);
				break;
			}
			case EPetCatchTimelineEventType.Timeline_UISuccessBigNum:
				m_curMaskPer = (int)((double)m_targetPer * 0.75);
				currentMaskTween = DOTween.To(GetMaskPer, SetMaskPer, 100, textTime);
				currentMaskTween.SetEase(Ease.Linear);
				break;
			}
			break;
		}
		case EPetCatchEventType.Catch_StartCatch:
			pageAnimation.Play(anim_capture_play);
			break;
		}
	}

	private void OnGrassAnimationFail()
	{
		animator_grass.Play(anim_getpet_up_fail);
	}

	private void OnNormalGrassPerChange(int addValue)
	{
		ResetTween();
		if (!perText.gameObject.activeSelf)
		{
			perText.gameObject.SetActive(value: true);
			perTextChar.gameObject.SetActive(value: true);
		}
		m_curPer = m_targetPer;
		m_targetPer = m_curPer + addValue;
		animator_grass?.Play(anim_getpet_big, 0, 0f);
		currentPerTextTween = DOTween.To(GetPer, SetPer, m_targetPer, textTime);
		currentPerTextTween.SetEase(Ease.Linear);
		m_curMaskPer = (int)((double)m_curPer * 0.75);
		currentMaskTween = DOTween.To(GetMaskPer, SetMaskPer, (int)((double)m_targetPer * 0.75), textTime);
		currentMaskTween.SetEase(Ease.Linear);
	}

	private void OnThirdGrassPerChange()
	{
		m_curPer = Random.Range(thirdSuccessCoundMin, thirdSuccessCoundMax);
		m_targetPer = 99;
		currentPerTextTween = DOTween.To(GetPer, SetPer, m_targetPer, thirdTime);
		currentPerTextTween.SetEase(Ease.Linear);
		m_curMaskPer = (int)((double)m_curPer * 0.75);
		currentMaskTween = DOTween.To(GetMaskPer, SetMaskPer, (int)((double)m_targetPer * 0.75), 0.1f);
		currentMaskTween.SetEase(Ease.Linear);
	}

	private void OnGrassScaleTween(float start, float end)
	{
		ResetGrassTween();
		m_sclae = start;
		grassScaleTween = DOTween.To(GetScale, SetScale, end, grassScaleTime);
	}

	public float GetScale()
	{
		return m_sclae;
	}

	public void SetScale(float scale)
	{
		m_sclae = scale;
		grass.transform.localScale = new Vector3(scale, scale, scale);
	}

	private void OnLittleGrassPerChange(int addValue)
	{
		ResetTween();
		m_curPer = m_targetPer;
		m_targetPer = m_curPer + addValue;
		if (!string.IsNullOrEmpty(anim_getpet_up_little))
		{
			animator_grass?.Play(anim_getpet_up_little);
		}
		currentPerTextTween = DOTween.To(GetPer, SetPer, m_targetPer, slowTime);
		currentPerTextTween.SetEase(Ease.Linear);
		m_curMaskPer = (int)((double)m_curPer * 0.75);
		currentMaskTween = DOTween.To(GetMaskPer, SetMaskPer, (int)((double)m_targetPer * 0.75), slowTime);
		currentMaskTween.SetEase(Ease.Linear);
	}

	private int GetMaskPer()
	{
		return m_curMaskPer;
	}

	private void SetMaskPer(int per)
	{
		m_curMaskPer = per;
		m_materialProperty.SetFloat(s_wave_progress, (float)m_curMaskPer / 100f);
		mask.AZSetPropertyBlock("PetCatchUIAnimator", m_materialProperty);
		mask1.AZSetPropertyBlock("PetCatchUIAnimator", m_materialProperty);
	}

	private void ResetTween()
	{
		if (currentPerTextTween != null && currentPerTextTween.active)
		{
			currentPerTextTween.Complete();
			currentPerTextTween.Kill();
			currentPerTextTween = null;
		}
		if (currentMaskTween != null && currentMaskTween.active)
		{
			currentMaskTween.Complete();
			currentMaskTween.Kill();
			currentMaskTween = null;
		}
	}

	private void ResetGrassTween()
	{
		if (grassScaleTween != null && grassScaleTween.active)
		{
			grassScaleTween.Complete();
			grassScaleTween.Kill();
			grassScaleTween = null;
		}
	}

	private int GetTweenValue(EPetCatchResultEffectType resultEffectType)
	{
		int[] array = null;
		switch (resultEffectType)
		{
		case EPetCatchResultEffectType.Max:
			array = BattleConfigManager.Data.catchBigeValues;
			break;
		case EPetCatchResultEffectType.Middle:
			array = BattleConfigManager.Data.catchMiddleValues;
			break;
		case EPetCatchResultEffectType.Small:
			array = BattleConfigManager.Data.catchSmallValues;
			break;
		}
		return Random.Range(array[0], array[1] + 1);
	}

	private int GetPer()
	{
		return m_curPer;
	}

	private void SetPer(int per)
	{
		BattleConfigData data = BattleConfigManager.Data;
		if (m_colorState == EColorState.Red && per > data.catchYellowColor)
		{
			m_colorState = EColorState.Yellow;
			OnTextColorAnimation(anim_capture_number_red2yellow);
		}
		if (m_colorState == EColorState.Yellow && per >= data.catchGreenColor)
		{
			m_colorState = EColorState.Green;
			OnTextColorAnimation(anim_capture_number_yellow2green);
		}
		m_curPer = per;
		perText.text = per.ToString();
	}

	private void OnTextColorAnimation(string state)
	{
		textColorAnimator.Play(state, 0, 0f);
	}

	public void OnReset()
	{
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
		m_targetPer = 0;
		m_curPer = 0;
		m_curMaskPer = 0;
		animator_grass.gameObject.SetActive(value: false);
		animator_grass?.Play(anim_get_rest);
		if (currentPerTextTween != null && currentPerTextTween.active)
		{
			currentPerTextTween.Kill();
			currentPerTextTween = null;
		}
		if (grassScaleTween != null && grassScaleTween.active)
		{
			grassScaleTween.Kill();
			grassScaleTween = null;
		}
		if (currentMaskTween != null && currentMaskTween.active)
		{
			currentMaskTween.Kill();
			currentMaskTween = null;
		}
	}

	public void OnDisable()
	{
		OnReset();
	}
}
