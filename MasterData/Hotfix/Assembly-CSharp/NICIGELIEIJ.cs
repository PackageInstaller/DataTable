using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class NICIGELIEIJ
{
	[CompilerGenerated]
	private sealed class BCIJOBOPJLD
	{
		public GameObject mainUi;

		internal void NGJCDBMLPHK()
		{
			mainUi.SetActive(value: false);
		}

		public BCIJOBOPJLD()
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

		internal void MHINNNHHONK()
		{
			mainUi.SetActive(value: true);
		}
	}

	private EPGMGGKBELD IBMLHAMCDAJ;

	private Dictionary<NODFEJPDEFA, Action<IIOGOAAHIJH>> IADLDJHNPGO = new Dictionary<NODFEJPDEFA, Action<IIOGOAAHIJH>>();

	private void OEKEHCBNJPF(IIOGOAAHIJH KMKEGIIBOND)
	{
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
		bool flag2 = KMKEGIIBOND.JAJMEIBNDNP.HGBBGCEMIAB;
		bool flag3 = KMKEGIIBOND.JAJMEIBNDNP.NBENPAHOFLF;
		if (!flag && !flag2 && !flag3)
		{
			MEJLAAEMNJB bOPHBKDDLNI = new MEJLAAEMNJB(886, null);
			BINKAFDADCM(bOPHBKDDLNI);
		}
		CNJLDOANJPF(KMKEGIIBOND.JAJMEIBNDNP);
	}

	private void CNJLDOANJPF(PKEIDBJMCGH JAJMEIBNDNP)
	{
		if (!JAJMEIBNDNP.NBENPAHOFLF)
		{
			return;
		}
		(bool, int, int, int) tuple = (true, 271309, 271310, 271311);
		new MEJLAAEMNJB(887, tuple).DKFGGMGIDHM(IHFBLBCKPEO.DzStart);
		uint num = JAJMEIBNDNP.NIGNAOPNOIE;
		NOGLOCMNNPG dataById = LKPKEOCIFAI.HNGKHKHEJIF.GetDataById(num, ignoreEmpty: true);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.ADOMOOMLOKK.GetDataById(dataById?.MNBFCJFELOK ?? 0, ignoreEmpty: true)?.AALIAMJAFOK;
		if (repeatedField == null)
		{
			return;
		}
		foreach (uint item in repeatedField)
		{
			FAMGANGLKCF dataById2 = LKPKEOCIFAI.ABGIDPJPBIM.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null)
			{
				new MEJLAAEMNJB(888, dataById2).DKFGGMGIDHM(IHFBLBCKPEO.DzMainTipsDialog);
			}
		}
	}

	public void BINKAFDADCM(BPDMJCEPANF BOPHBKDDLNI)
	{
		IBMLHAMCDAJ.BINKAFDADCM(IHFBLBCKPEO.DzStart, BOPHBKDDLNI);
	}

	private void OFCDAOFPOBF(IIOGOAAHIJH KMKEGIIBOND)
	{
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
		bool flag2 = KMKEGIIBOND.JAJMEIBNDNP.HGBBGCEMIAB;
		if (!flag && !flag2)
		{
			IKBFFDJMNDL(KMKEGIIBOND.JAJMEIBNDNP);
			MEJLAAEMNJB bOPHBKDDLNI = new MEJLAAEMNJB(878, null);
			BINKAFDADCM(bOPHBKDDLNI);
		}
	}

	private void DGCIHLJCHEP(IIOGOAAHIJH KMKEGIIBOND)
	{
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
		bool flag2 = KMKEGIIBOND.JAJMEIBNDNP.HGBBGCEMIAB;
		if (!flag && !flag2)
		{
			MEJLAAEMNJB bOPHBKDDLNI = new MEJLAAEMNJB(878, null);
			BINKAFDADCM(bOPHBKDDLNI);
		}
	}

	private void KGEOIHEDIJG(IIOGOAAHIJH KMKEGIIBOND)
	{
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
		bool flag2 = KMKEGIIBOND.JAJMEIBNDNP.HGBBGCEMIAB;
		if (!flag && !flag2)
		{
			MEJLAAEMNJB bOPHBKDDLNI = new MEJLAAEMNJB(878, null);
			BINKAFDADCM(bOPHBKDDLNI);
		}
	}

	private void IKBFFDJMNDL(PKEIDBJMCGH JAJMEIBNDNP)
	{
		if (!LKPKEOCIFAI.PBIPEICHMBH.GetDataById(JAJMEIBNDNP.BJJDGJBHGNC).GBGIGJENIDF)
		{
			return;
		}
		foreach (AICIAJGHLKO item in LKPKEOCIFAI.BBHPENANLDN.GetList())
		{
			if (Singleton<EBNLCPEGKCN>.Instance.CHDFDGDMIHC(item.IHCHOJFOAAJ) > 0)
			{
				break;
			}
		}
	}

	private void MACECGAGKDL(IIOGOAAHIJH KMKEGIIBOND)
	{
		bool flag = DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame);
		bool flag2 = KMKEGIIBOND.JAJMEIBNDNP.HGBBGCEMIAB;
		if (!flag && !flag2)
		{
			MEJLAAEMNJB bOPHBKDDLNI = new MEJLAAEMNJB(878, null);
			BINKAFDADCM(bOPHBKDDLNI);
		}
	}

	public NICIGELIEIJ(EPGMGGKBELD IBMLHAMCDAJ)
	{
		this.IBMLHAMCDAJ = IBMLHAMCDAJ;
		IADLDJHNPGO.Add(NODFEJPDEFA.DzQuest, MACECGAGKDL);
		IADLDJHNPGO.Add(NODFEJPDEFA.DzInfinity, OFCDAOFPOBF);
		IADLDJHNPGO.Add(NODFEJPDEFA.DzExplore, KGEOIHEDIJG);
		IADLDJHNPGO.Add(NODFEJPDEFA.DzCar, OEKEHCBNJPF);
		IADLDJHNPGO.Add(NODFEJPDEFA.DzRogue, DGCIHLJCHEP);
		IADLDJHNPGO.Add(NODFEJPDEFA.DzWeekly, MACECGAGKDL);
		IADLDJHNPGO.Add(NODFEJPDEFA.DzEthnic, MACECGAGKDL);
	}

	public void IAEAODFINFO(GameObject OEIGDLFHLBG)
	{
		BCIJOBOPJLD bCIJOBOPJLD = new BCIJOBOPJLD();
		bCIJOBOPJLD.mainUi = OEIGDLFHLBG;
		OKJKJNMNNEL bOPHBKDDLNI = new OKJKJNMNNEL(() =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.InitDzProgress);
		});
		BINKAFDADCM(bOPHBKDDLNI);
		OKJKJNMNNEL bOPHBKDDLNI2 = new OKJKJNMNNEL(() =>
		{
			bCIJOBOPJLD.mainUi.SetActive(value: false);
		});
		BINKAFDADCM(bOPHBKDDLNI2);
		IIOGOAAHIJH iIOGOAAHIJH = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as IIOGOAAHIJH;
		if (iIOGOAAHIJH != null && IADLDJHNPGO.TryGetValue(iIOGOAAHIJH.JAJMEIBNDNP.OJAABOLCFIE, out var value))
		{
			value(iIOGOAAHIJH);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC($"not find UIProcess by type:{iIOGOAAHIJH.JAJMEIBNDNP.OJAABOLCFIE}");
		}
		OKJKJNMNNEL bOPHBKDDLNI3 = new OKJKJNMNNEL(() =>
		{
			bCIJOBOPJLD.mainUi.SetActive(value: true);
		});
		BINKAFDADCM(bOPHBKDDLNI3);
		OKJKJNMNNEL bOPHBKDDLNI4 = new OKJKJNMNNEL(() =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.InitDzProgress);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000022u, null);
		});
		BINKAFDADCM(bOPHBKDDLNI4);
		BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.HJDKIFCBDPH?.KJODNNNEFBG();
	}
}
