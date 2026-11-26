using System.Collections.Generic;
using System.IO;
using System.Text;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class Formation : IStoreData<Group>
{
	public List<ulong> posData = new List<ulong>();

	public List<ulong> petData = new List<ulong>();

	public uint index;

	public string formationName;

	public ulong mainControl;

	public PetDuelGroupInfo petDuelGroupInfo;

	public virtual void Populate(Group formation)
	{
		posData.Clear();
		petData.Clear();
		foreach (GroupHeroPos hero in formation.heros)
		{
			posData.Add(hero.heroId);
			petData.Add(hero.petId);
		}
		if (formation.ShouldSerializeId())
		{
			index = formation.id;
		}
		if (formation.ShouldSerializeControl())
		{
			mainControl = formation.control;
		}
		if (formation.ShouldSerializeGroupName())
		{
			formationName = Encoding.UTF8.GetString(formation.groupName);
		}
		if (formation.ShouldSerializePetDuelGroupInfo())
		{
			using (MemoryStream source = new MemoryStream(formation.petDuelGroupInfo))
			{
				petDuelGroupInfo = Serializer.Deserialize<PetDuelGroupInfo>(source);
			}
		}
	}
}
