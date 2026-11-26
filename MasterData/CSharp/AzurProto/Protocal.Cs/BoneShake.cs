using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BoneShake : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__boneShakeIndex;

	private uint? __pbn__ramp;

	[ProtoMember(1)]
	public uint boneShakeIndex
	{
		get
		{
			return __pbn__boneShakeIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__boneShakeIndex = value;
		}
	}

	[ProtoMember(2, Name = "dir")]
	public Position dir { get; set; }

	[ProtoMember(3, Name = "ramp")]
	public uint ramp
	{
		get
		{
			return __pbn__ramp.GetValueOrDefault();
		}
		set
		{
			__pbn__ramp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBoneShakeIndex(uint boneShakeIndex)
	{
		if (!ProtoPoolBase.CheckDefault(boneShakeIndex))
		{
			this.boneShakeIndex = boneShakeIndex;
		}
	}

	public bool ShouldSerializeBoneShakeIndex()
	{
		return __pbn__boneShakeIndex.HasValue;
	}

	public void ResetBoneShakeIndex()
	{
		__pbn__boneShakeIndex = null;
	}

	public void SetRamp(uint ramp)
	{
		if (!ProtoPoolBase.CheckDefault(ramp))
		{
			this.ramp = ramp;
		}
	}

	public bool ShouldSerializeRamp()
	{
		return __pbn__ramp.HasValue;
	}

	public void ResetRamp()
	{
		__pbn__ramp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBoneShakeIndex();
		if (dir != null)
		{
			ProtoFactory.Recycle(dir);
			dir = null;
		}
		ResetRamp();
	}
}
