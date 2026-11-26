using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCropPlantReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isPet;

	[ProtoMember(1, Name = "plant_info")]
	public List<CSCropPlant> plantInfoes { get; } = new List<CSCropPlant>();

	[ProtoMember(2, Name = "is_pet")]
	public bool isPet
	{
		get
		{
			return __pbn__isPet == true;
		}
		set
		{
			__pbn__isPet = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsPet(bool isPet)
	{
		if (!ProtoPoolBase.CheckDefault(isPet))
		{
			this.isPet = isPet;
		}
	}

	public bool ShouldSerializeIsPet()
	{
		return __pbn__isPet.HasValue;
	}

	public void ResetIsPet()
	{
		__pbn__isPet = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CSCropPlant plantInfo in plantInfoes)
		{
			if (plantInfo != null)
			{
				ProtoFactory.Recycle(plantInfo);
			}
		}
		plantInfoes.Clear();
		ResetIsPet();
	}
}
