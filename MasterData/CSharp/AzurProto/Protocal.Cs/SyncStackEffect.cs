using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncStackEffect : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__sourceId;

	[ProtoMember(1, Name = "source_id")]
	public ulong sourceId
	{
		get
		{
			return __pbn__sourceId.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceId = value;
		}
	}

	[ProtoMember(2)]
	public List<StackEffect> stackEffects { get; } = new List<StackEffect>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSourceId(ulong sourceId)
	{
		if (!ProtoPoolBase.CheckDefault(sourceId))
		{
			this.sourceId = sourceId;
		}
	}

	public bool ShouldSerializeSourceId()
	{
		return __pbn__sourceId.HasValue;
	}

	public void ResetSourceId()
	{
		__pbn__sourceId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSourceId();
		foreach (StackEffect stackEffect in stackEffects)
		{
			if (stackEffect != null)
			{
				ProtoFactory.Recycle(stackEffect);
			}
		}
		stackEffects.Clear();
	}
}
