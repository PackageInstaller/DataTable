using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeHub : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "pos_infos")]
	public List<buildsInfo> posInfos { get; } = new List<buildsInfo>();

	[ProtoMember(2, Name = "station_pets")]
	public ulong[] stationPets { get; set; }

	[ProtoMember(3, Name = "fruit_tree_exp")]
	public List<FruitTreeExp> fruitTreeExps { get; } = new List<FruitTreeExp>();

	[ProtoMember(4, Name = "fruit_dna_tree_drop_exp")]
	public List<FruitTreeExp> fruitDnaTreeDropExps { get; } = new List<FruitTreeExp>();

	[ProtoMember(5, Name = "satiety_zero_work_pets")]
	public List<SatietyZeroWorkPet> satietyZeroWorkPets { get; } = new List<SatietyZeroWorkPet>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (buildsInfo posInfo in posInfos)
		{
			if (posInfo != null)
			{
				ProtoFactory.Recycle(posInfo);
			}
		}
		posInfos.Clear();
		stationPets = null;
		foreach (FruitTreeExp fruitTreeExp in fruitTreeExps)
		{
			if (fruitTreeExp != null)
			{
				ProtoFactory.Recycle(fruitTreeExp);
			}
		}
		fruitTreeExps.Clear();
		foreach (FruitTreeExp fruitDnaTreeDropExp in fruitDnaTreeDropExps)
		{
			if (fruitDnaTreeDropExp != null)
			{
				ProtoFactory.Recycle(fruitDnaTreeDropExp);
			}
		}
		fruitDnaTreeDropExps.Clear();
		foreach (SatietyZeroWorkPet satietyZeroWorkPet in satietyZeroWorkPets)
		{
			if (satietyZeroWorkPet != null)
			{
				ProtoFactory.Recycle(satietyZeroWorkPet);
			}
		}
		satietyZeroWorkPets.Clear();
	}
}
