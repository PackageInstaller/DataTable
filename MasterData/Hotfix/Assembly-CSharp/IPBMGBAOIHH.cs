using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class IPBMGBAOIHH : Singleton<IPBMGBAOIHH>
{
	public struct GKEKIPEOKAJ
	{
		public uint OMPKIALFHKL;

		public long DALKKPFGNAM;

		public long ONAHILOCLMM;

		public bool BGEPPJKBMOK;

		public List<BBIPLPPPFFN> NBGJBKAKGMN;

		public int APDIBAPKNLG;
	}

	private AJKNCHEJGEA JFHNNDMOCPK;

	private uint DNCJIGJOMJA;

	[CompilerGenerated]
	private Dictionary<uint, long> PEDLLKBKFBO__BackingField = new Dictionary<uint, long>();

	[CompilerGenerated]
	private List<GKEKIPEOKAJ> MHIMIBAPLCH__BackingField;

	public Dictionary<uint, long> ACBHICBILPH
	{
		[CompilerGenerated]
		get
		{
			return PEDLLKBKFBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDLLKBKFBO__BackingField = value;
		}
	}

	public List<GKEKIPEOKAJ> PAADKILBFMN
	{
		[CompilerGenerated]
		get
		{
			return MHIMIBAPLCH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHIMIBAPLCH__BackingField = value;
		}
	}

	public int PNMALGNIKPF()
	{
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		int num = (int)((int)(LKPKEOCIFAI.IHMIGPPBMCB.DGFNBINCECH / dataById.AHKIKIIJJNJ) * dataById.KEBPCGHDCNO);
		CJLKJKECION dataById2 = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM);
		if (dataById2 != null)
		{
			num += (int)dataById2.HDEHPHMCDCJ;
		}
		return num;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FNNEKIEOFPO>(AFKDMDMGOAJ.MsgScLobbyClaimAllLove, ALIICIDFPLJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ONIKENGEBED>(AFKDMDMGOAJ.MsgScLobbyClaimSingleLove, OIDEACJIKJK);
	}

	public void HIEEPMPIBJD()
	{
		JFHNNDMOCPK?.OFCHJEBIIKP();
		JFHNNDMOCPK = null;
		HEMNFDGIKFK();
	}

	public void FEILCALJDBG()
	{
		if (PAADKILBFMN != null && PAADKILBFMN.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyVowGainPanel, PAADKILBFMN);
		}
	}

	private void HEMNFDGIKFK()
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = Singleton<EDKIFPKEJCF>.Instance.OCBFCECEKHL("Main/Lobby/LoveUp");
		if (mFIGHDBBMCJ == null || mFIGHDBBMCJ.DPOGGFKLJLI == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, MFIGHDBBMCJ> item in mFIGHDBBMCJ.DPOGGFKLJLI)
		{
			list.Add(item.Value.LAIGGDHAOMK);
		}
		foreach (string item2 in list)
		{
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(item2);
		}
		mFIGHDBBMCJ.INADLADDJKH();
	}

	public void IIDDOGFODDB()
	{
		if (JFHNNDMOCPK == null)
		{
			OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
			DNCJIGJOMJA = dataById.AHKIKIIJJNJ;
			JFHNNDMOCPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(DNCJIGJOMJA, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}, null, -1);
		}
		else
		{
			OGLMIDJKPFM dataById2 = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
			if (DNCJIGJOMJA != dataById2.AHKIKIIJJNJ)
			{
				JFHNNDMOCPK.OFCHJEBIIKP();
				DNCJIGJOMJA = dataById2.AHKIKIIJJNJ;
				JFHNNDMOCPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(DNCJIGJOMJA, (object BPHHALPPCME) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
				}, null, -1);
			}
		}
		MMAHDMCNNJJ();
	}

	private void LMPBBKICEKM(uint GLMHFKJLMDP)
	{
		string jOKMLKMJMFD = "Main/Lobby/LoveUp/" + GLMHFKJLMDP;
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, MIGPOCBHCBE);
	}

	private int MIGPOCBHCBE(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		uint gLMHFKJLMDP = CBJNHMPKKCN.IDCDGIOHPGO.KBPCOLMMOPB();
		int num = Singleton<IPBMGBAOIHH>.Instance.PCJGADJEPGK(gLMHFKJLMDP);
		int num2 = Singleton<IPBMGBAOIHH>.Instance.PNMALGNIKPF();
		if (num < num2)
		{
			return 0;
		}
		return 1;
	}

	public void CGCEKMMBHFB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GDKEJLADJAH();
		EJNPGJOCKKE dKMPBDOFJNA = new EJNPGJOCKKE();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void ENJNGCKFGIN(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void MMAHDMCNNJJ()
	{
		if (ACBHICBILPH == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, long> item in ACBHICBILPH)
		{
			string jOKMLKMJMFD = "Main/Lobby/LoveUp/" + item.Key;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
		}
	}

	public long KBLKNPBJAJL(long BKAHDCCPEHL, long JIOKLLGBMKC, uint NAIKOPGPBDA)
	{
		long result = 0L;
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		if (dataById == null)
		{
			return result;
		}
		CJLKJKECION dataById2 = LKPKEOCIFAI.CCGFEDMGJKD.GetDataById(Singleton<BKEHAFOPMIA>.Instance.EBKFIDGMLLM);
		if (dataById2 == null)
		{
			return result;
		}
		if (dataById2.FKGFNGJKOON == 0)
		{
			return result;
		}
		int num = 0;
		if (dataById2.HDEHPHMCDCJ > NAIKOPGPBDA)
		{
			num = (int)((float)(dataById2.HDEHPHMCDCJ - NAIKOPGPBDA) * 1f / (float)dataById2.FKGFNGJKOON * (float)dataById.AHKIKIIJJNJ);
		}
		uint num2 = dataById2.HDEHPHMCDCJ / dataById2.FKGFNGJKOON * dataById.AHKIKIIJJNJ;
		result = (long)Mathf.Min(num, num2, JIOKLLGBMKC - BKAHDCCPEHL);
		return (long)Mathf.Max(result, 0f);
	}

	public int PCJGADJEPGK(uint GLMHFKJLMDP)
	{
		if (Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(GLMHFKJLMDP).hasMax)
		{
			return 0;
		}
		return OFICAGNHCAO(GLMHFKJLMDP);
	}

	public bool KPIGACGPGEG(uint GLMHFKJLMDP, uint EMIFMMPIFMP, NGIGNMFJIPO NMADCNHILHG)
	{
		bool result = false;
		if (ACBHICBILPH.TryGetValue(GLMHFKJLMDP, out var _))
		{
			if (PAADKILBFMN == null)
			{
				PAADKILBFMN = new List<GKEKIPEOKAJ>();
			}
			for (int i = 0; i < PAADKILBFMN.Count; i++)
			{
				GKEKIPEOKAJ value2 = PAADKILBFMN.get_Item(i);
				if (GLMHFKJLMDP == value2.OMPKIALFHKL)
				{
					value2.ONAHILOCLMM = EMIFMMPIFMP;
					PAADKILBFMN.set_Item(i, value2);
				}
			}
			result = ACBHICBILPH.Remove(GLMHFKJLMDP);
			HBGONOMPLNC(GLMHFKJLMDP);
		}
		IIDDOGFODDB();
		return result;
	}

	private void ALIICIDFPLJ(FNNEKIEOFPO DMLAAAJAFLL)
	{
		foreach (KeyValuePair<uint, long> item2 in DMLAAAJAFLL.LNOMCIBJAMI)
		{
			ABICKANDADF(item2.Key, item2.Value);
		}
		for (int i = 0; i < PAADKILBFMN.Count; i++)
		{
			GKEKIPEOKAJ value = PAADKILBFMN.get_Item(i);
			if (DMLAAAJAFLL.ONAHILOCLMM.ContainsKey(value.OMPKIALFHKL))
			{
				value.ONAHILOCLMM = DMLAAAJAFLL.ONAHILOCLMM[value.OMPKIALFHKL];
			}
			if (DMLAAAJAFLL.FGPDEGDPAOK.ContainsKey(value.OMPKIALFHKL))
			{
				value.BGEPPJKBMOK = true;
				value.NBGJBKAKGMN = new List<BBIPLPPPFFN>();
				foreach (KeyValuePair<uint, uint> item3 in DMLAAAJAFLL.FGPDEGDPAOK[value.OMPKIALFHKL].KJMONEFIHBF)
				{
					if (item3.Value != 0)
					{
						BBIPLPPPFFN item = new BBIPLPPPFFN(item3.Key, (int)item3.Value);
						value.NBGJBKAKGMN.Add(item);
					}
				}
				value.NBGJBKAKGMN.Sort((BBIPLPPPFFN a, BBIPLPPPFFN b) => a.CICBJAGANKJ.CompareTo(b.CICBJAGANKJ));
			}
			PAADKILBFMN.set_Item(i, value);
		}
		for (int num = PAADKILBFMN.Count - 1; num >= 0; num--)
		{
			GKEKIPEOKAJ gKEKIPEOKAJ = PAADKILBFMN.get_Item(num);
			if (gKEKIPEOKAJ.ONAHILOCLMM <= 0 || gKEKIPEOKAJ.ONAHILOCLMM - gKEKIPEOKAJ.DALKKPFGNAM <= 0 || (gKEKIPEOKAJ.BGEPPJKBMOK && gKEKIPEOKAJ.NBGJBKAKGMN.Count <= 0))
			{
				PAADKILBFMN.RemoveAt(num);
			}
		}
		PAADKILBFMN.Sort((GKEKIPEOKAJ a, GKEKIPEOKAJ b) =>
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(a.OMPKIALFHKL);
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(b.OMPKIALFHKL);
			bool flag = Singleton<CBKFICBBIIB>.Instance.JILOHLPEJEL(eOICOPLMKAL.OMPKIALFHKL);
			bool flag2 = Singleton<CBKFICBBIIB>.Instance.JILOHLPEJEL(eOICOPLMKAL2.OMPKIALFHKL);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			return (int)((eOICOPLMKAL != null && eOICOPLMKAL2 != null && eOICOPLMKAL.GNJKHHNHNDO != null && eOICOPLMKAL2.GNJKHHNHNDO != null && eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO != eOICOPLMKAL2.GNJKHHNHNDO.KEBPCGHDCNO) ? (eOICOPLMKAL2.GNJKHHNHNDO.KEBPCGHDCNO - eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO) : (b.OMPKIALFHKL - a.OMPKIALFHKL));
		});
	}

	public List<uint> EDOOAFOEFMM()
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, long> item in ACBHICBILPH)
		{
			list.Add(item.Key);
		}
		list.Sort((uint a, uint b) =>
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(a);
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(b);
			bool flag = Singleton<CBKFICBBIIB>.Instance.JILOHLPEJEL(eOICOPLMKAL.OMPKIALFHKL);
			bool flag2 = Singleton<CBKFICBBIIB>.Instance.JILOHLPEJEL(eOICOPLMKAL2.OMPKIALFHKL);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			return (int)((eOICOPLMKAL != null && eOICOPLMKAL2 != null && eOICOPLMKAL.GNJKHHNHNDO != null && eOICOPLMKAL2.GNJKHHNHNDO != null && eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO != eOICOPLMKAL2.GNJKHHNHNDO.KEBPCGHDCNO) ? (eOICOPLMKAL2.GNJKHHNHNDO.KEBPCGHDCNO - eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO) : (b - a));
		});
		return list;
	}

	[CompilerGenerated]
	private void HMLOCCKPDKO(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void MEJEEDFLPCN()
	{
		foreach (KeyValuePair<uint, long> item in ACBHICBILPH)
		{
			LMPBBKICEKM(item.Key);
		}
		MMAHDMCNNJJ();
	}

	public void GDKEJLADJAH()
	{
		PAADKILBFMN = new List<GKEKIPEOKAJ>();
		foreach (KeyValuePair<uint, long> item2 in ACBHICBILPH)
		{
			GKEKIPEOKAJ item = new GKEKIPEOKAJ
			{
				OMPKIALFHKL = item2.Key
			};
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.OMPKIALFHKL);
			if (eOICOPLMKAL != null && eOICOPLMKAL.GNJKHHNHNDO != null)
			{
				item.DALKKPFGNAM = eOICOPLMKAL.GNJKHHNHNDO.KEBPCGHDCNO;
			}
			item.BGEPPJKBMOK = false;
			PAADKILBFMN.Add(item);
		}
		PAADKILBFMN.Sort((GKEKIPEOKAJ a, GKEKIPEOKAJ b) => a.OMPKIALFHKL.CompareTo(b.OMPKIALFHKL));
	}

	public void DKKJKOKDCAF(OFLIKKCOACM DMLAAAJAFLL)
	{
		ACBHICBILPH.Clear();
		foreach (LPOKFKHMMPO item in DMLAAAJAFLL.NNLNCDFHMCM)
		{
			uint num = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(item.OMPKIALFHKL).get_Item(0);
			if (!ACBHICBILPH.ContainsKey(num) && num != 0 && item.EEJOMFGPPLE != 0L)
			{
				ACBHICBILPH.Add(num, item.EEJOMFGPPLE);
			}
		}
		MEJEEDFLPCN();
	}

	public void ABICKANDADF(uint GLMHFKJLMDP, long CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN <= 0)
		{
			return;
		}
		uint num = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP).get_Item(0);
		if (PAADKILBFMN != null)
		{
			for (int i = 0; i < PAADKILBFMN.Count; i++)
			{
				if (PAADKILBFMN.get_Item(i).OMPKIALFHKL == num)
				{
					GKEKIPEOKAJ value = PAADKILBFMN.get_Item(i);
					value.APDIBAPKNLG = Singleton<BKEHAFOPMIA>.Instance.GCFIOHHDJGM(GLMHFKJLMDP);
					PAADKILBFMN.set_Item(i, value);
					break;
				}
			}
		}
		if (ACBHICBILPH.ContainsKey(GLMHFKJLMDP))
		{
			ACBHICBILPH.set_Item(GLMHFKJLMDP, CBJNHMPKKCN);
		}
		else
		{
			ACBHICBILPH.Add(GLMHFKJLMDP, CBJNHMPKKCN);
			LMPBBKICEKM(GLMHFKJLMDP);
		}
		IIDDOGFODDB();
		uint gLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(num);
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(gLMHFKJLMDP);
		if (bIEKJCNGBCH != null && bIEKJCNGBCH.ODIOMGCMBHK != null)
		{
			if (bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE == null)
			{
				bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE = new KGLGPOBFABJ();
			}
			bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE.OLHCEDOOEKK = CBJNHMPKKCN;
			bIEKJCNGBCH.ODIOMGCMBHK.IECIINGBPCE.OGOCEOFAONF = 0u;
		}
	}

	public void OIDEACJIKJK(ONIKENGEBED DMLAAAJAFLL)
	{
		ABICKANDADF(DMLAAAJAFLL.OMPKIALFHKL, DMLAAAJAFLL.EBCAAIGBGDI);
		for (int i = 0; i < PAADKILBFMN.Count; i++)
		{
			GKEKIPEOKAJ value = PAADKILBFMN.get_Item(i);
			if (DMLAAAJAFLL.OMPKIALFHKL == value.OMPKIALFHKL)
			{
				value.ONAHILOCLMM = DMLAAAJAFLL.ONAHILOCLMM;
				PAADKILBFMN.set_Item(i, value);
			}
		}
		for (int num = PAADKILBFMN.Count - 1; num >= 0; num--)
		{
			GKEKIPEOKAJ gKEKIPEOKAJ = PAADKILBFMN.get_Item(num);
			if (gKEKIPEOKAJ.ONAHILOCLMM <= 0 || gKEKIPEOKAJ.ONAHILOCLMM - gKEKIPEOKAJ.DALKKPFGNAM <= 0 || (gKEKIPEOKAJ.BGEPPJKBMOK && gKEKIPEOKAJ.NBGJBKAKGMN.Count <= 0))
			{
				PAADKILBFMN.RemoveAt(num);
			}
		}
		foreach (GKEKIPEOKAJ item in PAADKILBFMN)
		{
			PDOCNHDPILG.IJGJDAACPMH(item);
		}
		PAADKILBFMN.Clear();
	}

	[CompilerGenerated]
	private bool DHLIMAMPCBO(KeyValuePair<uint, long> JLECDBHCKEP)
	{
		return PCJGADJEPGK(JLECDBHCKEP.Key) > 0;
	}

	public void DANMABKPNDM(IGECFELLKDA BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<uint, long> item in BPNAMLNEDMJ.LNOMCIBJAMI)
		{
			ABICKANDADF(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, long> item2 in BPNAMLNEDMJ.ONAHILOCLMM)
		{
			NGIGNMFJIPO nMADCNHILHG = null;
			if (BPNAMLNEDMJ.FGPDEGDPAOK.ContainsKey(item2.Key))
			{
				nMADCNHILHG = BPNAMLNEDMJ.FGPDEGDPAOK[item2.Key];
			}
			KPIGACGPGEG(item2.Key, (uint)item2.Value, nMADCNHILHG);
		}
	}

	public bool AMCJJLGKHLL(List<uint> BFLMGOAGEIB)
	{
		if (ACBHICBILPH.Count <= 0)
		{
			return false;
		}
		bool result = false;
		foreach (uint item in BFLMGOAGEIB)
		{
			uint key = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(item).get_Item(0);
			if (ACBHICBILPH.ContainsKey(key) && OFICAGNHCAO(item) > 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void HAIKKBKHAHM(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GDKEJLADJAH();
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP).get_Item(0);
		NLPAKLMPAMM dKMPBDOFJNA = new NLPAKLMPAMM
		{
			OMPKIALFHKL = GLMHFKJLMDP
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool PLLJNHJJFBK()
	{
		if (ACBHICBILPH.Count <= 0)
		{
			return false;
		}
		return ACBHICBILPH.Any((KeyValuePair<uint, long> JLECDBHCKEP) => PCJGADJEPGK(JLECDBHCKEP.Key) > 0);
	}

	public int JPLKFLEEIIJ(int GOLBJICPKEE)
	{
		int num = 0;
		string[] array = LKPKEOCIFAI.IHMIGPPBMCB.IHBMOEIHCFD.Split(',');
		int num2 = array.Length;
		for (int i = 0; i < num2; i++)
		{
			int num3 = array[i].Split(':')[0].BGEHJPHGIKO();
			int num4 = array[i].Split(':')[2].BGEHJPHGIKO();
			if (GOLBJICPKEE >= num3)
			{
				num += GOLBJICPKEE / num3 * num4;
				GOLBJICPKEE -= GOLBJICPKEE / num3 * num3;
			}
		}
		return num;
	}

	public int OFICAGNHCAO(uint GLMHFKJLMDP)
	{
		int result = 0;
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP).get_Item(0);
		if (!ACBHICBILPH.ContainsKey(GLMHFKJLMDP))
		{
			return result;
		}
		if (ACBHICBILPH.get_Item(GLMHFKJLMDP) <= 0)
		{
			return result;
		}
		OGLMIDJKPFM dataById = LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL);
		if (dataById == null)
		{
			return result;
		}
		result = (int)((int)((long)Mathf.Min(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - ACBHICBILPH.get_Item(GLMHFKJLMDP), LKPKEOCIFAI.IHMIGPPBMCB.DGFNBINCECH) / dataById.AHKIKIIJJNJ) * dataById.KEBPCGHDCNO);
		return result + Singleton<BKEHAFOPMIA>.Instance.GCFIOHHDJGM(GLMHFKJLMDP);
	}

	private void HBGONOMPLNC(uint GLMHFKJLMDP)
	{
		string jOKMLKMJMFD = "Main/Lobby/LoveUp/" + GLMHFKJLMDP;
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(jOKMLKMJMFD);
	}
}
