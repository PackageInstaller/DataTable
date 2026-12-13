using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class HomeSceneActorBase : HomeActorBase
{
	public Transform m_hudRoot;

	public long Id { get; protected set; }

	public HomeCustomizeSlotSetting HomeCustomizeSlotSetting { get; protected set; }

	protected virtual void Init(long _1, HomeCustomizeSlotSetting _1)
	{
		Id = _1;
		HomeCustomizeSlotSetting = _1;
		HomeCustomizeSlotSetting.mIsInUse = true;
	}

	public virtual void PointClick()
	{
	}

	public virtual Transform HudRoot()
	{
		return gameObject.transform;
	}
}
