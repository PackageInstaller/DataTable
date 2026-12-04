using CSnap.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class InteractBlipObject : AbstracBlipObject
{
	[SerializeField]
	private CanvasGroup grp_area;

	[SerializeField]
	private CanvasGroup grp_normal;

	[SerializeField]
	private Image img_icon;

	[SerializeField]
	private CanvasGroup grp_timer;

	[SerializeField]
	private Image img_timerIcon;

	[SerializeField]
	private UITextMeshPro txt_time;

	private bool _isShowTimer;

	private int iconId;

	private int displayTime;

	private bool IsShowTimer
	{
		get
		{
			return _isShowTimer;
		}
		set
		{
			if (_isShowTimer != value)
			{
				_isShowTimer = value;
				SetIcon(iconId);
			}
		}
	}

	protected void Awake()
	{
		UICanvasGroup = GetComponent<CanvasGroup>();
	}

	public void Init()
	{
		grp_area.alpha = 0f;
		SetTimer(-1f);
	}

	public override void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation)
	{
		if (mCachedPosition != hudPosition)
		{
			SetPosition(hudPosition);
			mCachedPosition = hudPosition;
		}
	}

	public new virtual void SetVisibilityFlags(int newFlags)
	{
	}

	public void SetIcon(int id)
	{
		if (iconId == id)
		{
			return;
		}
		iconId = id;
		grp_normal.alpha = ((!IsShowTimer) ? 1 : 0);
		grp_timer.alpha = (IsShowTimer ? 1 : 0);
		if (!IsShowTimer)
		{
			if (img_icon != null)
			{
				UIUtils.SetImageAsync(id, img_icon);
			}
		}
		else if (img_timerIcon != null)
		{
			UIUtils.SetImageAsync(id, img_timerIcon);
		}
	}

	public void SetTimer(float time)
	{
		if (time < 0f)
		{
			IsShowTimer = false;
			return;
		}
		IsShowTimer = true;
		int num = 0;
		if (time > 0f)
		{
			num = Mathf.CeilToInt(time);
		}
		if (displayTime != num)
		{
			displayTime = num;
			txt_time.SetText(IntToStringCache.ToStringCached(displayTime));
		}
	}

	public void SetAreaScale(Vector2 scale)
	{
		grp_area.alpha = 1f;
		grp_area.transform.localScale = scale;
	}
}
