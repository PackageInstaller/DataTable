using System.Collections.Generic;
using CSnap.Math;

namespace CustomGamePlay;

public class PlayerPermanentStaticsDetail
{
	public uint PlayerId;

	public uint PlayerEntityId;

	public bool IsBot = true;

	public float JoinFrame;

	public float QuitFrame;

	public float CrossFrame;

	public uint GroupId;

	public uint TeamId;

	public uint CurrentRoleId;

	public int PlayerQuit;

	public int PlayerQuitCount;

	public bool Mvp;

	public List<uint> RoleEntityIds = new List<uint>();

	public List<uint> RoleIds = new List<uint>();

	public List<int> BDList = new List<int>();

	public List<int> SpecialBDList = new List<int>();

	public Dictionary<int, int> BuffDic = new Dictionary<int, int>();

	public Dictionary<int, int> ItemDic = new Dictionary<int, int>();

	public Dictionary<int, int> StatisDic = new Dictionary<int, int>();

	public Dictionary<int, int> RatingPropertyDic = new Dictionary<int, int>();

	public float3 FinalPos;

	public float FinalHealth;

	public float FinalMaxHealth;

	public List<TrackRoleBaseData> TrackRoleBaseData = new List<TrackRoleBaseData>();

	public List<TrackingData> TrackingDataList = new List<TrackingData>();

	public PlayerPermanentStaticsDetail()
	{
		OnReset();
	}

	public void OnReset()
	{
		JoinFrame = 0f;
		QuitFrame = 0f;
		CrossFrame = 0f;
		GroupId = 0u;
		TeamId = 0u;
		CurrentRoleId = 0u;
		PlayerQuit = 0;
		PlayerQuitCount = 0;
		Mvp = false;
		RatingPropertyDic.Clear();
		RoleEntityIds.Clear();
		BDList.Clear();
		SpecialBDList.Clear();
		BuffDic.Clear();
		ItemDic.Clear();
		StatisDic.Clear();
		FinalPos = float3.zero;
		FinalHealth = 0f;
		FinalMaxHealth = 0f;
		TrackRoleBaseData.Clear();
		TrackingDataList.Clear();
		RoleIds.Clear();
	}
}
