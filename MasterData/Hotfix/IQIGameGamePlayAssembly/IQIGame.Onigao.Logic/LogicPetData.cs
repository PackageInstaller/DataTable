using CfgTable;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicPetData
{
	public long id;

	public CfgPet cfg;

	public long createTime;

	public string name;

	public int level;

	public int exp;

	public int cid => cfg.Id;

	public LogicPetData(PetPOD pod)
	{
		id = pod.id;
		createTime = pod.createTime;
		SyncData(pod);
	}

	public void SyncData(PetPOD pod)
	{
		name = pod.name;
		level = pod.level;
		exp = pod.exp;
		cfg = TableCenter.pet.Get(pod.cid);
	}
}
