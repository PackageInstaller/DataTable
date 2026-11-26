using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class MultiCityOtherPlayerData : IClass
{
	public uint playerId;

	public int aoiId;

	public OtherPlayerData playerData;

	public Vector3 pos;

	public bool isInRange;

	public bool isDisappear;

	public bool isVisible;

	public int entityId;

	public EntityHandle entityHandle;

	public float lastAppearReqTime;

	public double fadeEndTime;

	public EMultiCityFadeState fadeState;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool IsInvisible()
	{
		if (isInRange)
		{
			return isDisappear;
		}
		return true;
	}

	public void OnReset()
	{
		playerId = 0u;
		aoiId = 0;
		playerData = null;
		isInRange = false;
		isDisappear = false;
		fadeEndTime = 0.0;
		entityId = 0;
		entityHandle = null;
		isVisible = false;
		pos = Vector3.zero;
		lastAppearReqTime = 0f;
		fadeState = EMultiCityFadeState.Hidden;
	}
}
