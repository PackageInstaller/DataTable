using UnityEngine;

namespace CSnap.Gameplay.Service;

public class BLogData
{
	public float unscaledTime;

	public string log { get; set; }

	public string trace { get; set; }

	public LogType level { get; set; }

	public ELogAdditionalType AdditionalType { get; set; }

	public uint frame { get; set; }
}
