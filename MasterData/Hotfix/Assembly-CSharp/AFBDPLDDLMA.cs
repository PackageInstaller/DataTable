using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class AFBDPLDDLMA : EJFAGBGLCJM
{
	[CompilerGenerated]
	private sealed class DNKIIAHJJNH
	{
		public KIGIFPPMDJM enemyData;

		public uint enemyLevel;

		public DNKIIAHJJNH()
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

		internal void HJKDNBMBIPO()
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)enemyData.BJHIGAPDGBP, (int)enemyLevel);
		}
	}

	public List<OBFJLFIHCGJ> OMNKMALPLKI = new List<OBFJLFIHCGJ>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild COJOFOCAAJL;

	public override void DBBPPHOCLEC()
	{
		AGHHMENBCAK(HJPAABGGOED == OCIEHHIFJED.GuildQuest);
		if (HJPAABGGOED != OCIEHHIFJED.GuildQuest)
		{
			return;
		}
		foreach (OBFJLFIHCGJ item in OMNKMALPLKI)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		DHEFFNPAPKL dataById = LKPKEOCIFAI.HFDKJKIIHHK.GetDataById(Singleton<BGOLELMCJCK>.Instance.BJJDGJBHGNC);
		if (dataById == null)
		{
			return;
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = dataById.CLCCFJJKABH;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			DNKIIAHJJNH CS_0024_003C_003E8__locals6 = new DNKIIAHJJNH();
			if (OMNKMALPLKI.Count <= i)
			{
				OMNKMALPLKI.Add(new OBFJLFIHCGJ(COJOFOCAAJL.GHHMGPGKEBD()));
			}
			OBFJLFIHCGJ oBFJLFIHCGJ = OMNKMALPLKI.get_Item(i);
			CS_0024_003C_003E8__locals6.enemyData = HOMJKCMHFCE.BCAMEMFLENF(jHCFGJPMEPJ.OMLJOLDNBOE[i]);
			CS_0024_003C_003E8__locals6.enemyLevel = Singleton<BGOLELMCJCK>.Instance.ACGHGENHBGP;
			oBFJLFIHCGJ.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.enemyData, 0u, () =>
			{
				Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)CS_0024_003C_003E8__locals6.enemyData.BJHIGAPDGBP, (int)CS_0024_003C_003E8__locals6.enemyLevel);
			});
			oBFJLFIHCGJ.ABAGOKIGIEJ(CS_0024_003C_003E8__locals6.enemyLevel);
		}
	}

	public new void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		COJOFOCAAJL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC");
	}

	public AFBDPLDDLMA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
