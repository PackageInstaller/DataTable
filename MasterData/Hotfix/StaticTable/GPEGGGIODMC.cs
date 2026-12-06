public struct GPEGGGIODMC
{
	public int ADIKPNMNCNA;

	public (int, int, int, int, int, int, int) KAKAMAODCOI;

	public GPEGGGIODMC(string FCMKJABEDAA)
	{
		string[] array = FCMKJABEDAA.TrimStart(FOLNGIKNDAM.NBFJHNANNCK).DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
		ADIKPNMNCNA = 0;
		KAKAMAODCOI = default;
		if (array.Length >= 2)
		{
			ADIKPNMNCNA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[0].BBIDCLOJABF());
			string[] array2 = array[1].DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int i = 0; i < array2.Length; i++)
			{
				KAKAMAODCOI.LDLOOKIHCMO(i, OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array2[i].BBIDCLOJABF()));
			}
		}
	}
}
