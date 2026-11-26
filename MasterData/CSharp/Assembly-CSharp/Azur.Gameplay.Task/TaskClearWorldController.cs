using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskClearWorldController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskClearWorldController;

	[ProtoMember(530071)]
	public int selectType { get; set; }

	[ProtoMember(530072)]
	public int worldMapId { get; set; }

	[ProtoMember(530073)]
	public Vector3Data selectPosition { get; set; }

	[ProtoMember(530074)]
	public long selectNpcId { get; set; }

	[ProtoMember(530075)]
	public float radius { get; set; }

	[ProtoMember(530076)]
	public int[] clearObjectTypes { get; set; }

	[ProtoMember(530077)]
	public bool isAllTask { get; set; }

	[ProtoMember(530078)]
	public int rangeType { get; set; }

	[ProtoMember(530079)]
	public Vector3Data rangeSize { get; set; }

	[ProtoMember(530080)]
	public int[] clearEnemySpecialTypes { get; set; }

	[ProtoMember(530081)]
	public List<ClearWorldParameterData> clearParameters { get; set; }

	[ProtoMember(530082)]
	public bool clearSpacialMonster { get; set; }
}
