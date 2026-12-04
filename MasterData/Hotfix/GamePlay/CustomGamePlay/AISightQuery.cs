using System;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AISightQuery : IComparable<AISightQuery>, IResetable, IRecycle
{
	public bool InRange;

	public uint ListenerID { get; set; }

	public uint EntityID { get; set; }

	public float Score { get; set; }

	public float Importance { get; set; }

	public float3 LastSenseLocation { get; set; } = AIUtility.InvalidLocation;

	public uint LastProcessFrame { get; set; }

	public bool LastCheckValid { get; set; }

	public uint GetCurrentAge(uint curFrame)
	{
		return curFrame - LastProcessFrame;
	}

	public void RecalculateScore(uint curFrame)
	{
		Score = (float)GetCurrentAge(curFrame) + Importance;
	}

	public void OnProcessed(uint markFrame)
	{
		LastProcessFrame = markFrame;
	}

	public int CompareTo(AISightQuery other)
	{
		return Score.CompareTo(other.Score) * -1;
	}

	public static bool operator >(AISightQuery self, AISightQuery other)
	{
		return self.Score > other.Score;
	}

	public static bool operator <(AISightQuery self, AISightQuery other)
	{
		return self.Score < other.Score;
	}

	public void Reset()
	{
		ListenerID = 0u;
		EntityID = 0u;
		Score = 0f;
		Importance = 0f;
		LastSenseLocation = AIUtility.InvalidLocation;
		LastProcessFrame = 0u;
		LastCheckValid = false;
		InRange = false;
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		Reset();
	}

	public void OnDestroy()
	{
	}
}
