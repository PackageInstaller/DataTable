using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public sealed class JJPNAFKLDAL : DarKovEnemyBtActionBase
{
	public const string NDIOJCFPGNI = "es_play_enemy_sound_action";

	public KHLBDCGIDLB IDKKJOCHDLI;

	public float BCODDKCPLHH;

	protected override string PGCPEMEDFHF => "es_play_enemy_sound_action";

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("sound_type", (JsonData)IDKKJOCHDLI.ToString());
		jsonData.get_Item("params").set_Item("cooldown", (JsonData)BCODDKCPLHH);
		return jsonData;
	}

	public JJPNAFKLDAL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
