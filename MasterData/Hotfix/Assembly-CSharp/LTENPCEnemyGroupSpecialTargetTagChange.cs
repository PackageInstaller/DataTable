using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine;

public class LTENPCEnemyGroupSpecialTargetTagChange : LTESpecialTargetTagChange
{
	private const string LIFKNDDEFGB = "enemy_group_id";

	[CompilerGenerated]
	private readonly IFFCNBNDFLM FGJEJPDHHFE__BackingField = IFFCNBNDFLM.NPCEnemy;

	[SerializeField]
	public int EnemyGroupID = -1;

	protected override IFFCNBNDFLM OKFIDNJMIKI
	{
		[CompilerGenerated]
		get
		{
			return FGJEJPDHHFE__BackingField;
		}
	}

	private int CJFKIAOBHLB => (int)(LLDKCAAJPLP.OPALACLJDIA * 1000) + EnemyGroupID;

	protected override void OIGKDPHKIDK(XmlElement JJFCCPGGFEN)
	{
		EnemyGroupID = int.Parse(JJFCCPGGFEN.GetAttribute("enemy_group_id")) - (int)(LLDKCAAJPLP.OPALACLJDIA * 1000);
	}

	protected override string JHKKNKAGODL()
	{
		return $"{CJFKIAOBHLB}";
	}

	protected override bool NPBGGGLFFCP(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		JJFCCPGGFEN.SetAttribute("enemy_group_id", CJFKIAOBHLB.ToString());
		return true;
	}
}
