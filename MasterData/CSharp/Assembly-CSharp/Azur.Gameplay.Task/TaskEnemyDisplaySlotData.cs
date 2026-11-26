using Lens.Gameplay.Modules.Azur;
using ProtoBuf;
using UnityEngine;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskEnemyDisplaySlotData
{
	private const float POS_SCALE = 100f;

	private const float ROT_SCALE = 10000f;

	[ProtoMember(520651)]
	public int posX { get; set; }

	[ProtoMember(520652)]
	public int posY { get; set; }

	[ProtoMember(520653)]
	public int posZ { get; set; }

	[ProtoMember(520654)]
	public int rotX { get; set; }

	[ProtoMember(520655)]
	public int rotY { get; set; }

	[ProtoMember(520656)]
	public int rotZ { get; set; }

	[ProtoMember(520657)]
	public int rotW { get; set; }

	public EnemyDisplaySlot ToEnemyDisplaySlot()
	{
		return new EnemyDisplaySlot
		{
			pos = new Vector3((float)posX / 100f, (float)posY / 100f, (float)posZ / 100f),
			rot = new Quaternion((float)rotX / 10000f, (float)rotY / 10000f, (float)rotZ / 10000f, (float)rotW / 10000f)
		};
	}

	public static TaskEnemyDisplaySlotData FromEnemyDisplaySlot(EnemyDisplaySlot slot)
	{
		return new TaskEnemyDisplaySlotData
		{
			posX = Mathf.RoundToInt(slot.pos.x * 100f),
			posY = Mathf.RoundToInt(slot.pos.y * 100f),
			posZ = Mathf.RoundToInt(slot.pos.z * 100f),
			rotX = Mathf.RoundToInt(slot.rot.x * 10000f),
			rotY = Mathf.RoundToInt(slot.rot.y * 10000f),
			rotZ = Mathf.RoundToInt(slot.rot.z * 10000f),
			rotW = Mathf.RoundToInt(slot.rot.w * 10000f)
		};
	}
}
