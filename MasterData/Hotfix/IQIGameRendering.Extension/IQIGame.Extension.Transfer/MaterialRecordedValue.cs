using System;

namespace IQIGame.Extension.Transfer;

[Serializable]
public struct MaterialRecordedValue
{
	public int materialId;

	public TransferMixValue value;
}
