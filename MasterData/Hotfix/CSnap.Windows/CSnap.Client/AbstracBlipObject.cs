using UnityEngine;

namespace CSnap.Client;

public class AbstracBlipObject : MonoBehaviour, IBlipHandler
{
	protected CanvasGroup UICanvasGroup;

	protected UISoftMaskable[] UISoftMaskables;

	protected int CurVisibilityFlags;

	protected Vector2 mCachedPosition;

	protected Vector3 mCachedRotation;

	protected float mAlpha;

	public bool IsActive { get; set; }

	public int RenderOrder { get; set; }

	public void UpdateUI(int visibilityFlags, float alpha, Vector2 hudPosition, Vector3 hudRotation)
	{
		SetVisibilityFlags(visibilityFlags);
		UpdateIconsPostion(hudPosition, hudRotation);
		if (alpha != mAlpha)
		{
			SetAlpha(mAlpha);
		}
	}

	public virtual void SetVisibilityFlags(int newFlags)
	{
	}

	public virtual void UpdateComplexElem(BlipElement playData)
	{
	}

	public virtual void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation)
	{
		if (mCachedPosition != hudPosition)
		{
			SetPosition(hudPosition);
			mCachedPosition = hudPosition;
		}
		if (mCachedRotation != hudRotation)
		{
			SetRotaion(hudRotation);
			mCachedRotation = hudRotation;
		}
	}

	public void SetVisible(bool visible)
	{
		int num = (visible ? 1 : 0);
		UICanvasGroup.alpha = num;
		mAlpha = num;
	}

	public void SetAlpha(float value)
	{
		if (mAlpha != value)
		{
			mAlpha = value;
			UICanvasGroup.alpha = value;
		}
	}

	public void SetPosition(Vector2 position)
	{
		transform.localPosition = position;
	}

	public virtual void SetRotaion(Vector3 angle)
	{
		Quaternion localRotation = Quaternion.Euler(angle);
		transform.localRotation = localRotation;
	}

	public void SetScale(float scale)
	{
		transform.localScale = Vector3.one * scale;
	}

	public virtual void Clear()
	{
		mCachedPosition = Vector3.zero;
		mCachedRotation = Vector3.zero;
	}
}
