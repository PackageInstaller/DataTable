using BehaviorDesigner.Runtime.Tasks;
using GF.DarKov;
using LitJson;

[TaskCategory("新暗区")]
public class KPBEJAOPBFC : DarKovEnemyBtActionBase
{
	internal const DEBFDIKGINP HPOEFMHMLNI = DEBFDIKGINP.Run;

	internal const BNPDONAFMPI ONCKOFINGMF = BNPDONAFMPI.Start;

	internal const string INHOGABGIPD = "type";

	internal const string BNBBEGNBKOH = "action";

	public DEBFDIKGINP DPHKIJKNJMH = DEBFDIKGINP.Run;

	public BNPDONAFMPI CLBLKEGJNCF;

	protected override string PGCPEMEDFHF => "es_locomotion_action";

	internal static bool FGELHNIMALH(string AOFIBJHNADB, out BNPDONAFMPI EKKHGACDHMG)
	{
		if (!(AOFIBJHNADB == "start"))
		{
			if (AOFIBJHNADB == "end")
			{
				EKKHGACDHMG = BNPDONAFMPI.End;
				return true;
			}
			EKKHGACDHMG = BNPDONAFMPI.Start;
			return false;
		}
		EKKHGACDHMG = BNPDONAFMPI.Start;
		return true;
	}

	internal static bool IDOLBKCPADO(string AOFIBJHNADB, out DEBFDIKGINP PAPJDGEPNMB)
	{
		switch (AOFIBJHNADB)
		{
		case "move":
			PAPJDGEPNMB = DEBFDIKGINP.Move;
			return true;
		case "run":
			PAPJDGEPNMB = DEBFDIKGINP.Run;
			return true;
		case "sprint":
			PAPJDGEPNMB = DEBFDIKGINP.Sprint;
			return true;
		default:
			PAPJDGEPNMB = DEBFDIKGINP.Run;
			return false;
		}
	}

	public override JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = base.LIIFHNDIJAB();
		jsonData.get_Item("params").set_Item("type", (JsonData)PEDBPGNIOPH(DPHKIJKNJMH));
		jsonData.get_Item("params").set_Item("action", (JsonData)GGLIBEAOFFD(CLBLKEGJNCF));
		return jsonData;
	}

	internal static string GGLIBEAOFFD(BNPDONAFMPI EKKHGACDHMG)
	{
		if (EKKHGACDHMG != BNPDONAFMPI.End)
		{
			return "start";
		}
		return "end";
	}

	internal static string PEDBPGNIOPH(DEBFDIKGINP PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			DEBFDIKGINP.Move => "move", 
			DEBFDIKGINP.Sprint => "sprint", 
			_ => "run", 
		};
	}
}
