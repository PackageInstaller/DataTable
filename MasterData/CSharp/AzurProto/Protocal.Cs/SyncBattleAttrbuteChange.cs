using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncBattleAttrbuteChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2)]
	public List<BattleAttrbuteChangeInfo> attrButeInfos { get; } = new List<BattleAttrbuteChangeInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		foreach (BattleAttrbuteChangeInfo attrButeInfo in attrButeInfos)
		{
			if (attrButeInfo != null)
			{
				ProtoFactory.Recycle(attrButeInfo);
			}
		}
		attrButeInfos.Clear();
	}
}
