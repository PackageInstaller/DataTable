using System;
using System.Collections.Generic;

namespace IQIGame.Extension.Transfer;

[Serializable]
public struct TransferRecordedValue
{
	public TransferMixValue singleValue;

	public List<MaterialRecordedValue> materialValues;
}
