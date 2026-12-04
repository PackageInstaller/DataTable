using UnityEngine;

namespace CSnap.Client;

public class InteractBlipElement : IBlipData
{
	private int cfgIcon;

	private int stateIcon;

	public eMapControllerId DirtyScreen { get; set; }

	public bool IsSpotted { get; set; }

	public bool IsActive { get; set; }

	public Vector3 Position { get; set; }

	public Vector3 Angle { get; set; }

	public float DeadTime { get; set; }

	public uint EntityID { get; set; }

	public int InteractSubType { get; private set; }

	public int DisaplayIcon
	{
		get
		{
			if (stateIcon == 0)
			{
				return cfgIcon;
			}
			return stateIcon;
		}
	}

	public int DisaplayState { get; private set; }

	public int DisaplayOrder { get; private set; }

	public bool KeepInView { get; set; }

	public float FieldOfView { get; set; }

	public float Radius { get; set; }

	public void Init()
	{
		DeadTime = RadarDefine.TIMER_INIT;
		Position = Vector3.zero;
		Angle = Vector3.zero;
		Radius = 10f;
		cfgIcon = 0;
		stateIcon = 0;
		DirtyScreen = eMapControllerId.None;
	}

	public void StartRound()
	{
	}

	public void ClearAll()
	{
	}

	public void SetupIconsFromStates(bool OffMap, out int flags, out float alpha)
	{
		flags = 0;
		alpha = 1f;
	}

	public void SetData(int subtype, int showState, int cfgId, int renderOrder)
	{
		InteractSubType = subtype;
		DisaplayState = showState;
		DisaplayOrder = renderOrder;
		cfgIcon = cfgId;
		stateIcon = 0;
		DirtyScreen = eMapControllerId.All;
	}

	public void ChangeIcon(int icon = 0)
	{
		stateIcon = icon;
		DirtyScreen = eMapControllerId.All;
	}

	public void SetTimer(float startTime, float totalTime)
	{
		DeadTime = startTime + totalTime;
		DirtyScreen = eMapControllerId.All;
	}

	public void ClearTimer()
	{
		DeadTime = -1f;
		DirtyScreen = eMapControllerId.All;
	}

	public bool HasFlags(eInteractDisplayType type)
	{
		return ((uint)DisaplayState & (uint)type) == (uint)type;
	}
}
