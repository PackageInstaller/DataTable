using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ObjBattleInfoData : IStoreData<ObjBattleInfo>
{
	public ulong uuid;

	public int hp;

	public int sp;

	public uint reason;

	public void Populate(ObjBattleInfo objBattleInfo)
	{
		uuid = objBattleInfo.uuid;
		hp = (int)objBattleInfo.hp;
		sp = (int)objBattleInfo.sp;
		reason = objBattleInfo.reason;
	}

	public void Populate(HurtInfo hurtInfo)
	{
		uuid = hurtInfo.tarId;
		hp = (int)hurtInfo.curHp;
		sp = hurtInfo.tarSp / 100;
	}

	public void PopulateFrom(HurtInfo hurtInfo)
	{
		uuid = hurtInfo.fromId;
		sp = hurtInfo.fromSp;
	}

	public ObjBattleInfoData(ulong uuid)
	{
		this.uuid = uuid;
	}
}
