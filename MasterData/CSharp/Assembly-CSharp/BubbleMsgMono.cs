using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.HUD2;
using UnityEngine;

public class BubbleMsgMono : MonoBehaviour
{
	private static readonly int kShowID = Animator.StringToHash("show");

	private const string kAnimatorShow = "show";

	private const float kDefaultDuration = 3f;

	[SerializeField]
	private LImage m_LeftBg;

	[SerializeField]
	private LImage m_RightBg;

	[SerializeField]
	private LImage m_Icon;

	[SerializeField]
	private LTextMeshProUGUI m_Text;

	[SerializeField]
	private Transform m_MsgBox;

	[SerializeField]
	private Transform m_ScaledObject;

	[SerializeField]
	private Animator m_Animator;

	[SerializeField]
	private CanvasGroup m_CanvasGroup;

	[SerializeField]
	private float m_DestroyTime = 2f;

	[SerializeField]
	private Counter m_HideCounter;

	[SerializeField]
	private Counter m_RecycleCounter;

	public const string DEFAULT_BACKGROUND = "UI/Atlas/DialogPage/tex_worldinteractive_bg_npctalk_s.png";

	private bool m_Configured;

	private bool m_IsShowing;

	public HUDAttachmentElement m_Element { get; set; }

	public Vector2 Scale
	{
		get
		{
			if (!(m_ScaledObject != null))
			{
				return Vector2.one;
			}
			return m_ScaledObject.localScale;
		}
	}

	public void OnAttach()
	{
		if (m_MsgBox == null)
		{
			m_MsgBox = transform.Find("msgBox");
		}
		if (m_ScaledObject == null)
		{
			m_ScaledObject = transform.Find("msgBox/bg") ?? m_MsgBox ?? transform;
		}
		if (m_Text == null)
		{
			m_Text = transform.Find("msgBox/text")?.GetComponent<LTextMeshProUGUI>() ?? transform.Find("msgBox/bg/txtMsg")?.GetComponent<LTextMeshProUGUI>() ?? GetComponentInChildren<LTextMeshProUGUI>(includeInactive: true);
		}
		if (m_LeftBg == null)
		{
			m_LeftBg = transform.Find("msgBox/bg/img_left")?.GetComponent<LImage>() ?? transform.Find("bg/left")?.GetComponent<LImage>() ?? transform.Find("bg/img_left")?.GetComponent<LImage>();
		}
		if (m_RightBg == null)
		{
			m_RightBg = transform.Find("msgBox/bg/img_right")?.GetComponent<LImage>() ?? transform.Find("bg/right")?.GetComponent<LImage>() ?? transform.Find("bg/img_right")?.GetComponent<LImage>();
		}
		if (m_Icon == null)
		{
			m_Icon = transform.Find("msgBox/bg/txtMsg/icon")?.GetComponent<LImage>() ?? transform.Find("bg/icon")?.GetComponent<LImage>() ?? transform.Find("icon")?.GetComponent<LImage>();
		}
		if (m_Animator == null)
		{
			m_Animator = GetComponent<Animator>();
		}
		if (m_CanvasGroup == null && m_MsgBox != null)
		{
			m_CanvasGroup = m_MsgBox.GetComponent<CanvasGroup>();
		}
	}

	public bool IsVisible()
	{
		if (m_Configured && !m_IsShowing && !(m_CanvasGroup == null))
		{
			return m_CanvasGroup.alpha > 0f;
		}
		return true;
	}

	public void Configure(string text, string backgroundPath, string iconPath, float duration)
	{
		OnReset();
		SetText(text);
		if (!string.IsNullOrEmpty(backgroundPath))
		{
			SetBackGround(backgroundPath);
		}
		if (!string.IsNullOrEmpty(iconPath))
		{
			SetIcon(iconPath);
		}
		float num = ((duration > 0f) ? duration : 3f);
		m_HideCounter.Set(num);
		m_RecycleCounter.Set(num + Mathf.Max(0f, m_DestroyTime));
		m_Configured = true;
		m_IsShowing = true;
		m_Animator.Rebind();
		m_Animator.SetBool(kShowID, value: true);
		m_CanvasGroup.alpha = 0.001f;
	}

	public void Tick(float deltaTime)
	{
		if (m_Configured)
		{
			if (m_HideCounter.TickTrigger(deltaTime))
			{
				m_IsShowing = false;
				m_Animator.SetBool(kShowID, value: false);
			}
			if (m_RecycleCounter.TickTrigger(deltaTime))
			{
				m_Element?.RequestRecycle();
			}
		}
	}

	public void OnDetach()
	{
		m_Animator.SetBool(kShowID, value: false);
		m_HideCounter.Set(0f);
		m_RecycleCounter.Set(0f);
		m_Configured = false;
		m_IsShowing = false;
	}

	public void OnReset()
	{
		if (m_Text != null)
		{
			m_Text.text = "No Text";
		}
		m_LeftBg?.LoadSprite("UI/Atlas/DialogPage/tex_worldinteractive_bg_npctalk_s.png");
		m_RightBg?.LoadSprite("UI/Atlas/DialogPage/tex_worldinteractive_bg_npctalk_s.png");
	}

	public void SetText(string text)
	{
		if (m_Text != null)
		{
			m_Text.text = text;
		}
	}

	public void SetBackGround(string path)
	{
		m_LeftBg?.LoadSprite(path);
		m_RightBg?.LoadSprite(path);
	}

	public void SetIcon(string path)
	{
		m_Icon?.LoadSprite(path);
	}
}
