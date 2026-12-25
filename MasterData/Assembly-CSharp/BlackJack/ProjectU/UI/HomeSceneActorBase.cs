using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class HomeSceneActorBase : HomeActorBase
{
	public Transform m_hudRoot;

	public long Id { get; protected set; }

	public HomeCustomizeSlotSetting HomeCustomizeSlotSetting { get; protected set; }

	protected virtual void Init(long p1, HomeCustomizeSlotSetting p2)
	{
		Id = p1;
		HomeCustomizeSlotSetting = p2;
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
