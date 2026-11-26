using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpTrainAssistChar : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__startingId;

	[ProtoMember(1, Name = "starting_id")]
	public uint startingId
	{
		get
		{
			return __pbn__startingId.GetValueOrDefault();
		}
		set
		{
			__pbn__startingId = value;
		}
	}

	[ProtoMember(2, Name = "datas")]
	public List<GrowUpTrainAssistCharData> datas { get; } = new List<GrowUpTrainAssistCharData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStartingId(uint startingId)
	{
		if (!ProtoPoolBase.CheckDefault(startingId))
		{
			this.startingId = startingId;
		}
	}

	public bool ShouldSerializeStartingId()
	{
		return __pbn__startingId.HasValue;
	}

	public void ResetStartingId()
	{
		__pbn__startingId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStartingId();
		foreach (GrowUpTrainAssistCharData data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
	}
}
