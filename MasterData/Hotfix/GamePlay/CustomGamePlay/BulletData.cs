using System.Collections.Generic;

namespace CustomGamePlay;

public class BulletData
{
	public FBulletCommonData CommonData;

	public BulletDamageTargetData DamageTargetTotalData = new BulletDamageTargetData();

	public Dictionary<EntityTargetType, BulletDamageTargetData> DamageTargetTypeDataDic = new Dictionary<EntityTargetType, BulletDamageTargetData>(4);
}
