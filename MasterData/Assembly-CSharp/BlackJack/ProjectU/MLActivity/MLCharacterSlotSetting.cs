using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.MLActivity;

public class MLCharacterSlotSetting : MonoBehaviour
{
	[Tooltip("停留动作")]
	public int CharacterShowID;

	[Tooltip("初始默认动作")]
	public string IdleAnimation = "Combat_Idle";

	[Tooltip("解锁动作")]
	public string UnLockAnimation;

	[Tooltip("解锁后默认动作")]
	public string UnLockedIdleAnimation;

	[Tooltip("UIRoot")]
	public Transform HudRoot;

	[HideInInspector]
	public MLActivityHud Hud;

	[HideInInspector]
	public MLMovePathNode Node;

	private MLCharacter mCharacterShow;

	public MultiplexLinearActivityMapTask mTask;

	public MLCharacter Character => mCharacterShow;

	private void Awake()
	{
		mCharacterShow = new MLCharacter();
		mCharacterShow.SetParent(transform);
	}

	public void Clear()
	{
		mCharacterShow.Destroy();
	}

	public void CreateChr()
	{
		mCharacterShow.CreateCharacterByShowID(CharacterShowID);
		if (!string.IsNullOrEmpty(IdleAnimation))
		{
			mCharacterShow.AniPlayer.MaintainAnimation = IdleAnimation;
			mCharacterShow.AniPlayer._0024HNb();
		}
	}

	public MLCharacter GetClickChr(Transform _1)
	{
		if (mCharacterShow.GetShowCharObj == null)
		{
			return null;
		}
		if (transform == mCharacterShow.GetShowCharObj.transform || _1.IsChildOf(mCharacterShow.GetShowCharObj.transform))
		{
			return mCharacterShow;
		}
		return null;
	}

	private void Update()
	{
		mCharacterShow.Update(Time.deltaTime);
	}

	public void OnClick()
	{
		if (mTask != null)
		{
			mTask.InteractionWithNode(Node);
		}
	}

	public void OnUnLockInteraction()
	{
		if (!string.IsNullOrEmpty(UnLockAnimation))
		{
			mCharacterShow.AniPlayer._0024GNb(UnLockAnimation);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, 0.2f);
	}
}
