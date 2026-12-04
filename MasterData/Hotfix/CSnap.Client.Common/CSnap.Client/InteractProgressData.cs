using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public struct InteractProgressData
{
	public uint EntityId;

	public string Text;

	public float TotalTime;

	public float StartTime;

	public float CurrentProgress;

	public float Speed;

	public Color FillColor;

	public EInteractHandleUIEnum HandleType;
}
