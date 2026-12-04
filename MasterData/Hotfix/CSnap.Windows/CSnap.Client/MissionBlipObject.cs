using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MissionBlipObject : AbstracBlipObject
{
	[SerializeField]
	private Image icon;

	private int m_missionIndex;

	protected void Awake()
	{
		UICanvasGroup = GetComponent<CanvasGroup>();
	}

	public void SetIcon(int _levelMissionId)
	{
	}

	public override void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation)
	{
		if (mCachedPosition != hudPosition)
		{
			SetPosition(hudPosition);
			mCachedPosition = hudPosition;
		}
	}
}
