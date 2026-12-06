using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class CDDHFFCOGOB : INHMPGLAMAO
{
	private CNIGJLLFHJL HJGDGIGEBME;

	private Dictionary<JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP, CNIGJLLFHJL> KNKHJMJBKIE;

	public override void GCOIBHGFMOC()
	{
		if (KNKHJMJBKIE == null)
		{
			return;
		}
		foreach (KeyValuePair<JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP, CNIGJLLFHJL> item in KNKHJMJBKIE)
		{
			item.Value.GCOIBHGFMOC();
		}
		KNKHJMJBKIE.Clear();
		KNKHJMJBKIE = null;
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		PEFEECLIDJG();
		if (HJGDGIGEBME != null)
		{
			HJGDGIGEBME.HOBJOPKIAIN();
			HJGDGIGEBME = null;
		}
		if (!KNKHJMJBKIE.TryGetValue(CBHLMCCJJEE.PHNLJJOKODG.JJEIJPAPPME, out HJGDGIGEBME))
		{
			JPEAOPCAEDK.EBPLGDHFGAM($"{CBHLMCCJJEE.PHNLJJOKODG.JJEIJPAPPME}类型的地格事件未定义，直接完成！");
			HOBJOPKIAIN();
		}
		else
		{
			HJGDGIGEBME.DGFCIHCNDKP(CBHLMCCJJEE.PHNLJJOKODG, Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB, LCJPHCHEHGO);
		}
	}

	public CDDHFFCOGOB()
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 < (int)/*Error near IL_0003: ldarg 52 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PEFEECLIDJG()
	{
		if (KNKHJMJBKIE == null)
		{
			KNKHJMJBKIE = new Dictionary<JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP, CNIGJLLFHJL>();
			KNKHJMJBKIE.set_Item(JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.Loot, (CNIGJLLFHJL)new JPIDBNPMDMM());
			KNKHJMJBKIE.set_Item(JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameSlot, (CNIGJLLFHJL)new MABELBICGFE());
			KNKHJMJBKIE.set_Item(JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameFlipCard, (CNIGJLLFHJL)new LPJBEJKHKNJ());
		}
	}

	public override void NALMLFBHNBK()
	{
		if (HJGDGIGEBME != null)
		{
			HJGDGIGEBME.HOBJOPKIAIN();
			HJGDGIGEBME = null;
		}
	}

	private void LCJPHCHEHGO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB, null);
		HOBJOPKIAIN();
	}
}
