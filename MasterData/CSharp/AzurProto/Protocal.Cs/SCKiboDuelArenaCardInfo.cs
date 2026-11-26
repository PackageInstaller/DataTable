using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaCardInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__globalCdEndtime;

	[ProtoMember(1, Name = "pet_guids")]
	public ulong[] petGuids { get; set; }

	[ProtoMember(2, Name = "global_cd_endtime")]
	public ulong globalCdEndtime
	{
		get
		{
			return __pbn__globalCdEndtime.GetValueOrDefault();
		}
		set
		{
			__pbn__globalCdEndtime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGlobalCdEndtime(ulong globalCdEndtime)
	{
		if (!ProtoPoolBase.CheckDefault(globalCdEndtime))
		{
			this.globalCdEndtime = globalCdEndtime;
		}
	}

	public bool ShouldSerializeGlobalCdEndtime()
	{
		return __pbn__globalCdEndtime.HasValue;
	}

	public void ResetGlobalCdEndtime()
	{
		__pbn__globalCdEndtime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		petGuids = null;
		ResetGlobalCdEndtime();
	}
}
