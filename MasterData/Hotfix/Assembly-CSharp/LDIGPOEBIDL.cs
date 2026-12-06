using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDIGPOEBIDL
{
	[CompilerGenerated]
	private sealed class AILBPJOKGPA
	{
		public MHJIIPMGNOD.JEAMNEOFEDK info;

		public CKCFMAAMCKC packageItem;

		public LDIGPOEBIDL _003C_003E4__this;

		internal void PNEJKPGFCEC(CKCFMAAMCKC o)
		{
			_003C_003E4__this.ACGEMNEEGIL?.Invoke(info, packageItem);
		}

		public AILBPJOKGPA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private HJIDLMLOJGF PAPJDGEPNMB;

	private List<MHJIIPMGNOD.JEAMNEOFEDK> FJCKKPPFOEF;

	private List<CKCFMAAMCKC> GEENOEMFMPJ = new List<CKCFMAAMCKC>();

	private Action<MHJIIPMGNOD.JEAMNEOFEDK, CKCFMAAMCKC> ACGEMNEEGIL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KAJIADBBMCL;

	private Text HFNPHAELKID;

	public CKCFMAAMCKC EECLMPDDJHO(ulong EBPECFDFKJL)
	{
		CKCFMAAMCKC result = null;
		for (int i = 0; i < GEENOEMFMPJ.Count; i++)
		{
			MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = ((FJCKKPPFOEF != null && i < FJCKKPPFOEF.Count) ? FJCKKPPFOEF.get_Item(i) : null);
			bool flag = EBPECFDFKJL != 0L && jEAMNEOFEDK?.BBIPLPPPFFN != null && jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG == EBPECFDFKJL;
			GEENOEMFMPJ.get_Item(i)?.NHLDJLPAAAP(flag);
			if (flag)
			{
				result = GEENOEMFMPJ.get_Item(i);
			}
		}
		return result;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(List<MHJIIPMGNOD.JEAMNEOFEDK> NMADCNHILHG, HJIDLMLOJGF PAPJDGEPNMB, Action<MHJIIPMGNOD.JEAMNEOFEDK, CKCFMAAMCKC> OBCBPFPFOEO)
	{
		this.PAPJDGEPNMB = PAPJDGEPNMB;
		FJCKKPPFOEF = NMADCNHILHG;
		ACGEMNEEGIL = OBCBPFPFOEO;
		if (NMADCNHILHG == null || NMADCNHILHG.Count == 0)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		OGGCIBGBFGL();
		OOBMAFNFHCM();
	}

	public void MHEEICBDOEE()
	{
	}

	public void MABPMPIEBKF(Dictionary<ulong, MHJIIPMGNOD.JEAMNEOFEDK> DNICENLELLB)
	{
		if (FJCKKPPFOEF != null)
		{
			int num = ((FJCKKPPFOEF.Count < GEENOEMFMPJ.Count) ? FJCKKPPFOEF.Count : GEENOEMFMPJ.Count);
			for (int i = 0; i < num; i++)
			{
				MHJIIPMGNOD.JEAMNEOFEDK jEAMNEOFEDK = FJCKKPPFOEF.get_Item(i);
				bool dNICENLELLB = jEAMNEOFEDK?.BBIPLPPPFFN != null && jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG != 0L && DNICENLELLB != null && DNICENLELLB.ContainsKey(jEAMNEOFEDK.BBIPLPPPFFN.MEGFONCMLPG);
				GEENOEMFMPJ.get_Item(i)?.LCGEKGGGEPP(dNICENLELLB);
			}
		}
	}

	public void OGGCIBGBFGL()
	{
		switch (PAPJDGEPNMB)
		{
		case HJIDLMLOJGF.Equip:
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2005003);
			break;
		case HJIDLMLOJGF.Bag:
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2005004);
			break;
		case HJIDLMLOJGF.Repo:
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(2005005);
			break;
		}
	}

	public void OOBMAFNFHCM()
	{
		if (FJCKKPPFOEF == null || FJCKKPPFOEF.Count == 0)
		{
			return;
		}
		for (int i = GEENOEMFMPJ.Count; i < FJCKKPPFOEF.Count; i++)
		{
			GEENOEMFMPJ.Add(new CKCFMAAMCKC(KAJIADBBMCL.GHHMGPGKEBD()));
		}
		for (int j = FJCKKPPFOEF.Count; j < GEENOEMFMPJ.Count; j++)
		{
			GEENOEMFMPJ.get_Item(j)?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int k = 0; k < FJCKKPPFOEF.Count; k++)
		{
			AILBPJOKGPA CS_0024_003C_003E8__locals15 = new AILBPJOKGPA();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			CS_0024_003C_003E8__locals15.info = FJCKKPPFOEF.get_Item(k);
			if (CS_0024_003C_003E8__locals15.info != null && CS_0024_003C_003E8__locals15.info.BBIPLPPPFFN != null)
			{
				CS_0024_003C_003E8__locals15.packageItem = GEENOEMFMPJ.get_Item(k);
				CS_0024_003C_003E8__locals15.packageItem?.AGHHMENBCAK(IDJOLHPECMD: true);
				CS_0024_003C_003E8__locals15.packageItem?.MJBLGKLNGDI(CS_0024_003C_003E8__locals15.info.BBIPLPPPFFN, PAPJDGEPNMB, CS_0024_003C_003E8__locals15.info.DMPHBCMIKDG);
				CS_0024_003C_003E8__locals15.packageItem?.LCGEKGGGEPP(DNICENLELLB: false);
				CS_0024_003C_003E8__locals15.packageItem?.NHLDJLPAAAP(HKFCBABODJJ: false);
				CS_0024_003C_003E8__locals15.packageItem?.BLIEONLPDPM((CKCFMAAMCKC o) =>
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.ACGEMNEEGIL?.Invoke(CS_0024_003C_003E8__locals15.info, CS_0024_003C_003E8__locals15.packageItem);
				});
			}
		}
	}

	public LDIGPOEBIDL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
