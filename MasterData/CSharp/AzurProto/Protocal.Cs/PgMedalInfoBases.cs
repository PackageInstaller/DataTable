using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PgMedalInfoBases : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pgid;

	[ProtoMember(1, Name = "pgid")]
	public uint pgid
	{
		get
		{
			return __pbn__pgid.GetValueOrDefault();
		}
		set
		{
			__pbn__pgid = value;
		}
	}

	[ProtoMember(9, Name = "infos")]
	public List<PgMedalInfoBase> infos { get; } = new List<PgMedalInfoBase>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPgid(uint pgid)
	{
		if (!ProtoPoolBase.CheckDefault(pgid))
		{
			this.pgid = pgid;
		}
	}

	public bool ShouldSerializePgid()
	{
		return __pbn__pgid.HasValue;
	}

	public void ResetPgid()
	{
		__pbn__pgid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPgid();
		foreach (PgMedalInfoBase info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
