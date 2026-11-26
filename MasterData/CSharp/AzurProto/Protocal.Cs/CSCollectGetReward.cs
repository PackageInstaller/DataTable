using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCollectGetReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sourceBuild;

	[ProtoMember(1, Name = "guid")]
	public uint[] guids { get; set; }

	[ProtoMember(2, Name = "source_build")]
	public uint sourceBuild
	{
		get
		{
			return __pbn__sourceBuild.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceBuild = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSourceBuild(uint sourceBuild)
	{
		if (!ProtoPoolBase.CheckDefault(sourceBuild))
		{
			this.sourceBuild = sourceBuild;
		}
	}

	public bool ShouldSerializeSourceBuild()
	{
		return __pbn__sourceBuild.HasValue;
	}

	public void ResetSourceBuild()
	{
		__pbn__sourceBuild = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		guids = null;
		ResetSourceBuild();
	}
}
