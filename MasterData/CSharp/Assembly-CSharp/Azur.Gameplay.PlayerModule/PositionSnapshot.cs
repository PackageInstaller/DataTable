using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public struct PositionSnapshot
{
	public EPosLedgerSource source;

	public Vector3 position;

	public Quaternion rotation;

	public int frame;

	public float timestamp;
}
