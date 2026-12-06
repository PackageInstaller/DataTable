using System.Collections.Generic;
using UnityEngine;

public static class KOGHHNJMGHO
{
	private static float OFNFNFIGCPN(Vector3 IMBDBDFDNLH)
	{
		return Mathf.Max(IMBDBDFDNLH.x, Mathf.Max(IMBDBDFDNLH.y, IMBDBDFDNLH.z));
	}

	public static BNLDIHEGMIB FDPOFNJOGNF(EEICMLOMBMA DGOMDDPAONH, Vector3 OPADFCOKLIM, Vector3 NLEPJEHDPIN)
	{
		if (DGOMDDPAONH == null)
		{
			return null;
		}
		(Vector3, Vector3, JJHIGFGHGMP) tuple = DGOMDDPAONH.OFOBBEKPPFB();
		Vector3 mKEMAJFGGCH = Vector3.Scale(tuple.Item2, NLEPJEHDPIN);
		Vector3 vector = GILFOBPFLDA(NLEPJEHDPIN);
		return tuple.Item3 switch
		{
			JJHIGFGHGMP.Cube => new KBKAGNHHHOB(OPADFCOKLIM, mKEMAJFGGCH, Vector3.Scale(tuple.Item1, vector)), 
			JJHIGFGHGMP.Sphere => new FPHGDKJCODL(OPADFCOKLIM, mKEMAJFGGCH, tuple.Item1.x * OFNFNFIGCPN(vector)), 
			_ => DGOMDDPAONH.FJABCJPEOOM(OPADFCOKLIM), 
		};
	}

	public static GBKHGKCNLLH.ICBOBKCDFBF[] PFIMDBDIKDN(GBKHGKCNLLH.ICBOBKCDFBF[] HCPEGCJLEOB, Vector3 NLEPJEHDPIN)
	{
		if (HCPEGCJLEOB == null)
		{
			return null;
		}
		GBKHGKCNLLH.ICBOBKCDFBF[] array = new GBKHGKCNLLH.ICBOBKCDFBF[HCPEGCJLEOB.Length];
		Vector3 vector = GILFOBPFLDA(NLEPJEHDPIN);
		float num = OFNFNFIGCPN(vector);
		for (int i = 0; i < HCPEGCJLEOB.Length; i++)
		{
			GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = HCPEGCJLEOB[i];
			if (iCBOBKCDFBF != null)
			{
				array[i] = new GBKHGKCNLLH.ICBOBKCDFBF
				{
					NLCEOGLCJCH = iCBOBKCDFBF.NLCEOGLCJCH,
					LLNFIDOBHCG = Vector3.Scale(iCBOBKCDFBF.LLNFIDOBHCG, NLEPJEHDPIN),
					OCIPEFDNGOB = ((iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Sphere) ? (iCBOBKCDFBF.OCIPEFDNGOB * num) : Vector3.Scale(iCBOBKCDFBF.OCIPEFDNGOB, vector))
				};
			}
		}
		return array;
	}

	public static bool KICPMDMEJON<T>(this JFKCECHCMMP FJPEDDJOIPP, out T ADKOJCBHAGK) where T : JFKCECHCMMP
	{
		if (FJPEDDJOIPP is T val)
		{
			ADKOJCBHAGK = val;
			return true;
		}
		if (FJPEDDJOIPP is AGIDMJMDBGA aGIDMJMDBGA && aGIDMJMDBGA.GMKIAOMPEAK<T>(out ADKOJCBHAGK))
		{
			return true;
		}
		ADKOJCBHAGK = default;
		return false;
	}

	public static bool JBDHNJBNNEA(string BLBAOLKJKLI, out EEICMLOMBMA DGOMDDPAONH)
	{
		if (string.IsNullOrWhiteSpace(BLBAOLKJKLI))
		{
			if (IAFIIOHONGP.MKAAGLIIIPI("Collider:" + BLBAOLKJKLI))
			{
				ICGIBJMKKJL.JDBICMFCDPD("Collider 格式错误（必须为 Type|Offset|Volume）：" + BLBAOLKJKLI);
			}
			DGOMDDPAONH = new FJBKCMNFPNC(1f, Vector3.zero);
			return false;
		}
		string[] array = BLBAOLKJKLI.Split('|');
		if (array.Length != 3)
		{
			if (IAFIIOHONGP.MKAAGLIIIPI("Collider:" + BLBAOLKJKLI))
			{
				ICGIBJMKKJL.JDBICMFCDPD("Collider 格式错误（必须为 Type|Offset|Volume）：" + BLBAOLKJKLI);
			}
			DGOMDDPAONH = new FJBKCMNFPNC(1f, Vector3.zero);
			return false;
		}
		bool flag = uint.TryParse(array[0], out var result);
		if (!flag)
		{
			ICGIBJMKKJL.JDBICMFCDPD("Type 格式错误,不能转为int ：" + array[0]);
			DGOMDDPAONH = new FJBKCMNFPNC(1f, Vector3.zero);
			return false;
		}
		string[] array2 = array[1].Split(',');
		if (array2.Length != 3)
		{
			ICGIBJMKKJL.JDBICMFCDPD("Offset 格式错误（必须为 x,y,z）：" + array[1]);
			DGOMDDPAONH = new FJBKCMNFPNC(1f, Vector3.zero);
			return false;
		}
		flag &= int.TryParse(array2[0], out var result2);
		flag &= int.TryParse(array2[1], out var result3);
		if (!(flag & int.TryParse(array2[2], out var result4)))
		{
			ICGIBJMKKJL.JDBICMFCDPD("Offset 格式错误,其中有值不能转为int ：" + array[1]);
			DGOMDDPAONH = new FJBKCMNFPNC(1f, Vector3.zero);
			return false;
		}
		Vector3 mKEMAJFGGCH = new Vector3((float)result2 * 0.01f, (float)result3 * 0.01f, (float)result4 * 0.01f);
		string[] array3 = array[2].Split(',');
		switch (result)
		{
		case 2u:
		{
			if (array3.Length != 1 || !uint.TryParse(array3[0], out var result8))
			{
				ICGIBJMKKJL.JDBICMFCDPD("Sphere 的 Volume 只能填写半径：" + array[2]);
				DGOMDDPAONH = new FJBKCMNFPNC(1f, mKEMAJFGGCH);
				return false;
			}
			DGOMDDPAONH = new FJBKCMNFPNC((float)result8 * 0.01f, mKEMAJFGGCH);
			return true;
		}
		case 1u:
		{
			if (array3.Length != 3 || !uint.TryParse(array3[0], out var result5) || !uint.TryParse(array3[1], out var result6) || !uint.TryParse(array3[2], out var result7))
			{
				ICGIBJMKKJL.JDBICMFCDPD("Box 的 Volume 必须填写 SizeX,SizeY,SizeZ：" + array[2]);
				DGOMDDPAONH = new BOJKJFBNNLK(new Vector3(1f, 1f, 1f), mKEMAJFGGCH);
				return false;
			}
			DGOMDDPAONH = new BOJKJFBNNLK(new Vector3((float)result5 * 0.01f, (float)result6 * 0.01f, (float)result7 * 0.01f), mKEMAJFGGCH);
			return true;
		}
		default:
			ICGIBJMKKJL.JDBICMFCDPD($"未知的 Collider 类型：{result}");
			DGOMDDPAONH = new FJBKCMNFPNC(1f, Vector3.zero);
			return false;
		}
	}

	public static bool PCCLEODHGHN(CGKHNJMOKCF EBFPIMBCJIN)
	{
		if (EBFPIMBCJIN.AKFBPHIKGDJ == null || EBFPIMBCJIN.AKFBPHIKGDJ.MBFMPGDLIKN != 13)
		{
			return false;
		}
		List<HIHIFAFGBPG> list = DMAIBPDOCDD.OHHLCBNLLHK.IPCMKEAENFD(EBFPIMBCJIN.EJNJEKKMDMC);
		if (list == null || list.Count == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[EsItem拾取] 掉落数据未就绪, entityId:{EBFPIMBCJIN.EJNJEKKMDMC}");
			return false;
		}
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).AFFJPPPMDLD)
			{
				if (num2 < 0)
				{
					num2 = i;
				}
				num++;
			}
		}
		return num == 1;
	}

	public static bool GMJIFEDNBKB(string BLBAOLKJKLI, out GBKHGKCNLLH.ICBOBKCDFBF[] HCPEGCJLEOB)
	{
		bool flag = LMKFPIAPCCP(BLBAOLKJKLI, out var FKEIBFINEJB);
		if (flag)
		{
			HCPEGCJLEOB = new GBKHGKCNLLH.ICBOBKCDFBF[FKEIBFINEJB.Count];
			for (int i = 0; i < FKEIBFINEJB.Count; i++)
			{
				(Vector3, Vector3, JJHIGFGHGMP) tuple = FKEIBFINEJB.get_Item(i).OFOBBEKPPFB();
				GBKHGKCNLLH.ICBOBKCDFBF[] obj = HCPEGCJLEOB;
				int num = i;
				GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = new GBKHGKCNLLH.ICBOBKCDFBF
				{
					NLCEOGLCJCH = tuple.Item3,
					LLNFIDOBHCG = tuple.Item2
				};
				(iCBOBKCDFBF.OCIPEFDNGOB, _, _) = tuple;
				obj[num] = iCBOBKCDFBF;
			}
		}
		else
		{
			HCPEGCJLEOB = null;
		}
		return flag;
	}

	public static bool KFEKDACBHJA<T>(this JFKCECHCMMP FJPEDDJOIPP, ref List<T> ADKOJCBHAGK) where T : JFKCECHCMMP
	{
		if (FJPEDDJOIPP is T item)
		{
			if (ADKOJCBHAGK == null)
			{
				ADKOJCBHAGK = new List<T>();
			}
			ADKOJCBHAGK.Add(item);
		}
		else if (FJPEDDJOIPP is AGIDMJMDBGA aGIDMJMDBGA)
		{
			aGIDMJMDBGA.JFBHFONJBPJ(ref ADKOJCBHAGK);
		}
		return ADKOJCBHAGK != null;
	}

	public static bool CKHPDHPKMNA(CGKHNJMOKCF EBFPIMBCJIN)
	{
		if (EBFPIMBCJIN.AKFBPHIKGDJ == null)
		{
			return false;
		}
		uint item = EBFPIMBCJIN.AKFBPHIKGDJ.MBFMPGDLIKN;
		return LKPKEOCIFAI.PBKDJDIEMAG.LNOBJCMKKIO.Contains(item);
	}

	public static bool LMKFPIAPCCP(string BLBAOLKJKLI, out List<EEICMLOMBMA> FKEIBFINEJB)
	{
		FKEIBFINEJB = new List<EEICMLOMBMA>();
		if (string.IsNullOrWhiteSpace(BLBAOLKJKLI))
		{
			JBDHNJBNNEA(BLBAOLKJKLI, out var DGOMDDPAONH);
			FKEIBFINEJB.Add(DGOMDDPAONH);
			return false;
		}
		bool flag = true;
		string[] array = BLBAOLKJKLI.Split(';');
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				flag = false;
				continue;
			}
			bool flag2 = JBDHNJBNNEA(text.Trim(), out var DGOMDDPAONH2);
			flag &= flag2;
			if (flag2)
			{
				FKEIBFINEJB.Add(DGOMDDPAONH2);
			}
		}
		if (FKEIBFINEJB.Count == 0)
		{
			FKEIBFINEJB.Add(new FJBKCMNFPNC(1f, Vector3.zero));
			return false;
		}
		return flag;
	}

	private static JFKCECHCMMP OCOAPHOOADG(string BLBAOLKJKLI)
	{
		if (string.IsNullOrWhiteSpace(BLBAOLKJKLI))
		{
			return new BMCBAGNMNOB();
		}
		string[] array = BLBAOLKJKLI.Split('|');
		if (array.Length == 1)
		{
			JFKCECHCMMP jFKCECHCMMP = LDMNFIGELPC(array[0]);
			if (jFKCECHCMMP == null)
			{
				return new BMCBAGNMNOB();
			}
			return jFKCECHCMMP;
		}
		List<JFKCECHCMMP> list = new List<JFKCECHCMMP>();
		for (int i = 0; i < array.Length; i++)
		{
			JFKCECHCMMP jFKCECHCMMP2 = LDMNFIGELPC(array[i]);
			if (jFKCECHCMMP2 != null)
			{
				list.Add(jFKCECHCMMP2);
			}
		}
		if (list.Count == 0)
		{
			return new BMCBAGNMNOB();
		}
		if (list.Count == 1)
		{
			return list.get_Item(0);
		}
		return new HPJOIOOJDEI(list.ToArray());
	}

	public static void HPGFOIMBOID(uint MKCJOCBBDMM, uint DFEOLOMNKLF)
	{
		bool flag = DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ);
		bool flag2 = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.PLKJMBMCCDK(MKCJOCBBDMM, DFEOLOMNKLF, !flag) ?? false;
		if (flag)
		{
			DKCCIKDMMLJ.EFNIKCHMADF.HPGFOIMBOID(DFEOLOMNKLF);
		}
		else if (!flag2)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[InteractHp] AOI runtime state not found, id:{MKCJOCBBDMM}, hp:{DFEOLOMNKLF}");
		}
	}

	private static Vector3 GILFOBPFLDA(Vector3 IMBDBDFDNLH)
	{
		return new Vector3(Mathf.Abs(IMBDBDFDNLH.x), Mathf.Abs(IMBDBDFDNLH.y), Mathf.Abs(IMBDBDFDNLH.z));
	}

	public static MELNGAHFKKB LIAAIIDOJCC(string MFODFPIINOK, string HODCFKOMJGB)
	{
		JFKCECHCMMP dFDGMMHKHGI = OCOAPHOOADG(MFODFPIINOK);
		GNJOLCEGFNA kMJFHKHIHJC = AMPFAJECDFB(HODCFKOMJGB);
		return new MELNGAHFKKB
		{
			DFDGMMHKHGI = dFDGMMHKHGI,
			KMJFHKHIHJC = kMJFHKHIHJC
		};
	}

	public static GFPKAOMCCAD EEKLDNNEKOI(int PAPJDGEPNMB, string[] KOEPIHFFDIL)
	{
		switch (PAPJDGEPNMB)
		{
		case 1:
			return new DHKECFLINOK();
		case 2:
			return new LKLNFIHAGDG(Vector3.zero);
		case 3:
			return new JMJLAJKPADI();
		case 5:
		{
			uint.TryParse(KOEPIHFFDIL[1], out var result7);
			return new HLICEOPIAPJ(result7);
		}
		case 6:
		{
			uint.TryParse(KOEPIHFFDIL[1], out var result8);
			return new LBAEPBDNNMN(result8);
		}
		case 8:
		{
			string[] array = KOEPIHFFDIL[1].Split(',');
			int result5 = 0;
			int result6 = 0;
			if (array.Length == 0 || !int.TryParse(array[0], out result5))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsIobjResult.SpreadAlert 参数无法解析传播范围：" + KOEPIHFFDIL[1]);
			}
			if (array.Length <= 1 || !int.TryParse(array[1], out result6))
			{
				ICGIBJMKKJL.JDBICMFCDPD("EsIobjResult.SpreadAlert 参数无法解析警戒值：" + KOEPIHFFDIL[1]);
			}
			return new PGNBJAECKNI(result5, result6);
		}
		case 10:
			return new CENAKNHDEOL();
		case 11:
			return new MKMOPKOBNGA();
		case 12:
		{
			uint.TryParse(KOEPIHFFDIL[1], out var result4);
			return new COOIJHPBPHP(result4);
		}
		case 13:
		{
			uint.TryParse(KOEPIHFFDIL[1], out var result3);
			return new NHHAGHNIONO(result3);
		}
		case 15:
			return new GBFOMDCGBMH();
		case 16:
			return new HKFBCCKANOD();
		case 17:
			return new GNPPKKPJAEN();
		case 19:
			return new FPHBEOMEPFB(Vector3.zero);
		case 37:
			return new PMLKECPFAPM();
		case 20:
			return new KFDEMAPKGNA();
		case 21:
			return new KFCJBBCHAFG();
		case 22:
			return new HAHJMJDBBMN();
		case 23:
			return new JDPHKKMAMHM();
		case 24:
			return new PFFJFHBBDBB();
		case 32:
			return new NPKIHMHHNIJ((KOEPIHFFDIL.Length > 1) ? KOEPIHFFDIL[1] : string.Empty);
		case 29:
			return new JEFCGIHHNED();
		case 30:
			return new IGLMEPAIJFM();
		case 31:
		{
			uint.TryParse(KOEPIHFFDIL[1], out var result2);
			return new IHHPFPCEGJI(result2);
		}
		case 33:
		{
			uint.TryParse(KOEPIHFFDIL[1], out var result);
			return new NCELMCJHDPC(result);
		}
		case 34:
			return new FHJMOLMPODB();
		case 35:
			return new HJDPFDCMKCL();
		case 36:
			return new GCIMKMJCAJB();
		default:
			return null;
		}
	}

	public static string ALPNAACBMPL(PJJEJNAMPAL HHAHNKGGDNF, params string[] BLBAOLKJKLI)
	{
		ACDMKNGNKNA dataById = LKPKEOCIFAI.PNBPCKEAJGK.GetDataById((long)HHAHNKGGDNF);
		if (string.IsNullOrWhiteSpace(dataById.AFONJBDNMLM.EFBNCCHMFCE))
		{
			return string.Empty;
		}
		if (BLBAOLKJKLI == null || BLBAOLKJKLI.Length == 0)
		{
			return dataById.AFONJBDNMLM.EFBNCCHMFCE;
		}
		return string.Format(dataById.AFONJBDNMLM.EFBNCCHMFCE, BLBAOLKJKLI);
	}

	public static bool IPDEHBEEBKC(uint DCNCKLOKFJM, out FHKMCLOJIBG CBJNHMPKKCN)
	{
		if (DCNCKLOKFJM == 0)
		{
			CBJNHMPKKCN = FHKMCLOJIBG.PKIEGHJEDIJ(DCNCKLOKFJM);
			return false;
		}
		DNKPEHPHNDE dataById = LKPKEOCIFAI.GPBHDACJPDF.GetDataById(DCNCKLOKFJM, ignoreEmpty: true);
		if (dataById == null)
		{
			CBJNHMPKKCN = FHKMCLOJIBG.PKIEGHJEDIJ(DCNCKLOKFJM);
			return false;
		}
		CBJNHMPKKCN = new FHKMCLOJIBG();
		CBJNHMPKKCN.OLDDFFCJHHO = DCNCKLOKFJM;
		bool flag = dataById.AEGGDELNILB;
		if (flag)
		{
			CBJNHMPKKCN.GGEJCJKPBNP = LIAAIIDOJCC(dataById.DHCNOGBHEME, dataById.IBJGJMMLEDF);
			CBJNHMPKKCN.MBPPEJKHOEG = flag && CBJNHMPKKCN.GGEJCJKPBNP != null;
		}
		bool flag2 = dataById.KFMPICKNBHI;
		if (flag2)
		{
			CBJNHMPKKCN.DDIALIBMIKC = LIAAIIDOJCC(dataById.DHKBFIKNFKO, dataById.CHGGDEFNBGJ);
			CBJNHMPKKCN.PHFOFABHLKD = flag2 && CBJNHMPKKCN.DDIALIBMIKC != null;
		}
		bool flag3 = dataById.DPFNGJNNLBP;
		if (flag3)
		{
			CBJNHMPKKCN.PMELBFHPIOP = LIAAIIDOJCC(dataById.CPLMMIPLLNI, dataById.CHBFEPNFBDP);
			CBJNHMPKKCN.KELBPMLGAHE = flag3 && CBJNHMPKKCN.PMELBFHPIOP != null;
		}
		CBJNHMPKKCN.CFHCDPHLFGL = dataById.DNMACKBJFKH != 0;
		CBJNHMPKKCN.JIIGGMPKCCH = dataById.HIFPOOCAINB;
		string[] array = dataById.OIKOCDFGHPO.Split(',');
		if (array.Length == 3 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3))
		{
			CBJNHMPKKCN.ADFJIOPPCGK = new Vector3(result, result2, result3) * 0.01f;
		}
		CBJNHMPKKCN.CMIGHBDAHFC = dataById.OJHONCAAIBK;
		CBJNHMPKKCN.ELDNGDADCKP = dataById.ECLLOBMNDLF | CBJNHMPKKCN.KELBPMLGAHE;
		CBJNHMPKKCN.MDPDHMDKFDF = dataById.LDBOFHOOLBG;
		CBJNHMPKKCN.MLNKHKJHKGG = dataById.BHLBONKEABI;
		if (CBJNHMPKKCN.MLNKHKJHKGG)
		{
			CBJNHMPKKCN.NKBKBBJICLL = LIAAIIDOJCC(string.Empty, dataById.DBKLGDCHMAI);
		}
		uint.TryParse(dataById.NBCIJMHCNCC, out var result4);
		CBJNHMPKKCN.DFIBHFFIEDF = result4;
		return true;
	}

	private static GNJOLCEGFNA AMPFAJECDFB(string BLBAOLKJKLI)
	{
		if (string.IsNullOrWhiteSpace(BLBAOLKJKLI))
		{
			return null;
		}
		GNJOLCEGFNA gNJOLCEGFNA = new GNJOLCEGFNA();
		string[] array = BLBAOLKJKLI.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (int.TryParse(array2[0], out var result))
			{
				GFPKAOMCCAD gFPKAOMCCAD = EEKLDNNEKOI(result, array2);
				if (gFPKAOMCCAD != null)
				{
					gNJOLCEGFNA.LDLOOKIHCMO(gFPKAOMCCAD);
				}
			}
		}
		return gNJOLCEGFNA;
	}

	public static bool DHGJDOMKBDC(string EFBNCCHMFCE, char GBOMNDDCBDD, out Vector3 OMFJJHKHKNC)
	{
		OMFJJHKHKNC = Vector3.zero;
		string[] array = EFBNCCHMFCE.Split(GBOMNDDCBDD);
		if (array.Length != 3)
		{
			return false;
		}
		bool flag = float.TryParse(array[0], out var result);
		bool flag2 = float.TryParse(array[1], out var result2);
		bool flag3 = float.TryParse(array[2], out var result3);
		OMFJJHKHKNC = new Vector3(result, result2, result3);
		return flag & flag2 & flag3;
	}

	private static JFKCECHCMMP KPOMJEEHHHL(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split(':');
		if (!int.TryParse(array[0], out var result))
		{
			ICGIBJMKKJL.JDBICMFCDPD("interact_condition 配置错误：" + BLBAOLKJKLI);
			return null;
		}
		int result2 = 0;
		int result3 = 0;
		int result4 = 0;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		if (array.Length >= 2)
		{
			string[] array2 = array[1].Split('-');
			if (array2.Length != 0)
			{
				flag4 = !string.IsNullOrWhiteSpace(array2[0]);
				flag = flag4 && int.TryParse(array2[0], out result2);
			}
			if (array2.Length > 1)
			{
				flag5 = !string.IsNullOrWhiteSpace(array2[1]);
				flag2 = flag5 && int.TryParse(array2[1], out result3);
			}
			if (array2.Length > 2)
			{
				flag3 = int.TryParse(array2[2], out result4);
			}
		}
		switch (result)
		{
		case 1:
			return new EKHDPFPMIKK();
		case 2:
			if (!flag || !flag2 || !flag3)
			{
				ICGIBJMKKJL.JDBICMFCDPD("interact_condition 属性检查配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new LLLJFIPKGJE(result2, result4, (JHLACOJELLB)result3);
		case 3:
			if (!flag || !flag2)
			{
				ICGIBJMKKJL.JDBICMFCDPD("interact_condition 职业检查配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new NICKFKKCDHG(result3, (JHLACOJELLB)result2);
		case 4:
			if (!flag)
			{
				ICGIBJMKKJL.JDBICMFCDPD("interact_condition 天赋检查配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new MMKMBMKBOCG(result2);
		case 5:
			if (!flag)
			{
				ICGIBJMKKJL.JDBICMFCDPD("interact_condition 面向检查配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new NENBPIEMBAA(result2);
		case 6:
			return new LEFPBEBKCAA();
		case 7:
			if (!flag)
			{
				ICGIBJMKKJL.JDBICMFCDPD("interact_condition 有效时间检查配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new CFHKLIAJCDN(result2);
		case 8:
			return new KACDPLFAGCA();
		case 9:
			if (!flag)
			{
				ICGIBJMKKJL.JDBICMFCDPD("interact_condition 阵营检查配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new LLBPKOCFBMB(result2);
		case 10:
			return new BIFMKDLCIDJ();
		case 11:
			return new CLIKKOODDEK();
		case 12:
		{
			int jHEMHIPNCMC = 200;
			int lBNOGCEEPPF = 2;
			if (flag4)
			{
				if (!flag)
				{
					ICGIBJMKKJL.JDBICMFCDPD("interact_condition 脱战检查范围配置错误：" + BLBAOLKJKLI);
					return null;
				}
				jHEMHIPNCMC = result2;
			}
			if (flag5)
			{
				if (!flag2)
				{
					ICGIBJMKKJL.JDBICMFCDPD("interact_condition 脱战警戒值配置错误：" + BLBAOLKJKLI);
					return null;
				}
				lBNOGCEEPPF = result3;
			}
			return new LIDLPGNLIFA(jHEMHIPNCMC, lBNOGCEEPPF);
		}
		case 13:
			if (!flag)
			{
				ICGIBJMKKJL.JDBICMFCDPD("GunIdCondition 需要的人形id参数配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new OIANMHCGKDH((uint)result2);
		case 14:
			if (!flag || !flag2)
			{
				ICGIBJMKKJL.JDBICMFCDPD("CheckDifficultyCondition 需要的难度参数配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new LJGDKFEEFKL((JHLACOJELLB)result2, (uint)result3);
		case 15:
			if (!flag || !flag2)
			{
				ICGIBJMKKJL.JDBICMFCDPD("CheckAttackTime 需要的攻击次数参数配置错误：" + BLBAOLKJKLI);
				return null;
			}
			return new LPCCNIHGBFL((JHLACOJELLB)result2, (uint)result3);
		case 16:
			return new KFMHALKLMNE();
		default:
			ICGIBJMKKJL.JDBICMFCDPD($"未知的 AutoTriggerEntityType 类型：{result}");
			return new BMCBAGNMNOB();
		}
	}

	private static JFKCECHCMMP LDMNFIGELPC(string BLBAOLKJKLI)
	{
		string[] array = BLBAOLKJKLI.Split('&');
		if (array.Length == 1)
		{
			return KPOMJEEHHHL(array[0]);
		}
		List<JFKCECHCMMP> list = new List<JFKCECHCMMP>();
		for (int i = 0; i < array.Length; i++)
		{
			JFKCECHCMMP jFKCECHCMMP = KPOMJEEHHHL(array[i]);
			if (jFKCECHCMMP != null)
			{
				list.Add(jFKCECHCMMP);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count == 1)
		{
			return list.get_Item(0);
		}
		return new NEJKOIBFJCH(list.ToArray());
	}

	public static void LPPAJJGAGKC(uint MKCJOCBBDMM, uint DCNCKLOKFJM)
	{
		if (DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ))
		{
			DKCCIKDMMLJ.KOLPLDHJBPC.LPPAJJGAGKC(DCNCKLOKFJM);
			return;
		}
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		if (pEMFKELGDOC == null || !pEMFKELGDOC.HPCOPDCEOBJ(MKCJOCBBDMM, DCNCKLOKFJM))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[交互物状态] 未找到对应 AOI 主状态, id:{MKCJOCBBDMM}, state:{DCNCKLOKFJM}");
		}
	}
}
