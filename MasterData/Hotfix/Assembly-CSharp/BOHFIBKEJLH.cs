using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Darkov.Runtime;
using GF.DarKov;
using Google.Protobuf.Collections;
using UnityEngine;

public class BOHFIBKEJLH : NNMDFGDHBIO, JABAFMPHBFN
{
	[CompilerGenerated]
	private sealed class JBJAMLMMLAP
	{
		public bool found;

		public uint instanceId;

		public Vector3 loadedPosition;

		internal void KCLEKJGBAAI(NOIBENINIII entity)
		{
			if (!found && entity != null && entity.DECAHODEMEC == instanceId && KHJMECKLPGG(entity.COAJIAIFHLN.NNIKPDKALCI))
			{
				loadedPosition = entity.COAJIAIFHLN.NNIKPDKALCI;
				found = true;
			}
		}

		public JBJAMLMMLAP()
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

	public readonly global::NKAOJBMDBLJ<uint, uint, string, string, string> NBADJAMLGJB = new global::NKAOJBMDBLJ<uint, uint, string, string, string>();

	public readonly global::OCKAAAOJGID<ulong> HBDAEGCBOFI = new global::OCKAAAOJGID<ulong>();

	public readonly global::OCKAAAOJGID<ulong> POKBHKLFGFN = new global::OCKAAAOJGID<ulong>();

	public readonly HLOHGNEAHAE ALJFLPMCGOH = new HLOHGNEAHAE();

	private readonly Dictionary<uint, FAJEIFBDKHA> NELIFGCOHMH = new Dictionary<uint, FAJEIFBDKHA>();

	private readonly Dictionary<uint, OGDFINDPEOJ> HNMGOODJJKD = new Dictionary<uint, OGDFINDPEOJ>();

	private readonly PCCIHGEAHNN IIAKKECOACO = new PCCIHGEAHNN();

	private readonly Dictionary<uint, KHFBEKOEODF> ODNLPHJPJAH = new Dictionary<uint, KHFBEKOEODF>();

	private readonly Dictionary<uint, MPICGLMMMLC> CAMOEEPOFCO = new Dictionary<uint, MPICGLMMMLC>();

	private readonly Dictionary<uint, KHFBEKOEODF> GHKJCPIIALA = new Dictionary<uint, KHFBEKOEODF>();

	private readonly HashSet<uint> FGKHEIPIHMC = new HashSet<uint>();

	private readonly HashSet<uint> JEJJOAKAEPI = new HashSet<uint>();

	private const uint DAACJCJIHMC = 268435455u;

	private const ulong CHODLJHJEDE = 9223372036854775808uL;

	private const uint IIHBHHMOKIH = 9u;

	private const uint GKFDAKKGJDE = 3u;

	private const string PPBNAFBBOEL = "Iobjid_List";

	private readonly Dictionary<ulong, NBEIALGIALD> FEKKJOHLGCK = new Dictionary<ulong, NBEIALGIALD>();

	private readonly Dictionary<ulong, DCCCLBHPGFL> MHFBLHHNCOM = new Dictionary<ulong, DCCCLBHPGFL>();

	private readonly Dictionary<ulong, DCCCLBHPGFL> GKOOOMOLEJK = new Dictionary<ulong, DCCCLBHPGFL>();

	private readonly ACHLPHOJHJE DEHCFJHACID = new ACHLPHOJHJE();

	private readonly List<DEADNLFFIOM> DHDLFENOAMF = new List<DEADNLFFIOM>();

	private readonly HashSet<ulong> LCGIANCOKML = new HashSet<ulong>();

	private readonly List<ulong> PLIJELAEDKC = new List<ulong>();

	private readonly List<uint> KJDMMNIHLFC = new List<uint>();

	private bool ADPGMJJHHDG;

	private bool CAOCHMICGMO;

	private ulong CIBADCLMHOJ;

	private string BBIFEDLNLIM = "尚未收到地图事件同步";

	private string GKFPCDCEGCL = "无";

	private Dictionary<uint, int> IKLIEBAKGGH = new Dictionary<uint, int>();

	private int IDNFBGABCGM;

	private int OBOHDBMDNHM;

	public int GPPCLKGCAFA
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool EJCBCOHDHKA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public ulong KNKONBBCAKN => CIBADCLMHOJ;

	public bool HMBLLNNEKGD => CAOCHMICGMO;

	public string LEIEGPGBIAH => BBIFEDLNLIM;

	public string FCBFACBCNIE => GKFPCDCEGCL;

	public void IIJAIJAPHHC(uint FLDKLJBKJLD, uint JGCALJFDFKO)
	{
		if (FGKHEIPIHMC.Count != 0 && FGKHEIPIHMC.Contains(FLDKLJBKJLD))
		{
			NJIPOCPCCOH dataById = LKPKEOCIFAI.CCEMCEBHDGM.GetDataById(FLDKLJBKJLD);
			if (dataById != null)
			{
				GMIPHMEJEIN(dataById.ONGNCEJOLOF).DGFCIHCNDKP(dataById, JGCALJFDFKO);
			}
		}
	}

	private static uint OEDCIONHGKD(MCAGIBFCIKN OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return 0u;
		}
		if (OHOBGIGFMNL.IMEGMCKIAOD <= 0)
		{
			return OHOBGIGFMNL.MKLGCENPBKL;
		}
		return (uint)OHOBGIGFMNL.IMEGMCKIAOD;
	}

	public string GDLDBMAMLOI(long OFKNHBIDCLH)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		uint num = ACICDLHOIDK.IDLNIOJGKJA(OFKNHBIDCLH);
		stringBuilder.Append("Seq: ").Append(num).Append(" (legacy adapter ms: ")
			.Append(OFKNHBIDCLH)
			.AppendLine(")");
		ICGDCPBJBFP(stringBuilder);
		DCHBIPBOPDF(stringBuilder, num);
		OAKCNJNICBG(stringBuilder, num);
		DBPFPNPGECH(stringBuilder, OFKNHBIDCLH);
		return stringBuilder.ToString();
	}

	public bool NGKFHHLEPCH(uint IHCHOJFOAAJ, uint DCNCKLOKFJM, string OCJKKNLBEIH, uint LHGLPOPJFJC, uint JGCALJFDFKO, float EBHHIOPELPO = 0f)
	{
		if (DCNCKLOKFJM == 1)
		{
			return NGKFHHLEPCH(IHCHOJFOAAJ, DCNCKLOKFJM, Vector3.zero, LHGLPOPJFJC, JGCALJFDFKO, EBHHIOPELPO);
		}
		if (!CFBMGNNFEGF(OCJKKNLBEIH, out var NMKNAJPAIIM))
		{
			LMECJLCOJCD($"SP事件 {IHCHOJFOAAJ} 的 event_position 不是有效 x,y,z: '{OCJKKNLBEIH}'");
			return false;
		}
		return NGKFHHLEPCH(IHCHOJFOAAJ, DCNCKLOKFJM, NMKNAJPAIIM, LHGLPOPJFJC, JGCALJFDFKO, EBHHIOPELPO);
	}

	private static bool BMJFHGAHDBJ(uint BELEJMIPJMO, out Vector3 NMKNAJPAIIM)
	{
		JBJAMLMMLAP CS_0024_003C_003E8__locals11 = new JBJAMLMMLAP();
		CS_0024_003C_003E8__locals11.instanceId = BELEJMIPJMO;
		NMKNAJPAIIM = Vector3.zero;
		CS_0024_003C_003E8__locals11.found = false;
		CS_0024_003C_003E8__locals11.loadedPosition = Vector3.zero;
		DMAIBPDOCDD.FFKGBEPHKJP?.AGJJILOMFML((NOIBENINIII entity) =>
		{
			if (!CS_0024_003C_003E8__locals11.found && entity != null && entity.DECAHODEMEC == CS_0024_003C_003E8__locals11.instanceId && KHJMECKLPGG(entity.COAJIAIFHLN.NNIKPDKALCI))
			{
				CS_0024_003C_003E8__locals11.loadedPosition = entity.COAJIAIFHLN.NNIKPDKALCI;
				CS_0024_003C_003E8__locals11.found = true;
			}
		});
		if (CS_0024_003C_003E8__locals11.found)
		{
			NMKNAJPAIIM = CS_0024_003C_003E8__locals11.loadedPosition;
			return true;
		}
		List<DEADNLFFIOM> list = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BBFLBABAMJG?.BLHMOCIPJFB(PFOODOBIPBM.InteractObject);
		if (list != null)
		{
			for (int num = 0; num < list.Count; num++)
			{
				DEADNLFFIOM dEADNLFFIOM = list.get_Item(num);
				if (dEADNLFFIOM.DECAHODEMEC == CS_0024_003C_003E8__locals11.instanceId && !dEADNLFFIOM.MKLKIMEMKAM && KHJMECKLPGG(dEADNLFFIOM.MICOJKOEJPG))
				{
					NMKNAJPAIIM = dEADNLFFIOM.MICOJKOEJPG;
					return true;
				}
			}
		}
		List<DarkovInteractiveObjectRuntimeData> list2 = (DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>())?.EMKLINHILAL();
		if (list2 == null)
		{
			return false;
		}
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			DarkovInteractiveObjectRuntimeData darkovInteractiveObjectRuntimeData = list2.get_Item(num2);
			if (darkovInteractiveObjectRuntimeData != null && darkovInteractiveObjectRuntimeData.instanceId == CS_0024_003C_003E8__locals11.instanceId && KHJMECKLPGG(darkovInteractiveObjectRuntimeData.position))
			{
				NMKNAJPAIIM = darkovInteractiveObjectRuntimeData.position;
				return true;
			}
		}
		return false;
	}

	public bool FIBPJNJGFKA(ulong COGHMMDJFOF, out NBEIALGIALD EEPGILDJNCD)
	{
		return FEKKJOHLGCK.TryGetValue(COGHMMDJFOF, out EEPGILDJNCD);
	}

	public void MPMENPPFGMG(IList<uint> DIOODKFOFMG)
	{
		FGKHEIPIHMC.Clear();
		if (DIOODKFOFMG != null)
		{
			for (int i = 0; i < DIOODKFOFMG.Count; i++)
			{
				uint item = DIOODKFOFMG.get_Item(i);
				FGKHEIPIHMC.Add(item);
			}
		}
	}

	private void KGGJGLOPACK(uint EBIKBKEKOHI, ref bool HGLHDPELNPL)
	{
		PLIJELAEDKC.Clear();
		foreach (KeyValuePair<ulong, NBEIALGIALD> item in FEKKJOHLGCK)
		{
			if (!item.Value.MIFAJJGMOME && item.Value.EGMMPPMFOHG == EBIKBKEKOHI)
			{
				PLIJELAEDKC.Add(item.Key);
			}
		}
		for (int i = 0; i < PLIJELAEDKC.Count; i++)
		{
			HGLHDPELNPL |= PNOAIGKPDEB(PLIJELAEDKC.get_Item(i));
		}
	}

	private string CEBAMIHEMKI(MPICGLMMMLC EEPGILDJNCD)
	{
		IReadOnlyList<KHFBEKOEODF> readOnlyList = EEPGILDJNCD.CKKNAPJFDPD;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return "0";
		}
		StringBuilder stringBuilder = new StringBuilder(readOnlyList.Count * 3);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append((readOnlyList.get_Item(i) != null) ? readOnlyList.get_Item(i).NLCEOGLCJCH : 0u);
		}
		return stringBuilder.ToString();
	}

	internal IKGEDAEGMDH PBMACDFPICE(NBEIALGIALD EEPGILDJNCD, bool LJMFGMAMBEB)
	{
		if (!MHFBLHHNCOM.TryGetValue(EEPGILDJNCD.LBOBLPEGFIJ, out var value))
		{
			return new IKGEDAEGMDH(LJMFGMAMBEB, EEPGILDJNCD.MINALEJLDHM, EEPGILDJNCD.PKGABAEELAA);
		}
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.GADLNOPEHOM<PEMFKELGDOC>();
		if (!ACICDLHOIDK.EOIDOHOJADJ(out var _) || ACICDLHOIDK.IAHMBKEDGPN == 0 || pEMFKELGDOC == null)
		{
			return value.JLMICOGNMBA(null);
		}
		if (pEMFKELGDOC.BBFLBABAMJG is FDMLJBGFLJA fDMLJBGFLJA)
		{
			fDMLJBGFLJA.MFOGPANNPIO(PFOODOBIPBM.InteractObject, DHDLFENOAMF);
		}
		else
		{
			DHDLFENOAMF.Clear();
			List<DEADNLFFIOM> list = pEMFKELGDOC.BBFLBABAMJG?.BLHMOCIPJFB(PFOODOBIPBM.InteractObject);
			if (list != null)
			{
				DHDLFENOAMF.AddRange(list);
			}
		}
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL != null)
		{
			for (int i = 0; i < DHDLFENOAMF.Count; i++)
			{
				DEADNLFFIOM value2 = DHDLFENOAMF.get_Item(i);
				if (value2.MBJEKCKOAJM is BFJMDODNFDK bFJMDODNFDK && bFJMDODNFDK.CAPFJNDIMAF == value.CAPFJNDIMAF && gMHPHGGHCAL.NJNAICOMIBM(bFJMDODNFDK.EJNJEKKMDMC, out var DKCCIKDMMLJ) && DKCCIKDMMLJ.EECLMFDFDOC != null && DKCCIKDMMLJ.EFNIKCHMADF != null && DKCCIKDMMLJ.EECLMFDFDOC.KDILAFCPNBE == bFJMDODNFDK.CAPFJNDIMAF && DKCCIKDMMLJ.EECLMFDFDOC.PKAELGHNPLD == bFJMDODNFDK.PKAELGHNPLD)
				{
					value2.BFNMHCFDELN = DKCCIKDMMLJ.EFNIKCHMADF.CAALNAJGKJO;
					DHDLFENOAMF.set_Item(i, value2);
				}
			}
		}
		return value.JLMICOGNMBA(DHDLFENOAMF);
	}

	public void ANCLIHOJEJK(uint FLDKLJBKJLD, long OFKNHBIDCLH)
	{
		IIJAIJAPHHC(FLDKLJBKJLD, ACICDLHOIDK.IDLNIOJGKJA(OFKNHBIDCLH));
	}

	private bool MLNCJNGLDNE(uint IHCHOJFOAAJ, uint DCNCKLOKFJM, Vector3 NMKNAJPAIIM, uint LHGLPOPJFJC, uint JGCALJFDFKO, long KNCGBGLPDPG, float EBHHIOPELPO, DCCCLBHPGFL ECANCCOLJMB = null)
	{
		if (IHCHOJFOAAJ == 0 || IHCHOJFOAAJ > 268435455)
		{
			LMECJLCOJCD($"SpEventUpdate 的事件 ID 非法: {IHCHOJFOAAJ}");
			return false;
		}
		if (DCNCKLOKFJM > 1)
		{
			LMECJLCOJCD($"SpEventUpdate 的事件状态非法: EventId={IHCHOJFOAAJ}, State={DCNCKLOKFJM}");
			return false;
		}
		ulong num = (ulong)(long.MinValue | IHCHOJFOAAJ);
		if (DCNCKLOKFJM == 1)
		{
			bool flag = PNOAIGKPDEB(num);
			BBIFEDLNLIM = $"SpEventUpdate EventId={IHCHOJFOAAJ} State=1 Removed={flag}";
			if (flag)
			{
				ALJFLPMCGOH.KPOBJBNKLJP();
			}
			return true;
		}
		if (KNCGBGLPDPG < 0)
		{
			LMECJLCOJCD($"SpEventUpdate 的服务器时间非法: EventId={IHCHOJFOAAJ}, TimeMs={KNCGBGLPDPG}");
			return false;
		}
		if (!KHJMECKLPGG(NMKNAJPAIIM))
		{
			LMECJLCOJCD($"SP事件 {IHCHOJFOAAJ} 的地图圆心包含非法数值: {NMKNAJPAIIM}");
			return false;
		}
		if (float.IsNaN(EBHHIOPELPO) || float.IsInfinity(EBHHIOPELPO) || EBHHIOPELPO < 0f)
		{
			LMECJLCOJCD($"SP事件 {IHCHOJFOAAJ} 的地图半径非法: {EBHHIOPELPO}");
			return false;
		}
		if (ECANCCOLJMB != null)
		{
			LHGLPOPJFJC = 0u;
		}
		long num2 = (long)LHGLPOPJFJC * 1000L;
		if (num2 > 0 && KNCGBGLPDPG > long.MaxValue - num2)
		{
			LMECJLCOJCD($"SP事件 {IHCHOJFOAAJ} 的 duration 导致结束时间溢出: {LHGLPOPJFJC}");
			return false;
		}
		bool HGLHDPELNPL = false;
		KGGJGLOPACK(IHCHOJFOAAJ, ref HGLHDPELNPL);
		bool flag2 = !FEKKJOHLGCK.ContainsKey(num);
		long lMKKMOCDHDL = ((num2 > 0) ? (KNCGBGLPDPG + num2) : 0);
		uint num3 = ((LHGLPOPJFJC != 0) ? (JGCALJFDFKO + ACICDLHOIDK.DILHPBGPPMH(num2)) : 0u);
		FEKKJOHLGCK.set_Item(num, new NBEIALGIALD(num, IHCHOJFOAAJ, NMKNAJPAIIM, EBHHIOPELPO, KNCGBGLPDPG, lMKKMOCDHDL, JGCALJFDFKO, num3, DIDOOFIMPHJ: true));
		if (ECANCCOLJMB != null)
		{
			MHFBLHHNCOM.set_Item(num, ECANCCOLJMB);
			PBMACDFPICE(FEKKJOHLGCK.get_Item(num), LJMFGMAMBEB: true);
		}
		else
		{
			MHFBLHHNCOM.Remove(num);
		}
		LCGIANCOKML.Remove(num);
		if (flag2)
		{
			HBDAEGCBOFI.KPOBJBNKLJP(num);
		}
		BBIFEDLNLIM = $"SpEventUpdate EventId={IHCHOJFOAAJ} State=0 StartSeq={JGCALJFDFKO} EndSeq={num3}";
		ALJFLPMCGOH.KPOBJBNKLJP();
		return true;
	}

	public void NLBGOPFFFLH(uint EBIKBKEKOHI, uint JGCALJFDFKO)
	{
		if (!CAMOEEPOFCO.TryGetValue(EBIKBKEKOHI, out var value))
		{
			if (!JMIDKJMEMHF(EBIKBKEKOHI))
			{
				return;
			}
			value = CAMOEEPOFCO.get_Item(EBIKBKEKOHI);
		}
		MPBGHGIKAPI(value, JGCALJFDFKO);
		value.FMDJFGFMLAB(JGCALJFDFKO);
	}

	public bool DNABEADGBAN(uint IHCHOJFOAAJ, uint DCNCKLOKFJM, string OCJKKNLBEIH, uint LHGLPOPJFJC, long JKLLLBIGAEJ, float EBHHIOPELPO = 0f)
	{
		if (DCNCKLOKFJM == 1)
		{
			return DNABEADGBAN(IHCHOJFOAAJ, DCNCKLOKFJM, Vector3.zero, LHGLPOPJFJC, JKLLLBIGAEJ, EBHHIOPELPO);
		}
		if (!CFBMGNNFEGF(OCJKKNLBEIH, out var NMKNAJPAIIM))
		{
			LMECJLCOJCD($"SP事件 {IHCHOJFOAAJ} 的 event_position 不是有效 x,y,z: '{OCJKKNLBEIH}'");
			return false;
		}
		return DNABEADGBAN(IHCHOJFOAAJ, DCNCKLOKFJM, NMKNAJPAIIM, LHGLPOPJFJC, JKLLLBIGAEJ, EBHHIOPELPO);
	}

	public bool KINCDMGNILN(uint EBIKBKEKOHI, long OFKNHBIDCLH, bool GCKFLKDCNLF = false)
	{
		if (GCKFLKDCNLF)
		{
			JEJJOAKAEPI.Add(EBIKBKEKOHI);
		}
		if (!JEJJOAKAEPI.Contains(EBIKBKEKOHI))
		{
			Debug.LogError($"该关卡可执行Sp事件中未包含该事件{EBIKBKEKOHI}");
			return false;
		}
		NLBGOPFFFLH(EBIKBKEKOHI, ACICDLHOIDK.IDLNIOJGKJA(OFKNHBIDCLH));
		return true;
	}

	public bool NGKFHHLEPCH(uint IHCHOJFOAAJ, uint DCNCKLOKFJM, Vector3 NMKNAJPAIIM, uint LHGLPOPJFJC, uint JGCALJFDFKO, float EBHHIOPELPO = 0f)
	{
		long kNCGBGLPDPG = (long)JGCALJFDFKO * (long)ACICDLHOIDK.IAHMBKEDGPN;
		return MLNCJNGLDNE(IHCHOJFOAAJ, DCNCKLOKFJM, NMKNAJPAIIM, LHGLPOPJFJC, JGCALJFDFKO, kNCGBGLPDPG, EBHHIOPELPO);
	}

	private IReadOnlyList<KHFBEKOEODF> GDNBIFOAJPA(RepeatedField<uint> PBGJAOCAACE)
	{
		List<KHFBEKOEODF> list = new List<KHFBEKOEODF>(PBGJAOCAACE?.Count ?? 0);
		if (PBGJAOCAACE != null)
		{
			for (int i = 0; i < PBGJAOCAACE.Count; i++)
			{
				KHFBEKOEODF kHFBEKOEODF = JCINCBBMKBB(PBGJAOCAACE[i]);
				if (kHFBEKOEODF != null && !list.Contains(kHFBEKOEODF))
				{
					list.Add(kHFBEKOEODF);
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(IIAKKECOACO);
		}
		return list;
	}

	public void ANNHDFLFOJO(long JKLLLBIGAEJ)
	{
		AIELJNCKBBM(ACICDLHOIDK.IDLNIOJGKJA(JKLLLBIGAEJ));
	}

	public void CAKOIEFFJEM(uint OHIEAEDCIGB, uint CPMIKNACCMH)
	{
		FIABBMDLCDG(OHIEAEDCIGB);
		AIELJNCKBBM(OHIEAEDCIGB);
	}

	public bool NJIMLHNJDBJ(ulong COGHMMDJFOF)
	{
		if (COGHMMDJFOF != 0L)
		{
			return LCGIANCOKML.Contains(COGHMMDJFOF);
		}
		return false;
	}

	private void ICGDCPBJBFP(StringBuilder NLPHAFMBOPM)
	{
		NLPHAFMBOPM.AppendLine();
		NLPHAFMBOPM.AppendLine("[全局事件]");
		if (FGKHEIPIHMC.Count == 0)
		{
			NLPHAFMBOPM.AppendLine("- 可触发列表为空");
			return;
		}
		List<uint> list = new List<uint>(FGKHEIPIHMC);
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			NJIPOCPCCOH dataById = LKPKEOCIFAI.CCEMCEBHDGM.GetDataById(num);
			if (dataById == null)
			{
				NLPHAFMBOPM.Append("- ID=").Append(num).AppendLine(" 配置缺失");
			}
			else
			{
				NLPHAFMBOPM.Append("- ID=").Append(num).Append(" Type=")
					.Append(dataById.ONGNCEJOLOF)
					.AppendLine();
			}
		}
	}

	public void PKKEKACBNNL(KJDMEKNLCDA DMLAAAJAFLL)
	{
		KAPGGOJPIPP(DMLAAAJAFLL);
	}

	private void AIELJNCKBBM(uint OHIEAEDCIGB)
	{
		PLIJELAEDKC.Clear();
		foreach (KeyValuePair<ulong, NBEIALGIALD> item in FEKKJOHLGCK)
		{
			if (item.Value.COICNIOPOCG(OHIEAEDCIGB))
			{
				PLIJELAEDKC.Add(item.Key);
			}
		}
		if (PLIJELAEDKC.Count != 0)
		{
			for (int i = 0; i < PLIJELAEDKC.Count; i++)
			{
				PNOAIGKPDEB(PLIJELAEDKC.get_Item(i));
			}
			ALJFLPMCGOH.KPOBJBNKLJP();
		}
	}

	public bool EOLPLOOGOHM(DarKovMapEventSyncBatch NFBGPDPNNKD)
	{
		return GGIGHNBEGOF(NFBGPDPNNKD, JPOPEIJACAD());
	}

	private void NFJKHHAEMPH(KHFBEKOEODF BOEELJBBKPE)
	{
		if (BOEELJBBKPE != null)
		{
			GHKJCPIIALA.set_Item(BOEELJBBKPE.NLCEOGLCJCH, BOEELJBBKPE);
		}
	}

	public override void HFDIIEGCJFF()
	{
		PMOPOAMOAHO.KKEFBKJAOGA<KOHAGOENEEJ>()?.CLDNEONMILO(this);
		CAMOEEPOFCO.Clear();
		ODNLPHJPJAH.Clear();
		GHKJCPIIALA.Clear();
		HNMGOODJJKD.Clear();
		NELIFGCOHMH.Clear();
		FGKHEIPIHMC.Clear();
		JEJJOAKAEPI.Clear();
		HPDCNFIONPM(HLMFEMPKOEP: true);
	}

	private KHFBEKOEODF JCINCBBMKBB(uint FJLCJIEGCKC)
	{
		if (GHKJCPIIALA.TryGetValue(FJLCJIEGCKC, out var value) && value != null)
		{
			return value;
		}
		return IIAKKECOACO;
	}

	public override void BIAFEHHDHEF()
	{
		CIMFOAJNAOC();
		BJFNDIEGPJM();
		CHKJJGEHNBG();
		HNMGOODJJKD.Clear();
		CAMOEEPOFCO.Clear();
		FGKHEIPIHMC.Clear();
		JEJJOAKAEPI.Clear();
		HPDCNFIONPM(HLMFEMPKOEP: false);
	}

	private static void CMHPCAOFODN(StringBuilder NLPHAFMBOPM, NBEIALGIALD EEPGILDJNCD, long OFKNHBIDCLH)
	{
		long value = ((EEPGILDJNCD.JGAAMPAAIDD > 0) ? Math.Max(0L, EEPGILDJNCD.JGAAMPAAIDD - OFKNHBIDCLH) : (-1));
		NLPHAFMBOPM.Append("- RuntimeId=").Append(EEPGILDJNCD.LBOBLPEGFIJ).Append(" EventId=")
			.Append(EEPGILDJNCD.EGMMPPMFOHG)
			.Append(" Pos=")
			.Append(EEPGILDJNCD.PKGABAEELAA)
			.Append(" Radius=")
			.Append(EEPGILDJNCD.CMGEDHLBNLI)
			.Append(" Start=")
			.Append(EEPGILDJNCD.AEBPPLKJFOO)
			.Append(" End=")
			.Append(EEPGILDJNCD.JGAAMPAAIDD)
			.Append(" RemainMs=")
			.Append(value)
			.AppendLine();
	}

	private void CIMFOAJNAOC()
	{
		NELIFGCOHMH.Clear();
		GEIIIPCBJKL(new LHJLKIIFEEL());
		GEIIIPCBJKL(new JGJLGHOIAGM());
		GEIIIPCBJKL(new HMKKEMDMGFI());
		GEIIIPCBJKL(new HGPJGFPKJNI());
		GEIIIPCBJKL(new DHGDJGBHJDB());
	}

	private void CHKJJGEHNBG()
	{
		GHKJCPIIALA.Clear();
	}

	private void BJFNDIEGPJM()
	{
		ODNLPHJPJAH.Clear();
		FIKMEAEGJBK(new LPGDKJLAPJE());
		FIKMEAEGJBK(new EIAADAAPFPI());
	}

	public int DEBIEJODFLI(uint IHCHOJFOAAJ)
	{
		if (IKLIEBAKGGH.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return 0;
	}

	private static float IILKPDHKLMP(MCAGIBFCIKN OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL != null)
		{
			return (float)OHOBGIGFMNL.JMDICHDIPJE / 100f;
		}
		return 0f;
	}

	public void IGNEKOHJHKE(uint EBIKBKEKOHI)
	{
		FGKHEIPIHMC.Add(EBIKBKEKOHI);
	}

	private void DCHBIPBOPDF(StringBuilder NLPHAFMBOPM, uint OHIEAEDCIGB)
	{
		NLPHAFMBOPM.AppendLine();
		NLPHAFMBOPM.AppendLine("[Sp事件 - 可触发列表]");
		if (JEJJOAKAEPI.Count == 0)
		{
			NLPHAFMBOPM.AppendLine("- 可触发列表为空");
			return;
		}
		List<uint> list = new List<uint>(JEJJOAKAEPI);
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			if (!CAMOEEPOFCO.TryGetValue(num, out var value) && JMIDKJMEMHF(num))
			{
				value = CAMOEEPOFCO.get_Item(num);
			}
			if (value == null)
			{
				NLPHAFMBOPM.Append("- ID=").Append(num).AppendLine(" 配置缺失/运行时未创建");
				continue;
			}
			value.GNJPNAEPOND(OHIEAEDCIGB);
			uint value2 = ACICDLHOIDK.CBMMNJHIOLH(OHIEAEDCIGB, value.AOIHOHFFDLN);
			NLPHAFMBOPM.Append("- ID=").Append(num).Append(" Type=")
				.Append(CEBAMIHEMKI(value))
				.Append(" Active=")
				.Append(value.LPFHOLFIGME)
				.Append(" CooldownRemainFrames=")
				.Append(value2)
				.Append(" DurationSec=")
				.Append(value.HPCDKENPEDD)
				.Append(" CooldownSec=")
				.Append(value.CNODBLJNBLM)
				.AppendLine();
		}
	}

	private void FIABBMDLCDG(uint OHIEAEDCIGB)
	{
		if (JEJJOAKAEPI.Count == 0)
		{
			return;
		}
		foreach (uint item in JEJJOAKAEPI)
		{
			EJACHHJBPLE(item, OHIEAEDCIGB);
		}
	}

	private static bool CFBMGNNFEGF(string OCJKKNLBEIH, out Vector3 NMKNAJPAIIM)
	{
		if (!MGHCAMHPCOB.CHLEOGOIBPG(OCJKKNLBEIH, out NMKNAJPAIIM) || !KHJMECKLPGG(NMKNAJPAIIM))
		{
			return false;
		}
		NMKNAJPAIIM /= 100f;
		return KHJMECKLPGG(NMKNAJPAIIM);
	}

	public bool DJJDFHHHAPN(ulong COGHMMDJFOF)
	{
		if (MHFBLHHNCOM.TryGetValue(COGHMMDJFOF, out var value))
		{
			return !value.JICPAABPLBH.CJMIODAMPAK;
		}
		return false;
	}

	private void DBPFPNPGECH(StringBuilder NLPHAFMBOPM, long OFKNHBIDCLH)
	{
		NLPHAFMBOPM.AppendLine();
		NLPHAFMBOPM.AppendLine("[地图事件 - 调试批次]");
		NLPHAFMBOPM.Append("- 最后同步: ").AppendLine(BBIFEDLNLIM);
		NLPHAFMBOPM.Append("- 最后配置错误: ").AppendLine(GKFPCDCEGCL);
		int num = 0;
		foreach (NBEIALGIALD value in FEKKJOHLGCK.Values)
		{
			if (!value.MIFAJJGMOME)
			{
				num++;
				CMHPCAOFODN(NLPHAFMBOPM, value, OFKNHBIDCLH);
			}
		}
		if (num == 0)
		{
			NLPHAFMBOPM.AppendLine("- 无活动事件");
		}
		NLPHAFMBOPM.AppendLine();
		NLPHAFMBOPM.AppendLine("[地图事件 - 现网 SpEventUpdate]");
		int num2 = 0;
		foreach (NBEIALGIALD value2 in FEKKJOHLGCK.Values)
		{
			if (value2.MIFAJJGMOME)
			{
				num2++;
				CMHPCAOFODN(NLPHAFMBOPM, value2, OFKNHBIDCLH);
			}
		}
		if (num2 == 0)
		{
			NLPHAFMBOPM.AppendLine("- 无现网事件");
		}
	}

	public bool GGJPANFKGBJ(uint EBIKBKEKOHI)
	{
		return FGKHEIPIHMC.Remove(EBIKBKEKOHI);
	}

	public void EJFKMJPPGEI(List<NBEIALGIALD> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		JNPKKNPHAOK.Clear();
		foreach (NBEIALGIALD value in FEKKJOHLGCK.Values)
		{
			JNPKKNPHAOK.Add(value);
		}
	}

	private void EJACHHJBPLE(uint EBIKBKEKOHI, uint OHIEAEDCIGB)
	{
		if (!CAMOEEPOFCO.TryGetValue(EBIKBKEKOHI, out var value))
		{
			if (!JMIDKJMEMHF(EBIKBKEKOHI))
			{
				return;
			}
			value = CAMOEEPOFCO.get_Item(EBIKBKEKOHI);
		}
		if (value.BHJJHABHLIL.KDDFEDAEPEP(value, this, OHIEAEDCIGB))
		{
			MPBGHGIKAPI(value, OHIEAEDCIGB);
			value.FMDJFGFMLAB(OHIEAEDCIGB);
		}
	}

	private void FIKMEAEGJBK(KHFBEKOEODF BOEELJBBKPE)
	{
		if (BOEELJBBKPE != null)
		{
			ODNLPHJPJAH.set_Item(BOEELJBBKPE.NLCEOGLCJCH, BOEELJBBKPE);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	private bool HKMGIKOEACE(uint EBIKBKEKOHI, MCAGIBFCIKN OHOBGIGFMNL, out Vector3 NMKNAJPAIIM, out string PGJKIKKCAPJ)
	{
		if (CFBMGNNFEGF(OHOBGIGFMNL?.EPENBENJFEL, out NMKNAJPAIIM))
		{
			PGJKIKKCAPJ = string.Empty;
			return true;
		}
		if (OHOBGIGFMNL?.OJBCICLPBKE == null || !OHOBGIGFMNL.OJBCICLPBKE.Contains(9u))
		{
			PGJKIKKCAPJ = "event_position 不是有效 x,y,z: '" + OHOBGIGFMNL?.EPENBENJFEL + "'";
			return false;
		}
		GBEIMKMIHID dataById = LKPKEOCIFAI.EPLIPNBEBKF.GetDataById(3L);
		if (dataById == null)
		{
			PGJKIKKCAPJ = $"event_position 无效，且找不到效果 {3u} 配置";
			return false;
		}
		if (!MDKICHCENHE.HBCDDMPCHMC(OHOBGIGFMNL.OJBCICLPBKE, OHOBGIGFMNL.HMNKCKFMFCH, 3u, dataById.OHONBAIHFMB, "Iobjid_List", out var IMBDBDFDNLH, out var PGJKIKKCAPJ2))
		{
			PGJKIKKCAPJ = "event_position 无效，交互物参数解析失败: " + PGJKIKKCAPJ2;
			return false;
		}
		if (!MDKICHCENHE.DGLNFLPOBGO(IMBDBDFDNLH, KJDMMNIHLFC, out var PGJKIKKCAPJ3))
		{
			PGJKIKKCAPJ = "event_position 无效，交互物参数解析失败: " + PGJKIKKCAPJ3;
			return false;
		}
		for (int i = 0; i < KJDMMNIHLFC.Count; i++)
		{
			if (BMJFHGAHDBJ(KJDMMNIHLFC.get_Item(i), out NMKNAJPAIIM))
			{
				PGJKIKKCAPJ = string.Empty;
				return true;
			}
		}
		PGJKIKKCAPJ = "event_position 无效，且交互物 [" + IMBDBDFDNLH + "] 的实体、AOI 与关卡静态位置均不存在";
		return false;
	}

	public bool KAOFKBHODHP(DarKovMapEventSyncBatch NFBGPDPNNKD, long JKLLLBIGAEJ)
	{
		return GGIGHNBEGOF(NFBGPDPNNKD, ACICDLHOIDK.IDLNIOJGKJA(JKLLLBIGAEJ));
	}

	public void LMECJLCOJCD(string DKMPBDOFJNA)
	{
		GKFPCDCEGCL = (string.IsNullOrEmpty(DKMPBDOFJNA) ? "无" : DKMPBDOFJNA);
	}

	private void OAKCNJNICBG(StringBuilder NLPHAFMBOPM, uint OHIEAEDCIGB)
	{
		List<uint> list = new List<uint>(CAMOEEPOFCO.Keys);
		list.Sort();
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (!JEJJOAKAEPI.Contains(list.get_Item(i)))
			{
				if (!flag)
				{
					flag = true;
					NLPHAFMBOPM.AppendLine();
					NLPHAFMBOPM.AppendLine("[Sp事件 - 仅运行时(不在可触发列表)]");
				}
				uint num = list.get_Item(i);
				MPICGLMMMLC mPICGLMMMLC = CAMOEEPOFCO.get_Item(num);
				mPICGLMMMLC.GNJPNAEPOND(OHIEAEDCIGB);
				uint value = ACICDLHOIDK.CBMMNJHIOLH(OHIEAEDCIGB, mPICGLMMMLC.AOIHOHFFDLN);
				NLPHAFMBOPM.Append("- ID=").Append(num).Append(" Type=")
					.Append(CEBAMIHEMKI(mPICGLMMMLC))
					.Append(" Active=")
					.Append(mPICGLMMMLC.LPFHOLFIGME)
					.Append(" CooldownRemainFrames=")
					.Append(value)
					.AppendLine();
			}
		}
		if (!flag)
		{
			NLPHAFMBOPM.AppendLine();
			NLPHAFMBOPM.AppendLine("[Sp事件 - 仅运行时(不在可触发列表)]");
			NLPHAFMBOPM.AppendLine("- 无");
		}
	}

	public void LKPCCMFIPGK(IList<uint> DIOODKFOFMG)
	{
		JEJJOAKAEPI.Clear();
		if (DIOODKFOFMG != null)
		{
			for (int i = 0; i < DIOODKFOFMG.Count; i++)
			{
				uint item = DIOODKFOFMG.get_Item(i);
				JEJJOAKAEPI.Add(item);
			}
		}
	}

	public override void DMACILDKJIL()
	{
		PMOPOAMOAHO.KKEFBKJAOGA<KOHAGOENEEJ>()?.PCJNINFHCEL(this);
	}

	private void MPBGHGIKAPI(MPICGLMMMLC EEPGILDJNCD, uint JGCALJFDFKO)
	{
		IReadOnlyList<KHFBEKOEODF> readOnlyList = EEPGILDJNCD.CKKNAPJFDPD;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			readOnlyList.get_Item(i)?.DGFCIHCNDKP(EEPGILDJNCD.ANIDKGANJNI, JGCALJFDFKO);
		}
	}

	private bool IGCGOILLGEN(OGDFINDPEOJ OJHPPGBFCLG)
	{
		if (OJHPPGBFCLG == null)
		{
			return false;
		}
		if (!NELIFGCOHMH.TryGetValue(OJHPPGBFCLG.PAPJDGEPNMB, out var value) || value == null)
		{
			return false;
		}
		return value.JPGGJIDOMLD(OJHPPGBFCLG, this);
	}

	public bool CEIHDAOLFBF(uint EBIKBKEKOHI)
	{
		return JEJJOAKAEPI.Remove(EBIKBKEKOHI);
	}

	private void HPDCNFIONPM(bool HLMFEMPKOEP)
	{
		if (HLMFEMPKOEP)
		{
			PLIJELAEDKC.Clear();
			PLIJELAEDKC.AddRange(FEKKJOHLGCK.Keys);
			for (int i = 0; i < PLIJELAEDKC.Count; i++)
			{
				POKBHKLFGFN.KPOBJBNKLJP(PLIJELAEDKC.get_Item(i));
			}
		}
		bool flag = FEKKJOHLGCK.Count > 0;
		FEKKJOHLGCK.Clear();
		MHFBLHHNCOM.Clear();
		GKOOOMOLEJK.Clear();
		DEHCFJHACID.NIJCKENBIHJ();
		DHDLFENOAMF.Clear();
		LCGIANCOKML.Clear();
		ADPGMJJHHDG = false;
		CAOCHMICGMO = false;
		CIBADCLMHOJ = 0uL;
		BBIFEDLNLIM = "尚未收到地图事件同步";
		GKFPCDCEGCL = "无";
		if (HLMFEMPKOEP & flag)
		{
			ALJFLPMCGOH.KPOBJBNKLJP();
		}
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH.x) && !float.IsInfinity(IMBDBDFDNLH.x) && !float.IsNaN(IMBDBDFDNLH.y) && !float.IsInfinity(IMBDBDFDNLH.y) && !float.IsNaN(IMBDBDFDNLH.z))
		{
			return !float.IsInfinity(IMBDBDFDNLH.z);
		}
		return false;
	}

	private bool PNOAIGKPDEB(ulong COGHMMDJFOF)
	{
		if (MHFBLHHNCOM.TryGetValue(COGHMMDJFOF, out var value))
		{
			GKOOOMOLEJK.set_Item(COGHMMDJFOF, value);
			MHFBLHHNCOM.Remove(COGHMMDJFOF);
		}
		bool result = COGHMMDJFOF != 0L && LCGIANCOKML.Add(COGHMMDJFOF);
		if (!FEKKJOHLGCK.Remove(COGHMMDJFOF))
		{
			return result;
		}
		POKBHKLFGFN.KPOBJBNKLJP(COGHMMDJFOF);
		return true;
	}

	public void IOJNHIFBOHL(uint EBIKBKEKOHI)
	{
		JEJJOAKAEPI.Add(EBIKBKEKOHI);
	}

	public void JAPADEDAAAJ(int CCFNJIAIHMB)
	{
		OBOHDBMDNHM = CCFNJIAIHMB;
	}

	private void HFJPJEFNDLA(uint EBIKBKEKOHI, ref bool HGLHDPELNPL)
	{
		ulong cOGHMMDJFOF = (ulong)(long.MinValue | EBIKBKEKOHI);
		HGLHDPELNPL |= PNOAIGKPDEB(cOGHMMDJFOF);
	}

	private KHFBEKOEODF GMIPHMEJEIN(uint FJLCJIEGCKC)
	{
		if (ODNLPHJPJAH.TryGetValue(FJLCJIEGCKC, out var value) && value != null)
		{
			return value;
		}
		return IIAKKECOACO;
	}

	public bool DNABEADGBAN(uint IHCHOJFOAAJ, uint DCNCKLOKFJM, Vector3 NMKNAJPAIIM, uint LHGLPOPJFJC, long JKLLLBIGAEJ, float EBHHIOPELPO = 0f)
	{
		return MLNCJNGLDNE(IHCHOJFOAAJ, DCNCKLOKFJM, NMKNAJPAIIM, LHGLPOPJFJC, ACICDLHOIDK.IDLNIOJGKJA(JKLLLBIGAEJ), JKLLLBIGAEJ, EBHHIOPELPO);
	}

	public void IKGCGMKBKAG(RepeatedField<uint> EGKCJCKCKFB)
	{
	}

	private static bool MFBHBMMMAIH(MCAGIBFCIKN OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL != null)
		{
			return !string.IsNullOrWhiteSpace(OHOBGIGFMNL.GKGCJCCEELN);
		}
		return false;
	}

	internal bool FKHOAPGHPNJ(IList<uint> BPCJAPCGBNI)
	{
		if (BPCJAPCGBNI == null || BPCJAPCGBNI.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < BPCJAPCGBNI.Count; i++)
		{
			if (!HNMGOODJJKD.TryGetValue(BPCJAPCGBNI.get_Item(i), out var value))
			{
				value = LKPKEOCIFAI.MJAMEALAIJH.GetDataById(BPCJAPCGBNI.get_Item(i));
				if (value == null)
				{
					return false;
				}
				HNMGOODJJKD.set_Item(BPCJAPCGBNI.get_Item(i), value);
			}
			if (!IGCGOILLGEN(value))
			{
				return false;
			}
		}
		return true;
	}

	public int JCCMLADCCHB()
	{
		return LBKIEKEGODH.KJPHGIKBMNC(IDNFBGABCGM, OBOHDBMDNHM);
	}

	public bool GNJDMBIIEBN(uint IHCHOJFOAAJ, uint DCNCKLOKFJM)
	{
		if (IHCHOJFOAAJ == 0 || IHCHOJFOAAJ > 268435455)
		{
			LMECJLCOJCD($"SpEventUpdate 的事件ID非法: {IHCHOJFOAAJ}");
			return false;
		}
		MCAGIBFCIKN dataById = LKPKEOCIFAI.KJJPCHFDJJA.GetDataById(IHCHOJFOAAJ);
		if (dataById == null || dataById.ICBBHJLLOLA == 0)
		{
			LMECJLCOJCD($"SpEventUpdate 找不到SP事件配置: {IHCHOJFOAAJ}或者该事件配置为不通知");
			return false;
		}
		NBADJAMLGJB.KPOBJBNKLJP(IHCHOJFOAAJ, DCNCKLOKFJM, dataById.KAOHNIEIBPF, dataById.OBDIMOACNBE?.EFBNCCHMFCE, dataById.OBADHPIEFOO?.EFBNCCHMFCE);
		if (dataById.DOGIAJNDEHB != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.DOGIAJNDEHB);
		}
		switch (DCNCKLOKFJM)
		{
		default:
			LMECJLCOJCD($"SpEventUpdate 的事件状态非法: EventId={IHCHOJFOAAJ}, State={DCNCKLOKFJM}");
			return false;
		case 1u:
			return NGKFHHLEPCH(IHCHOJFOAAJ, DCNCKLOKFJM, null, 0u, JPOPEIJACAD());
		case 0u:
		{
			if (!MFBHBMMMAIH(dataById))
			{
				BBIFEDLNLIM = $"SpEventUpdate EventId={IHCHOJFOAAJ} State=0 MapSkipped=NoMapIcon";
				return true;
			}
			ulong key = (ulong)(long.MinValue | IHCHOJFOAAJ);
			if (!MHFBLHHNCOM.TryGetValue(key, out var value))
			{
				GKOOOMOLEJK.TryGetValue(key, out var value2);
				value = DEHCFJHACID.CPHAJOBJLKL(dataById, value2, out var PGJKIKKCAPJ);
				if (!string.IsNullOrEmpty(PGJKIKKCAPJ))
				{
					LMECJLCOJCD(PGJKIKKCAPJ);
					Debug.LogWarning("[DarKovMapEvent] " + PGJKIKKCAPJ);
				}
			}
			float eBHHIOPELPO = IILKPDHKLMP(dataById);
			if (!HKMGIKOEACE(IHCHOJFOAAJ, dataById, out var NMKNAJPAIIM, out var PGJKIKKCAPJ2))
			{
				if (value == null)
				{
					string text = $"圆心解析失败: SP事件 {IHCHOJFOAAJ} {PGJKIKKCAPJ2}";
					LMECJLCOJCD(text);
					Debug.LogError("[DarKovMapEvent] " + text);
					return false;
				}
				NMKNAJPAIIM = Vector3.zero;
			}
			uint num = JPOPEIJACAD();
			return MLNCJNGLDNE(IHCHOJFOAAJ, DCNCKLOKFJM, NMKNAJPAIIM, OEDCIONHGKD(dataById), num, (long)num * (long)ACICDLHOIDK.IAHMBKEDGPN, eBHHIOPELPO, value);
		}
		}
	}

	public bool NKGPPEPGPFG(uint FLDKLJBKJLD, long OFKNHBIDCLH, bool GCKFLKDCNLF = false)
	{
		if (GCKFLKDCNLF)
		{
			FGKHEIPIHMC.Add(FLDKLJBKJLD);
		}
		if (!FGKHEIPIHMC.Contains(FLDKLJBKJLD))
		{
			Debug.LogError($"该关卡可执行全局事件中未包含该事件{FLDKLJBKJLD}");
			return false;
		}
		IIJAIJAPHHC(FLDKLJBKJLD, ACICDLHOIDK.IDLNIOJGKJA(OFKNHBIDCLH));
		return true;
	}

	private void GEIIIPCBJKL(FAJEIFBDKHA BKAAJALFCPE)
	{
		if (BKAAJALFCPE != null)
		{
			NELIFGCOHMH.set_Item(BKAAJALFCPE.NLCEOGLCJCH, BKAAJALFCPE);
		}
	}

	private void KAPGGOJPIPP(KJDMEKNLCDA DMLAAAJAFLL)
	{
		foreach (KeyValuePair<uint, int> item in DMLAAAJAFLL.GNDLPDGPEAF)
		{
			uint key = item.Key;
			int value = item.Value;
			IKLIEBAKGGH.set_Item(key, value);
		}
		int num = 0;
		foreach (int value2 in IKLIEBAKGGH.Values)
		{
			num += value2;
		}
		IDNFBGABCGM = num;
	}

	public void NKOMNIHHCGO(RepeatedField<uint> EPKCAGPLFBN)
	{
		foreach (uint item in EPKCAGPLFBN)
		{
			EJACHHJBPLE(item, JPOPEIJACAD());
		}
	}

	public void HFDFNMBKAKJ(uint EBIKBKEKOHI, long OFKNHBIDCLH)
	{
		NLBGOPFFFLH(EBIKBKEKOHI, ACICDLHOIDK.IDLNIOJGKJA(OFKNHBIDCLH));
	}

	public bool GGIGHNBEGOF(DarKovMapEventSyncBatch NFBGPDPNNKD, uint MAGNOBPIFHH)
	{
		if (NFBGPDPNNKD == null)
		{
			BBIFEDLNLIM = "拒绝空地图事件同步批次";
			return false;
		}
		if (ADPGMJJHHDG && NFBGPDPNNKD.Revision <= CIBADCLMHOJ)
		{
			BBIFEDLNLIM = $"忽略旧地图事件同步 Revision={NFBGPDPNNKD.Revision}, Current={CIBADCLMHOJ}";
			return false;
		}
		uint eCBCNGFNLMP = ((NFBGPDPNNKD.StateSeq != 0) ? NFBGPDPNNKD.StateSeq : MAGNOBPIFHH);
		bool HGLHDPELNPL = false;
		HashSet<ulong> hashSet = (NFBGPDPNNKD.IsFullSnapshot ? new HashSet<ulong>() : null);
		for (int i = 0; i < NFBGPDPNNKD.ActiveEntries.Count; i++)
		{
			DarKovMapEventSyncEntry darKovMapEventSyncEntry = NFBGPDPNNKD.ActiveEntries.get_Item(i);
			if (darKovMapEventSyncEntry == null || darKovMapEventSyncEntry.RuntimeId == 0L || darKovMapEventSyncEntry.EventId == 0)
			{
				continue;
			}
			hashSet?.Add(darKovMapEventSyncEntry.RuntimeId);
			HFJPJEFNDLA(darKovMapEventSyncEntry.EventId, ref HGLHDPELNPL);
			uint pJAFKALODCF = ((darKovMapEventSyncEntry.StartSeq != 0) ? darKovMapEventSyncEntry.StartSeq : ACICDLHOIDK.IDLNIOJGKJA(darKovMapEventSyncEntry.StartTimeMs));
			uint num = ((darKovMapEventSyncEntry.EndSeq != 0) ? darKovMapEventSyncEntry.EndSeq : ACICDLHOIDK.IDLNIOJGKJA(darKovMapEventSyncEntry.EndTimeMs));
			if (num != 0 && ACICDLHOIDK.NKPPALFJDKH(eCBCNGFNLMP, num))
			{
				HGLHDPELNPL |= PNOAIGKPDEB(darKovMapEventSyncEntry.RuntimeId);
				continue;
			}
			NBEIALGIALD value = new NBEIALGIALD(darKovMapEventSyncEntry.RuntimeId, darKovMapEventSyncEntry.EventId, darKovMapEventSyncEntry.WorldPosition, darKovMapEventSyncEntry.RadiusMeters, darKovMapEventSyncEntry.StartTimeMs, darKovMapEventSyncEntry.EndTimeMs, pJAFKALODCF, num);
			bool flag = !FEKKJOHLGCK.ContainsKey(darKovMapEventSyncEntry.RuntimeId);
			FEKKJOHLGCK.set_Item(darKovMapEventSyncEntry.RuntimeId, value);
			LCGIANCOKML.Remove(darKovMapEventSyncEntry.RuntimeId);
			HGLHDPELNPL = true;
			if (flag)
			{
				HBDAEGCBOFI.KPOBJBNKLJP(darKovMapEventSyncEntry.RuntimeId);
			}
		}
		for (int j = 0; j < NFBGPDPNNKD.RemovedRuntimeIds.Count; j++)
		{
			HGLHDPELNPL |= PNOAIGKPDEB(NFBGPDPNNKD.RemovedRuntimeIds.get_Item(j));
		}
		if (NFBGPDPNNKD.IsFullSnapshot)
		{
			PLIJELAEDKC.Clear();
			foreach (KeyValuePair<ulong, NBEIALGIALD> item in FEKKJOHLGCK)
			{
				if (!hashSet.Contains(item.Key))
				{
					PLIJELAEDKC.Add(item.Key);
				}
			}
			for (int k = 0; k < PLIJELAEDKC.Count; k++)
			{
				HGLHDPELNPL |= PNOAIGKPDEB(PLIJELAEDKC.get_Item(k));
			}
			CAOCHMICGMO = true;
		}
		ADPGMJJHHDG = true;
		CIBADCLMHOJ = NFBGPDPNNKD.Revision;
		BBIFEDLNLIM = $"Revision={NFBGPDPNNKD.Revision} Full={NFBGPDPNNKD.IsFullSnapshot} Active={NFBGPDPNNKD.ActiveEntries.Count} Removed={NFBGPDPNNKD.RemovedRuntimeIds.Count}";
		if (HGLHDPELNPL)
		{
			ALJFLPMCGOH.KPOBJBNKLJP();
		}
		return true;
	}

	private bool JMIDKJMEMHF(uint EBIKBKEKOHI)
	{
		MCAGIBFCIKN dataById = LKPKEOCIFAI.KJJPCHFDJJA.GetDataById(EBIKBKEKOHI);
		if (dataById == null)
		{
			return false;
		}
		IReadOnlyList<KHFBEKOEODF> oDPBLBNLBFA = GDNBIFOAJPA(dataById.OJBCICLPBKE);
		MPICGLMMMLC value = new MPICGLMMMLC(EBIKBKEKOHI, dataById, dataById.MKLGCENPBKL, dataById.NPGBDLEIDIM, new PLJEKNIFFMA(dataById), oDPBLBNLBFA);
		CAMOEEPOFCO.set_Item(EBIKBKEKOHI, value);
		return true;
	}

	private static uint JPOPEIJACAD()
	{
		if (!ACICDLHOIDK.EOIDOHOJADJ(out var OKCEHEAJJHK))
		{
			return 0u;
		}
		return OKCEHEAJJHK;
	}
}
