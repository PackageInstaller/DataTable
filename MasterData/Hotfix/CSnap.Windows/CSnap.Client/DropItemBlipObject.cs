using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class DropItemBlipObject : AbstracBlipObject
{
	[SerializeField]
	private Image icon;

	private int curShowIconId;

	protected void Awake()
	{
		UICanvasGroup = GetComponent<CanvasGroup>();
	}

	public override void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation)
	{
		if (mCachedPosition != hudPosition)
		{
			SetPosition(hudPosition);
			mCachedPosition = hudPosition;
		}
	}

	public void SetIcon(int id)
	{
		if (icon != null && curShowIconId != id)
		{
			curShowIconId = id;
			UIUtils.SetImageAsync(id, icon);
		}
	}
}
