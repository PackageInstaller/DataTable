using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;
using Sirenix.OdinInspector;

[TaskCategory("新暗区")]
public class NAGJOAAHEPG : DarKovEnemyBtActionBase
{
	public uint DNEECAMACGF;

	public uint OMCFNDJELDN;

	public float BCODDKCPLHH;

	protected override string PGCPEMEDFHF => "es_entity_hud_action";

	private ValueDropdownList<uint> DEOLNCLCEEI()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (JIMGIHFMPAJ item in LKPKEOCIFAI.IEEKMJONJFO.GetList())
		{
			valueDropdownList.Add(JPKBLHJDOAI.MEKONCAOKFG(item.LFGKLDPELDJ), item.BJHIGAPDGBP);
		}
		return valueDropdownList;
	}

	public NAGJOAAHEPG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		JsonData jsonData2 = jsonData.get_Item("params");
		jsonData2.set_Item("emoji_type", (JsonData)DNEECAMACGF);
		jsonData2.set_Item("emoji_time", (JsonData)OMCFNDJELDN);
		jsonData2.set_Item("cooldown", (JsonData)BCODDKCPLHH);
		return jsonData;
	}
}
