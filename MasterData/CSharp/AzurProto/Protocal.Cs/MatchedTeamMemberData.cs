using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchedTeamMemberData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pid;

	private bool? __pbn__ready;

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

	[ProtoMember(2, Name = "ready")]
	public bool ready
	{
		get
		{
			return __pbn__ready == true;
		}
		set
		{
			__pbn__ready = value;
		}
	}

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

	public void SetReady(bool ready)
	{
		if (!ProtoPoolBase.CheckDefault(ready))
		{
			this.ready = ready;
		}
	}

	public bool ShouldSerializeReady()
	{
		return __pbn__ready.HasValue;
	}

	public void ResetReady()
	{
		__pbn__ready = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPid();
		ResetReady();
	}
}
