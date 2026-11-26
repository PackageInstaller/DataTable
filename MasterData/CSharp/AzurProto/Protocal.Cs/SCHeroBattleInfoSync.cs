using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHeroBattleInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pid;

	[ProtoMember(1, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(2, Name = "infos")]
	public List<HeroBattleInfo> infos { get; } = new List<HeroBattleInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPid();
		foreach (HeroBattleInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
