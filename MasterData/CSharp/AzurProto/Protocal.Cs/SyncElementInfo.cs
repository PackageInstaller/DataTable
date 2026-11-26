using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncElementInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__opTime;

	[ProtoMember(1, Name = "info")]
	public List<BufChgInfo> infoes { get; } = new List<BufChgInfo>();

	[ProtoMember(2, Name = "op_time")]
	public ulong opTime
	{
		get
		{
			return __pbn__opTime.GetValueOrDefault();
		}
		set
		{
			__pbn__opTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOpTime(ulong opTime)
	{
		if (!ProtoPoolBase.CheckDefault(opTime))
		{
			this.opTime = opTime;
		}
	}

	public bool ShouldSerializeOpTime()
	{
		return __pbn__opTime.HasValue;
	}

	public void ResetOpTime()
	{
		__pbn__opTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BufChgInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
		ResetOpTime();
	}
}
