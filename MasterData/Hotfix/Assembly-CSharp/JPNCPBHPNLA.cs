using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;

public class JPNCPBHPNLA : Singleton<JPNCPBHPNLA>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IMBPPIPBPBG
	{
		public HashSet<uint> result;

		public List<uint> resultList;
	}

	public static uint LINHEHLFDCJ = 1u;

	public ushort NLAJBCLHELN = 4;

	public ushort DAMAIDKKHMH = 4;

	private bool PEIOFCNFCHI;

	private Dictionary<sbyte, IEHLEGIHDBC> GCPJGJDHOJB = new Dictionary<sbyte, IEHLEGIHDBC>();

	private Dictionary<int, CNAKHGBIELG> EMGJKLJJPGJ = new Dictionary<int, CNAKHGBIELG>();

	private List<EOICOPLMKAL> DFOCLBLEMJL = new List<EOICOPLMKAL>();

	private List<EOICOPLMKAL> IANOOCADOKD = new List<EOICOPLMKAL>();

	private List<EOICOPLMKAL> MDJEJHMCDJF = new List<EOICOPLMKAL>();

	private Dictionary<uint, uint> ONLDLNGCKMB = new Dictionary<uint, uint>();

	public const string HPBDAAFAEAN = "ReverseGunKey";

	public ECELNMCINFH HACFLICJODJ;

	private Dictionary<int, EOICOPLMKAL[]> GDMENHEEBON = new Dictionary<int, EOICOPLMKAL[]>();

	private int ANEDCJKICBC;

	private bool PGBAEJANDGJ;

	private uint EPCPODFAFNA;

	private Dictionary<ulong, Dictionary<uint, float>> EBMDDDEEGOL = new Dictionary<ulong, Dictionary<uint, float>>();

	private List<PCODPEIDJAH> DIJGCOPJMDA;

	private Dictionary<uint, MAHOBGJJGPA> MHHPDMFOBPC = new Dictionary<uint, MAHOBGJJGPA>();

	private AJKNCHEJGEA JPPDNFEBNAB;

	private bool PAPJMIMABPB;

	private readonly float BBHLIBPLCMG = 3.5f;

	private List<EOICOPLMKAL> HDOIBJMHGEN;

	private HashSet<uint> LJFBDPBMBJM = new HashSet<uint>();

	private readonly string MKFBKJCAJMO = "TransformRedPointFlagKey";

	public Dictionary<uint, uint> AAOHJPPLACC => ONLDLNGCKMB;

	public int BPOOIOBJPLL => DFOCLBLEMJL.Count;

	public List<EOICOPLMKAL> AIHNOHMJAKL => DFOCLBLEMJL;

	public List<EOICOPLMKAL> ADOHHHDJEMC => JOCJKMLDPKK();

	public List<EOICOPLMKAL> NMOAAEPELKA => DINKAODNNCM();

	public Dictionary<int, EOICOPLMKAL[]> KFOMFFDNHCI => GDMENHEEBON;

	public unsafe uint GPDHJIAPJBG
	{
		get
		{
			return EPCPODFAFNA;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid calli metadata token*/;
		}
	}

	public Dictionary<uint, MAHOBGJJGPA> GDJKHEBFJDJ => MHHPDMFOBPC;

	public void LLFGGLAPJBI(CEAEFDODDFO[] MJBCLIGOCKL)
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		DFOCLBLEMJL.Clear();
		IANOOCADOKD.Clear();
		foreach (PCODPEIDJAH item in DCAPFGJLHCI())
		{
			IANOOCADOKD.Add(new EOICOPLMKAL().PKBKGFGNFBL(item.BJHIGAPDGBP));
		}
		for (int i = 0; i < MJBCLIGOCKL.Length; i++)
		{
			if (!ICEHGNLPDBN(MJBCLIGOCKL[i].BJHIGAPDGBP))
			{
				continue;
			}
			EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL().PKBKGFGNFBL(MJBCLIGOCKL[i]);
			if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null)
			{
				eOICOPLMKAL.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
			}
			DFOCLBLEMJL.Add(eOICOPLMKAL);
			foreach (EOICOPLMKAL item2 in IANOOCADOKD)
			{
				if (item2.OMPKIALFHKL == eOICOPLMKAL.OMPKIALFHKL)
				{
					IANOOCADOKD.Remove(item2);
					break;
				}
			}
			Singleton<LIKELBFEHGG>.Instance.JJGOMGPBHAL(eOICOPLMKAL.DKNLBJLDEBP);
		}
		POCCJGBHFIG();
		HACFLICJODJ = (ECELNMCINFH)GameSettingConfig.GetInt("GunSortType", 101007);
		Singleton<MAIACLPCDLN>.Instance.JIAIGKNMLJO = true;
		DFOCLBLEMJL = DFOCLBLEMJL.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
	}

	private void DABPJEJMLIP()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100077) == 0)
		{
			return;
		}
		LKPKEOCIFAI.NAJFNCOPGAA.ForcePreLoadAll();
		List<CPHNCFHNNKN> list = LKPKEOCIFAI.NAJFNCOPGAA.GetList();
		MHHPDMFOBPC.Clear();
		Dictionary<uint, MAHOBGJJGPA> dictionary = new Dictionary<uint, MAHOBGJJGPA>();
		foreach (CPHNCFHNNKN item in list)
		{
			if (!dictionary.ContainsKey(item.KOPEKKOAHAD))
			{
				MAHOBGJJGPA mAHOBGJJGPA = new MAHOBGJJGPA(item.KOPEKKOAHAD, item.KOPEKKOAHAD);
				mAHOBGJJGPA.JDADJJMJOJI.AddRange(item.FJEFNAJICFB);
				dictionary.Add(item.KOPEKKOAHAD, mAHOBGJJGPA);
			}
			else
			{
				dictionary.get_Item(item.KOPEKKOAHAD).JDADJJMJOJI.AddRange(item.FJEFNAJICFB);
			}
			foreach (uint item2 in item.FJEFNAJICFB)
			{
				if (!dictionary.ContainsKey(item2))
				{
					MAHOBGJJGPA mAHOBGJJGPA2 = new MAHOBGJJGPA(item2, item.KOPEKKOAHAD);
					mAHOBGJJGPA2.JDADJJMJOJI.Add(item.KOPEKKOAHAD);
					LMLMOPBNKNJ dataById = LKPKEOCIFAI.HJOMOJNABIF.GetDataById(item2);
					if (dataById != null)
					{
						mAHOBGJJGPA2.ABEGAIGOLLE.AddRange(dataById.LAHKCBFIDFA);
					}
					dictionary.Add(item2, mAHOBGJJGPA2);
				}
				else
				{
					dictionary.get_Item(item2).JDADJJMJOJI.Add(item.KOPEKKOAHAD);
				}
			}
		}
		int num = 0;
		foreach (KeyValuePair<uint, MAHOBGJJGPA> item3 in dictionary)
		{
			if (KFALKHIAGNC(item3.Key))
			{
				item3.Value.JDADJJMJOJI.RemoveWhere((uint IHCHOJFOAAJ) => !KFALKHIAGNC(IHCHOJFOAAJ));
				if (item3.Value.JDADJJMJOJI.Count > 0)
				{
					MHHPDMFOBPC.Add(item3.Key, item3.Value);
				}
				continue;
			}
			int num2 = 0;
			foreach (uint item4 in LKPKEOCIFAI.FOBIDBHMBFK.GetDataById(46L).BJHIGAPDGBP)
			{
				DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				CEIALKKAAJD dataById2 = LKPKEOCIFAI.KBOPGFPGOIA.GetDataById(item4, ignoreEmpty: true);
				if (dataById2 != null && dataById2.BIOFALBEGEH == item3.Key)
				{
					num2 = (int)dataById2.ACFFDNHHDGH;
				}
			}
			num2 -= (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			num = ((num != 0 || num2 <= 0) ? Mathf.Min(num, num2) : num2);
		}
		HFGOGNNHHMN(num);
	}

	public bool BPIBNCCDKOJ(uint GLMHFKJLMDP)
	{
		if (NNBPKAJMANJ(GLMHFKJLMDP))
		{
			List<uint> list = IGDDKNFGGNP(GLMHFKJLMDP);
			uint num = GLMHFKJLMDP;
			if (list.get_Item(0) == GLMHFKJLMDP)
			{
				num = list.get_Item(1);
			}
			foreach (EOICOPLMKAL item in DFOCLBLEMJL)
			{
				if (item.OMPKIALFHKL == num)
				{
					return true;
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	private int NBHIFKGGCNI(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	public HashSet<uint> CIBGEDOFJNA()
	{
		return LJFBDPBMBJM;
	}

	public void GCOIBHGFMOC()
	{
		GDMENHEEBON.Clear();
		DFOCLBLEMJL.Clear();
	}

	public CFMFBPGFFMN EECPLDHADFI(int NHHIPDPGILN, int GLMHFKJLMDP)
	{
		//Discarded unreachable code: IL_001b, IL_001d, IL_001e, IL_0030, IL_0044, IL_0045, IL_004a
		//IL_0047: Expected VT, but got I4
		if (/*Error near IL_0006: Stack underflow*/ < /*Error: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0044*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0030*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0xED*/;
	}

	public List<int> IIFGBCEMBNN()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, EOICOPLMKAL[]> item in GDMENHEEBON)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public List<uint> IGDDKNFGGNP(uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		IGDDKNFGGNP(GLMHFKJLMDP, list);
		return list;
	}

	public EOICOPLMKAL LHCFNNNLDEH(long IHCHOJFOAAJ, uint JONOLPJOCKG)
	{
		for (int i = 0; i < DFOCLBLEMJL.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = DFOCLBLEMJL.get_Item(i);
			if (eOICOPLMKAL.IHCHOJFOAAJ == IHCHOJFOAAJ && eOICOPLMKAL.JONOLPJOCKG == JONOLPJOCKG)
			{
				return eOICOPLMKAL;
			}
		}
		EKLJLHLAIFM eKLJLHLAIFM = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ;
		if (eKLJLHLAIFM != null)
		{
			for (int j = 0; j < eKLJLHLAIFM.LNCEEEKAGBJ(); j++)
			{
				NDHMMAOAIGH nDHMMAOAIGH = eKLJLHLAIFM.BFDCKDFPLCC(j);
				if (nDHMMAOAIGH.LDANMBHJFMP())
				{
					continue;
				}
				for (int k = 0; k < nDHMMAOAIGH.HKBCLHLLPBK(); k++)
				{
					JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(k);
					if (jABKANNGELA.OMPKIALFHKL != 0)
					{
						EOICOPLMKAL eOICOPLMKAL2 = EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA);
						if (eOICOPLMKAL2.IHCHOJFOAAJ == IHCHOJFOAAJ && j + 1 == JONOLPJOCKG)
						{
							return eOICOPLMKAL2;
						}
					}
				}
			}
		}
		return null;
	}

	public List<EOICOPLMKAL> PADMHGNLNPJ(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.Level;
		if (HFPHBCHABPD(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		DFOCLBLEMJL = EJGOPOLDFAG(DFOCLBLEMJL);
		IANOOCADOKD = EJGOPOLDFAG(IANOOCADOKD);
		return EJGOPOLDFAG(HPGJEDJCMNM);
	}

	private void LFADCHIMMAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		uint num2 = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == 49)
		{
			uint num3 = num2 / 100;
			CIOKFKJDEMB(num3)?.PIIIILFOBAM(num2);
		}
	}

	public List<EOICOPLMKAL> MBJIPIFPMBG(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.Rank;
		return GCGHBIDCEGO(HPGJEDJCMNM);
	}

	private int ENOECEGAJLJ(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		return ENOECEGAJLJ();
	}

	[CompilerGenerated]
	private bool MPNFJGPCJBG(EOICOPLMKAL GLMFLEDLPEK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Not a type handle*/;
		}
	}

	public void AFGIKBJPKNF(uint MDAAMANINBM)
	{
		foreach (EOICOPLMKAL item in DFOCLBLEMJL)
		{
			item.OCIFMMLLGIF(MDAAMANINBM);
		}
	}

	private void IPCPEMOBPAI(DCCIGLECMHN PPJGFEAOAKE)
	{
	}

	private bool HFPHBCHABPD(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		for (int i = 1; i < HPGJEDJCMNM.Count; i++)
		{
			if (HPGJEDJCMNM.get_Item(i - 1).JJDBINEHHEK < HPGJEDJCMNM.get_Item(i).JJDBINEHHEK)
			{
				return false;
			}
			if (HPGJEDJCMNM.get_Item(i - 1).JJDBINEHHEK == HPGJEDJCMNM.get_Item(i).JJDBINEHHEK && HPGJEDJCMNM.get_Item(i - 1).IHEAEIAIEAK < HPGJEDJCMNM.get_Item(i).IHEAEIAIEAK)
			{
				return false;
			}
			if (HPGJEDJCMNM.get_Item(i - 1).JJDBINEHHEK == HPGJEDJCMNM.get_Item(i).JJDBINEHHEK && HPGJEDJCMNM.get_Item(i - 1).IHEAEIAIEAK == HPGJEDJCMNM.get_Item(i).IHEAEIAIEAK && HPGJEDJCMNM.get_Item(i - 1).LLHOLOLDGHL < HPGJEDJCMNM.get_Item(i).LLHOLOLDGHL)
			{
				return false;
			}
			if (HPGJEDJCMNM.get_Item(i - 1).JJDBINEHHEK == HPGJEDJCMNM.get_Item(i).JJDBINEHHEK && HPGJEDJCMNM.get_Item(i - 1).IHEAEIAIEAK == HPGJEDJCMNM.get_Item(i).IHEAEIAIEAK && HPGJEDJCMNM.get_Item(i - 1).LLHOLOLDGHL == HPGJEDJCMNM.get_Item(i).LLHOLOLDGHL && HPGJEDJCMNM.get_Item(i - 1).IHCHOJFOAAJ < HPGJEDJCMNM.get_Item(i).IHCHOJFOAAJ)
			{
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private int PPPLMAKLAJB(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	public bool AEHJFOBNOHA(uint KLJHMGFHEJD, uint CLEJHENANDK, bool OEKIKHICBGH = true)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(KLJHMGFHEJD);
		if (dataById.GGDJBLMKGIH.Length == 0)
		{
			return OEKIKHICBGH;
		}
		return dataById.GGDJBLMKGIH.Contains(CLEJHENANDK);
	}

	public void EIHNKFGKODN()
	{
		PGBAEJANDGJ = true;
		LCJFACMOJJA();
	}

	private List<EOICOPLMKAL> GFICMFGAPPK(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		return ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, bool>)((EOICOPLMKAL d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF6*/;
		})).ToList();
	}

	[CompilerGenerated]
	private void BHAJKPDDDCB(RepeatedField<uint> IBDDEPCJOAK, RepeatedField<uint> NJLELAOLJLP, bool ICHHKLKAHEH)
	{
		IBDDEPCJOAK.Clear();
		for (int i = 0; i < NJLELAOLJLP.Count; i++)
		{
			uint item = (ICHHKLKAHEH ? PLKPHEPIFHK(NJLELAOLJLP[i]) : NJLELAOLJLP[i]);
			IBDDEPCJOAK.Add(item);
		}
	}

	public EOICOPLMKAL[] KENPGCHANBF(int IHCHOJFOAAJ)
	{
		if (!GDMENHEEBON.ContainsKey(IHCHOJFOAAJ))
		{
			return null;
		}
		return GDMENHEEBON.get_Item(IHCHOJFOAAJ);
	}

	public bool OCPCPAPOHFG(EOICOPLMKAL MCNKCMNGEFG)
	{
		foreach (EOICOPLMKAL item in IANOOCADOKD)
		{
			if (item.BJHIGAPDGBP == MCNKCMNGEFG.BJHIGAPDGBP)
			{
				return true;
			}
		}
		return false;
	}

	public void CMBKNOLGCEP()
	{
		DFOCLBLEMJL.Reverse();
		IANOOCADOKD.Reverse();
	}

	public void NENPHGDOMFO(uint BEKFCBDHGMA, uint MFPHJPLKMOJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (PAPJMIMABPB)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(160213));
			return;
		}
		PAPJMIMABPB = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BBHLIBPLCMG, (object BPHHALPPCME) =>
		{
			PAPJMIMABPB = false;
		});
		OHDPILNAIEJ oHDPILNAIEJ = new OHDPILNAIEJ();
		oHDPILNAIEJ.OMPKIALFHKL = BEKFCBDHGMA;
		if (BEKFCBDHGMA == MFPHJPLKMOJ)
		{
			oHDPILNAIEJ.AFNCPJFDAOP = 0u;
		}
		else
		{
			oHDPILNAIEJ.AFNCPJFDAOP = MFPHJPLKMOJ;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oHDPILNAIEJ, JJKNCOLEFOO);
	}

	private bool ANBAPHECFCL(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		for (int i = 1; i < HPGJEDJCMNM.Count; i++)
		{
			int num = BDHCIDKGAEF(HPGJEDJCMNM.get_Item(i - 1).KHPNDKKKENF);
			int num2 = BDHCIDKGAEF(HPGJEDJCMNM.get_Item(i).KHPNDKKKENF);
			if (num < num2)
			{
				return false;
			}
			if (num == num2 && HPGJEDJCMNM.get_Item(i - 1).LLHOLOLDGHL < HPGJEDJCMNM.get_Item(i).LLHOLOLDGHL)
			{
				return false;
			}
			if (num == num2 && HPGJEDJCMNM.get_Item(i - 1).LLHOLOLDGHL == HPGJEDJCMNM.get_Item(i).LLHOLOLDGHL && HPGJEDJCMNM.get_Item(i - 1).GDCHGKKPJEF < HPGJEDJCMNM.get_Item(i).GDCHGKKPJEF)
			{
				return false;
			}
		}
		return true;
	}

	private List<EOICOPLMKAL> LKCKKIALKGP(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		if (MLOGACLCJJB(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		List<EOICOPLMKAL> list = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL GLMFLEDLPEK) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCC*/;
		})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}))
			.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}))
			.ToList();
		if (DMKKLACAHMA())
		{
			list.Reverse();
		}
		return list;
	}

	private List<EOICOPLMKAL> GCGHBIDCEGO(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		checked
		{
			List<EOICOPLMKAL> list = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, bool>)((EOICOPLMKAL GLMFLEDLPEK) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Not a type handle*/;
			})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFF*/;
			})).ThenByDescending((EOICOPLMKAL d) => d.IHEAEIAIEAK)
				.ThenByDescending((EOICOPLMKAL d) => d.JJDBINEHHEK)
				.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
				{
					//IL_0004: Expected Obj, but got I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0003: Read out of bounds.*/;
				}))
				.ToList();
			if (DMKKLACAHMA())
			{
				list.Reverse();
			}
			return list;
		}
	}

	[CompilerGenerated]
	private int NLLGNENLPOM(EOICOPLMKAL GLMFLEDLPEK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCC*/;
	}

	public void GDEDAMDAILN(uint PAPNJOHELJJ)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		if (dataById == null)
		{
			return;
		}
		CNAKHGBIELG cNAKHGBIELG = new CNAKHGBIELG();
		cNAKHGBIELG.PAPNJOHELJJ = PAPNJOHELJJ;
		new JGHGOHIBBDL().GICFPAGICGE = PAPNJOHELJJ;
		DFOCLBLEMJL = new List<EOICOPLMKAL>();
		foreach (PCODPEIDJAH item in DCAPFGJLHCI())
		{
			EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
			CEAEFDODDFO cEAEFDODDFO = new CEAEFDODDFO();
			KBEBLHEANKM.DNCLHCFKLDJ(item, cEAEFDODDFO);
			cEAEFDODDFO.CBLHHMLLKCE = 1u;
			cEAEFDODDFO.GEHDGIPELJC = item.JCNMFBDICCF;
			cEAEFDODDFO.PMLLHAMHPFL = item.JCNMFBDICCF;
			cEAEFDODDFO.LMDNLBCMGBO = item.LOOJIMMPAKK;
			LLNPCPJODCH lLNPCPJODCH = new LLNPCPJODCH();
			lLNPCPJODCH.HHCCPINIOMA = new PBFKEBDAPEC();
			lLNPCPJODCH.HHCCPINIOMA.BJHIGAPDGBP = item.GNENGMCHKGN;
			lLNPCPJODCH.HHCCPINIOMA.MCGAGLHLLPG = item.GNENGMCHKGN;
			Singleton<KOBBPNOHLFJ>.Instance.PPPMNFKAHCK(lLNPCPJODCH);
			cEAEFDODDFO.HOHEFNPLCLH = item.GNENGMCHKGN;
			eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO);
			DFOCLBLEMJL.Add(eOICOPLMKAL);
			cNAKHGBIELG.BOPFNDEBJNI.set_Item(item.IHCHOJFOAAJ, new PMLJBCEJODO(cEAEFDODDFO));
		}
		EMGJKLJJPGJ.set_Item(dataById.PAPJDGEPNMB, cNAKHGBIELG);
	}

	public bool ABGIKLLMCNP(uint GLMHFKJLMDP)
	{
		if (MHHPDMFOBPC.TryGetValue(GLMHFKJLMDP, out var _))
		{
			return true;
		}
		foreach (KeyValuePair<uint, MAHOBGJJGPA> item in MHHPDMFOBPC)
		{
			if (item.Value != null && item.Value.JKBGNCMFHPC == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	public EOICOPLMKAL DPJGHDJDBJH(long IHCHOJFOAAJ)
	{
		EOICOPLMKAL eOICOPLMKAL = null;
		eOICOPLMKAL = CIOKFKJDEMB(IHCHOJFOAAJ);
		if (eOICOPLMKAL == null || (eOICOPLMKAL != null && eOICOPLMKAL.KHPNDKKKENF.PGFBCNEONGP))
		{
			return null;
		}
		for (int i = 0; i < eOICOPLMKAL.MAFGGLOJCLL.Count; i++)
		{
			uint num = eOICOPLMKAL.MAFGGLOJCLL[i];
			LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				return null;
			}
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.BJHIGAPDGBP))
			{
				return null;
			}
		}
		return eOICOPLMKAL;
	}

	[CompilerGenerated]
	private bool KEOEKNLPKJB(EOICOPLMKAL GLMFLEDLPEK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Not a type handle*/;
		}
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (EOICOPLMKAL item in AIHNOHMJAKL)
		{
			item.AFNFGDEDMIL();
		}
	}

	public List<EOICOPLMKAL> LAEOEPCIFMP()
	{
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in DFOCLBLEMJL)
		{
			if (NKMEELGEKIF((uint)item.IHCHOJFOAAJ))
			{
				list.Add(item);
			}
		}
		return LAEOEPCIFMP(list);
	}

	public CNAKHGBIELG CELAEDBEPDJ(int PAPJDGEPNMB)
	{
		EMGJKLJJPGJ.TryGetValue(PAPJDGEPNMB, out var value);
		return value;
	}

	public EOICOPLMKAL BIFPOJKJINF(int AGGPHIGDBLI, int JFDBEBMJNEE)
	{
		if (!GDMENHEEBON.ContainsKey(AGGPHIGDBLI))
		{
			return null;
		}
		if (JFDBEBMJNEE >= GDMENHEEBON.get_Item(AGGPHIGDBLI).Length)
		{
			return null;
		}
		return GDMENHEEBON.get_Item(AGGPHIGDBLI)[JFDBEBMJNEE];
	}

	public int ENOECEGAJLJ()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Barrack))
		{
			return 0;
		}
		return 0 + OJMKGEOGFDE() + (Singleton<CHBCOICEBKF>.Instance.LKJGOGNOCBB() ? 1 : 0);
	}

	public void EBHMENPMJHF(RepeatedField<uint> BOIBJLMDFLD)
	{
		LJFBDPBMBJM = new HashSet<uint>();
		foreach (uint item in BOIBJLMDFLD)
		{
			List<uint> range = IGDDKNFGGNP(item);
			LJFBDPBMBJM.AddRange(range);
		}
	}

	public EOICOPLMKAL MLDLCHMLBNA(long IHCHOJFOAAJ, uint JONOLPJOCKG = 0u)
	{
		List<EOICOPLMKAL> list = JOCJKMLDPKK();
		for (int i = 0; i < list.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = list.get_Item(i);
			if (eOICOPLMKAL.IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return eOICOPLMKAL;
			}
		}
		return null;
	}

	public List<EOICOPLMKAL> IICOPMIKIGI(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.FightingCapacity;
		if (DEACPJJPBML(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		DFOCLBLEMJL = ODACEIPPGFG(DFOCLBLEMJL);
		IANOOCADOKD = ODACEIPPGFG(IANOOCADOKD);
		return ODACEIPPGFG(HPGJEDJCMNM);
	}

	public uint EBKECMLHDEK(uint MFPHJPLKMOJ)
	{
		if (MHHPDMFOBPC.TryGetValue(MFPHJPLKMOJ, out var value))
		{
			return value.JKBGNCMFHPC;
		}
		return MFPHJPLKMOJ;
	}

	private List<EOICOPLMKAL> LPFDBKDHPCO(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		List<EOICOPLMKAL> list = HPGJEDJCMNM.OrderByDescending((EOICOPLMKAL d) => d.GNJKHHNHNDO?.KEBPCGHDCNO ?? 0).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		}))
			.ToList();
		if (DMKKLACAHMA())
		{
			list.Reverse();
		}
		return list;
	}

	public bool LAIPKHFALMF(uint NINJCIELGDO, uint IDKDGPNMIPD)
	{
		if (MHHPDMFOBPC.TryGetValue(NINJCIELGDO, out var value))
		{
			return value.JDADJJMJOJI.Contains(IDKDGPNMIPD);
		}
		return false;
	}

	private List<EOICOPLMKAL> IPJLPDDINJC(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		if (ANBAPHECFCL(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		List<EOICOPLMKAL> list = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL GLMFLEDLPEK) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCC*/;
		})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		}))
			.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}))
			.ToList();
		if (DMKKLACAHMA())
		{
			list.Reverse();
		}
		return list.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
	}

	public int BDHCIDKGAEF(PCODPEIDJAH DMLAAAJAFLL)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunClassUpdate))
		{
			return 0;
		}
		int num = 0;
		if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(DMLAAAJAFLL.NHLFKPJDCCJ, MDNIILLFDAD: false, 0L) >= DMLAAAJAFLL.FNCPCBDIIOM)
		{
			return num + 1;
		}
		return num;
	}

	private bool FIEJPFFFFNI(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000c: Stack underflow*/% /*Error near IL_000c: Stack underflow*/;
		/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[CompilerGenerated]
	private int GEKKLAKBCKD(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	public ushort NPEHFEKCIBB()
	{
		return BNGMAKOMKFF.NKALPMFEKBE;
	}

	[CompilerGenerated]
	internal static void GCNLOEGEDAK(uint IHCHOJFOAAJ, ref IMBPPIPBPBG P_1)
	{
		if (P_1.result.Add(IHCHOJFOAAJ))
		{
			P_1.resultList.Add(IHCHOJFOAAJ);
		}
	}

	public void LCJFACMOJJA()
	{
		foreach (EOICOPLMKAL item in DFOCLBLEMJL)
		{
			item.JBJDOJKKFHL(LBOHAHPMCJI: false);
		}
		if (PGBAEJANDGJ)
		{
			CPNCBLNIBIJ();
		}
	}

	public void DKGEFFFDHGF(uint GLMHFKJLMDP, bool MCBKBCODMMM)
	{
		bool flag = false;
		List<uint> list = IGDDKNFGGNP(GLMHFKJLMDP);
		uint num = list.get_Item(0);
		if (LJFBDPBMBJM.Contains(num) && !MCBKBCODMMM)
		{
			flag = true;
			LJFBDPBMBJM.ExceptWith(list);
		}
		else if (!LJFBDPBMBJM.Contains(num) & MCBKBCODMMM)
		{
			flag = true;
			LJFBDPBMBJM.AddRange(list);
		}
		if (flag)
		{
			Singleton<AccountNetCmdHandler>.Instance.CFOFOOGPNDD();
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GunMarkLog, null, new NNJIDHHDJAJ
			{
				KOPEKKOAHAD = num,
				OMBDIJEFBBF = (MCBKBCODMMM ? 1u : 2u)
			});
			ADKEGHOAFCJ();
			DFOCLBLEMJL = DFOCLBLEMJL.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
		}
	}

	[CompilerGenerated]
	private void MJGDAFBIPHL(object BPHHALPPCME)
	{
		PAPJMIMABPB = false;
	}

	public void IIFFGMBCFFD(uint GLMHFKJLMDP)
	{
		PGCDLFJOLEL.HOFNHGOGACB(MKFBKJCAJMO, true);
	}

	public List<EOICOPLMKAL> PHLAOGCJFFL(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HPGJEDJCMNM.Sort((EOICOPLMKAL x, EOICOPLMKAL y) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Unknown opcode: 0xFB*/;
			}
			_ = 2;
			/*Error near IL_0061: Invalid branch target*/;
		});
		return HPGJEDJCMNM;
	}

	public PCODPEIDJAH BPJJMLIGAJI(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH pCODPEIDJAH = null;
		if (MHHPDMFOBPC.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(value.JKBGNCMFHPC);
		}
		return LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
	}

	public int KMOBNOBDDKI()
	{
		return BNGMAKOMKFF.DBDHHGENBKL;
	}

	[CompilerGenerated]
	private int HGEGBCBGCMI(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	public uint PLKPHEPIFHK(uint GLMHFKJLMDP)
	{
		if (NNBPKAJMANJ(GLMHFKJLMDP))
		{
			if (LDMMHBGKLHF(GLMHFKJLMDP))
			{
				List<uint> list = IGDDKNFGGNP(GLMHFKJLMDP);
				if (AAOHJPPLACC.TryGetValue(list.get_Item(0), out var value))
				{
					return value;
				}
				return list.get_Item(0);
			}
			if (AAOHJPPLACC.TryGetValue(GLMHFKJLMDP, out var value2))
			{
				return value2;
			}
			return GLMHFKJLMDP;
		}
		return GLMHFKJLMDP;
	}

	public bool NNBPKAJMANJ(uint GLMHFKJLMDP)
	{
		return MHHPDMFOBPC.ContainsKey(GLMHFKJLMDP);
	}

	public bool FIHAGECDHMC(uint KLJHMGFHEJD, uint CLEJHENANDK, bool OEKIKHICBGH = true)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(KLJHMGFHEJD);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.BAIAFHGECIA.Length == 0)
		{
			return OEKIKHICBGH;
		}
		return dataById.BAIAFHGECIA.Contains(CLEJHENANDK);
	}

	public List<EOICOPLMKAL> HBCGIMJIOMM(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.Rank;
		if (LFNALMMNFNC(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		DFOCLBLEMJL = PFGOKMPLLGP(DFOCLBLEMJL);
		IANOOCADOKD = PFGOKMPLLGP(IANOOCADOKD);
		return PFGOKMPLLGP(HPGJEDJCMNM);
	}

	[CompilerGenerated]
	private int GCMFFAPNACP(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	private List<EOICOPLMKAL> ODACEIPPGFG(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		if (DEACPJJPBML(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		checked
		{
			List<EOICOPLMKAL> list = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, bool>)((EOICOPLMKAL GLMFLEDLPEK) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Not a type handle*/;
			})).ThenByDescending((EOICOPLMKAL d) => d.IHEAEIAIEAK).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFF*/;
			}))
				.ThenByDescending((EOICOPLMKAL d) => d.JJDBINEHHEK)
				.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
				{
					//IL_0004: Expected Obj, but got I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0003: Read out of bounds.*/;
				}))
				.ToList();
			if (DMKKLACAHMA())
			{
				list.Reverse();
			}
			return list.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
		}
	}

	public PMLJBCEJODO CGBKBAMOEBK(int NHHIPDPGILN, ulong DMOHFNMNLLL, int GLMHFKJLMDP)
	{
		/*Error: Read out of bounds.*/;
	}

	public bool GNMALOHMGEH()
	{
		if (HDOIBJMHGEN != null)
		{
			return HDOIBJMHGEN.Count > 1;
		}
		return true;
	}

	public void DGBJEIJLENK(IEHLEGIHDBC HAHDGADPDBM)
	{
		if (GCPJGJDHOJB.ContainsKey((sbyte)HAHDGADPDBM.JOFKANPGNHN))
		{
			GCPJGJDHOJB.set_Item((sbyte)HAHDGADPDBM.JOFKANPGNHN, HAHDGADPDBM);
		}
		else
		{
			GCPJGJDHOJB.Add((sbyte)HAHDGADPDBM.JOFKANPGNHN, HAHDGADPDBM);
		}
	}

	public EOICOPLMKAL ADGMEBHAHPF(long IHCHOJFOAAJ)
	{
		EOICOPLMKAL eOICOPLMKAL = null;
		eOICOPLMKAL = CIOKFKJDEMB(IHCHOJFOAAJ);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = EDIDLJDOPMF((uint)IHCHOJFOAAJ);
		}
		if (eOICOPLMKAL == null || (eOICOPLMKAL != null && eOICOPLMKAL.KHPNDKKKENF.PGFBCNEONGP))
		{
			return null;
		}
		for (int i = 0; i < eOICOPLMKAL.MAFGGLOJCLL.Count; i++)
		{
			uint num = eOICOPLMKAL.MAFGGLOJCLL[i];
			LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				return null;
			}
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.BJHIGAPDGBP))
			{
				return null;
			}
		}
		return eOICOPLMKAL;
	}

	public List<EOICOPLMKAL> FGCOOENKMJA()
	{
		return JOCJKMLDPKK(IANOOCADOKD, CKPBPHPLDOC: true);
	}

	[CompilerGenerated]
	private bool JEADEHNOBLO(uint IHCHOJFOAAJ)
	{
		return !KFALKHIAGNC(IHCHOJFOAAJ);
	}

	[CompilerGenerated]
	private int MMBOPPIHHCE(EOICOPLMKAL BPHHALPPCME)
	{
		if (BPHHALPPCME.AFJBHENALFN)
		{
			if (BDHCIDKGAEF(BPHHALPPCME.KHPNDKKKENF) > 0)
			{
				return 0;
			}
			return 1;
		}
		return 3;
	}

	public EOICOPLMKAL DLHPIHMPJFI(uint CMJCEJMNODO)
	{
		for (int i = 0; i < DFOCLBLEMJL.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = DFOCLBLEMJL.get_Item(i);
			if (eOICOPLMKAL.GOPBIHCCKAD.IHCHOJFOAAJ == CMJCEJMNODO)
			{
				return eOICOPLMKAL;
			}
		}
		return null;
	}

	public List<PCODPEIDJAH> DCAPFGJLHCI()
	{
		if (DIJGCOPJMDA == null || DIJGCOPJMDA.Count == 0)
		{
			DLNLAOEJKLL();
		}
		return DIJGCOPJMDA;
	}

	[CompilerGenerated]
	private int CBAAGJCDAKK(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	public void KLNLIMEDLBE()
	{
		if (GameSettingConfig.GetInt("GunSortType", 101007) == 101001)
		{
			PADMHGNLNPJ(DFOCLBLEMJL);
		}
	}

	public EOICOPLMKAL EDIDLJDOPMF(uint CMJCEJMNODO)
	{
		for (int i = 0; i < IANOOCADOKD.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = IANOOCADOKD.get_Item(i);
			if (eOICOPLMKAL.GOPBIHCCKAD.IHCHOJFOAAJ == CMJCEJMNODO)
			{
				return eOICOPLMKAL;
			}
		}
		return null;
	}

	public bool NKMEELGEKIF(uint GLMHFKJLMDP)
	{
		if (NNBPKAJMANJ(GLMHFKJLMDP))
		{
			if (IGDDKNFGGNP(GLMHFKJLMDP).get_Item(0) == GLMHFKJLMDP)
			{
				return !AAOHJPPLACC.ContainsKey(GLMHFKJLMDP);
			}
			return AAOHJPPLACC.ContainsValue(GLMHFKJLMDP);
		}
		return true;
	}

	[CompilerGenerated]
	private int DCIJJFLKAMB(EOICOPLMKAL BPHHALPPCME)
	{
		if (!NCPGCCEENEM(BPHHALPPCME.OMPKIALFHKL))
		{
			return 0;
		}
		return 1;
	}

	public EOICOPLMKAL EGJIMMJDCPM()
	{
		return JOCJKMLDPKK().get_Item(0);
	}

	public unsafe void MBICJMLBCNL(uint LMPKNNDBFFF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid calli metadata token*/;
	}

	public EOICOPLMKAL IKJBAPAJMNH(long IHCHOJFOAAJ)
	{
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			CEAEFDODDFO cEAEFDODDFO = new CEAEFDODDFO();
			cEAEFDODDFO.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
			cEAEFDODDFO.GEHDGIPELJC = 0u;
			cEAEFDODDFO.LMDNLBCMGBO = dataById.OKKOOLHAJIJ;
			cEAEFDODDFO.CBLHHMLLKCE = (uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM;
			cEAEFDODDFO.PMLLHAMHPFL = 8u;
			cEAEFDODDFO.PMBNHFBBLDJ = long.MaxValue;
			cEAEFDODDFO.LBPJFICJPJO = MEIMFDABNLB.Split;
			eOICOPLMKAL.EHNCEAEADKO = new RepeatedField<uint>();
			eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO);
		}
		return eOICOPLMKAL;
	}

	public void POCCJGBHFIG()
	{
		GDMENHEEBON.Clear();
		_ = DFOCLBLEMJL.Count;
	}

	private List<EOICOPLMKAL> LAEOEPCIFMP(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in HPGJEDJCMNM)
		{
			if (!item.GOPBIHCCKAD.BDOACHPHOKE && !item.OGDPLLNIDOE)
			{
				list.Add(item);
			}
		}
		list.Sort((EOICOPLMKAL x, EOICOPLMKAL y) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Unknown opcode: 0xFB*/;
			}
			_ = 2;
			/*Error near IL_0061: Invalid branch target*/;
		});
		return list;
	}

	public List<EOICOPLMKAL> DINKAODNNCM(List<EOICOPLMKAL> OBOODCINIEG)
	{
		/*Error: Read out of bounds.*/;
	}

	public List<EOICOPLMKAL> BBKFFEDBNOK(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		return ((ECELNMCINFH)GameSettingConfig.GetInt("GunSortType", 101007)) switch
		{
			ECELNMCINFH.Level => PADMHGNLNPJ(HPGJEDJCMNM), 
			ECELNMCINFH.Rank => HBCGIMJIOMM(HPGJEDJCMNM), 
			_ => IICOPMIKIGI(HPGJEDJCMNM), 
		};
	}

	[CompilerGenerated]
	private void GDAKGNIIPDA(object BPHHALPPCME)
	{
		JPPDNFEBNAB = null;
		DABPJEJMLIP();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Barracks", ENOECEGAJLJ);
		Singleton<MessageSystemEx>.Instance.AddListener(6000u, LFADCHIMMAL);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.AddListener(29103u, KGOMJFKMOOI);
		Singleton<MessageSystemEx>.Instance.AddListener(29108u, KGOMJFKMOOI);
		LAJFHCIHOJL();
	}

	[CompilerGenerated]
	private int PAKOAGNBGMG(EOICOPLMKAL GLMFLEDLPEK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xCC*/;
	}

	public EOICOPLMKAL JDDCMJIBDFD(long IHCHOJFOAAJ, bool GLOELFEHPNK = false, bool OBFKNGCAKKP = false)
	{
		EOICOPLMKAL eOICOPLMKAL = CIOKFKJDEMB(IHCHOJFOAAJ);
		if ((eOICOPLMKAL == null) | GLOELFEHPNK)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ);
			if (dataById != null)
			{
				eOICOPLMKAL = new EOICOPLMKAL();
				CEAEFDODDFO cEAEFDODDFO = new CEAEFDODDFO();
				cEAEFDODDFO.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
				cEAEFDODDFO.GEHDGIPELJC = dataById.JCNMFBDICCF;
				cEAEFDODDFO.CBLHHMLLKCE = 1u;
				cEAEFDODDFO.LMDNLBCMGBO = dataById.OKKOOLHAJIJ;
				if (OBFKNGCAKKP)
				{
					cEAEFDODDFO.CBLHHMLLKCE = (uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM;
				}
				cEAEFDODDFO.PMLLHAMHPFL = dataById.JCNMFBDICCF;
				cEAEFDODDFO.PMBNHFBBLDJ = long.MaxValue;
				cEAEFDODDFO.LBPJFICJPJO = MEIMFDABNLB.Split;
				eOICOPLMKAL.EHNCEAEADKO = new RepeatedField<uint>();
				eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO);
			}
		}
		return eOICOPLMKAL;
	}

	public int JOOAHECKKCI(EOICOPLMKAL AHIMLLJCLLP)
	{
		if (!Singleton<HGEHPKLBIDM>.Instance.FLHJDEMNJOP(AHIMLLJCLLP.OMPKIALFHKL) || !Singleton<HGEHPKLBIDM>.Instance.IAJEAFBLOHF())
		{
			return 0;
		}
		return 1;
	}

	public int MMOOLEBAIPI(EOICOPLMKAL AHIMLLJCLLP)
	{
		return AHIMLLJCLLP.JDEEKEHDEKM();
	}

	private List<EOICOPLMKAL> EJGOPOLDFAG(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		if (HFPHBCHABPD(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		checked
		{
			List<EOICOPLMKAL> list = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, bool>)((EOICOPLMKAL GLMFLEDLPEK) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Not a type handle*/;
			})).ThenByDescending((EOICOPLMKAL d) => d.JJDBINEHHEK).ThenByDescending((EOICOPLMKAL d) => d.IHEAEIAIEAK)
				.ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xFF*/;
				}))
				.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
				{
					//IL_0004: Expected Obj, but got I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0003: Read out of bounds.*/;
				}))
				.ToList();
			if (DMKKLACAHMA())
			{
				list.Reverse();
			}
			return list.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
		}
	}

	public List<EOICOPLMKAL> GIBMHGBHKHB(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.Rank;
		if (ANBAPHECFCL(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		return IPJLPDDINJC(HPGJEDJCMNM);
	}

	public bool KFALKHIAGNC(uint GLMHFKJLMDP)
	{
		return HOMJKCMHFCE.LCKCNCHCODK(GLMHFKJLMDP, HOMJKCMHFCE.AMIMOHLAOML.GunIdTransform);
	}

	public bool LDMMHBGKLHF(uint GLMHFKJLMDP)
	{
		if (MHHPDMFOBPC.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value.GLMHFKJLMDP != value.JKBGNCMFHPC;
		}
		return false;
	}

	public IEHLEGIHDBC DHKGIHGOHIE(sbyte BHOIKAIOJIH)
	{
		if (!GCPJGJDHOJB.TryGetValue(BHOIKAIOJIH, out var value))
		{
			return null;
		}
		return value;
	}

	public float OAPOBINEPOO(uint PAPNJOHELJJ)
	{
		float result = 0f;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		if (EBMDDDEEGOL.TryGetValue(uID, out var value))
		{
			if (value.TryGetValue(PAPNJOHELJJ, out var value2))
			{
				result = value2;
			}
		}
		else
		{
			EBMDDDEEGOL.Clear();
		}
		return result;
	}

	public bool NCPGCCEENEM(uint GLMHFKJLMDP)
	{
		return LJFBDPBMBJM.Contains(GLMHFKJLMDP);
	}

	public EOICOPLMKAL BAPDHOBCIFK(long IHCHOJFOAAJ)
	{
		if (!NKMEELGEKIF((uint)IHCHOJFOAAJ))
		{
			return null;
		}
		for (int i = 0; i < DFOCLBLEMJL.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = DFOCLBLEMJL.get_Item(i);
			if (eOICOPLMKAL.IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return eOICOPLMKAL;
			}
		}
		return null;
	}

	[CompilerGenerated]
	private bool EOAADIPOBHH(EOICOPLMKAL GLMFLEDLPEK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Not a type handle*/;
		}
	}

	public bool ICEHGNLPDBN(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return false;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return false;
		}
		return HOMJKCMHFCE.LCKCNCHCODK(GLMHFKJLMDP, HOMJKCMHFCE.AMIMOHLAOML.Gun);
	}

	public List<EOICOPLMKAL> DINKAODNNCM()
	{
		return JOCJKMLDPKK(IANOOCADOKD);
	}

	[CompilerGenerated]
	private bool ECACKPLIMHB(EOICOPLMKAL GLMFLEDLPEK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Not a type handle*/;
		}
	}

	public void CPNCBLNIBIJ()
	{
		if (GameSettingConfig.GetInt("GunSortType", 101007) == 101007)
		{
			IICOPMIKIGI(DFOCLBLEMJL);
		}
	}

	public bool DMKKLACAHMA()
	{
		return GameSettingConfig.GetInt("ReverseGunKey") != 0;
	}

	public bool HMJEBKIENPB(uint GLMHFKJLMDP)
	{
		if (MHHPDMFOBPC.TryGetValue(GLMHFKJLMDP, out var value))
		{
			foreach (uint item in value.ABEGAIGOLLE)
			{
				if (!Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.TransformGunUnlock, item))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private List<EOICOPLMKAL> PFGOKMPLLGP(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		if (LFNALMMNFNC(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		checked
		{
			List<EOICOPLMKAL> list = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, bool>)((EOICOPLMKAL GLMFLEDLPEK) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0004: Stack underflow*/- unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0004: Not a type handle*/;
			})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFF*/;
			})).ThenByDescending((EOICOPLMKAL d) => d.IHEAEIAIEAK)
				.ThenByDescending((EOICOPLMKAL d) => d.JJDBINEHHEK)
				.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL d) =>
				{
					//IL_0004: Expected Obj, but got I4
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0003: Read out of bounds.*/;
				}))
				.ToList();
			if (DMKKLACAHMA())
			{
				list.Reverse();
			}
			return list.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
		}
	}

	public int BDFLCJKHCDF(long KOPEKKOAHAD, ulong FJLPDJOIEAI = 0uL, uint NBOCOKIIJDP = 0u)
	{
		if (FJLPDJOIEAI != 0L)
		{
			return ECDCOJJMMFD(Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(FJLPDJOIEAI, (int)KOPEKKOAHAD, NBOCOKIIJDP));
		}
		return ECDCOJJMMFD(CIOKFKJDEMB(KOPEKKOAHAD));
	}

	public EOICOPLMKAL DFGCLCEBKAC(long IHCHOJFOAAJ, bool GNNMPHMIFFF = true)
	{
		List<EOICOPLMKAL> list = ((HDOIBJMHGEN != null) ? HDOIBJMHGEN : JOCJKMLDPKK());
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				num = (GNNMPHMIFFF ? (i + 1) : (i - 1));
				break;
			}
		}
		if (num < 0)
		{
			num = list.Count - 1;
		}
		if (num >= list.Count)
		{
			num = 0;
		}
		return list.get_Item(num);
	}

	public CFMFBPGFFMN OKFLEDDCMBN(int NHHIPDPGILN, int GLMHFKJLMDP)
	{
		//Discarded unreachable code: IL_001b, IL_001d, IL_001e, IL_0030, IL_0044, IL_0045, IL_004a
		//IL_0047: Expected VT, but got I4
		if (/*Error near IL_0006: Stack underflow*/ < /*Error: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0044*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_0030*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0xED*/;
	}

	public void CIECLOPKJCE(CEAEFDODDFO AHIMLLJCLLP)
	{
		if (!ICEHGNLPDBN(AHIMLLJCLLP.BJHIGAPDGBP))
		{
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL().PKBKGFGNFBL(AHIMLLJCLLP);
		if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null)
		{
			eOICOPLMKAL.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
		}
		DFOCLBLEMJL.Add(eOICOPLMKAL);
		Singleton<MessageSystemEx>.Instance.SendMessage(41602u, this);
		foreach (EOICOPLMKAL item in IANOOCADOKD)
		{
			if (item.OMPKIALFHKL == AHIMLLJCLLP.BJHIGAPDGBP)
			{
				IANOOCADOKD.Remove(item);
				break;
			}
		}
		BBKFFEDBNOK(DFOCLBLEMJL);
		if (BarrackHelper.JNODPEICECO != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL.OMPKIALFHKL == AHIMLLJCLLP.BJHIGAPDGBP)
		{
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.PKBKGFGNFBL(eOICOPLMKAL);
		}
	}

	private List<EOICOPLMKAL> JOCJKMLDPKK(List<EOICOPLMKAL> HPGJEDJCMNM, bool CKPBPHPLDOC = false)
	{
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in HPGJEDJCMNM)
		{
			if (!item.GOPBIHCCKAD.BDOACHPHOKE && (CKPBPHPLDOC || ICEHGNLPDBN(item.GOPBIHCCKAD.IHCHOJFOAAJ)))
			{
				list.Add(item);
			}
		}
		return list.OrderByDescending((EOICOPLMKAL BPHHALPPCME) => NCPGCCEENEM(BPHHALPPCME.OMPKIALFHKL) ? 1 : 0).ToList();
	}

	public bool GKPPPLJANMI(uint KLJHMGFHEJD, uint AHCNJPPPHFH)
	{
		if (AHCNJPPPHFH == 0)
		{
			return true;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(KLJHMGFHEJD);
		if (dataById == null)
		{
			return true;
		}
		if (dataById.BAIAFHGECIA.Length == 0)
		{
			return true;
		}
		uint num = dataById.BAIAFHGECIA[0];
		EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num);
		return AHCNJPPPHFH == dataById2.AHCNJPPPHFH;
	}

	private void HFGOGNNHHMN(int LMPKNNDBFFF)
	{
		if (LMPKNNDBFFF > 0)
		{
			JPPDNFEBNAB?.OFCHJEBIIKP();
			JPPDNFEBNAB = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(LMPKNNDBFFF, (object BPHHALPPCME) =>
			{
				JPPDNFEBNAB = null;
				DABPJEJMLIP();
			});
		}
	}

	public void IKDAEONIHJB(MapField<uint, IEHLEGIHDBC> FKGBGGPMPNG)
	{
		GCPJGJDHOJB.Clear();
		foreach (KeyValuePair<uint, IEHLEGIHDBC> item in FKGBGGPMPNG)
		{
			GCPJGJDHOJB.Add((sbyte)item.Value.JOFKANPGNHN, item.Value);
		}
	}

	public int ECDCOJJMMFD(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK == null)
		{
			return 0;
		}
		long count = LKPKEOCIFAI.GOALDFHAOML.Count;
		double[] array = new double[5];
		for (int i = 1; i <= count; i++)
		{
			AHPAGPPCMDF dataById = LKPKEOCIFAI.GOALDFHAOML.GetDataById(i);
			if (dataById == null)
			{
				continue;
			}
			double num = 0.0;
			DevelopProperty developProperty = dataById.LOFOELMBDBM.FGGNFGFHFCG();
			if (developProperty != DevelopProperty.None)
			{
				num = HFFBNOLPGEK.PPABBJACPFG(dataById.LOFOELMBDBM);
				if (developProperty == DevelopProperty.CritMult)
				{
					num -= 1000.0;
				}
			}
			else if (dataById.PAPJDGEPNMB == 2)
			{
				if (dataById.LOFOELMBDBM.Equals("gun_rank"))
				{
					num = HFFBNOLPGEK.LLHOLOLDGHL;
				}
				if (dataById.LOFOELMBDBM.Equals("grade_skill_1") && !HFFBNOLPGEK.AFJBHENALFN)
				{
					num = HFFBNOLPGEK.AIKMAMJMDAH?.HGBFLAPDKOG ?? 0.0;
				}
				if (dataById.LOFOELMBDBM.Equals("weapon_rank"))
				{
					num = HFFBNOLPGEK.GOOJKACKHMK?.IILPPJKCLIO ?? 0;
				}
				if (dataById.LOFOELMBDBM.Equals("skill_weapon_1"))
				{
					num = HFFBNOLPGEK.GOOJKACKHMK?.MOGFGGEICIA ?? 0.0;
				}
				if (dataById.LOFOELMBDBM.Equals("skill_weapon_2") && HFFBNOLPGEK.FDHPJIIIGOO())
				{
					num = LKPKEOCIFAI.NFHGNKKDPII.ABOHOGLMONH;
				}
				if (dataById.LOFOELMBDBM.Equals("skill_talent") && !HFFBNOLPGEK.AFJBHENALFN)
				{
					RepeatedField<uint> repeatedField = HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL;
					double num2 = 0.0;
					foreach (uint item in repeatedField)
					{
						if (item != 0)
						{
							num2 += LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item)?.HGBFLAPDKOG ?? 0.0;
						}
					}
					num = num2;
				}
				if (dataById.LOFOELMBDBM.Equals("skill_talent_active") && !HFFBNOLPGEK.AFJBHENALFN)
				{
					RepeatedField<uint> repeatedField2 = HFFBNOLPGEK.DHANAGEHHOM.FIBMEDLEBAH;
					double num3 = 0.0;
					foreach (uint item2 in repeatedField2)
					{
						if (item2 != 0)
						{
							num3 += LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item2)?.HGBFLAPDKOG ?? 0.0;
						}
					}
					num = num3;
				}
				if (dataById.LOFOELMBDBM.Equals("skill_equip"))
				{
					num = 0.0;
					if (HFFBNOLPGEK.GOOJKACKHMK != null)
					{
						DFCCBHAKAFM dFCCBHAKAFM = HFFBNOLPGEK.GOOJKACKHMK.BBNEDFIBMFA();
						if (dFCCBHAKAFM != null)
						{
							num = dFCCBHAKAFM.HGBFLAPDKOG;
						}
					}
				}
			}
			else if (dataById.PAPJDGEPNMB == 3)
			{
				num = 1.0;
			}
			else if (dataById.PAPJDGEPNMB == 4)
			{
				if (dataById.LOFOELMBDBM.Equals("remoulding_pattern"))
				{
					num = HFFBNOLPGEK.FEOBPLPBGOM(DevelopProperty.None.ToString());
				}
				if (dataById.LOFOELMBDBM.Equals("talent_key") && !HFFBNOLPGEK.AFJBHENALFN)
				{
					num = Singleton<IPOOJMGOLIE>.Instance.MIAFJDDFDHM(HFFBNOLPGEK);
				}
			}
			AEOPEBNGJPC dataById2 = LKPKEOCIFAI.FGFODKABMLC.GetDataById(HFFBNOLPGEK.IHCHOJFOAAJ, ignoreEmpty: true);
			if (dataById2 != null && dataById2.HKIEMMNIGCH.ContainsKey(dataById.IHCHOJFOAAJ))
			{
				double num4 = dataById2.HKIEMMNIGCH[dataById.IHCHOJFOAAJ];
				array[dataById.PAPJDGEPNMB] += num * num4;
			}
			else
			{
				array[dataById.PAPJDGEPNMB] += num * dataById.IMBDBDFDNLH;
			}
		}
		return GFMath.CeilToInt((float)(array[1] * (array[2] + 1.0) * array[3] + array[4]));
	}

	public void OBPFCPBIEIE(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		DFOCLBLEMJL = HPGJEDJCMNM;
	}

	public void OGPKNHFIEGM(List<EOICOPLMKAL> JPFCMHEDDEJ)
	{
		HDOIBJMHGEN = JPFCMHEDDEJ;
	}

	public void HJODLFGBLLM(int GNICMPBBMDI)
	{
		ANEDCJKICBC = GNICMPBBMDI;
		DFOCLBLEMJL.Sort(ELKPPEBIIDP);
	}

	public void IGDDKNFGGNP(uint GLMHFKJLMDP, List<uint> HHMLDMAPCHM)
	{
		IMBPPIPBPBG iMBPPIPBPBG = default;
		iMBPPIPBPBG.resultList = HHMLDMAPCHM;
		iMBPPIPBPBG.result = new HashSet<uint>();
		if (MHHPDMFOBPC.TryGetValue(GLMHFKJLMDP, out var value))
		{
			GCNLOEGEDAK(value.JKBGNCMFHPC, ref iMBPPIPBPBG);
			foreach (uint item in value.JDADJJMJOJI)
			{
				GCNLOEGEDAK(item, ref iMBPPIPBPBG);
			}
			GCNLOEGEDAK(GLMHFKJLMDP, ref iMBPPIPBPBG);
		}
		else
		{
			GCNLOEGEDAK(GLMHFKJLMDP, ref iMBPPIPBPBG);
		}
	}

	public void MEMFKAMJDBM(uint PAPNJOHELJJ, float MGDKBABICII)
	{
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		_ = $"{uID}${PAPNJOHELJJ}";
		if (EBMDDDEEGOL.TryGetValue(uID, out var value))
		{
			value.set_Item(PAPNJOHELJJ, MGDKBABICII);
			return;
		}
		Dictionary<uint, float> dictionary = new Dictionary<uint, float>();
		dictionary.set_Item(PAPNJOHELJJ, MGDKBABICII);
		EBMDDDEEGOL.set_Item(uID, dictionary);
	}

	public void HIEEPMPIBJD()
	{
		PGBAEJANDGJ = false;
		JPPDNFEBNAB?.OFCHJEBIIKP();
		JPPDNFEBNAB = null;
	}

	public List<EOICOPLMKAL> BNIFDJEPIGD(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		if (HPGJEDJCMNM == null || HPGJEDJCMNM.Count == 0)
		{
			return HPGJEDJCMNM;
		}
		return HPGJEDJCMNM.OrderBy((EOICOPLMKAL BPHHALPPCME) => BPHHALPPCME.AFJBHENALFN ? ((BDHCIDKGAEF(BPHHALPPCME.KHPNDKKKENF) <= 0) ? 1 : 0) : 3).ToList();
	}

	public List<EOICOPLMKAL> PLEBCGINGGM(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.Favorability;
		return LPFDBKDHPCO(HPGJEDJCMNM);
	}

	public bool IKCNKGCEEBC()
	{
		return HACFLICJODJ == ECELNMCINFH.FightingCapacity;
	}

	private void LGGHOBOKPME(Dictionary<uint, uint> DKOMJJHFLFI)
	{
		ONLDLNGCKMB = DKOMJJHFLFI;
	}

	private bool MLOGACLCJJB(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		for (int i = 1; i < HPGJEDJCMNM.Count; i++)
		{
			int num = BDHCIDKGAEF(HPGJEDJCMNM.get_Item(i - 1).KHPNDKKKENF);
			int num2 = BDHCIDKGAEF(HPGJEDJCMNM.get_Item(i).KHPNDKKKENF);
			if (num < num2)
			{
				return false;
			}
			if (num == num2 && HPGJEDJCMNM.get_Item(i - 1).GDCHGKKPJEF < HPGJEDJCMNM.get_Item(i).GDCHGKKPJEF)
			{
				return false;
			}
			if (num == num2 && HPGJEDJCMNM.get_Item(i - 1).GDCHGKKPJEF == HPGJEDJCMNM.get_Item(i).GDCHGKKPJEF && HPGJEDJCMNM.get_Item(i - 1).LLHOLOLDGHL < HPGJEDJCMNM.get_Item(i).LLHOLOLDGHL)
			{
				return false;
			}
		}
		return true;
	}

	public void ADKEGHOAFCJ()
	{
		BBKFFEDBNOK(DFOCLBLEMJL);
	}

	public List<EOICOPLMKAL> JOCJKMLDPKK()
	{
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in DFOCLBLEMJL)
		{
			if (NKMEELGEKIF((uint)item.IHCHOJFOAAJ))
			{
				list.Add(item);
			}
		}
		return JOCJKMLDPKK(list);
	}

	public List<EOICOPLMKAL> PPJDPDIGEED(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		DFOCLBLEMJL = GFICMFGAPPK(DFOCLBLEMJL);
		IANOOCADOKD = GFICMFGAPPK(IANOOCADOKD);
		return GFICMFGAPPK(HPGJEDJCMNM);
	}

	public bool OBODHGIKNHH(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.All))
		{
			return false;
		}
		if (!NNBPKAJMANJ(GLMHFKJLMDP))
		{
			return false;
		}
		if (BPIBNCCDKOJ(GLMHFKJLMDP))
		{
			return false;
		}
		if (!PGCDLFJOLEL.HMJGALHBBFB(MKFBKJCAJMO))
		{
			return true;
		}
		CPHNCFHNNKN dataById = LKPKEOCIFAI.NAJFNCOPGAA.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		LMLMOPBNKNJ dataById2 = LKPKEOCIFAI.HJOMOJNABIF.GetDataById(dataById.FJEFNAJICFB[0], ignoreEmpty: true);
		if (dataById2 == null)
		{
			return false;
		}
		foreach (uint item in dataById2.LAHKCBFIDFA)
		{
			if (!Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.TransformGunUnlock, item))
			{
				return false;
			}
		}
		uint iHCHOJFOAAJ = dataById2.OIANFCAIOMH;
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.GunTransform.GetHashCode(), iHCHOJFOAAJ) < LINHEHLFDCJ)
		{
			return false;
		}
		return true;
	}

	public int OJMKGEOGFDE(bool EFHMLPBLBNG = true)
	{
		LKPKEOCIFAI.PEDBKAPFHAB.ForcePreLoadAll();
		int num = 0;
		List<PCODPEIDJAH> list = DCAPFGJLHCI();
		for (int i = 0; i < list.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = CIOKFKJDEMB(list.get_Item(i).IHCHOJFOAAJ);
			if (eOICOPLMKAL != null)
			{
				if (eOICOPLMKAL.GOPBIHCCKAD.BDOACHPHOKE)
				{
					return 0;
				}
				num += eOICOPLMKAL.MIHIKCOOMJK();
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
				num += MMOOLEBAIPI(eOICOPLMKAL);
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
				num += JOOAHECKKCI(eOICOPLMKAL);
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
				num += ELOHFPJBFPL(eOICOPLMKAL);
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
				num += Singleton<IPOOJMGOLIE>.Instance.FNEFIGIFGAO(LKPKEOCIFAI.PEDBKAPFHAB[i].IHCHOJFOAAJ);
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
				num += Singleton<KOBBPNOHLFJ>.Instance.DELHDAAOGJI(eOICOPLMKAL.HOHEFNPLCLH, eOICOPLMKAL.OMPKIALFHKL);
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
				if (Singleton<IPOOJMGOLIE>.Instance.OBOKDBGKPAL((uint)eOICOPLMKAL.IHCHOJFOAAJ))
				{
					num++;
					if (EFHMLPBLBNG && num != 0)
					{
						return num;
					}
				}
				if (Singleton<CPEBOKAGMIK>.Instance.PDAIDFFEFFF((uint)eOICOPLMKAL.IHCHOJFOAAJ))
				{
					num++;
					if (EFHMLPBLBNG && num != 0)
					{
						return num;
					}
				}
				if (Singleton<KDNAIFILDIH>.Instance.CKDGJMKGPNL(eOICOPLMKAL.IHCHOJFOAAJ))
				{
					num++;
					if (EFHMLPBLBNG && num != 0)
					{
						return num;
					}
				}
			}
			else
			{
				num += BDHCIDKGAEF(LKPKEOCIFAI.PEDBKAPFHAB[i]);
				if (EFHMLPBLBNG && num != 0)
				{
					return num;
				}
			}
		}
		return num;
	}

	private void LAJFHCIHOJL()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DCCIGLECMHN>(AFKDMDMGOAJ.MsgScGunTransform, IPCPEMOBPAI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<POFAOBCJAOG>(AFKDMDMGOAJ.MsgScGunSelected, IELCINMDFMA);
	}

	public int ELOHFPJBFPL(EOICOPLMKAL AHIMLLJCLLP)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart))
		{
			return 0;
		}
		int num = 0;
		if (AHIMLLJCLLP != null && AHIMLLJCLLP.GOOJKACKHMK != null)
		{
			num += AHIMLLJCLLP.GOOJKACKHMK.ELOHFPJBFPL();
		}
		return num;
	}

	private bool MNMFGFOCMAC(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		for (int i = 1; i < HPGJEDJCMNM.Count; i++)
		{
			if (HPGJEDJCMNM.get_Item(i - 1).GNJKHHNHNDO != null && HPGJEDJCMNM.get_Item(i).GNJKHHNHNDO != null && HPGJEDJCMNM.get_Item(i - 1).GNJKHHNHNDO.KEBPCGHDCNO < HPGJEDJCMNM.get_Item(i).GNJKHHNHNDO.KEBPCGHDCNO)
			{
				return false;
			}
		}
		return true;
	}

	public bool ODLAOFOHBLF(long EKAICMDIJDF)
	{
		for (int i = 0; i < DFOCLBLEMJL.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = DFOCLBLEMJL.get_Item(i);
			if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(eOICOPLMKAL.IHCHOJFOAAJ).HFEHAIICHFN == EKAICMDIJDF)
			{
				return true;
			}
		}
		return false;
	}

	public void BHDEFBFLKPE(OAAGKCFAPHD IBPOIIPBJOD)
	{
	}

	public EOICOPLMKAL GGCOLILBHLL(long IHCHOJFOAAJ)
	{
		EOICOPLMKAL eOICOPLMKAL = null;
		eOICOPLMKAL = EDIDLJDOPMF((uint)IHCHOJFOAAJ);
		if (eOICOPLMKAL == null || (eOICOPLMKAL != null && eOICOPLMKAL.KHPNDKKKENF.PGFBCNEONGP))
		{
			return null;
		}
		for (int i = 0; i < eOICOPLMKAL.MAFGGLOJCLL.Count; i++)
		{
			uint num = eOICOPLMKAL.MAFGGLOJCLL[i];
			LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num, ignoreEmpty: true);
			if (dataById == null)
			{
				return eOICOPLMKAL;
			}
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.BJHIGAPDGBP))
			{
				return null;
			}
		}
		return eOICOPLMKAL;
	}

	private void DLNLAOEJKLL()
	{
		LKPKEOCIFAI.PEDBKAPFHAB.ForcePreLoadAll();
		LKPKEOCIFAI.DBHBPOIKAPB.ForcePreLoadAll();
		LKPKEOCIFAI.GFJAIFMDLKN.ForcePreLoadAll();
		DIJGCOPJMDA = new List<PCODPEIDJAH>();
		foreach (PCODPEIDJAH item in LKPKEOCIFAI.PEDBKAPFHAB.GetList())
		{
			if (!item.BDOACHPHOKE)
			{
				DIJGCOPJMDA.Add(item);
			}
		}
	}

	public EOICOPLMKAL HMHFECBKGKO()
	{
		List<EOICOPLMKAL> list = JOCJKMLDPKK();
		EOICOPLMKAL eOICOPLMKAL = PKBHFINDGGO(0);
		foreach (EOICOPLMKAL item in list)
		{
			if (item.EIBILALLMAF > eOICOPLMKAL.EIBILALLMAF)
			{
				eOICOPLMKAL = item;
			}
		}
		return eOICOPLMKAL;
	}

	public void LLFGGLAPJBI(HLAFHLOABAD IHIJNGMLPPK)
	{
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		DFOCLBLEMJL.Clear();
		IANOOCADOKD.Clear();
		MDJEJHMCDJF.Clear();
		ONLDLNGCKMB.Clear();
		DABPJEJMLIP();
		LGGHOBOKPME(IHIJNGMLPPK.MEGMCGKJFIJ.ToDictionary((KeyValuePair<uint, uint> x) => x.Key, (KeyValuePair<uint, uint> x) => x.Value));
		MEIPBEOMHPN(((IEnumerable<KeyValuePair<uint, CEAEFDODDFO>>)IHIJNGMLPPK.MNOFOJKJENC).ToDictionary((Func<KeyValuePair<uint, CEAEFDODDFO>, uint>)((KeyValuePair<uint, CEAEFDODDFO> x) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}), (Func<KeyValuePair<uint, CEAEFDODDFO>, CEAEFDODDFO>)((KeyValuePair<uint, CEAEFDODDFO> x) => x.Value)));
		foreach (PCODPEIDJAH item in DCAPFGJLHCI())
		{
			if (!LDMMHBGKLHF(item.BJHIGAPDGBP))
			{
				IANOOCADOKD.Add(new EOICOPLMKAL().PKBKGFGNFBL(item.BJHIGAPDGBP));
			}
		}
		for (int num = 0; num < IHIJNGMLPPK.NNLNCDFHMCM.Length; num++)
		{
			if (!ICEHGNLPDBN(IHIJNGMLPPK.NNLNCDFHMCM[num].BJHIGAPDGBP))
			{
				continue;
			}
			EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL().PKBKGFGNFBL(IHIJNGMLPPK.NNLNCDFHMCM[num]);
			if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null)
			{
				eOICOPLMKAL.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
			}
			DFOCLBLEMJL.Add(eOICOPLMKAL);
			foreach (EOICOPLMKAL item2 in IANOOCADOKD)
			{
				if (item2.OMPKIALFHKL == eOICOPLMKAL.OMPKIALFHKL)
				{
					IANOOCADOKD.Remove(item2);
					break;
				}
			}
			Singleton<LIKELBFEHGG>.Instance.JJGOMGPBHAL(eOICOPLMKAL.DKNLBJLDEBP);
		}
		foreach (KeyValuePair<uint, CEAEFDODDFO> item3 in IHIJNGMLPPK.MNOFOJKJENC)
		{
			if (!ICEHGNLPDBN(item3.Value.BJHIGAPDGBP))
			{
				continue;
			}
			EOICOPLMKAL eOICOPLMKAL2 = new EOICOPLMKAL().PKBKGFGNFBL(item3.Value);
			if (Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG != null)
			{
				eOICOPLMKAL2.OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
			}
			DFOCLBLEMJL.Add(eOICOPLMKAL2);
			foreach (EOICOPLMKAL item4 in IANOOCADOKD)
			{
				if (item4.OMPKIALFHKL == eOICOPLMKAL2.OMPKIALFHKL)
				{
					IANOOCADOKD.Remove(item4);
					break;
				}
			}
			Singleton<LIKELBFEHGG>.Instance.JJGOMGPBHAL(eOICOPLMKAL2.DKNLBJLDEBP);
		}
		POCCJGBHFIG();
		HACFLICJODJ = (ECELNMCINFH)GameSettingConfig.GetInt("GunSortType", 101007);
		Singleton<MAIACLPCDLN>.Instance.JIAIGKNMLJO = true;
		DFOCLBLEMJL = DFOCLBLEMJL.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL)) ? 1 : 0).ToList();
	}

	public List<EOICOPLMKAL> GNNEGBPINAA()
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, JPMPMFICJBO> item in Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.FOKGIECGNFO)
		{
			if (item.Value != null)
			{
				list.AddRange(item.Value.MBKDIPHKEFF);
			}
		}
		List<EOICOPLMKAL> list2 = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item2 in DFOCLBLEMJL)
		{
			uint num = item2.OMPKIALFHKL;
			if (NNBPKAJMANJ(num))
			{
				List<uint> list3 = IGDDKNFGGNP(num);
				if (list.Contains(list3.get_Item(0)) || list.Contains(list3.get_Item(1)))
				{
					if (list.Contains(num))
					{
						list2.Add(item2);
					}
				}
				else if (NKMEELGEKIF(num))
				{
					list2.Add(item2);
				}
			}
			else
			{
				list2.Add(item2);
			}
		}
		return JOCJKMLDPKK(list2);
	}

	public void MPCNKJNKGOL()
	{
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		if (!EBMDDDEEGOL.TryGetValue(uID, out var _))
		{
			EBMDDDEEGOL.Clear();
		}
		DLNLAOEJKLL();
	}

	public void IBHANFCDNAH(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0)
		{
			CIOKFKJDEMB(GLMHFKJLMDP)?.JBJDOJKKFHL();
		}
	}

	public bool FKNCOHJIEIO()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(15100u);
	}

	private void KGOMJFKMOOI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LCJFACMOJJA();
	}

	private bool LFNALMMNFNC(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000c: Stack underflow*/% /*Error near IL_000c: Stack underflow*/;
		/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public EOICOPLMKAL CIOKFKJDEMB(long IHCHOJFOAAJ, uint JONOLPJOCKG = 0u)
	{
		for (int i = 0; i < DFOCLBLEMJL.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = DFOCLBLEMJL.get_Item(i);
			if (eOICOPLMKAL.IHCHOJFOAAJ == IHCHOJFOAAJ)
			{
				return eOICOPLMKAL;
			}
		}
		return null;
	}

	private void MEIPBEOMHPN(Dictionary<uint, CEAEFDODDFO> CFFDCACHDKM)
	{
		foreach (KeyValuePair<uint, MAHOBGJJGPA> item in GDJKHEBFJDJ)
		{
			if (LDMMHBGKLHF(item.Key) && !CFFDCACHDKM.ContainsKey(item.Key))
			{
				MDJEJHMCDJF.Add(new EOICOPLMKAL().PKBKGFGNFBL(item.Key));
			}
		}
	}

	private bool DEACPJJPBML(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		for (int i = 1; i < HPGJEDJCMNM.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = HPGJEDJCMNM.get_Item(i - 1);
			EOICOPLMKAL eOICOPLMKAL2 = HPGJEDJCMNM.get_Item(i);
			int num = eOICOPLMKAL.IHEAEIAIEAK;
			int num2 = eOICOPLMKAL2.IHEAEIAIEAK;
			if (num < num2)
			{
				return false;
			}
			if (num == num2 && eOICOPLMKAL.LLHOLOLDGHL < eOICOPLMKAL2.LLHOLOLDGHL)
			{
				return false;
			}
			if (num == num2 && eOICOPLMKAL.LLHOLOLDGHL == eOICOPLMKAL2.LLHOLOLDGHL && eOICOPLMKAL.JJDBINEHHEK < eOICOPLMKAL2.JJDBINEHHEK)
			{
				return false;
			}
			if (num == num2 && eOICOPLMKAL.LLHOLOLDGHL == eOICOPLMKAL2.LLHOLOLDGHL && eOICOPLMKAL.JJDBINEHHEK == eOICOPLMKAL2.JJDBINEHHEK && eOICOPLMKAL.IHCHOJFOAAJ < eOICOPLMKAL2.IHCHOJFOAAJ)
			{
				return false;
			}
		}
		return true;
	}

	public int GLOAPAPKPAK(int HIHOPLBLHGM, List<uint> EMNEKGKIMMK = null)
	{
		if (HIHOPLBLHGM == 0)
		{
			return 0;
		}
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
		if (dataById.NAMHIENFCLM > 0)
		{
			return dataById.NAMHIENFCLM;
		}
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.PMFHNCIIDAG);
		uint num = dataById.PMFHNCIIDAG;
		uint num2 = 0u;
		uint num3 = dataById.JJDBINEHHEK;
		bool flag = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC ?? false;
		if (flag)
		{
			num3 = Math.Max(Singleton<AccountNetCmdHandler>.Instance.GetLevel(), dataById.JJDBINEHHEK);
		}
		DNBMAADLBOI dataById3 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(num3);
		if (dataById.FIIFNNPEIGF != 0)
		{
			num = dataById.FIIFNNPEIGF;
			if (flag)
			{
				DHCDOPJCPFN dataById4 = LKPKEOCIFAI.GEIHNOKHEJN.GetDataById(dataById.FIIFNNPEIGF);
				if (dataById4 != null)
				{
					uint num4 = dataById4.KCIPJFKDOHH;
					CFMCIDKJKGP dataById5 = LKPKEOCIFAI.BMINPONBGNN.GetDataById(num4);
					if (dataById5 != null)
					{
						foreach (uint item in dataById5.BJHIGAPDGBP)
						{
							DHCDOPJCPFN dataById6 = LKPKEOCIFAI.GEIHNOKHEJN.GetDataById(item);
							if (dataById6 != null && dataById6.JJDBINEHHEK == num3)
							{
								num = dataById6.BJHIGAPDGBP;
							}
						}
					}
				}
			}
			num2 = 0u;
		}
		else
		{
			num = dataById2.FOFDDIEMHCJ;
			num2 = dataById3.NJAPFKJDJBP;
		}
		uint num5 = dataById2.MFEDIPDEJIO * 100 + dataById.GEHDGIPELJC + 1;
		INANBOKMMBD dataById7 = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(num5);
		EJNIMGOPKGL dataById8 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(dataById.FBCJAAKEGHB);
		long count = LKPKEOCIFAI.GOALDFHAOML.Count;
		int num6 = 0;
		double[] array = new double[5];
		for (int i = 1; i <= count; i++)
		{
			AHPAGPPCMDF dataById9 = LKPKEOCIFAI.GOALDFHAOML.GetDataById(i);
			if (dataById9 == null)
			{
				continue;
			}
			double num7 = 0.0;
			DevelopProperty developProperty = dataById9.LOFOELMBDBM.FGGNFGFHFCG();
			if (developProperty != DevelopProperty.None)
			{
				num7 = KJPIAEMBNHH.FDAKBOHHNLM(num, num2, developProperty, num2 == 0, EMNEKGKIMMK);
				if (developProperty == DevelopProperty.CritMult)
				{
					num7 -= 1000.0;
				}
			}
			else if (dataById9.PAPJDGEPNMB == 2)
			{
				if (dataById9.LOFOELMBDBM.Equals("gun_rank"))
				{
					num7 = dataById2.LLHOLOLDGHL;
				}
				if (dataById9.LOFOELMBDBM.Equals("grade_skill_1"))
				{
					num7 = dataById7.HGBFLAPDKOG;
				}
				if (dataById9.LOFOELMBDBM.Equals("weapon_rank"))
				{
					num7 = dataById8.LLHOLOLDGHL;
				}
				if (dataById9.LOFOELMBDBM.Equals("skill_weapon_1"))
				{
					uint num8 = dataById8.IHCHOJFOAAJ * 10 + dataById.KGALJBGLDHG;
					num7 = LKPKEOCIFAI.AGAFLMJCGHP.GetDataById(num8).HGBFLAPDKOG;
				}
				if (dataById9.LOFOELMBDBM.Equals("skill_weapon_2"))
				{
					if (dataById2.GGDJBLMKGIH.Length == 0 || !dataById2.GGDJBLMKGIH.Contains(dataById.FBCJAAKEGHB))
					{
						continue;
					}
					num7 = LKPKEOCIFAI.NFHGNKKDPII.ABOHOGLMONH;
				}
				if (dataById9.LOFOELMBDBM.Equals("skill_equip"))
				{
					num7 = 0.0;
				}
			}
			else if (dataById9.PAPJDGEPNMB == 3)
			{
				num7 = 1.0;
			}
			AEOPEBNGJPC dataById10 = LKPKEOCIFAI.FGFODKABMLC.GetDataById(dataById2.IHCHOJFOAAJ, ignoreEmpty: true);
			if (dataById10 != null && dataById10.HKIEMMNIGCH.ContainsKey(dataById9.IHCHOJFOAAJ))
			{
				double num9 = dataById10.HKIEMMNIGCH[dataById9.IHCHOJFOAAJ];
				array[dataById9.PAPJDGEPNMB] += num7 * num9;
			}
			else
			{
				array[dataById9.PAPJDGEPNMB] += num7 * dataById9.IMBDBDFDNLH;
			}
		}
		num6 = GFMath.CeilToInt((float)(array[1] * (array[2] + 1.0) * array[3] + array[4]));
		if (dataById.CHENDFHAIIL != 0 && dataById.MNLPICDHLLA != 0)
		{
			int num10 = dataById.NMBMEJJPIKH;
			if (num10 < 0 && dataById2.BCFPNALHMNP.Count > 0)
			{
				num10 = (int)dataById2.BCFPNALHMNP[0];
			}
			LAGPCGHMOKH dataById11 = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(num10);
			if (dataById11 != null)
			{
				List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				list.Clear();
				list.Add(dataById11.NKKEFCJNGJJ);
				list.Add(dataById11.CNCKBLJDCCM);
				list.Add(dataById11.EMPPKNHJFGL);
				list.Add(dataById11.HMLCNBHLMBP);
				list.Add(dataById11.CHPBIJOBICN);
				list.Add(dataById11.IKLHENIIDDH);
				for (int j = 0; j < list.Count; j++)
				{
					if (j < dataById.MNLPICDHLLA)
					{
						LKABKKBJFDM dataById12 = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(list.get_Item(j));
						if (dataById12 != null)
						{
							num6 += (int)dataById12.EIBILALLMAF;
						}
					}
				}
				global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			}
		}
		return num6;
	}

	public List<EOICOPLMKAL> CPLIINGDIPN()
	{
		List<EOICOPLMKAL> list = DINKAODNNCM();
		List<EOICOPLMKAL> list2 = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in list)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.KHPNDKKKENF.NHLFKPJDCCJ, MDNIILLFDAD: false, 0L) >= item.KHPNDKKKENF.FNCPCBDIIOM)
			{
				list2.Add(item);
			}
		}
		return ((IEnumerable<EOICOPLMKAL>)list2).OrderByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenByDescending((EOICOPLMKAL o) => o.CMJCEJMNODO).ToList();
	}

	public List<EOICOPLMKAL> KIHGAPPFHMA(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = ECELNMCINFH.CoreNum;
		if (MLOGACLCJJB(HPGJEDJCMNM))
		{
			if (DMKKLACAHMA())
			{
				HPGJEDJCMNM.Reverse();
			}
			return HPGJEDJCMNM;
		}
		return LKCKKIALKGP(HPGJEDJCMNM);
	}

	public EOICOPLMKAL LJLJPBCFJJN(long IHCHOJFOAAJ, bool ELNBJLMGBIP)
	{
		EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			CEAEFDODDFO cEAEFDODDFO = new CEAEFDODDFO();
			cEAEFDODDFO.BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
			cEAEFDODDFO.GEHDGIPELJC = 0u;
			cEAEFDODDFO.LMDNLBCMGBO = dataById.OKKOOLHAJIJ;
			cEAEFDODDFO.CBLHHMLLKCE = ((!ELNBJLMGBIP) ? 1u : ((uint)LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM));
			cEAEFDODDFO.PMLLHAMHPFL = 8u;
			cEAEFDODDFO.PMLLHAMHPFL = ((!ELNBJLMGBIP) ? 1u : 8u);
			cEAEFDODDFO.PMBNHFBBLDJ = long.MaxValue;
			eOICOPLMKAL.EHNCEAEADKO = new RepeatedField<uint>();
			cEAEFDODDFO.LBPJFICJPJO = MEIMFDABNLB.Split;
			eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO);
		}
		return eOICOPLMKAL;
	}

	public List<EOICOPLMKAL> JCCCFGDBOPE()
	{
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		foreach (EOICOPLMKAL item in DFOCLBLEMJL)
		{
			if (!LDMMHBGKLHF((uint)item.IHCHOJFOAAJ))
			{
				list.Add(item);
			}
		}
		return LAEOEPCIFMP(list);
	}

	public uint AGPMGLLMNCA(uint GLMHFKJLMDP)
	{
		if (GDJKHEBFJDJ.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value.JDADJJMJOJI.First();
		}
		return 0u;
	}

	[CompilerGenerated]
	private int PNMPBDMEMCC(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (!LJFBDPBMBJM.Contains(GLMFLEDLPEK.OMPKIALFHKL))
		{
			return 1;
		}
		return 0;
	}

	private void IELCINMDFMA(POFAOBCJAOG AEGBDPPNNHC)
	{
		if (ONLDLNGCKMB.ContainsKey(AEGBDPPNNHC.OMPKIALFHKL))
		{
			if (AEGBDPPNNHC.AFNCPJFDAOP == 0)
			{
				ONLDLNGCKMB.Remove(AEGBDPPNNHC.OMPKIALFHKL);
			}
			else
			{
				ONLDLNGCKMB.set_Item(AEGBDPPNNHC.OMPKIALFHKL, AEGBDPPNNHC.AFNCPJFDAOP);
			}
		}
		else if (AEGBDPPNNHC.AFNCPJFDAOP != 0)
		{
			ONLDLNGCKMB.Add(AEGBDPPNNHC.OMPKIALFHKL, AEGBDPPNNHC.AFNCPJFDAOP);
		}
	}

	public uint DNGCDPOAHFN(uint GLMHFKJLMDP)
	{
		if (!AAOHJPPLACC.ContainsKey(GLMHFKJLMDP))
		{
			return GLMHFKJLMDP;
		}
		return AAOHJPPLACC.get_Item(GLMHFKJLMDP);
	}

	public List<EOICOPLMKAL> PADHDMDKMLN(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HPGJEDJCMNM.Sort((EOICOPLMKAL x, EOICOPLMKAL y) =>
		{
			if (x.OMPKIALFHKL == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB)
			{
				return -1;
			}
			if (y.OMPKIALFHKL == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB)
			{
				return 1;
			}
			uint num = ((x.GNJKHHNHNDO != null) ? x.GNJKHHNHNDO.IKFEJIEOGIP : 0u);
			uint num2 = ((y.GNJKHHNHNDO != null) ? y.GNJKHHNHNDO.IKFEJIEOGIP : 0u);
			return (num == num2) ? ((x.GOPBIHCCKAD.LLHOLOLDGHL == y.GOPBIHCCKAD.LLHOLOLDGHL) ? (-x.OMPKIALFHKL.CompareTo(y.OMPKIALFHKL)) : (-x.GOPBIHCCKAD.LLHOLOLDGHL.CompareTo(y.GOPBIHCCKAD.LLHOLOLDGHL))) : (-num.CompareTo(num2));
		});
		return HPGJEDJCMNM;
	}

	public bool CGIDADIDAEE()
	{
		return KFOMFFDNHCI.Count > 0;
	}

	private int ELKPPEBIIDP(EOICOPLMKAL ACCGGGPIHAM, EOICOPLMKAL FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.AGGPHIGDBLI == 0 && FMDHHEJLPML.AGGPHIGDBLI != 0)
		{
			return 1;
		}
		if (ACCGGGPIHAM.AGGPHIGDBLI != 0 && FMDHHEJLPML.AGGPHIGDBLI == 0)
		{
			return -1;
		}
		if (ACCGGGPIHAM.AGGPHIGDBLI != 0 && FMDHHEJLPML.AGGPHIGDBLI != 0)
		{
			if (ACCGGGPIHAM.AGGPHIGDBLI == ANEDCJKICBC && FMDHHEJLPML.AGGPHIGDBLI != ANEDCJKICBC)
			{
				return 1;
			}
			if (ACCGGGPIHAM.AGGPHIGDBLI == ANEDCJKICBC && FMDHHEJLPML.AGGPHIGDBLI == ANEDCJKICBC)
			{
				return 1;
			}
			if (ACCGGGPIHAM.AGGPHIGDBLI != ANEDCJKICBC && FMDHHEJLPML.AGGPHIGDBLI == ANEDCJKICBC)
			{
				return -1;
			}
			if (ACCGGGPIHAM.AGGPHIGDBLI > FMDHHEJLPML.AGGPHIGDBLI)
			{
				return 1;
			}
			if (ACCGGGPIHAM.AGGPHIGDBLI == FMDHHEJLPML.AGGPHIGDBLI)
			{
				return 0;
			}
			return -1;
		}
		return 0;
	}

	public void FKHOBANDPLI(uint BEKFCBDHGMA, uint MFPHJPLKMOJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NAELEBNLBMF nAELEBNLBMF = new NAELEBNLBMF();
		nAELEBNLBMF.OMPKIALFHKL = BEKFCBDHGMA;
		nAELEBNLBMF.AFNCPJFDAOP = MFPHJPLKMOJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nAELEBNLBMF, JJKNCOLEFOO);
	}

	public List<PCODPEIDJAH> KEALDINMFGC()
	{
		List<PCODPEIDJAH> list = new List<PCODPEIDJAH>();
		foreach (PCODPEIDJAH item in DCAPFGJLHCI())
		{
			if (NKMEELGEKIF(item.IHCHOJFOAAJ))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public EOICOPLMKAL PKBHFINDGGO(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BPOOIOBJPLL)
		{
			return null;
		}
		return DFOCLBLEMJL.get_Item(JFDBEBMJNEE);
	}

	public void JCDMGIPHCNH(uint GLMHFKJLMDP, uint JCLIANGLPBP, uint NAMLGNJMMLF)
	{
		EOICOPLMKAL eOICOPLMKAL = CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.KPJMPKBBDDP(JCLIANGLPBP);
			eOICOPLMKAL.GPACFMHGKKJ = NAMLGNJMMLF;
		}
	}

	public void HOKKEMAGKLP(JGHGOHIBBDL MFILMLIGPIC)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(MFILMLIGPIC.GICFPAGICGE);
		if (dataById == null)
		{
			return;
		}
		CNAKHGBIELG cNAKHGBIELG = new CNAKHGBIELG();
		cNAKHGBIELG.PAPNJOHELJJ = MFILMLIGPIC.GICFPAGICGE;
		cNAKHGBIELG.CLDMBMPLOFD = MFILMLIGPIC.HMLOCELPAKD;
		bool iCHHKLKAHEH = !LKPKEOCIFAI.NFHGNKKDPII.NCDBCLPIEAB.Contains((uint)dataById.PAPJDGEPNMB);
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI { BLKFJPCJEMJ: not null } bOMIGPKFMMI && bOMIGPKFMMI.BLKFJPCJEMJ.Count > 0)
		{
			iCHHKLKAHEH = false;
		}
		if (dataById.OECMNJCCHKC != 10)
		{
			if (MFILMLIGPIC.OCAHJKLPGKK.Count != 0)
			{
				foreach (KeyValuePair<uint, CEAEFDODDFO> item in MFILMLIGPIC.OCAHJKLPGKK)
				{
					cNAKHGBIELG.BOPFNDEBJNI.set_Item(item.Key, new PMLJBCEJODO(item.Value));
				}
				foreach (EOICOPLMKAL item2 in AIHNOHMJAKL)
				{
					cNAKHGBIELG.KHLBCBKGFBP.set_Item(item2.OMPKIALFHKL, new PMLJBCEJODO(item2.DHANAGEHHOM));
					if (item2.DKNLBJLDEBP != null)
					{
						cNAKHGBIELG.KHLBCBKGFBP.get_Item(item2.OMPKIALFHKL).PNLAEMLGJOB(item2.DKNLBJLDEBP);
					}
					cNAKHGBIELG.KHLBCBKGFBP.get_Item(item2.OMPKIALFHKL).OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.ICIEBHFAEHN);
				}
			}
			else
			{
				foreach (EOICOPLMKAL item3 in AIHNOHMJAKL)
				{
					cNAKHGBIELG.BOPFNDEBJNI.set_Item(item3.OMPKIALFHKL, new PMLJBCEJODO(item3.DHANAGEHHOM));
					if (item3.DKNLBJLDEBP != null)
					{
						cNAKHGBIELG.BOPFNDEBJNI.get_Item(item3.OMPKIALFHKL).PNLAEMLGJOB(item3.DKNLBJLDEBP);
					}
					cNAKHGBIELG.BOPFNDEBJNI.get_Item(item3.OMPKIALFHKL).OCIFMMLLGIF(Singleton<MAIACLPCDLN>.Instance.ICIEBHFAEHN);
				}
				cNAKHGBIELG.KHLBCBKGFBP = cNAKHGBIELG.BOPFNDEBJNI;
			}
		}
		cNAKHGBIELG.NDHLAIMOOAC = dataById.PAPJDGEPNMB;
		if (dataById.OECMNJCCHKC != 10)
		{
			BHAJKPDDDCB(cNAKHGBIELG.NJBFHPBJMMG, MFILMLIGPIC.MOJENHHBOMH, iCHHKLKAHEH);
		}
		EMGJKLJJPGJ.set_Item(dataById.PAPJDGEPNMB, cNAKHGBIELG);
		BHAJKPDDDCB(cNAKHGBIELG.FCKMCFMJIDI, MFILMLIGPIC.EJINJNLEOFD, iCHHKLKAHEH);
		cNAKHGBIELG.LDDAKEMGNJN = MFILMLIGPIC.LHPCJAELCBK;
		cNAKHGBIELG.LEENPPGJLDJ = MFILMLIGPIC.CJKPLMIEDIO;
		if (cNAKHGBIELG.FCKMCFMJIDI != null && cNAKHGBIELG.FCKMCFMJIDI.Count > 0)
		{
			Singleton<IPEDFCLPJCD>.Instance.MDBGJFKHFOM(cNAKHGBIELG.FCKMCFMJIDI);
		}
		cNAKHGBIELG.BLHGACKNOOK = MFILMLIGPIC.OPDMFEDMGIP;
	}
}
