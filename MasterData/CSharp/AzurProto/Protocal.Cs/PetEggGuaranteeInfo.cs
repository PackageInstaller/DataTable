using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetEggGuaranteeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eggId;

	[ProtoMember(1, Name = "egg_id")]
	public uint eggId
	{
		get
		{
			return __pbn__eggId.GetValueOrDefault();
		}
		set
		{
			__pbn__eggId = value;
		}
	}

	[ProtoMember(2, Name = "info")]
	public List<GuaranteeInfo> infoes { get; } = new List<GuaranteeInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEggId(uint eggId)
	{
		if (!ProtoPoolBase.CheckDefault(eggId))
		{
			this.eggId = eggId;
		}
	}

	public bool ShouldSerializeEggId()
	{
		return __pbn__eggId.HasValue;
	}

	public void ResetEggId()
	{
		__pbn__eggId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEggId();
		foreach (GuaranteeInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
	}
}
