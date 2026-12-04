using UnityEngine;

namespace CSnap.Client;

public class BlipElement : IBlipData
{
	public bool IsLocalPlayer;

	public uint RoleId;

	public bool IsSelected;

	public bool IsDead;

	public bool IsSpottedByFriendsOnly;

	public bool IsOnLocalTeam;

	public int PlayerIndex;

	public string PlayerName;

	public bool FixedPosition;

	private bool IsStartRound;

	public bool KeepInView { get; set; }

	public float FieldOfView { get; set; }

	public float Radius { get; set; }

	public bool IsSpotted { get; set; }

	public bool IsActive { get; set; }

	public Vector3 Position { get; set; }

	public Vector3 Angle { get; set; }

	public float RoundStartTime { get; set; }

	public float DeadTime { get; set; }

	public uint EntityID { get; set; }

	public int PlayerType { get; set; }

	public ICON_PACK_TYPE IconPackType { get; set; }

	public bool IsVisible()
	{
		return IsSpotted;
	}

	public bool IsDecoyType()
	{
		return IconPackType == ICON_PACK_TYPE.ICON_PACK_DECOY;
	}

	public bool IsPlayerType()
	{
		return IconPackType == ICON_PACK_TYPE.ICON_PACK_PLAYER;
	}

	public void Init()
	{
		Radius = 10f;
		StartRound();
	}

	public void StartRound()
	{
		IsSpotted = false;
		IsSpottedByFriendsOnly = false;
		IsDead = false;
		DeadTime = RadarDefine.TIMER_INIT;
		RoundStartTime = Time.time;
		FixedPosition = false;
		Position = Vector3.zero;
		Angle = Vector3.zero;
		PlayerIndex = -1;
		IsStartRound = true;
	}

	public void ClearAll()
	{
		EntityID = 0u;
		IsActive = false;
		IsSpotted = false;
		IsSpottedByFriendsOnly = false;
		IsDead = false;
		DeadTime = RadarDefine.TIMER_INIT;
		IsOnLocalTeam = false;
		RoundStartTime = RadarDefine.TIMER_INIT;
		Position = Vector3.zero;
		Angle = Vector3.zero;
		PlayerIndex = -1;
	}

	public void SetIsPlayer(bool value)
	{
		IsLocalPlayer = value;
	}

	public void SetIsSelected(bool value)
	{
		IsSelected = value;
	}

	public void SetIsDead(bool value)
	{
		if (value != IsDead)
		{
			if (value)
			{
				IsStartRound = false;
				DeadTime = Time.time;
			}
			else
			{
				IsSpotted = false;
				DeadTime = RadarDefine.TIMER_INIT;
			}
			IsDead = value;
		}
	}

	public void SetPlayerTeam(int newType)
	{
		if (newType != -1 && PlayerType != newType)
		{
			PlayerType = newType;
			IsSpotted = false;
		}
	}

	public void SetIsSpotted(bool value)
	{
		if (Time.time - RoundStartTime > 1f && value != IsSpotted)
		{
			IsSpotted = value;
		}
	}

	public void SetIsSpottedByFriendsOnly(bool value)
	{
		if (Time.time - RoundStartTime > 0.25f)
		{
			IsSpottedByFriendsOnly = value;
		}
	}

	public void SetIsOnLocalTeam(bool value)
	{
		IsOnLocalTeam = value;
	}

	public void SetPlayerIndex(int value)
	{
		if (PlayerIndex != value)
		{
			PlayerIndex = value;
		}
	}

	public void SetPlayerRoleId(uint curRoleId)
	{
		RoleId = curRoleId;
	}

	public void SetPlayerName(string name)
	{
		PlayerName = name;
	}

	public void SetupIconsFromStates(bool OffMap, out int flags, out float alpha)
	{
		flags = 0;
		alpha = 1f;
		FixedPosition = false;
		if (PlayerType == 0)
		{
			return;
		}
		if (IsLocalPlayer)
		{
			flags = 256;
			flags |= 2048;
		}
		else
		{
			flags = 1 << PlayerType;
		}
		if (IsDead)
		{
			if (!IsSpotted)
			{
				flags = 0;
				alpha = 0f;
			}
			else
			{
				if (IsLocalPlayer)
				{
					flags &= -2049;
				}
				float num = 0f;
				float num2 = Time.time - DeadTime;
				if (!IsOnLocalTeam)
				{
					if (num2 > RadarDefine.DEAD_FADE_TIME)
					{
						DeadTime = RadarDefine.TIMER_INIT;
						flags = 0;
						alpha = num;
					}
					else
					{
						alpha = Mathf.Clamp(1f - num2 / RadarDefine.DEAD_FADE_TIME, num, 1f);
					}
				}
				else
				{
					alpha = 1f;
				}
				if (PlayerIndex != -1)
				{
					flags |= 4;
					flags |= 2;
				}
			}
			FixedPosition = true;
		}
		else if (!IsSpotted)
		{
			flags = 0;
		}
		else
		{
			bool flag = false;
			if (!flag && IsDecoyType())
			{
				flag = true;
			}
			if (PlayerIndex != -1)
			{
				flags |= 4;
			}
			if (IsSelected)
			{
				flags |= 1024;
			}
			if (!flag && PlayerType != 7)
			{
				flags |= 512;
			}
			if (OffMap)
			{
				alpha = 0.6f;
			}
		}
		if (OffMap && !IsOnLocalTeam)
		{
			flags = 0;
		}
	}
}
