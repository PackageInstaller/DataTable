using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class JGIHGBPNDPA : DarKovEnemyBtActionBase
{
	internal const float AHFBNCHPNAA = 0f;

	internal const int OBMKDPMJPHI = -1;

	internal const float EHNOBGIEGNB = 0f;

	internal const float GIHNNIHCCCG = 0f;

	internal const float CHHDMPONDAB = 0f;

	internal const float LPAIEDDODPC = 0f;

	internal const bool KPFECMCDKCJ = false;

	internal const bool BPJMINHJFJA = false;

	internal const bool MDBNACKOPOC = true;

	internal const float HDKKJEKKGEO = 90f;

	internal const DNIKDODAFLL JJNCEMIOLGC = DNIKDODAFLL.Default;

	internal const IKBICKFLCMK BABFBIPMNHJ = IKBICKFLCMK.Default;

	public uint CMIJCFHPPEM;

	public int HFJDIJMJKPO = -1;

	public GLIJABKPFGH JHAODJEEJIM;

	public float OLOOOHHBJGI;

	public DNIKDODAFLL KLGOHLKNJAJ;

	public IKBICKFLCMK PLIMOFFGMGG;

	public bool LENDNKAFAGD;

	public float DHKFCPINIDA;

	public float JBNKBFMCJGC;

	public float LIKDGCIFAHM;

	public float KJDOIDNOAGC;

	public bool CICKMHOIHNM = true;

	public bool GIMIFGCDCDM;

	public bool BNACNADGKHC = true;

	public float EHBDONBGMHA = 90f;

	protected override string PGCPEMEDFHF => "es_skill_action";

	private bool DGFHMODEMEO()
	{
		if (KLGOHLKNJAJ != DNIKDODAFLL.Friend)
		{
			return KLGOHLKNJAJ == DNIKDODAFLL.Hostile;
		}
		return true;
	}

	private bool EDCAGICOOGE()
	{
		if (KLGOHLKNJAJ == DNIKDODAFLL.Default)
		{
			if (HFJDIJMJKPO != -1)
			{
				return true;
			}
			AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
			if (dataById == null)
			{
				return false;
			}
			return dataById.GMBNJEDFJDC == 0;
		}
		return KLGOHLKNJAJ == DNIKDODAFLL.Pos;
	}

	private bool IBOHDAKCOCC()
	{
		if (EDCAGICOOGE())
		{
			return JHAODJEEJIM == GLIJABKPFGH.MovingTarget;
		}
		return false;
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("skillId", (JsonData)CMIJCFHPPEM);
		jsonData.get_Item("params").set_Item("skillIndex", (JsonData)HFJDIJMJKPO);
		jsonData.get_Item("params").set_Item("choose_pos_type", (JsonData)(int)JHAODJEEJIM);
		jsonData.get_Item("params").set_Item("prediction_distance", (JsonData)OLOOOHHBJGI);
		jsonData.get_Item("params").set_Item("es_skill_target_type", (JsonData)(int)KLGOHLKNJAJ);
		jsonData.get_Item("params").set_Item("is_skill_playing", (JsonData)LENDNKAFAGD);
		jsonData.get_Item("params").set_Item("min_angle", (JsonData)DHKFCPINIDA);
		jsonData.get_Item("params").set_Item("max_angle", (JsonData)JBNKBFMCJGC);
		jsonData.get_Item("params").set_Item("min_distance", (JsonData)LIKDGCIFAHM);
		jsonData.get_Item("params").set_Item("max_distance", (JsonData)KJDOIDNOAGC);
		jsonData.get_Item("params").set_Item("facing_skill", (JsonData)CICKMHOIHNM);
		jsonData.get_Item("params").set_Item("is_facing_skill_target", (JsonData)GIMIFGCDCDM);
		jsonData.get_Item("params").set_Item("skill_is_return_idle", (JsonData)BNACNADGKHC);
		jsonData.get_Item("params").set_Item("skill_min_angle", (JsonData)EHBDONBGMHA);
		jsonData.get_Item("params").set_Item("es_target_select_ruler", (JsonData)(int)PLIMOFFGMGG);
		return jsonData;
	}
}
