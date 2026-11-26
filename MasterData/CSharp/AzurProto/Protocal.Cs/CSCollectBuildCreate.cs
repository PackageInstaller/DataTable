using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCollectBuildCreate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__collectId;

	private uint? __pbn__sourceBuild;

	[ProtoMember(1, Name = "collect_id")]
	public uint collectId
	{
		get
		{
			return __pbn__collectId.GetValueOrDefault();
		}
		set
		{
			__pbn__collectId = value;
		}
	}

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

	public void SetCollectId(uint collectId)
	{
		if (!ProtoPoolBase.CheckDefault(collectId))
		{
			this.collectId = collectId;
		}
	}

	public bool ShouldSerializeCollectId()
	{
		return __pbn__collectId.HasValue;
	}

	public void ResetCollectId()
	{
		__pbn__collectId = null;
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
		ResetCollectId();
		ResetSourceBuild();
	}
}
