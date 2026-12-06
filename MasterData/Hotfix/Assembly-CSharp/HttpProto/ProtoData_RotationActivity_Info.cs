using System;

namespace HttpProto;

[Serializable]
public class ProtoData_RotationActivity_Info
{
	public int[] rewards;

	public ProtoData_RotationActivity_ScoreInfo[] rotations;
}
