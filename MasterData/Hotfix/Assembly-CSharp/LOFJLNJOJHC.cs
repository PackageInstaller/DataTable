using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;

public class LOFJLNJOJHC : Singleton<LOFJLNJOJHC>
{
	[CompilerGenerated]
	private sealed class BFNGABAJEDM
	{
		public uint currentLevel;

		public BFNGABAJEDM()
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

		internal bool LJJJKEJKNAP(AKPOCBDLAHC data)
		{
			return data.IHCHOJFOAAJ == currentLevel;
		}
	}

	[CompilerGenerated]
	private sealed class KLDMGAKLAGA
	{
		public Action endCallback;

		public KLDMGAKLAGA()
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

		internal void CLKAELNEGIN(int o)
		{
			if (o == -1000001)
			{
				endCallback?.Invoke();
			}
		}
	}

	private List<IDJMPNOMEDE> EJFNMCLEKCP;

	[CompilerGenerated]
	private KCFANEKNEHK MLLLJCKJPBP__BackingField;

	[CompilerGenerated]
	private uint DHJNLDCPIDM__BackingField;

	public List<IDJMPNOMEDE> MIMMMONOGLO
	{
		get
		{
			if (EJFNMCLEKCP == null)
			{
				EJFNMCLEKCP = new List<IDJMPNOMEDE>();
				LKPKEOCIFAI.AMBEFNHMANE.ForcePreLoadAll();
				foreach (IDJMPNOMEDE item in LKPKEOCIFAI.AMBEFNHMANE.GetList())
				{
					if (item.JGKEJECDMNF == 1)
					{
						EJFNMCLEKCP.Add(item);
					}
				}
				EJFNMCLEKCP = EJFNMCLEKCP.OrderBy((IDJMPNOMEDE o) => o.HDLBLNMJEIF).ToList();
			}
			return EJFNMCLEKCP;
		}
	}

	public KCFANEKNEHK AKHAIKLNADO
	{
		[CompilerGenerated]
		get
		{
			return MLLLJCKJPBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLLLJCKJPBP__BackingField = value;
		}
	}

	public uint KLEOLNBFPKC
	{
		[CompilerGenerated]
		get
		{
			return DHJNLDCPIDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHJNLDCPIDM__BackingField = value;
		}
	}

	public bool KPFHEGHDKFK(EOICOPLMKAL KHPNDKKKENF, int JFDBEBMJNEE)
	{
		if (KHPNDKKKENF == null || !GMCKEGCAGOG(JFDBEBMJNEE, out var EGEPAPIPAOE))
		{
			return false;
		}
		uint num = KHPNDKKKENF.OMPKIALFHKL;
		if (num == 0)
		{
			return false;
		}
		if (EGEPAPIPAOE.IndexOf(num) >= 0)
		{
			return true;
		}
		return false;
	}

	public uint GIBEMKIODHE(uint EKMMPLAMKFN)
	{
		LKPKEOCIFAI.FIMEDJBILKH.ForcePreLoadAll();
		uint result = 0u;
		foreach (AKPOCBDLAHC item in LKPKEOCIFAI.FIMEDJBILKH.GetList().OrderBy((AKPOCBDLAHC data) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}))
		{
			if (item.GOLBJICPKEE > EKMMPLAMKFN)
			{
				break;
			}
			result = item.IHCHOJFOAAJ;
		}
		return result;
	}

	public uint OINCBALOIJI(uint GLMHFKJLMDP)
	{
		uint eKMMPLAMKFN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP)?.CNOHFKPNGPH ?? 0;
		return GIBEMKIODHE(eKMMPLAMKFN);
	}

	private void MIDGLDMKKHH(IEnumerable<uint> EGEPAPIPAOE)
	{
		List<uint> list = ((EGEPAPIPAOE == null) ? new List<uint>() : new List<uint>(EGEPAPIPAOE));
		int num = BMDIHNJEMMJ();
		KCFANEKNEHK kCFANEKNEHK = KCFANEKNEHK.LPOOPOALEEM(num);
		int num2 = Math.Min(list.Count, num);
		for (int i = 0; i < num2; i++)
		{
			uint num3 = list.get_Item(i);
			kCFANEKNEHK.NNLNCDFHMCM[i] = num3;
			if (num3 != 0)
			{
				kCFANEKNEHK.FJJCGMPCCFB.set_Item(i, HHDCFCGEEHC(num3));
			}
		}
		kCFANEKNEHK.NJPHIOHJBJJ = ((kCFANEKNEHK.NNLNCDFHMCM.Count > 0) ? kCFANEKNEHK.NNLNCDFHMCM[0] : 0u);
		AKHAIKLNADO = kCFANEKNEHK;
		Singleton<MessageSystemEx>.Instance.SendMessage(1010011u, null);
	}

	public uint DBAJHOGCAKG(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		int lLAAIHEOMDD = 0;
		if (eOICOPLMKAL != null)
		{
			lLAAIHEOMDD = eOICOPLMKAL.LLAAIHEOMDD;
		}
		return DBAJHOGCAKG(GLMHFKJLMDP, lLAAIHEOMDD);
	}

	private void BIJCAGMIDGB()
	{
	}

	public List<uint> AENONOCMFFJ(uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			list.Add(dataById.KNBHFLHNPHF);
		}
		foreach (OFILAKCDFLK item in OIFNDOOCJNP(GLMHFKJLMDP))
		{
			if (item.IFICJHIFNCH != 0)
			{
				list.Add(item.IFICJHIFNCH);
			}
		}
		return list;
	}

	public bool KFLMKIBGHLM(EOICOPLMKAL KHPNDKKKENF, int JFDBEBMJNEE)
	{
		if (KHPNDKKKENF == null || !GMCKEGCAGOG(JFDBEBMJNEE, out var EGEPAPIPAOE))
		{
			return false;
		}
		uint num = KHPNDKKKENF.OMPKIALFHKL;
		if (num == 0)
		{
			return false;
		}
		uint value = EGEPAPIPAOE.get_Item(JFDBEBMJNEE);
		int num2 = EGEPAPIPAOE.IndexOf(num);
		if (num2 == JFDBEBMJNEE)
		{
			return false;
		}
		EGEPAPIPAOE.set_Item(JFDBEBMJNEE, num);
		if (num2 >= 0)
		{
			EGEPAPIPAOE.set_Item(num2, value);
		}
		MLECJBMEMBH(EGEPAPIPAOE);
		return true;
	}

	public bool ADHJDFPKIGK(EOICOPLMKAL ANLDKKKCABK)
	{
		if (ANLDKKKCABK == null)
		{
			return false;
		}
		return ADHJDFPKIGK(ANLDKKKCABK.OMPKIALFHKL);
	}

	public int HKBCLHLLPBK()
	{
		return AKHAIKLNADO.LOGFDMFPNFI();
	}

	public uint EKBIKFOPPOO()
	{
		LKPKEOCIFAI.GEMJPDLAIME.ForcePreLoadAll();
		List<LKMMKJBBGOL> list = LKPKEOCIFAI.GEMJPDLAIME.GetList();
		uint num = 0u;
		foreach (LKMMKJBBGOL item in list)
		{
			if (!ADHJDFPKIGK(item.IHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public bool HKACKEAMCOP(List<uint> EGEPAPIPAOE, Action ECEEOMFCHKE)
	{
		KLDMGAKLAGA CS_0024_003C_003E8__locals4 = new KLDMGAKLAGA();
		CS_0024_003C_003E8__locals4.endCallback = ECEEOMFCHKE;
		bool flag = false;
		if (EGEPAPIPAOE == null)
		{
			CS_0024_003C_003E8__locals4.endCallback?.Invoke();
			return false;
		}
		List<uint> list = new List<uint>(EGEPAPIPAOE.Count);
		int num = 0;
		bool flag2 = false;
		for (int i = 0; i < EGEPAPIPAOE.Count; i++)
		{
			uint num2 = EGEPAPIPAOE.get_Item(i);
			if (num2 == 0)
			{
				flag2 = true;
				num++;
				continue;
			}
			if (flag2)
			{
				flag = true;
			}
			list.Add(num2);
		}
		for (int j = 0; j < num; j++)
		{
			list.Add(0u);
		}
		if (flag)
		{
			MLECJBMEMBH(list, (int o) =>
			{
				if (o == -1000001)
				{
					CS_0024_003C_003E8__locals4.endCallback?.Invoke();
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals4.endCallback?.Invoke();
		}
		return flag;
	}

	public uint ADLIEEMFLNF(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		int lLAAIHEOMDD = 0;
		if (eOICOPLMKAL != null)
		{
			lLAAIHEOMDD = eOICOPLMKAL.LLAAIHEOMDD;
		}
		return ADLIEEMFLNF(GLMHFKJLMDP, lLAAIHEOMDD);
	}

	public void MLECJBMEMBH(List<uint> EGEPAPIPAOE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DOFMEJCLDHK dOFMEJCLDHK = new DOFMEJCLDHK();
		dOFMEJCLDHK.MBKDIPHKEFF.AddRange(EGEPAPIPAOE);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dOFMEJCLDHK, JJKNCOLEFOO);
	}

	public void MJLINAJIDNJ(FPDCOIFGKJM BPNAMLNEDMJ)
	{
		MIDGLDMKKHH(BPNAMLNEDMJ?.OMKMEFEFCGA?.MBKDIPHKEFF);
		NIBHNHHAANA(BPNAMLNEDMJ?.OMKMEFEFCGA?.KLEOLNBFPKC ?? 0);
	}

	public RepeatedField<uint> IMKHPKFEGOH()
	{
		return AKHAIKLNADO.OPKEHBEIJJK();
	}

	public bool JGNNIAGOBKN(uint DLCAAJHOCGI, int JJDBINEHHEK)
	{
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(DLCAAJHOCGI);
		if (gDHAKPPDOJN != null)
		{
			return GIBEMKIODHE(gDHAKPPDOJN.CNOHFKPNGPH) >= JJDBINEHHEK;
		}
		return true;
	}

	public uint KFALPNKGFOK(int MKBEJPGNALH)
	{
		if (MKBEJPGNALH < 0)
		{
			return 0u;
		}
		int num = 0;
		foreach (uint item in AKHAIKLNADO.NNLNCDFHMCM)
		{
			if (item != 0)
			{
				if (num == MKBEJPGNALH)
				{
					return item;
				}
				num++;
			}
		}
		return 0u;
	}

	private static int BMDIHNJEMMJ()
	{
		return (int)LKPKEOCIFAI.PBKDJDIEMAG.NOKJCMBGOAG;
	}

	public bool MDAAJJGCPNL(int JFDBEBMJNEE)
	{
		if (!GMCKEGCAGOG(JFDBEBMJNEE, out var EGEPAPIPAOE) || EGEPAPIPAOE.get_Item(JFDBEBMJNEE) == 0)
		{
			return false;
		}
		EGEPAPIPAOE.set_Item(JFDBEBMJNEE, 0u);
		MLECJBMEMBH(EGEPAPIPAOE);
		return true;
	}

	private bool GMCKEGCAGOG(int JFDBEBMJNEE, out List<uint> EGEPAPIPAOE)
	{
		EGEPAPIPAOE = null;
		int num = BMDIHNJEMMJ();
		if (AKHAIKLNADO == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= num)
		{
			return false;
		}
		EGEPAPIPAOE = new List<uint>(num);
		for (int i = 0; i < num; i++)
		{
			EGEPAPIPAOE.Add((i < AKHAIKLNADO.NNLNCDFHMCM.Count) ? AKHAIKLNADO.NNLNCDFHMCM[i] : 0u);
		}
		return true;
	}

	public void HIEEPMPIBJD()
	{
		AKHAIKLNADO = null;
		EJFNMCLEKCP = null;
	}

	public uint DBAJHOGCAKG(uint GLMHFKJLMDP, int LLAAIHEOMDD)
	{
		uint result = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP).KNBHFLHNPHF;
		if (LLAAIHEOMDD > 0)
		{
			foreach (OFILAKCDFLK item in OIFNDOOCJNP(GLMHFKJLMDP))
			{
				if (item.HBAJGBJBAAD <= LLAAIHEOMDD && item.IFICJHIFNCH != 0)
				{
					result = item.IFICJHIFNCH;
				}
			}
		}
		return result;
	}

	public string GFLKBAPCLEN(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		int lLAAIHEOMDD = 0;
		if (eOICOPLMKAL != null)
		{
			lLAAIHEOMDD = eOICOPLMKAL.LLAAIHEOMDD;
		}
		return GFLKBAPCLEN(GLMHFKJLMDP, lLAAIHEOMDD);
	}

	private static EOICOPLMKAL HHDCFCGEEHC(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(GLMHFKJLMDP);
		if (eOICOPLMKAL != null)
		{
			return eOICOPLMKAL;
		}
		LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		uint eICKOKPLAJM = 0u;
		if (dataById != null)
		{
			eICKOKPLAJM = ((dataById.JLIBOCHGJIE != 0) ? dataById.JLIBOCHGJIE : dataById.AOPGIGPCOOF);
		}
		eOICOPLMKAL = EOICOPLMKAL.LKGMMCOEACJ(GLMHFKJLMDP, eICKOKPLAJM);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"暗区编队人形展示数据构造失败: gunId={GLMHFKJLMDP}");
		}
		return eOICOPLMKAL;
	}

	public float OIIKPBCLOIE(uint EKMMPLAMKFN)
	{
		var (num, num2) = HPLFDDEBIKD(EKMMPLAMKFN);
		if (num2 == 0)
		{
			return 0f;
		}
		double val = (double)num / (double)num2;
		return (float)Math.Max(0.0, Math.Min(1.0, val));
	}

	public uint ADLIEEMFLNF(uint GLMHFKJLMDP, int LLAAIHEOMDD)
	{
		uint result = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP).PAICNDDONKG;
		if (LLAAIHEOMDD > 0)
		{
			foreach (OFILAKCDFLK item in OIFNDOOCJNP(GLMHFKJLMDP))
			{
				if (item.HBAJGBJBAAD <= LLAAIHEOMDD && item.NOBCKOBEGNG != 0)
				{
					result = item.NOBCKOBEGNG;
				}
			}
		}
		return result;
	}

	public void NIBHNHHAANA(uint PDOCBNHMHML)
	{
		KLEOLNBFPKC = PDOCBNHMHML;
	}

	public List<OFILAKCDFLK> OIFNDOOCJNP(uint GLMHFKJLMDP)
	{
		List<OFILAKCDFLK> list = new List<OFILAKCDFLK>();
		foreach (uint item in LKPKEOCIFAI.AKIBOJCBEMO.GetDataById(GLMHFKJLMDP).BJHIGAPDGBP)
		{
			OFILAKCDFLK dataById = LKPKEOCIFAI.DFIIBJCBHNH.GetDataById(item);
			list.Add(dataById);
		}
		return list.OrderBy((OFILAKCDFLK d) => d.HBAJGBJBAAD).ToList();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LDDPMMGJCLL>(AFKDMDMGOAJ.MsgScSetDarkovFormation, JGJAGHHEBEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KJFAKADGBJN>(AFKDMDMGOAJ.MsgScDarkovGunSetWeapon, DKMNOJFNNEE);
	}

	public uint EGJIMMJDCPM()
	{
		int num = AKHAIKLNADO.FKDMDGBGHLF();
		if (num < 0)
		{
			return 0u;
		}
		return AKHAIKLNADO.NNLNCDFHMCM[num];
	}

	private void JGJAGHHEBEO(LDDPMMGJCLL GBHGCBDFLID)
	{
		MIDGLDMKKHH(GBHGCBDFLID?.OMKMEFEFCGA?.MBKDIPHKEFF);
		if (GBHGCBDFLID?.OMKMEFEFCGA != null)
		{
			NIBHNHHAANA(GBHGCBDFLID.OMKMEFEFCGA.KLEOLNBFPKC);
		}
	}

	public bool ADHJDFPKIGK(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		bool result = true;
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
		if (gDHAKPPDOJN != null)
		{
			result = !gDHAKPPDOJN.PCPFALMGEFF;
		}
		return result;
	}

	public bool FHOCJINKCPG(uint DLCAAJHOCGI)
	{
		GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(DLCAAJHOCGI);
		List<OFILAKCDFLK> list = OIFNDOOCJNP(DLCAAJHOCGI);
		if (gDHAKPPDOJN != null)
		{
			return GIBEMKIODHE(gDHAKPPDOJN.CNOHFKPNGPH) >= list.Count;
		}
		return true;
	}

	public (uint currentValue, uint requiredValue) HPLFDDEBIKD(uint EKMMPLAMKFN)
	{
		BFNGABAJEDM CS_0024_003C_003E8__locals2 = new BFNGABAJEDM();
		LKPKEOCIFAI.FIMEDJBILKH.ForcePreLoadAll();
		List<AKPOCBDLAHC> list = LKPKEOCIFAI.FIMEDJBILKH.GetList().OrderBy((AKPOCBDLAHC data) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}).ToList();
		if (list.Count == 0)
		{
			return (currentValue: 0u, requiredValue: 0u);
		}
		CS_0024_003C_003E8__locals2.currentLevel = GIBEMKIODHE(EKMMPLAMKFN);
		int num = list.FindIndex((AKPOCBDLAHC data) => data.IHCHOJFOAAJ == CS_0024_003C_003E8__locals2.currentLevel);
		if (num < 0)
		{
			return (currentValue: 0u, requiredValue: 0u);
		}
		if (num >= list.Count - 1)
		{
			if (list.Count == 1)
			{
				return (currentValue: 1u, requiredValue: 1u);
			}
			uint num2 = list.get_Item(num).GOLBJICPKEE - list.get_Item(num - 1).GOLBJICPKEE;
			if (num2 == 0)
			{
				return (currentValue: 1u, requiredValue: 1u);
			}
			return (currentValue: num2, requiredValue: num2);
		}
		uint num3 = list.get_Item(num).GOLBJICPKEE;
		uint num4 = list.get_Item(num + 1).GOLBJICPKEE;
		if (num4 <= num3)
		{
			return (currentValue: 1u, requiredValue: 1u);
		}
		return (currentValue: EKMMPLAMKFN - num3, requiredValue: num4 - num3);
	}

	public List<uint> EFJBDIPDHLN(uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			list.Add(dataById.PAICNDDONKG);
		}
		foreach (OFILAKCDFLK item in OIFNDOOCJNP(GLMHFKJLMDP))
		{
			if (item.NOBCKOBEGNG != 0)
			{
				list.Add(item.NOBCKOBEGNG);
			}
		}
		return list;
	}

	private void DKMNOJFNNEE(KJFAKADGBJN JFAPFGPBLIB)
	{
	}

	public string GFLKBAPCLEN(uint GLMHFKJLMDP, int LLAAIHEOMDD)
	{
		string text = "";
		if (LLAAIHEOMDD > 0)
		{
			foreach (OFILAKCDFLK item in OIFNDOOCJNP(GLMHFKJLMDP))
			{
				if (item.HBAJGBJBAAD <= LLAAIHEOMDD && !MFOJJCADFLK.FNGCCMMKDEK(item.LFBJLGIOOEE))
				{
					text += JPKBLHJDOAI.MEKONCAOKFG(item.DJJINIEEFMB);
					text += "\n";
				}
			}
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return null;
		}
		text.TrimEnd('\n');
		return text;
	}

	public List<KBGJGIPFKBL> HPBNCOHMLAE(uint DLCAAJHOCGI)
	{
		JOPINEOPGJP dataById = LKPKEOCIFAI.JMBNEDLEFLC.GetDataById(DLCAAJHOCGI);
		List<KBGJGIPFKBL> list = new List<KBGJGIPFKBL>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			KBGJGIPFKBL dataById2 = LKPKEOCIFAI.NKBNONADKMF.GetDataById(item);
			list.Add(dataById2);
		}
		return list.OrderBy((KBGJGIPFKBL o) => o.IHCHOJFOAAJ).ToList();
	}
}
