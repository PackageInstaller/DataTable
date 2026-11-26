using System;
using Lens.Framework.Extension;
using Lens.Gameplay.World.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

[RequireComponent(typeof(CanvasRenderer))]
[RequireComponent(typeof(CanvasGroup))]
public class LGuideMask : MaskableGraphic
{
	public enum GuideType
	{
		None,
		Rect,
		Circle
	}

	public delegate bool CheckHandler();

	public float multipleX;

	public float multipleY;

	public float scaleX;

	public float scaleY;

	public Material rectMaterial;

	public Material circleMaterial;

	public float scalingTime = 10f;

	public RectTransform m_TargetArea;

	private CheckHandler m_ClickCheckHandler;

	private Vector3 m_Center;

	private RectTransform m_Target;

	private Vector2 m_TargetMin;

	private Vector2 m_TargetMax;

	private float m_Timer;

	private float m_Progress;

	private bool m_IsScaling;

	private Vector3[] m_TargetCorners = new Vector3[4];

	private float m_r;

	private float m_ScaleR;

	private GuideType m_GuideType;

	private float m_width;

	private float m_height;

	private float m_scalewidth;

	private float m_scaleheight;

	private bool m_isLoop;

	private bool m_isDown;

	private CanvasGroup m_cg;

	private bool m_canDelay;

	private float m_delayTime;

	private int m_type;

	private RectTransform m_target;

	private bool m_isPlay;

	private LGuideVirtualButton m_currVirtualBtn;

	private Action<PointerEventData> m_pointerAction;

	private long m_startMilliseconds;

	private long m_endMilliseconds;

	private DateTime m_dateTime1970 = new DateTime(1970, 1, 1, 0, 0, 0);

	private RectTransform focusRectTran;

	private float m_delayPlayTime;

	public void AddClickCheckHandler(CheckHandler action)
	{
		m_ClickCheckHandler = (CheckHandler)Delegate.Combine(m_ClickCheckHandler, action);
	}

	public void RemoveClickCheckHandler(CheckHandler action)
	{
		m_ClickCheckHandler = (CheckHandler)Delegate.Remove(m_ClickCheckHandler, action);
	}

	protected override void Awake()
	{
		base.Awake();
		m_pointerAction = (PointerEventData data) =>
		{
			m_ClickCheckHandler();
		};
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_cg = gameObject.GetOrAddComponent<CanvasGroup>();
		m_cg.alpha = 0f;
	}

	public void DelayedPlay(int type, Rect rect, bool isLoop, float delayPlayTime)
	{
		m_TargetArea.sizeDelta = Vector2.zero;
		if (m_GuideType == GuideType.Circle)
		{
			material.SetFloat("_Slider", 0f);
		}
		else if (m_GuideType == GuideType.Rect)
		{
			material.SetFloat("_SliderX", 0f);
			material.SetFloat("_SliderY", 0f);
		}
		m_currVirtualBtn = m_TargetArea.transform.PickComponent<LGuideVirtualButton>();
		m_IsScaling = false;
		m_isPlay = false;
		if (!gameObject.IsNull() && gameObject.activeInHierarchy)
		{
			m_TargetArea.sizeDelta = new Vector2(rect.width, rect.height);
			m_TargetArea.localPosition = new Vector2(rect.x, rect.y);
			m_delayTime = delayPlayTime + 0.1f;
			m_isLoop = isLoop;
			m_type = type;
			m_target = m_TargetArea;
			m_canDelay = true;
		}
	}

	public void DelayedPlay(int type, RectTransform target, bool isLoop, float delayPlayTime)
	{
		m_TargetArea.sizeDelta = Vector2.zero;
		if (m_GuideType == GuideType.Circle)
		{
			material.SetFloat("_Slider", 0f);
		}
		else if (m_GuideType == GuideType.Rect)
		{
			material.SetFloat("_SliderX", 0f);
			material.SetFloat("_SliderY", 0f);
		}
		m_currVirtualBtn = m_TargetArea.transform.PickComponent<LGuideVirtualButton>();
		m_delayTime = delayPlayTime + 0.1f;
		m_IsScaling = false;
		m_isLoop = isLoop;
		m_type = type;
		m_target = target;
		m_isPlay = false;
		m_canDelay = true;
	}

	private void Delay()
	{
		if (m_canDelay)
		{
			if (m_delayTime <= 0f && !m_isPlay)
			{
				m_isPlay = true;
				m_canDelay = false;
				Play(m_type, m_target);
			}
			if (m_delayTime > 0f)
			{
				m_delayTime -= Time.deltaTime;
			}
		}
	}

	public void Play(int type, RectTransform target)
	{
		m_cg.alpha = 1f;
		m_GuideType = (GuideType)type;
		target.GetWorldCorners(m_TargetCorners);
		Vector3[] array = new Vector3[4];
		for (int i = 0; i < m_TargetCorners.Length; i++)
		{
			array[i] = WorldToScreenPoints(canvas, m_TargetCorners[i]);
		}
		m_Center.x = array[0].x + (array[3].x - array[0].x) / 2f;
		m_Center.y = array[0].y + (array[1].y - array[0].y) / 2f;
		float num = target.rect.width;
		float num2 = target.rect.height;
		if (multipleX < 1f)
		{
			num *= multipleX;
		}
		if (multipleY < 1f)
		{
			num2 *= multipleY;
		}
		m_TargetArea.sizeDelta = new Vector2(num, num2) * 0.93f;
		m_TargetArea.localPosition = m_Center;
		if (m_GuideType == GuideType.Circle)
		{
			material = circleMaterial;
			m_width = (array[3].x - array[0].x) / 2f;
			m_height = (array[1].y - array[0].y) / 2f;
			m_width *= multipleX;
			m_height *= multipleY;
			m_r = Mathf.Sqrt(m_width * m_width + m_height * m_height);
			m_ScaleR = m_r * scaleX;
			material.SetFloat("_Slider", m_ScaleR);
			m_Timer = 0f;
			m_IsScaling = true;
		}
		else if (m_GuideType == GuideType.Rect)
		{
			material = rectMaterial;
			m_width = (array[3].x - array[0].x) / 2f;
			m_height = (array[1].y - array[0].y) / 2f;
			m_width *= multipleX;
			m_height *= multipleY;
			m_scalewidth = m_width * scaleX;
			m_scaleheight = m_height * scaleY;
			material.SetFloat("_SliderX", m_scalewidth);
			material.SetFloat("_SliderY", m_scaleheight);
			m_IsScaling = true;
			m_Timer = 0f;
		}
		if (!Application.isPlaying)
		{
			m_startMilliseconds = Convert.ToInt64((DateTime.UtcNow - m_dateTime1970).TotalMilliseconds);
		}
		material.SetVector("_Center", m_Center);
		gameObject.SetActive(value: true);
		m_TargetArea.ForceUpdateRectTransforms();
		m_Target = m_TargetArea;
		m_Target.ForceUpdateRectTransforms();
		if (m_currVirtualBtn != null)
		{
			EventSystem.current.SetSelectedGameObject(m_currVirtualBtn.gameObject);
			m_currVirtualBtn.onPointerClick = m_pointerAction;
		}
	}

	private void ScaleAni()
	{
		if (!m_IsScaling)
		{
			return;
		}
		m_Timer += Time.deltaTime;
		m_Progress = m_Timer / scalingTime;
		if (m_GuideType == GuideType.Rect)
		{
			material.SetFloat("_SliderX", Mathf.Lerp(m_scalewidth, m_width, m_Progress));
			material.SetFloat("_SliderY", Mathf.Lerp(m_scaleheight, m_height, m_Progress));
		}
		else if (m_GuideType == GuideType.Circle)
		{
			material.SetFloat("_Slider", Mathf.Lerp(m_ScaleR, m_r, m_Progress));
		}
		if (m_Progress >= 1f)
		{
			m_Timer = 0f;
			m_Progress = 0f;
			if (!m_isLoop)
			{
				m_IsScaling = false;
			}
		}
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			Delay();
			ScaleAni();
		}
	}

	public void EditorUpdate()
	{
	}

	public void SetGuideData(LuaTable luaTable)
	{
		focusRectTran = luaTable.Get<RectTransform>("focusRectTran");
		scaleX = luaTable.Get<float>("scaleX");
		multipleX = luaTable.Get<float>("multipleX");
		scalingTime = luaTable.Get<float>("scalingTime");
		m_isLoop = luaTable.Get<bool>("isLoop");
		m_delayPlayTime = luaTable.Get<float>("delayPlayTime");
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}

	private Vector2 WorldToScreenPoints(Canvas canvas, Vector3 world)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, world);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.GetComponent<RectTransform>(), screenPoint, canvas.worldCamera, out var localPoint);
		return localPoint;
	}
}
