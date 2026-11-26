using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonData : ITransmitArgs, IClass
{
	public ulong kiBoGuid;

	public bool isDragging;

	public int pointerId;

	public ulong kiboEntityGuid;

	public Vector3 pos;

	public float rot;

	public int cfgId;

	public bool lockPos;

	public int skinId;

	public uint colorMatId;

	public ulong replaceKiboEntityGuid;

	public int entityId;

	public int state;

	public bool isFirst;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		kiBoGuid = 0uL;
		pointerId = 0;
		isDragging = false;
		kiboEntityGuid = 0uL;
		pos = Vector3.zero;
		rot = 0f;
		cfgId = 0;
		lockPos = false;
		skinId = 0;
		replaceKiboEntityGuid = 0uL;
		entityId = 0;
		state = 0;
		isFirst = false;
	}
}
