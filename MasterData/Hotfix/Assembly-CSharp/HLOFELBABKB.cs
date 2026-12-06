using System.Collections.Generic;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

public class HLOFELBABKB
{
	private class IKNBDNKBECN
	{
		public int IGHHLIHLHKH;

		public Vector2 BEGGJMADLDC;

		public Vector2 PKNACAPIMAD;

		public IKNBDNKBECN()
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

	public static string FJBJIMNABMH = "collosion";

	private static Queue<IKNBDNKBECN> NIFCEJOJMNN = new Queue<IKNBDNKBECN>();

	private static List<IKNBDNKBECN> EAMCOOEDJMN = new List<IKNBDNKBECN>();

	private static List<IKNBDNKBECN> IBINCOMOJCL = new List<IKNBDNKBECN>();

	public static Queue<List<float>> ADAGJHAEMCF = new Queue<List<float>>();

	private const char EEBCKECEKBO = '#';

	public static void CHAENMGOPIE(int INBEPFFJIJG)
	{
		Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().DBLGDPELFAF.FLAEIHHNCPF.IEPOHNAOPPK(INBEPFFJIJG);
	}

	public static float AHGKEBEIDGH(float IMBDBDFDNLH)
	{
		return IMBDBDFDNLH * 1000f;
	}

	public static void HKMILPMODPH(GBKHJPLILON GGDFCADEMHF, GBKHJPLILON OLBACJILOGN)
	{
		if (GGDFCADEMHF.NAMKJOPHMLN() == AOGLOPIJFAP.Charge || OLBACJILOGN.NAMKJOPHMLN() == AOGLOPIJFAP.Charge)
		{
			GGDFCADEMHF.FAPNIPODGDB.isKinematic = true;
			OLBACJILOGN.FAPNIPODGDB.isKinematic = true;
		}
	}

	private static void JLGHDFIDBAH(Vector3 AFEANGCIHIP, float DIJLACIBFFF, float AAMODNFKGFF)
	{
		for (int i = 0; i < 3; i++)
		{
			IKNBDNKBECN iKNBDNKBECN = ((NIFCEJOJMNN.Count <= 0) ? new IKNBDNKBECN() : NIFCEJOJMNN.Dequeue());
			switch (i)
			{
			case 0:
				iKNBDNKBECN.IGHHLIHLHKH = 0;
				iKNBDNKBECN.BEGGJMADLDC = AFEANGCIHIP;
				iKNBDNKBECN.PKNACAPIMAD = new Vector2(DIJLACIBFFF * 2f, AAMODNFKGFF - DIJLACIBFFF * 2f);
				break;
			case 1:
				iKNBDNKBECN.IGHHLIHLHKH = 1;
				iKNBDNKBECN.BEGGJMADLDC = AFEANGCIHIP + new Vector3(0f, (AAMODNFKGFF - DIJLACIBFFF * 2f) * 0.5f, 0f);
				iKNBDNKBECN.PKNACAPIMAD = new Vector2(DIJLACIBFFF, DIJLACIBFFF);
				break;
			case 2:
				iKNBDNKBECN.IGHHLIHLHKH = 1;
				iKNBDNKBECN.BEGGJMADLDC = AFEANGCIHIP - new Vector3(0f, (AAMODNFKGFF - DIJLACIBFFF * 2f) * 0.5f, 0f);
				iKNBDNKBECN.PKNACAPIMAD = new Vector2(DIJLACIBFFF, DIJLACIBFFF);
				break;
			}
			IBINCOMOJCL.Add(iKNBDNKBECN);
		}
	}

	public static LJPIDECHBCG FJAFKHJABON(AIAMOKHKEJG ABOLEMFJCPM, bool JMIBAFKJDJF = true)
	{
		LJPIDECHBCG lJPIDECHBCG = new LJPIDECHBCG();
		if (Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL() == null || ABOLEMFJCPM == null)
		{
			lJPIDECHBCG.AOJLKMGGJCD = false;
			return lJPIDECHBCG;
		}
		if (Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK == null || ABOLEMFJCPM == null)
		{
			lJPIDECHBCG.AOJLKMGGJCD = false;
			return lJPIDECHBCG;
		}
		lJPIDECHBCG.MCECGOJNAPA = ABOLEMFJCPM.JDNBNOOPFOA();
		lJPIDECHBCG.DIODKDCNOPM = ABOLEMFJCPM.KALAKEACIPL();
		lJPIDECHBCG.MAGJOGKMMNO = ABOLEMFJCPM.MLHKADFJLFG();
		lJPIDECHBCG.FMEKEKDLEIB = ABOLEMFJCPM.CKFJEAHGBBK();
		lJPIDECHBCG.BIOFGJEFKFJ = ABOLEMFJCPM.NGNENMAGGEC()?.MLHKADFJLFG() ?? 0f;
		lJPIDECHBCG.NOLFPLKOHNM = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.OOHIGDCLJMD;
		lJPIDECHBCG.AOJLKMGGJCD = JMIBAFKJDJF;
		if (ABOLEMFJCPM.OOFNHKBPKHK.MDKNKKPMLJG == 5)
		{
			int value = 0;
			Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.KDMHANFCLJC.TryGetValue((uint)ABOLEMFJCPM.OOFNHKBPKHK.GPMBFPDHJKH[0], out value);
			lJPIDECHBCG.LOJPMMKFKFJ = value;
		}
		if (ABOLEMFJCPM.OOFNHKBPKHK.MDKNKKPMLJG == 6)
		{
			int value2 = 0;
			Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.KHDMLDOOKIF.TryGetValue(ABOLEMFJCPM.OOFNHKBPKHK.GPMBFPDHJKH[2], out value2);
			lJPIDECHBCG.CHCNGNJPJKN = value2;
		}
		return lJPIDECHBCG;
	}

	public static void PFOGOEGMJHB(OCGAJBLMNAC FOKCCMBPPMC, GBKHJPLILON IGHOKCLHMJE, float LOKMLJIFKIO, int PGDLEPENCMN, bool DFOHHLDOJHC)
	{
		if (IGHOKCLHMJE != null && !(IGHOKCLHMJE.GKDAGPBODOB() <= 0f))
		{
			int num = Mathf.RoundToInt(LOKMLJIFKIO);
			IGHOKCLHMJE.IEPOHNAOPPK(-num);
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().NAEHOKCDHHC(IGHOKCLHMJE.NPOBPNMFFBB.position, num, (EIOGOAGEBBN)PGDLEPENCMN, DFOHHLDOJHC);
			if (IGHOKCLHMJE.GKDAGPBODOB() <= 0f)
			{
				MOCIFMCAHLK(NBCKPKBLDHA.BeforeDead, IGHOKCLHMJE, FOKCCMBPPMC);
				IGHOKCLHMJE.FCLDMJHKEPK(FOKCCMBPPMC);
			}
			KIHNKFAIPAC(IGHOKCLHMJE);
		}
	}

	private static OCGAJBLMNAC FFLCIOPHNLC(OCGAJBLMNAC ACGEGJINAJE)
	{
		if (ACGEGJINAJE != null && ACGEGJINAJE.NPOBPNMFFBB != null)
		{
			return ACGEGJINAJE;
		}
		return Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
	}

	public static bool BKCMJMLJILI(OCGAJBLMNAC FOKCCMBPPMC, GBKHJPLILON IGHOKCLHMJE)
	{
		List<LJPIDECHBCG> list = IGHOKCLHMJE.NONJLMHBFPP();
		HashSet<int> hashSet = FOKCCMBPPMC.NHHEFFJIEGN();
		for (int i = 0; i < list.Count; i++)
		{
			if (hashSet.Contains(list.get_Item(i).MCECGOJNAPA))
			{
				return true;
			}
		}
		return false;
	}

	public static void EICAPONPMMO(OCGAJBLMNAC ACGEGJINAJE, GBKHJPLILON LBIILDINDEP)
	{
		if (!ACGEGJINAJE.ECNLBLFMABN && !ACGEGJINAJE.HDMLNBCKHLJ)
		{
			NHJGJDMDIEN(ACGEGJINAJE, LBIILDINDEP);
		}
	}

	public static float IKGGLHFGFJJ()
	{
		return Random.Range(0f, 100f);
	}

	public static bool MIKNHPJDPHF(GJPAEHGPFOC MKADKIIGJDF, string MMNMDBMPGAN, string NOAFIFBGIOI, List<JMKLFMHKNJN> KBOKJMHFPFK, JMKLFMHKNJN GEEIOAEFEIG)
	{
		if (MKADKIIGJDF == GJPAEHGPFOC.FullScreen || MKADKIIGJDF == GJPAEHGPFOC.Unit)
		{
			return true;
		}
		float dNCCEDHLCFO = LFJCBBNFKIB(MMNMDBMPGAN, KBOKJMHFPFK, GEEIOAEFEIG);
		float num = LFJCBBNFKIB(NOAFIFBGIOI, KBOKJMHFPFK, GEEIOAEFEIG);
		Transform transform = KBOKJMHFPFK.get_Item(KBOKJMHFPFK.Count - 1).NPOBPNMFFBB;
		Transform transform2 = GEEIOAEFEIG.NPOBPNMFFBB;
		if (transform == null || transform2 == null)
		{
			return false;
		}
		Vector3 vector = transform2.position - transform.position;
		switch (MKADKIIGJDF)
		{
		case GJPAEHGPFOC.Square:
		{
			float num2 = num * 0.5f;
			if (Mathf.Abs(vector.x) <= num2 && Mathf.Abs(vector.y) <= num2)
			{
				return true;
			}
			break;
		}
		case GJPAEHGPFOC.Circle:
			if (num * num >= vector.x * vector.x + vector.y * vector.y)
			{
				return true;
			}
			break;
		case GJPAEHGPFOC.Cross:
			if (GEEIOAEFEIG is GBKHJPLILON)
			{
				CapsuleCollider capsuleCollider = (GEEIOAEFEIG as GBKHJPLILON).NIBNOIDMJOB;
				Vector3 localScale = capsuleCollider.transform.localScale;
				return NAPLBAGDAIM(transform.position, dNCCEDHLCFO, num, transform2.position, capsuleCollider.radius, capsuleCollider.height, localScale);
			}
			break;
		}
		return false;
	}

	public static void CDLELAKLDEN(OCGAJBLMNAC ACGEGJINAJE, OPOOFCOIBAB OILBDNPEMKI)
	{
		OILBDNPEMKI.EPBKNOEGOHO++;
		OILBDNPEMKI.LNNLPNAHFGH = true;
		BLJNCDEKHOK(OILBDNPEMKI.BAJPKLKHOBA, ACGEGJINAJE, OILBDNPEMKI);
		if (!ACGEGJINAJE.ECNLBLFMABN && !ACGEGJINAJE.HDMLNBCKHLJ)
		{
			NHJGJDMDIEN(ACGEGJINAJE, OILBDNPEMKI);
		}
	}

	public static void OELEHFLJJDP()
	{
		MOCIFMCAHLK(NBCKPKBLDHA.UpGrade, Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA(), Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA());
	}

	public static GameObject CMNNCJIBLDG(JMKLFMHKNJN HLENOEFFOKD, string ILCCKGIIDBC, MLMFPGBHAHP AMJHFNKBMMH, POFAOJJKLIJ FJGNLLKNIHD, float MICLJJNHJEA, int IHCHOJFOAAJ)
	{
		GameObject gameObject = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().JDPHFDEHFBK(FJBJIMNABMH).gameObject;
		gameObject.name = FJBJIMNABMH + "_" + IHCHOJFOAAJ;
		gameObject.layer = LayerMask.NameToLayer(ILCCKGIIDBC);
		if (FJGNLLKNIHD == POFAOJJKLIJ.Square)
		{
			BoxCollider boxCollider = gameObject.GGIKAPJFCNL<BoxCollider>();
			boxCollider.size = new Vector2(MICLJJNHJEA, MICLJJNHJEA);
			boxCollider.isTrigger = true;
		}
		else
		{
			SphereCollider sphereCollider = gameObject.GGIKAPJFCNL<SphereCollider>();
			sphereCollider.radius = MICLJJNHJEA;
			sphereCollider.isTrigger = true;
		}
		FLOCollisionMono fLOCollisionMono = gameObject.GGIKAPJFCNL<FLOCollisionMono>();
		fLOCollisionMono.CollisionType = AMJHFNKBMMH;
		fLOCollisionMono.HKIHEJNODJG(HLENOEFFOKD);
		return gameObject;
	}

	public static List<JMKLFMHKNJN> NLMJBDAINGK(JMKLFMHKNJN HLENOEFFOKD, NNLNGBBKEAB OKCKKPBICJH, JMKLFMHKNJN GIKCCEJJIDK)
	{
		List<JMKLFMHKNJN> list = new List<JMKLFMHKNJN>();
		switch (OKCKKPBICJH)
		{
		case NNLNGBBKEAB.Target:
			if (GIKCCEJJIDK != null)
			{
				list.Add(GIKCCEJJIDK);
			}
			else
			{
				list.Add(HLENOEFFOKD);
			}
			break;
		case NNLNGBBKEAB.Caster:
			list.Add(HLENOEFFOKD);
			break;
		case NNLNGBBKEAB.OriginalCaster:
		{
			JMKLFMHKNJN jMKLFMHKNJN = HLENOEFFOKD;
			while (jMKLFMHKNJN.BAJPKLKHOBA != null)
			{
				jMKLFMHKNJN = jMKLFMHKNJN.BAJPKLKHOBA;
			}
			list.Add(jMKLFMHKNJN);
			break;
		}
		case NNLNGBBKEAB.Friend:
		{
			if (!(HLENOEFFOKD is GBKHJPLILON))
			{
				break;
			}
			List<GBKHJPLILON> list3 = Singleton<LLDABKLNGOM>.Instance.JJMDLNPKPOJ();
			for (int j = 0; j < list3.Count; j++)
			{
				if (!list3.get_Item(j).LNNLPNAHFGH && list3.get_Item(j).JPHEIIICDCO != (HLENOEFFOKD as GBKHJPLILON).JPHEIIICDCO)
				{
					list.Add(list3.get_Item(j));
				}
			}
			break;
		}
		case NNLNGBBKEAB.Player:
			list.Add(Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA());
			break;
		case NNLNGBBKEAB.Monster:
		{
			List<GBKHJPLILON> list2 = Singleton<LLDABKLNGOM>.Instance.JJMDLNPKPOJ();
			for (int i = 0; i < list2.Count; i++)
			{
				if (!list2.get_Item(i).LNNLPNAHFGH)
				{
					list.Add(list2.get_Item(i));
				}
			}
			break;
		}
		}
		return list;
	}

	public static float LFJCBBNFKIB(string COIDBKAFFGL, List<JMKLFMHKNJN> KBOKJMHFPFK, JMKLFMHKNJN GEEIOAEFEIG)
	{
		if (COIDBKAFFGL.Length <= 0)
		{
			return 0f;
		}
		if (!COIDBKAFFGL.get_Chars(0).Equals('#'))
		{
			return COIDBKAFFGL.PEJFEFKAJNC();
		}
		int num = COIDBKAFFGL.Replace("#", "").BGEHJPHGIKO();
		KICJCHNINPC dataById = LKPKEOCIFAI.JINNMPIMGAJ.GetDataById(num);
		List<float> list = ((ADAGJHAEMCF.Count <= 0) ? new List<float>(3) : ADAGJHAEMCF.Dequeue());
		JMKLFMHKNJN jMKLFMHKNJN = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
		for (int i = 0; i < dataById.OKGDADKEBFL.Count; i++)
		{
			JMKLFMHKNJN jMKLFMHKNJN2;
			if (dataById.KMJELPJKBLC[i] != 1)
			{
				jMKLFMHKNJN2 = ((dataById.KMJELPJKBLC[i] != 2) ? jMKLFMHKNJN : GEEIOAEFEIG);
			}
			else
			{
				jMKLFMHKNJN2 = KBOKJMHFPFK.get_Item(KBOKJMHFPFK.Count - 1);
			}
			float item = jMKLFMHKNJN2.OPODKNHGLMD((LKLMENKHLFH)dataById.OKGDADKEBFL[i]);
			list.Add(item);
		}
		for (int j = 0; j < dataById.JECALPKCGAH.Count; j++)
		{
			JMKLFMHKNJN jMKLFMHKNJN3;
			if (dataById.GEAGHPNHHOL[j] != 1)
			{
				jMKLFMHKNJN3 = ((dataById.GEAGHPNHHOL[j] != 2) ? jMKLFMHKNJN : GEEIOAEFEIG);
			}
			else
			{
				jMKLFMHKNJN3 = KBOKJMHFPFK.get_Item(KBOKJMHFPFK.Count - 1);
			}
			int num2 = jMKLFMHKNJN3.KLLDPAFPGPD(dataById.JECALPKCGAH[j]);
			list.Add(num2);
		}
		Dictionary<uint, int> kDMHANFCLJC = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.KDMHANFCLJC;
		for (int k = 0; k < dataById.OJAKCAPLHAF.Count; k++)
		{
			if (dataById.OJAKCAPLHAF[k] > 0)
			{
				int value = 0;
				kDMHANFCLJC.TryGetValue((uint)dataById.OJAKCAPLHAF[k], out value);
				list.Add(value);
			}
		}
		if (dataById.FAGMGGJEEDO == 1)
		{
			int num3 = Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF;
			list.Add(num3);
		}
		else if (dataById.FAGMGGJEEDO == 2)
		{
			list.Add(Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().GKDAGPBODOB());
		}
		else if (dataById.FAGMGGJEEDO == 3)
		{
			list.Add(Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().BJGCMDALLIH());
		}
		double num4 = 0.0;
		switch ((DFAJHKECAPE)dataById.OOAFEPJDHCB)
		{
		case DFAJHKECAPE.Type_573659255:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 1)
			{
				num4 = (double)list.get_Item(0) * dataById.NBEHIHANDDJ[0];
			}
			break;
		case DFAJHKECAPE.Type_22614477:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = dataById.NBEHIHANDDJ[0] - dataById.NBEHIHANDDJ[1] * (double)list.get_Item(0);
			}
			break;
		case DFAJHKECAPE.Type_972001815:
			if (list.Count >= 3 && dataById.NBEHIHANDDJ.Count >= 4)
			{
				num4 = (dataById.NBEHIHANDDJ[0] * (double)list.get_Item(0) + dataById.NBEHIHANDDJ[1] * (double)list.get_Item(1)) * (dataById.NBEHIHANDDJ[2] * (double)list.get_Item(2) + dataById.NBEHIHANDDJ[3]);
			}
			break;
		case DFAJHKECAPE.Type_934307501:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = dataById.NBEHIHANDDJ[0] * (double)list.get_Item(0) + dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_541456538:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 1)
			{
				num4 = (double)list.get_Item(0) / dataById.NBEHIHANDDJ[0];
			}
			break;
		case DFAJHKECAPE.Type_936230351:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = 0.0 - dataById.NBEHIHANDDJ[0] * (double)list.get_Item(0) - dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_3768:
			if (list.Count >= 1)
			{
				num4 = list.get_Item(0);
			}
			break;
		case DFAJHKECAPE.Type_867366400:
			if (list.Count >= 3 && dataById.NBEHIHANDDJ.Count >= 3)
			{
				num4 = (double)(list.get_Item(0) * list.get_Item(1)) * (dataById.NBEHIHANDDJ[0] * (double)list.get_Item(2) + dataById.NBEHIHANDDJ[1]) / dataById.NBEHIHANDDJ[2];
			}
			break;
		case DFAJHKECAPE.Type_309892101:
			if (list.Count >= 3 && dataById.NBEHIHANDDJ.Count >= 4)
			{
				num4 = (double)list.get_Item(0) * (dataById.NBEHIHANDDJ[0] * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1] * (double)list.get_Item(2) + dataById.NBEHIHANDDJ[2]) / dataById.NBEHIHANDDJ[3];
			}
			break;
		case DFAJHKECAPE.Type_446046565:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 1)
			{
				num4 = (double)(list.get_Item(0) + list.get_Item(1)) + dataById.NBEHIHANDDJ[0];
			}
			break;
		case DFAJHKECAPE.Type_517098394:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = dataById.NBEHIHANDDJ[0] * (double)list.get_Item(0) - dataById.NBEHIHANDDJ[1] * (double)list.get_Item(1);
			}
			break;
		case DFAJHKECAPE.Type_280497823:
			if (list.Count >= 3)
			{
				num4 = list.get_Item(0) + list.get_Item(1) + list.get_Item(2);
			}
			break;
		case DFAJHKECAPE.Type_47013:
			if (list.Count >= 1)
			{
				num4 = 0f - list.get_Item(0);
			}
			break;
		case DFAJHKECAPE.Type_954611591:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = (double)list.get_Item(0) * dataById.NBEHIHANDDJ[0] + (double)list.get_Item(1) * dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_905508425:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 1)
			{
				num4 = (double)list.get_Item(0) + dataById.NBEHIHANDDJ[0];
			}
			break;
		case DFAJHKECAPE.Type_268803038:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 3)
			{
				num4 = (double)list.get_Item(0) * dataById.NBEHIHANDDJ[0] + (double)list.get_Item(1) * dataById.NBEHIHANDDJ[1] + dataById.NBEHIHANDDJ[2];
			}
			break;
		case DFAJHKECAPE.Type_112419557:
			if (list.Count >= 3 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = (double)(list.get_Item(0) + list.get_Item(1)) + (double)list.get_Item(2) * dataById.NBEHIHANDDJ[0] + dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_990381977:
			if (list.Count >= 1 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = dataById.NBEHIHANDDJ[0] - (double)list.get_Item(0) / dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_639805146:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = (double)list.get_Item(0) + dataById.NBEHIHANDDJ[0] * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_383892818:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = dataById.NBEHIHANDDJ[0] * (double)list.get_Item(0) * (dataById.NBEHIHANDDJ[1] + (double)list.get_Item(1));
			}
			break;
		case DFAJHKECAPE.Type_403411143:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 3)
			{
				num4 = (double)list.get_Item(0) * (dataById.NBEHIHANDDJ[0] * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1]) / dataById.NBEHIHANDDJ[2];
			}
			break;
		case DFAJHKECAPE.Type_843630619:
			if (list.Count >= 3 && dataById.NBEHIHANDDJ.Count >= 3)
			{
				num4 = (double)list.get_Item(0) * (dataById.NBEHIHANDDJ[0] * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1] * (double)list.get_Item(2) + dataById.NBEHIHANDDJ[2]);
			}
			break;
		case DFAJHKECAPE.Type_142122595:
			if (list.Count >= 4 && dataById.NBEHIHANDDJ.Count >= 3)
			{
				num4 = (double)list.get_Item(0) * (dataById.NBEHIHANDDJ[0] * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1] * (double)list.get_Item(2) * (double)list.get_Item(3) + dataById.NBEHIHANDDJ[2]);
			}
			break;
		case DFAJHKECAPE.Type_50767001:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = dataById.NBEHIHANDDJ[0] * (double)list.get_Item(0) * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_771904149:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 2)
			{
				num4 = (0.0 - dataById.NBEHIHANDDJ[0]) * (double)list.get_Item(0) * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[1];
			}
			break;
		case DFAJHKECAPE.Type_564300511:
			if (list.Count >= 2 && dataById.NBEHIHANDDJ.Count >= 3)
			{
				num4 = (0.0 - dataById.NBEHIHANDDJ[0]) * (double)list.get_Item(0) - dataById.NBEHIHANDDJ[1] * (double)list.get_Item(1) + dataById.NBEHIHANDDJ[2];
			}
			break;
		}
		list.Clear();
		ADAGJHAEMCF.Enqueue(list);
		if (dataById.AEEHNMDDMAF && num4 > dataById.ENMCPOMCPOP)
		{
			num4 = dataById.ENMCPOMCPOP;
		}
		if (dataById.IIHFJJGGDJJ && num4 < dataById.LLPOPEKHFDJ)
		{
			num4 = dataById.LLPOPEKHFDJ;
		}
		return (float)num4;
	}

	private static void KIHNKFAIPAC(GBKHJPLILON IGHOKCLHMJE)
	{
		if (IGHOKCLHMJE != null && IGHOKCLHMJE.GKDAGPBODOB() <= 0f)
		{
			IGHOKCLHMJE.DHBMJMFFEKP();
		}
	}

	public static void DFAMFDPEEOH(GBKHJPLILON GGDFCADEMHF, GBKHJPLILON OLBACJILOGN)
	{
		if (GGDFCADEMHF.NAMKJOPHMLN() == AOGLOPIJFAP.Charge || OLBACJILOGN.NAMKJOPHMLN() == AOGLOPIJFAP.Charge)
		{
			if (GGDFCADEMHF.NAMKJOPHMLN() != AOGLOPIJFAP.Charge)
			{
				GGDFCADEMHF.FAPNIPODGDB.isKinematic = false;
			}
			if (OLBACJILOGN.NAMKJOPHMLN() != AOGLOPIJFAP.Charge)
			{
				OLBACJILOGN.FAPNIPODGDB.isKinematic = false;
			}
		}
	}

	public static List<float> DPMICCNACOI(int INBEPFFJIJG, float ADIGPBOOPGC)
	{
		List<float> list = new List<float>();
		if (INBEPFFJIJG % 2 == 0)
		{
			for (int i = 0; i < INBEPFFJIJG; i++)
			{
				float item = ADIGPBOOPGC * 0.5f + (float)((i + 1) / 2) * ADIGPBOOPGC * (float)((i % 2 == 0) ? 1 : (-1));
				list.Add(item);
			}
		}
		else
		{
			for (int j = 0; j < INBEPFFJIJG; j++)
			{
				if (j == 0)
				{
					float item2 = 0f;
					list.Add(item2);
				}
				else
				{
					float item3 = (float)((j + 1) / 2) * ADIGPBOOPGC * (float)((j % 2 == 0) ? 1 : (-1));
					list.Add(item3);
				}
			}
		}
		return list;
	}

	public static void GBHCAAMBPON(JOEGAOOCEIA KJJNNBEPGIA)
	{
		IKNOOOPANME iKNOOOPANME = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK;
		int num = KJJNNBEPGIA.DHKKLFBCCFJ.LDDHHGFEBBI;
		int num2 = KJJNNBEPGIA.DHKKLFBCCFJ.PKIPKFPKKEI;
		switch (num)
		{
		case 1:
			iKNOOOPANME.LDGIGHCJCIM += num2;
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LHDFDLKGDBD(num2, iKNOOOPANME.LDGIGHCJCIM);
			return;
		case 2:
			CHAENMGOPIE(num2);
			return;
		case 3:
			iKNOOOPANME.HKLEHDCGJPI += num2;
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LOCGECLNBLI(iKNOOOPANME.HKLEHDCGJPI);
			return;
		}
		uint num3 = KJJNNBEPGIA.DHKKLFBCCFJ.BJHIGAPDGBP;
		if (Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK.KDMHANFCLJC.TryGetValue(num3, out var value))
		{
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.NIFPHLKEBLO((int)num3, value);
		}
	}

	private static bool NHPBKBNLMBI(IKNBDNKBECN CADGOEHHAMD, IKNBDNKBECN HANNFKAALII)
	{
		if (HANNFKAALII.IGHHLIHLHKH == 0)
		{
			return LIJKGOBEPJL(CADGOEHHAMD, HANNFKAALII);
		}
		if (HANNFKAALII.IGHHLIHLHKH == 1)
		{
			return LOCJOHCMPNB(CADGOEHHAMD, HANNFKAALII);
		}
		return false;
	}

	private static void FMAEAKLBHDC(OCGAJBLMNAC FOKCCMBPPMC, GBKHJPLILON IGHOKCLHMJE, OPOOFCOIBAB HHBFCFFGAPI, bool PBNMGNLAPCB = true)
	{
		if ((PBNMGNLAPCB && IGHOKCLHMJE.IMDPDIPEMOD(1, 0, FOKCCMBPPMC)) || IGHOKCLHMJE.GKDAGPBODOB() <= 0f)
		{
			return;
		}
		float num = HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Attack);
		float num2 = HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Hit_Damage_Fix);
		float num3 = HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Hit_Damage_Percent);
		float num4 = IGHOKCLHMJE.OPODKNHGLMD(LKLMENKHLFH.Behit_Damage);
		float num5 = HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Buff_Damage_Percent) - 1f;
		float num6 = HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Buff_Damage_Fix);
		float num7;
		if (PBNMGNLAPCB)
		{
			num7 = ((!BKCMJMLJILI(FOKCCMBPPMC, IGHOKCLHMJE)) ? ((num * num3 + num2) * num4) : ((num * num3 + num2) * (num4 + num5) + num6));
		}
		else
		{
			num7 = num * num4;
		}
		float num8 = HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Crit);
		float num9 = IKGGLHFGFJJ();
		bool dFOHHLDOJHC = false;
		if (num9 <= num8 * 100f)
		{
			num7 *= HHBFCFFGAPI.NPCPBGIJKEM(LKLMENKHLFH.Crit_mult);
			dFOHHLDOJHC = true;
		}
		int num10 = Mathf.RoundToInt(num7);
		IGHOKCLHMJE.IEPOHNAOPPK(-num10);
		if (!(IGHOKCLHMJE.NPOBPNMFFBB == null))
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().NAEHOKCDHHC(IGHOKCLHMJE.NPOBPNMFFBB.position, num10, EIOGOAGEBBN.baseHurt, dFOHHLDOJHC);
			float num11 = ((HHBFCFFGAPI.AFBJKPILLPH != JNJPLOALDLK.ResultProject) ? FOKCCMBPPMC.OPODKNHGLMD(LKLMENKHLFH.Repel_Size) : HHBFCFFGAPI.OPODKNHGLMD(LKLMENKHLFH.Repel_Size));
			float num12 = IGHOKCLHMJE.OPODKNHGLMD(LKLMENKHLFH.Repel_Resist);
			float num13 = num11 - num12;
			if (num13 > 0f)
			{
				Vector3 position = IGHOKCLHMJE.NPOBPNMFFBB.position;
				Vector2 vector = HHBFCFFGAPI.NPOBPNMFFBB.transform.right;
				Vector3 position2 = new Vector3(position.x + vector.x * num13, position.y + vector.y * num13, 0f);
				IGHOKCLHMJE.POADHODGPFC(ALOICNOIAHL.Bullet_Repel, JADBCDLKNMM: true, KJGLHFNLAGN: false);
				IGHOKCLHMJE.NPOBPNMFFBB.position = position2;
				IGHOKCLHMJE.POADHODGPFC(ALOICNOIAHL.Bullet_Repel, JADBCDLKNMM: false, KJGLHFNLAGN: false);
			}
			if (IGHOKCLHMJE.GKDAGPBODOB() <= 0f)
			{
				MOCIFMCAHLK(NBCKPKBLDHA.BeforeDead, IGHOKCLHMJE, FOKCCMBPPMC);
				IGHOKCLHMJE.FCLDMJHKEPK(FOKCCMBPPMC);
				KIHNKFAIPAC(IGHOKCLHMJE);
			}
		}
	}

	private static bool LOCJOHCMPNB(IKNBDNKBECN HFCGHBEINHB, IKNBDNKBECN KLHFDNCHEEM)
	{
		Vector2 vector = KLHFDNCHEEM.BEGGJMADLDC - HFCGHBEINHB.BEGGJMADLDC;
		float x = Mathf.Abs(vector.x);
		float y = Mathf.Abs(vector.y);
		Vector2 vector2 = new Vector2(x, y);
		Vector2 vector3 = HFCGHBEINHB.PKNACAPIMAD * 0.5f;
		Vector2 vector4 = vector2 - vector3;
		if (vector4.x < 0f)
		{
			vector4 = new Vector2(0f, vector4.y);
		}
		if (vector4.y < 0f)
		{
			vector4 = new Vector2(vector4.x, 0f);
		}
		return vector4.x * vector4.x + vector4.y * vector4.y <= KLHFDNCHEEM.PKNACAPIMAD.x * KLHFDNCHEEM.PKNACAPIMAD.x;
	}

	private static bool LIJKGOBEPJL(IKNBDNKBECN CADGOEHHAMD, IKNBDNKBECN HANNFKAALII)
	{
		float num = CADGOEHHAMD.BEGGJMADLDC.x - CADGOEHHAMD.PKNACAPIMAD.x / 2f;
		float num2 = CADGOEHHAMD.BEGGJMADLDC.x + CADGOEHHAMD.PKNACAPIMAD.x / 2f;
		float num3 = CADGOEHHAMD.BEGGJMADLDC.y - CADGOEHHAMD.PKNACAPIMAD.y / 2f;
		float num4 = CADGOEHHAMD.BEGGJMADLDC.y + CADGOEHHAMD.PKNACAPIMAD.y / 2f;
		float num5 = HANNFKAALII.BEGGJMADLDC.x - HANNFKAALII.PKNACAPIMAD.x / 2f;
		float num6 = HANNFKAALII.BEGGJMADLDC.x + HANNFKAALII.PKNACAPIMAD.x / 2f;
		float num7 = HANNFKAALII.BEGGJMADLDC.y - HANNFKAALII.PKNACAPIMAD.y / 2f;
		float num8 = HANNFKAALII.BEGGJMADLDC.y + HANNFKAALII.PKNACAPIMAD.y / 2f;
		if (num2 > num5 && num < num6 && num4 > num7)
		{
			return num3 < num8;
		}
		return false;
	}

	public static void BLJNCDEKHOK(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN GEEIOAEFEIG, OPOOFCOIBAB OILBDNPEMKI)
	{
		if (OILBDNPEMKI.AFBJKPILLPH == JNJPLOALDLK.ResultProject)
		{
			for (int i = 0; i < OILBDNPEMKI.BMCLDKOFEHC.Count; i++)
			{
				Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)OILBDNPEMKI.BMCLDKOFEHC.get_Item(i), EBMBKEMFICN, 1, 0f, GEEIOAEFEIG);
			}
		}
	}

	public static float HCLHNOJNOJK(float IMBDBDFDNLH)
	{
		return IMBDBDFDNLH * 0.001f;
	}

	private static void OPNOCDIOPHC(Vector3 OJDMOMFLBGC, float DNCCEDHLCFO, float KCMACCCCOMI)
	{
		for (int i = 0; i < 2; i++)
		{
			IKNBDNKBECN iKNBDNKBECN = ((NIFCEJOJMNN.Count <= 0) ? new IKNBDNKBECN() : NIFCEJOJMNN.Dequeue());
			iKNBDNKBECN.IGHHLIHLHKH = 0;
			iKNBDNKBECN.BEGGJMADLDC = OJDMOMFLBGC;
			float num = DNCCEDHLCFO + KCMACCCCOMI * 2f;
			if (i == 0)
			{
				iKNBDNKBECN.PKNACAPIMAD = new Vector2(DNCCEDHLCFO, num);
			}
			else
			{
				iKNBDNKBECN.PKNACAPIMAD = new Vector2(num, DNCCEDHLCFO);
			}
			EAMCOOEDJMN.Add(iKNBDNKBECN);
		}
	}

	public static void JMAMDKGHJHI(JMKLFMHKNJN HLENOEFFOKD, Transform OCCBKEOMPOK)
	{
		OCCBKEOMPOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		List<Collider> list = OCCBKEOMPOK.NCABPDCMOAC<Collider>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).enabled)
			{
				list.get_Item(i).transform.GGIKAPJFCNL<FLOCollisionMono>().HKIHEJNODJG(HLENOEFFOKD);
			}
		}
	}

	public static void GMLFGADFFBN(GBKHJPLILON LBIILDINDEP, OPOOFCOIBAB OILBDNPEMKI)
	{
		if (!OILBDNPEMKI.EELPIIMPJEJ(LBIILDINDEP))
		{
			return;
		}
		OILBDNPEMKI.KGEIFJPLHGK(LBIILDINDEP);
		if (OILBDNPEMKI.BAJPKLKHOBA is OCGAJBLMNAC oCGAJBLMNAC)
		{
			LBIILDINDEP.NIAFGEAHGDC(FFLCIOPHNLC(oCGAJBLMNAC));
			bool pBNMGNLAPCB = true;
			float num;
			if (OILBDNPEMKI.AFBJKPILLPH == JNJPLOALDLK.ResultProject)
			{
				pBNMGNLAPCB = false;
				num = OILBDNPEMKI.OPODKNHGLMD(LKLMENKHLFH.Bullet_Collision);
			}
			else
			{
				num = OILBDNPEMKI.NPCPBGIJKEM(LKLMENKHLFH.Bullet_Collision);
				MOCIFMCAHLK(NBCKPKBLDHA.BulletHitWithBuffId, oCGAJBLMNAC, LBIILDINDEP);
				MOCIFMCAHLK(NBCKPKBLDHA.BulletHited, oCGAJBLMNAC, LBIILDINDEP);
			}
			OILBDNPEMKI.EPBKNOEGOHO++;
			if ((float)OILBDNPEMKI.EPBKNOEGOHO >= num)
			{
				OILBDNPEMKI.LNNLPNAHFGH = true;
			}
			LBIILDINDEP.FBCFIPGBMFJ(FFLCIOPHNLC(oCGAJBLMNAC));
			MOCIFMCAHLK(NBCKPKBLDHA.BeHit, LBIILDINDEP, oCGAJBLMNAC);
			if (OILBDNPEMKI.AFBJKPILLPH == JNJPLOALDLK.ResultProject)
			{
				BLJNCDEKHOK(oCGAJBLMNAC, LBIILDINDEP, OILBDNPEMKI);
			}
			else
			{
				FMAEAKLBHDC(oCGAJBLMNAC, LBIILDINDEP, OILBDNPEMKI, pBNMGNLAPCB);
			}
		}
	}

	private static bool NAPLBAGDAIM(Vector3 OJDMOMFLBGC, float DNCCEDHLCFO, float KCMACCCCOMI, Vector3 AFEANGCIHIP, float DIJLACIBFFF, float AAMODNFKGFF, Vector3 NLEPJEHDPIN)
	{
		EAMCOOEDJMN.Clear();
		IBINCOMOJCL.Clear();
		OPNOCDIOPHC(OJDMOMFLBGC, DNCCEDHLCFO, KCMACCCCOMI);
		JLGHDFIDBAH(AFEANGCIHIP, DIJLACIBFFF * NLEPJEHDPIN.x, AAMODNFKGFF * NLEPJEHDPIN.y);
		for (int i = 0; i < EAMCOOEDJMN.Count; i++)
		{
			for (int j = 0; j < IBINCOMOJCL.Count; j++)
			{
				if (NHPBKBNLMBI(EAMCOOEDJMN.get_Item(i), IBINCOMOJCL.get_Item(j)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void NHJGJDMDIEN(OCGAJBLMNAC ACGEGJINAJE, JMKLFMHKNJN HLENOEFFOKD)
	{
		if (!ACGEGJINAJE.HDMLNBCKHLJ && !(ACGEGJINAJE.GKDAGPBODOB() <= 0f) && !ACGEGJINAJE.IMDPDIPEMOD(1, 0, HLENOEFFOKD))
		{
			if (ACGEGJINAJE.CBIOPCCOCMM() > 0f)
			{
				MOCIFMCAHLK(NBCKPKBLDHA.SheildHpExpend, ACGEGJINAJE, HLENOEFFOKD);
				ACGEGJINAJE.KIFADHFNBBN = true;
			}
			else
			{
				ACGEGJINAJE.KIFADHFNBBN = false;
			}
			CHAENMGOPIE(-1);
			MOCIFMCAHLK(NBCKPKBLDHA.BeHit, ACGEGJINAJE, HLENOEFFOKD);
			if (ACGEGJINAJE.GKDAGPBODOB() <= 0f)
			{
				KABFGAGGGIN();
				return;
			}
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().AEDMMKOEPPN(EDNEFFPMJNJ.SubPlayerHp);
			ACGEGJINAJE.KPDPONOBBEM(NECKPKCEBJM: true);
		}
	}

	private static (float, float) GDGFLBHJFFE(Transform OCCBKEOMPOK)
	{
		CapsuleCollider component = OCCBKEOMPOK.GetComponent<CapsuleCollider>();
		float num = 1f;
		if (component.direction == 0)
		{
			num = OCCBKEOMPOK.localScale.x;
		}
		else if (component.direction == 1)
		{
			num = OCCBKEOMPOK.localScale.y;
		}
		else if (component.direction == 2)
		{
			num = OCCBKEOMPOK.localScale.z;
		}
		float item = component.radius * 2f * num;
		float item2 = component.height * num;
		return (item, item2);
	}

	public static void MOCIFMCAHLK(NBCKPKBLDHA PEDPBELODOD, JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		if (EBMBKEMFICN == null)
		{
			return;
		}
		List<ANKGNOJFCMD> list = EBMBKEMFICN.GBNIJONFLOD(PEDPBELODOD);
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<ANKGNOJFCMD> list2 = new List<ANKGNOJFCMD>(list);
		for (int i = 0; i < list2.Count; i++)
		{
			if (!list2.get_Item(i).LNNLPNAHFGH && !EBMBKEMFICN.LNNLPNAHFGH)
			{
				list2.get_Item(i).MOCIFMCAHLK(EBMBKEMFICN, CADAAEOBODM);
			}
		}
	}

	public static void KABFGAGGGIN()
	{
		Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.GIDEHOJLNNB(CMAOBAABMGF.BattleEnd);
		Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
	}

	public HLOFELBABKB()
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
