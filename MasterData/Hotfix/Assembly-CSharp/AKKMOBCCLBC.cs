using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class AKKMOBCCLBC : Singleton<AKKMOBCCLBC>
{
	[CompilerGenerated]
	private sealed class EGHCNAOIHGE
	{
		public uint id;

		public EGHCNAOIHGE()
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

		internal bool CGHCJNNPGBH(LIPICCADAFM x)
		{
			return x.KAEFBEIDEDG == id;
		}
	}

	private MapField<uint, BELNHMPKJFP> CGICEHFOBHD = new MapField<uint, BELNHMPKJFP>();

	private MapField<uint, long> PGIIPCCKPMN = new MapField<uint, long>();

	private Dictionary<uint, uint> FEHGBLGNEBL = new Dictionary<uint, uint>();

	private List<uint> KLDGINFKNIF = new List<uint>();

	[CompilerGenerated]
	private bool IPDPHNLJNBM__BackingField = true;

	[CompilerGenerated]
	private bool GOOGIEADBME__BackingField = true;

	[CompilerGenerated]
	private readonly uint BDOJINFFHDC__BackingField = 4001u;

	public const string BNHAEEBNLPP = "GachaEntryPoint";

	public const string NKEIGDPNEPK = "GachaGroupRedPoint";

	[CompilerGenerated]
	private readonly uint BNNPAFMACPN__BackingField = 1u;

	[CompilerGenerated]
	private readonly uint IBEIBOKFLCP__BackingField = 2u;

	public bool DKKHHCFAGNL
	{
		[CompilerGenerated]
		get
		{
			return IPDPHNLJNBM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IPDPHNLJNBM__BackingField = value;
		}
	}

	public bool AKKMBKHPIFB
	{
		[CompilerGenerated]
		get
		{
			return GOOGIEADBME__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GOOGIEADBME__BackingField = value;
		}
	}

	public uint CDBPHDDFMOO
	{
		[CompilerGenerated]
		get
		{
			return BDOJINFFHDC__BackingField;
		}
	}

	public uint IGFEKNKFDHJ
	{
		[CompilerGenerated]
		get
		{
			return BNNPAFMACPN__BackingField;
		}
	}

	public uint MNFLANJEDML
	{
		[CompilerGenerated]
		get
		{
			return IBEIBOKFLCP__BackingField;
		}
	}

	public bool NFNDDGNJFLM(MFNFLIEADHP AIEEOHNGEGG)
	{
		uint num = JHMINJNKKIO(AIEEOHNGEGG);
		if (num == 0)
		{
			return false;
		}
		uint num2 = NGDLKHOAKBA(num);
		if (num2 == 0)
		{
			return false;
		}
		uint num3 = NFEFBHDEODO(num2);
		IKCNODDDIHA iKCNODDDIHA = MFAACCCHEEH(num, num3);
		if (iKCNODDDIHA == null)
		{
			return false;
		}
		LIPICCADAFM lIPICCADAFM = MJPNGLELNMC(num2, num3);
		if (lIPICCADAFM == null)
		{
			return false;
		}
		HHFNDGPBNPN dataById = LKPKEOCIFAI.GCNOEHJJMBE.GetDataById(iKCNODDDIHA.JGCLALCNDOH);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			EHPBDFIEFEO dataById2 = LKPKEOCIFAI.AMINJOMPFFL.GetDataById(item);
			if (dataById2 == null || dataById2.PAPJDGEPNMB != IGFEKNKFDHJ)
			{
				continue;
			}
			uint num4 = 0u;
			foreach (KeyValuePair<uint, uint> item2 in lIPICCADAFM.CDLGLPAMBLK)
			{
				if (item2.Key == dataById2.IHCHOJFOAAJ)
				{
					num4 = item2.Value;
					break;
				}
			}
			if (num4 < dataById2.COABMBEAKKN)
			{
				return false;
			}
		}
		return !CNCJHPNLJLL(num, num3);
	}

	public bool GMIHHPAMAOO(MFNFLIEADHP AIEEOHNGEGG)
	{
		uint num = JHMINJNKKIO(AIEEOHNGEGG);
		if (num == 0)
		{
			return false;
		}
		if (!DBFDPDHEAAF(num))
		{
			return false;
		}
		return !NFNLKFKNNEI(num);
	}

	public void GADLAJBDMEP(uint BNGBDKFKIFH)
	{
		PlayerPrefs.SetInt(string.Format("{0}:{1}:{2}", Singleton<AccountNetCmdHandler>.Instance.GetUID(), "GachaEntryPoint", BNGBDKFKIFH), 1);
	}

	private bool FNONFELLNHD(MFNFLIEADHP AIEEOHNGEGG)
	{
		uint num = JHMINJNKKIO(AIEEOHNGEGG);
		if (num == 0)
		{
			return false;
		}
		if (!DBFDPDHEAAF(num))
		{
			return false;
		}
		uint num2 = NGDLKHOAKBA(num);
		if (num2 == 0)
		{
			return false;
		}
		NIDBHLGEDKB dataById = LKPKEOCIFAI.ANCAMCKGJLJ.GetDataById(num);
		if (dataById == null)
		{
			return false;
		}
		uint nLNIODAMACF = NFEFBHDEODO(num2);
		IKCNODDDIHA iKCNODDDIHA = MFAACCCHEEH(num, nLNIODAMACF);
		if (iKCNODDDIHA == null || iKCNODDDIHA.PJCENFAKHBI == null || iKCNODDDIHA.PJCENFAKHBI.Count == 0)
		{
			return false;
		}
		uint num3 = iKCNODDDIHA.PJCENFAKHBI[0];
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + "GachaRaffleCount" + num;
		if (PlayerPrefs.HasKey(key))
		{
			num3 = (uint)PlayerPrefs.GetInt(key);
		}
		int num4 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.EJOJMEEPJJK, 0L);
		uint num5 = num3 * dataById.GEPNNAOBBAL;
		return num4 >= num5;
	}

	public LIPICCADAFM MJPNGLELNMC(uint JDOAEINPJFL, uint HGHLHEFIMCL)
	{
		if (HGHLHEFIMCL == 0)
		{
			return null;
		}
		if (CGICEHFOBHD.TryGetValue(JDOAEINPJFL, out var value))
		{
			if (value.NMDEIGADJOP.Count < HGHLHEFIMCL)
			{
				return null;
			}
			int index = Mathf.Max(0, (int)(HGHLHEFIMCL - 1));
			return value.NMDEIGADJOP[index];
		}
		return null;
	}

	public uint JHMINJNKKIO(MFNFLIEADHP LNMMGEBFIAF)
	{
		if (LNMMGEBFIAF == null)
		{
			return 0u;
		}
		uint result = 0u;
		foreach (KeyValuePair<uint, uint> item in LNMMGEBFIAF.IHKPHLFBMKJ)
		{
			if (item.Key == CDBPHDDFMOO)
			{
				result = item.Value;
				break;
			}
		}
		return result;
	}

	public LIPICCADAFM OELMLCAGABN(uint JDOAEINPJFL, uint JFDBEBMJNEE)
	{
		if (!CGICEHFOBHD.TryGetValue(JDOAEINPJFL, out var value))
		{
			return null;
		}
		if (value.NMDEIGADJOP.Count - 1 < JFDBEBMJNEE)
		{
			return null;
		}
		return value.NMDEIGADJOP[(int)JFDBEBMJNEE];
	}

	public LIPICCADAFM BBFPOAEGMKK(uint JDOAEINPJFL, uint IHCHOJFOAAJ)
	{
		EGHCNAOIHGE CS_0024_003C_003E8__locals2 = new EGHCNAOIHGE();
		CS_0024_003C_003E8__locals2.id = IHCHOJFOAAJ;
		if (CGICEHFOBHD.TryGetValue(JDOAEINPJFL, out var value))
		{
			return value.NMDEIGADJOP.FirstOrDefault((LIPICCADAFM x) => x.KAEFBEIDEDG == CS_0024_003C_003E8__locals2.id);
		}
		return null;
	}

	public IKCNODDDIHA MFAACCCHEEH(uint BNGBDKFKIFH, uint NLNIODAMACF)
	{
		if (NLNIODAMACF == 0)
		{
			return null;
		}
		ILGMKPCFIKA dataById = LKPKEOCIFAI.KKICNAPKFCI.GetDataById(BNGBDKFKIFH);
		if (dataById == null)
		{
			return null;
		}
		if (NLNIODAMACF > dataById.BJHIGAPDGBP.Count)
		{
			return null;
		}
		return LKPKEOCIFAI.KPGKAENHDLG.GetDataById(dataById.BJHIGAPDGBP[(int)(NLNIODAMACF - 1)]);
	}

	public void AKLHECBJBOC(uint JDOAEINPJFL, uint HGHLHEFIMCL, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BELNHMPKJFP bELNHMPKJFP = HCEBLPCGFNH(JDOAEINPJFL);
		if (bELNHMPKJFP == null)
		{
			Debug.LogError($"发送抽奖协议, 找不到活动ID:{JDOAEINPJFL}对应的数据!");
			return;
		}
		if (HGHLHEFIMCL > bELNHMPKJFP.NMDEIGADJOP.Count || HGHLHEFIMCL == 0)
		{
			Debug.LogError($"发送扭蛋抽奖协议, 找不到扭蛋活动编号{HGHLHEFIMCL}对应的数据, 当前扭蛋记录数量:{bELNHMPKJFP.NMDEIGADJOP.Count}!");
			return;
		}
		DLMPDKEKLFM dLMPDKEKLFM = new DLMPDKEKLFM();
		dLMPDKEKLFM.KPHCPDGPJBC = JDOAEINPJFL;
		dLMPDKEKLFM.DLNMMODBIIJ = INBEPFFJIJG;
		dLMPDKEKLFM.LPKFCMPEIPO = HGHLHEFIMCL - 1;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dLMPDKEKLFM, JJKNCOLEFOO);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PHIPPOLNLNF>(AFKDMDMGOAJ.MsgScActivityGacha, FOHDDECICNC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BHACLEHJEHO>(AFKDMDMGOAJ.MsgScActivityGacha, INNIAPKHHMN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NIIHHOPKMOB>(AFKDMDMGOAJ.MsgScActivityGachaGroupChange, DLIHKAPNKEO);
	}

	private void FOHDDECICNC(PHIPPOLNLNF FJIJPJEHALB)
	{
		CGICEHFOBHD = FJIJPJEHALB.DPKKCNDIHKI;
		PGIIPCCKPMN = FJIJPJEHALB.IPGJFMJCEBE;
		OIFBBMPHOOJ();
	}

	public int NMJBFOPACDB(uint BNGBDKFKIFH)
	{
		return LKPKEOCIFAI.KKICNAPKFCI.GetDataById(BNGBDKFKIFH)?.BJHIGAPDGBP.Count ?? 0;
	}

	private void DLIHKAPNKEO(NIIHHOPKMOB FJIJPJEHALB)
	{
		uint num = FJIJPJEHALB.KPHCPDGPJBC;
		BELNHMPKJFP bELNHMPKJFP = HCEBLPCGFNH(num);
		if (bELNHMPKJFP == null)
		{
			Debug.LogError($"扭蛋活动池子状态转变, 找不到活动ID:{num}对应的扭蛋数据");
			return;
		}
		foreach (LIPICCADAFM item in bELNHMPKJFP.NMDEIGADJOP)
		{
			if (item.KAEFBEIDEDG == FJIJPJEHALB.KAEFBEIDEDG)
			{
				item.BFNMHCFDELN = ((FJIJPJEHALB.BFNMHCFDELN == OOBOFPLOFEF.End) ? OOBOFPLOFEF.End : OOBOFPLOFEF.Start);
				if (item.BFNMHCFDELN == OOBOFPLOFEF.Start)
				{
					item.CDLGLPAMBLK.Clear();
					Singleton<MessageSystemEx>.Instance.SendMessage(1402u, null);
				}
				return;
			}
		}
		LIPICCADAFM lIPICCADAFM = new LIPICCADAFM();
		lIPICCADAFM.KAEFBEIDEDG = FJIJPJEHALB.KAEFBEIDEDG;
		lIPICCADAFM.BFNMHCFDELN = OOBOFPLOFEF.Start;
		bELNHMPKJFP.NMDEIGADJOP.Add(lIPICCADAFM);
		Singleton<MessageSystemEx>.Instance.SendMessage(1402u, null);
	}

	public void JBCAGIFDKNK(uint JDOAEINPJFL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!CGICEHFOBHD.ContainsKey(JDOAEINPJFL) && !KLDGINFKNIF.Contains(JDOAEINPJFL))
		{
			KLDGINFKNIF.Add(JDOAEINPJFL);
			KCANAEMHCDC(JJKNCOLEFOO);
		}
	}

	public bool AKMGMMFNCJK(MFNFLIEADHP LNMMGEBFIAF)
	{
		if (!GMIHHPAMAOO(LNMMGEBFIAF) && !NFNDDGNJFLM(LNMMGEBFIAF))
		{
			return FNONFELLNHD(LNMMGEBFIAF);
		}
		return true;
	}

	private void INNIAPKHHMN(BHACLEHJEHO FJIJPJEHALB)
	{
		LIPICCADAFM lIPICCADAFM = OELMLCAGABN(FJIJPJEHALB.KPHCPDGPJBC, FJIJPJEHALB.LPKFCMPEIPO);
		if (lIPICCADAFM == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in FJIJPJEHALB.NLDIEBOKMDP)
		{
			if (lIPICCADAFM.CDLGLPAMBLK.ContainsKey(item.Key))
			{
				lIPICCADAFM.CDLGLPAMBLK[item.Key] += item.Value;
			}
			else
			{
				lIPICCADAFM.CDLGLPAMBLK[item.Key] = item.Value;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1400u, FJIJPJEHALB.NLDIEBOKMDP, FJIJPJEHALB.BKJGILFNHBN);
	}

	public void LPGHBBNLIFA()
	{
		DKKHHCFAGNL = true;
		AKKMBKHPIFB = true;
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PHIPPOLNLNF>(AFKDMDMGOAJ.MsgScGetActivityGacha, FOHDDECICNC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BHACLEHJEHO>(AFKDMDMGOAJ.MsgScActivityGacha, INNIAPKHHMN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIIHHOPKMOB>(AFKDMDMGOAJ.MsgScActivityGachaGroupChange, DLIHKAPNKEO);
	}

	public bool NFNLKFKNNEI(uint BNGBDKFKIFH)
	{
		return PlayerPrefs.GetInt(string.Format("{0}:{1}:{2}", Singleton<AccountNetCmdHandler>.Instance.GetUID(), "GachaEntryPoint", BNGBDKFKIFH)) == 1;
	}

	public void HIEEPMPIBJD()
	{
		DKKHHCFAGNL = true;
		AKKMBKHPIFB = true;
		KLDGINFKNIF.Clear();
	}

	private void OIFBBMPHOOJ()
	{
		foreach (DALANANJKPD item in LKPKEOCIFAI.FHBIFFBLIIF.GetList())
		{
			foreach (uint item2 in item.FOPMADAGIDE)
			{
				KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(item2);
				if (dataById == null)
				{
					Debug.LogError($"初始化扭蛋活动列表, 找不到对应的入口ID:{item2}");
					continue;
				}
				MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FFLDLHLGKPA);
				if (dataById2 == null)
				{
					Debug.LogError($"初始化扭蛋活动列表, 找不到对应的模块ID:{dataById.FFLDLHLGKPA}");
				}
				else
				{
					if (!dataById2.JFGMAJNDNND.ContainsKey(CDBPHDDFMOO))
					{
						continue;
					}
					uint num = dataById2.JFGMAJNDNND[CDBPHDDFMOO];
					NIDBHLGEDKB dataById3 = LKPKEOCIFAI.ANCAMCKGJLJ.GetDataById(num);
					if (dataById3 != null)
					{
						if (!FEHGBLGNEBL.ContainsKey(item.BJHIGAPDGBP))
						{
							FEHGBLGNEBL.set_Item(item.BJHIGAPDGBP, num);
						}
						break;
					}
					Debug.LogError($"初始化扭蛋活动列表, 找不到对应的扭蛋活动ID:{num}");
				}
			}
		}
	}

	public void KCANAEMHCDC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NJEDLLKCHCJ dKMPBDOFJNA = new NJEDLLKCHCJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public BELNHMPKJFP HCEBLPCGFNH(uint JDOAEINPJFL)
	{
		if (!CGICEHFOBHD.TryGetValue(JDOAEINPJFL, out var value))
		{
			return null;
		}
		return value;
	}

	public void PENOPGINEOE(uint BNGBDKFKIFH, uint LILNFHGGLML)
	{
		PlayerPrefs.SetInt(string.Format("{0}:{1}:{2}:{3}", Singleton<AccountNetCmdHandler>.Instance.GetUID(), "GachaGroupRedPoint", BNGBDKFKIFH, LILNFHGGLML), 1);
	}

	public bool CNCJHPNLJLL(uint BNGBDKFKIFH, uint LILNFHGGLML)
	{
		return PlayerPrefs.GetInt(string.Format("{0}:{1}:{2}:{3}", Singleton<AccountNetCmdHandler>.Instance.GetUID(), "GachaGroupRedPoint", BNGBDKFKIFH, LILNFHGGLML)) == 1;
	}

	public uint JNELFJFJEID(uint JDOAEINPJFL)
	{
		if (FEHGBLGNEBL.TryGetValue(JDOAEINPJFL, out var value))
		{
			return 0u;
		}
		return value;
	}

	public long AJBFOCHLFBJ(uint JDOAEINPJFL)
	{
		if (PGIIPCCKPMN.TryGetValue(JDOAEINPJFL, out var value))
		{
			return value;
		}
		return 0L;
	}

	public void OKNFMKCICEF(uint JDOAEINPJFL, bool JCECOLIPJCB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public uint NFEFBHDEODO(uint JDOAEINPJFL)
	{
		uint result = 1u;
		if (CGICEHFOBHD.TryGetValue(JDOAEINPJFL, out var value))
		{
			return (uint)value.NMDEIGADJOP.Count;
		}
		return result;
	}

	public uint NGDLKHOAKBA(uint JDOAEINPJFL)
	{
		foreach (KeyValuePair<uint, uint> item in FEHGBLGNEBL)
		{
			if (item.Value == JDOAEINPJFL)
			{
				return item.Key;
			}
		}
		return 0u;
	}

	public bool DBFDPDHEAAF(uint BNGBDKFKIFH)
	{
		NIDBHLGEDKB dataById = LKPKEOCIFAI.ANCAMCKGJLJ.GetDataById(BNGBDKFKIFH);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.JCBIJCJMMHJ != 0)
		{
			FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ);
			if (dataById2 != null && (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById2.INGKKACELNO || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > dataById2.ONICPOLHFEP))
			{
				return false;
			}
		}
		if (dataById.IDFIBFNELBG != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.IDFIBFNELBG))
		{
			return false;
		}
		return true;
	}
}
