using System;
using System.Collections.Generic;

internal sealed class CDLHMDKHJHI
{
	public const string KIDJPJPJIKK = "Battle.Freeze";

	public const string BJOPGGEJHEC = "Battle.Visible";

	public const string EPIFBHCBKJN = "Battle.Encounter";

	public const string MLAFCNOHCNC = "Actor.Shoot";

	public const string NADHDNJCCGL = "Flow.Wait";

	public const string JFAOEHPCKPE = "Flow.WaitAll";

	public const string OGALCHGHNFM = "Flow.Signal";

	public const string MIGGLPAPICE = "Flow.FinishStage";

	public const string BDIBNOMONGI = "Screen.Fade";

	public const string NLBGLJEEOKO = "Avg.Play";

	public const string LJCFGANOEAK = "Actor.Visible";

	public const string CEEHNKMNBIF = "Actor.PlaceAt";

	public const string PFMPJDOFIIG = "Actor.Face";

	public const string MPOFKIOMLEB = "Actor.PlayAnim";

	public const string BGJHAOIPPCM = "Actor.MoveTo";

	public const string OACPADLGNDI = "Camera.Activate";

	public const string NNOCAKGGCGD = "Camera.Move";

	public const string IMKHEGPGKKD = "Camera.Release";

	private readonly Dictionary<string, Func<KNOADMABPCE>> PEHEMJHOEKL = new Dictionary<string, Func<KNOADMABPCE>>(32, StringComparer.Ordinal);

	public ICollection<string> NGDBFFOKJAK => PEHEMJHOEKL.Keys;

	public int PLOJGEPEHHL => PEHEMJHOEKL.Count;

	public KNOADMABPCE CPHAJOBJLKL(string JJHIEGJDPCP)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return null;
		}
		if (!PEHEMJHOEKL.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return null;
		}
		return value();
	}

	public bool IFJABGMAMOB(string JJHIEGJDPCP)
	{
		if (!string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return PEHEMJHOEKL.ContainsKey(JJHIEGJDPCP);
		}
		return false;
	}

	private void HBADCEFODGB(string JJHIEGJDPCP, Func<KNOADMABPCE> BKBECJGLENL)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP) || BKBECJGLENL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] mark register ignored, key or factory is null");
			return;
		}
		if (PEHEMJHOEKL.ContainsKey(JJHIEGJDPCP))
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] mark key duplicated, override key=" + JJHIEGJDPCP);
		}
		PEHEMJHOEKL.set_Item(JJHIEGJDPCP, BKBECJGLENL);
	}

	public CDLHMDKHJHI()
	{
		HBADCEFODGB("Actor.Shoot", () => new BOGIGNOCBGI());
		HBADCEFODGB("Battle.Freeze", () => new MADGPNDJMCB());
		HBADCEFODGB("Battle.Visible", () => new MECFFLBEGIN());
		HBADCEFODGB("Battle.Encounter", () => new BIILMIBJBEL());
		HBADCEFODGB("Flow.Wait", () => new CBMEMCFMMGD());
		HBADCEFODGB("Flow.WaitAll", () => new GNGEECJKNOI());
		HBADCEFODGB("Flow.Signal", () => new PPNNFDPDOLC());
		HBADCEFODGB("Flow.FinishStage", () => new MCOMLHGDDEH());
		HBADCEFODGB("Screen.Fade", () => new IIBHEDAEIMD());
		HBADCEFODGB("Avg.Play", () => new OOGFFDLKNNG());
		HBADCEFODGB("Actor.Visible", () => new PHNCLEEHDLP());
		HBADCEFODGB("Actor.PlaceAt", () => new DLJEAGFEIEH());
		HBADCEFODGB("Actor.Face", () => new HLODJOBEEPK());
		HBADCEFODGB("Actor.PlayAnim", () => new FCOMBIPPJIB());
		HBADCEFODGB("Actor.MoveTo", () => new GKGNFKMOBJM());
		HBADCEFODGB("Camera.Activate", () => new NBCEPLGKPEH());
		HBADCEFODGB("Camera.Move", () => new PNKLBDGECHI());
		HBADCEFODGB("Camera.Release", () => new PHAFEMMKIDJ());
	}
}
