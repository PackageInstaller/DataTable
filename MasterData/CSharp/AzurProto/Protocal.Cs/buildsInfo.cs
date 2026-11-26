using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class buildsInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildType;

	[ProtoMember(1, Name = "build_type")]
	public uint buildType
	{
		get
		{
			return __pbn__buildType.GetValueOrDefault();
		}
		set
		{
			__pbn__buildType = value;
		}
	}

	[ProtoMember(2, Name = "builds")]
	public List<buildPosInfo> builds { get; } = new List<buildPosInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBuildType(uint buildType)
	{
		if (!ProtoPoolBase.CheckDefault(buildType))
		{
			this.buildType = buildType;
		}
	}

	public bool ShouldSerializeBuildType()
	{
		return __pbn__buildType.HasValue;
	}

	public void ResetBuildType()
	{
		__pbn__buildType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildType();
		foreach (buildPosInfo build in builds)
		{
			if (build != null)
			{
				ProtoFactory.Recycle(build);
			}
		}
		builds.Clear();
	}
}
