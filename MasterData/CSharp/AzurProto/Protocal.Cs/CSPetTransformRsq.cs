using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetTransformRsq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errorCode;

	[ProtoMember(1, Name = "error_code")]
	public uint errorCode
	{
		get
		{
			return __pbn__errorCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errorCode = value;
		}
	}

	[ProtoMember(2, Name = "transform_pets")]
	public List<TransformPet> transformPets { get; } = new List<TransformPet>();

	[ProtoMember(3, Name = "del_transform_pets")]
	public ulong[] delTransformPets { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrorCode(uint errorCode)
	{
		if (!ProtoPoolBase.CheckDefault(errorCode))
		{
			this.errorCode = errorCode;
		}
	}

	public bool ShouldSerializeErrorCode()
	{
		return __pbn__errorCode.HasValue;
	}

	public void ResetErrorCode()
	{
		__pbn__errorCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrorCode();
		foreach (TransformPet transformPet in transformPets)
		{
			if (transformPet != null)
			{
				ProtoFactory.Recycle(transformPet);
			}
		}
		transformPets.Clear();
		delTransformPets = null;
	}
}
