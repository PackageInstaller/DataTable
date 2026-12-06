using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;

public class IPOOJMGOLIE : Singleton<IPOOJMGOLIE>
{
	public class CGLLDNJOFFG
	{
		public DevelopProperty CKNIKBGKEMN;

		public uint CMNFIDONDJH;

		public uint DOLJDNOALOH;

		public CGLLDNJOFFG()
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

	public class MFAJNCPJHKD
	{
		public readonly CEAEFDODDFO AFALBEJNOGK;

		private readonly ECFNDFJPPAE[][] EGBHPMEOOKH;

		public uint OMPKIALFHKL
		{
			get
			{
				if (AFALBEJNOGK.LBPJFICJPJO == MEIMFDABNLB.Preset)
				{
					return LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AFALBEJNOGK.BJHIGAPDGBP).PMFHNCIIDAG;
				}
				return AFALBEJNOGK.BJHIGAPDGBP;
			}
		}

		public MFAJNCPJHKD(CEAEFDODDFO AHIMLLJCLLP)
		{
			AFALBEJNOGK = AHIMLLJCLLP;
			List<uint> list = Singleton<IPOOJMGOLIE>.Instance.FMFNMIKAOID(OMPKIALFHKL);
			int count = list.Count;
			EGBHPMEOOKH = new ECFNDFJPPAE[count][];
			for (int i = 0; i < count; i++)
			{
				EGBHPMEOOKH[i] = new ECFNDFJPPAE[3];
			}
			Dictionary<long, long> dictionary = global::CBJBMMNFNCJ<Dictionary<long, long>>.BPNNBLKPKGL();
			for (int j = 0; j < count; j++)
			{
				uint num = list.get_Item(j);
				GICAIAAJKCK dataById = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(num);
				for (int k = 0; k < 3; k++)
				{
					if (k >= dataById.DHHMCAOGLEP.Count)
					{
						continue;
					}
					long num2 = (long)dataById.DHHMCAOGLEP[k];
					dictionary.TryGetValue(num2, out var value);
					EGBHPMEOOKH[j][k] = new ECFNDFJPPAE(AFALBEJNOGK, num2, value, k == 0);
					if (!dictionary.ContainsKey(num2))
					{
						dictionary.Add(num2, value);
					}
					foreach (long item in LKPKEOCIFAI.MACLPPJGCGI.GetDataById(num2).KBEHADKODKE)
					{
						if (!dictionary.ContainsKey(item))
						{
							dictionary.Add(item, num2);
						}
					}
				}
			}
			global::CBJBMMNFNCJ<Dictionary<long, long>>.ReleaseGlobal(dictionary);
		}

		public ECFNDFJPPAE DLGJEKFKEMG()
		{
			int length = EGBHPMEOOKH.GetLength(0);
			int num = 3;
			for (int num2 = length - 1; num2 >= 0; num2--)
			{
				for (int num3 = num - 1; num3 >= 0; num3--)
				{
					ECFNDFJPPAE result = EGBHPMEOOKH[num2][num3];
					if (result.NOPHLKALINB() > 1)
					{
						return result;
					}
				}
			}
			return default;
		}

		public void HHNNDCGCNOH(ref List<ECFNDFJPPAE> HHMLDMAPCHM)
		{
			for (int i = 0; i < EGBHPMEOOKH.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					ECFNDFJPPAE item = EGBHPMEOOKH[i][j];
					if (item.MIAIBKHBOOM() && item.NLCEOGLCJCH == ECFNDFJPPAE.CBGHDAKDNPF.SPTalent)
					{
						HHMLDMAPCHM.Add(item);
					}
				}
			}
		}

		public ECFNDFJPPAE.CBGHDAKDNPF EHDNNEELLOF(long DONIJOKCEHD)
		{
			return GNGLOGNENCG(DONIJOKCEHD).NLCEOGLCJCH;
		}

		public void LOOLMMHNCEI(List<uint> DCAPJGFNDFA)
		{
			for (int i = 0; i < EGBHPMEOOKH.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					ECFNDFJPPAE eCFNDFJPPAE = EGBHPMEOOKH[i][j];
					if (eCFNDFJPPAE.CBLHHMLLKCE >= 1)
					{
						JANPHCABLFB jANPHCABLFB = Singleton<IPOOJMGOLIE>.Instance.IICGPKODGJF(eCFNDFJPPAE.NIGNAOPNOIE, eCFNDFJPPAE.CBLHHMLLKCE);
						if (jANPHCABLFB != null && jANPHCABLFB.NJAPFKJDJBP != 0)
						{
							DCAPJGFNDFA.Add(jANPHCABLFB.NJAPFKJDJBP);
						}
					}
				}
			}
		}

		public void JMOPALKOAPG(ref List<ECFNDFJPPAE> HHMLDMAPCHM)
		{
			for (int i = 0; i < EGBHPMEOOKH.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					ECFNDFJPPAE item = EGBHPMEOOKH[i][j];
					if (item.MIAIBKHBOOM() && item.NLCEOGLCJCH == ECFNDFJPPAE.CBGHDAKDNPF.PrivateTalentKey)
					{
						HHMLDMAPCHM.Add(item);
					}
				}
			}
		}

		public void MFJDCPKCFDC(ref List<ECFNDFJPPAE> HHMLDMAPCHM)
		{
			LHLKBEGKJHK(ref HHMLDMAPCHM);
			for (int num = HHMLDMAPCHM.Count - 1; num >= 0; num--)
			{
				if (HHMLDMAPCHM.get_Item(num).NLCEOGLCJCH != ECFNDFJPPAE.CBGHDAKDNPF.NormalAttribute || HHMLDMAPCHM.get_Item(num).NLCEOGLCJCH != ECFNDFJPPAE.CBGHDAKDNPF.AdvancedAttribute)
				{
					HHMLDMAPCHM.Remove(HHMLDMAPCHM.get_Item(num));
				}
			}
		}

		public bool GDCOGOHLLII()
		{
			bool flag = true;
			for (int i = 0; i < EGBHPMEOOKH.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					ECFNDFJPPAE eCFNDFJPPAE = EGBHPMEOOKH[i][j];
					if (eCFNDFJPPAE.MMEHOBGBHEF)
					{
						flag &= eCFNDFJPPAE.MIAIBKHBOOM();
						if (!flag)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		public bool MMEHOBGBHEF(long DONIJOKCEHD)
		{
			return GNGLOGNENCG(DONIJOKCEHD).MMEHOBGBHEF;
		}

		public void LHLKBEGKJHK(ref List<ECFNDFJPPAE> HHMLDMAPCHM)
		{
			for (int i = 0; i < EGBHPMEOOKH.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					ECFNDFJPPAE item = EGBHPMEOOKH[i][j];
					if (item.MIAIBKHBOOM())
					{
						HHMLDMAPCHM.Add(item);
					}
				}
			}
		}

		public bool MDLPLDJJBKD(uint DONIJOKCEHD)
		{
			int length = EGBHPMEOOKH.GetLength(0);
			int num = 3;
			for (int i = 0; i < num; i++)
			{
				if (EGBHPMEOOKH[length - 1][i].NIGNAOPNOIE == DONIJOKCEHD)
				{
					return true;
				}
			}
			return false;
		}

		public bool KDKIFMILIOP(uint DONIJOKCEHD)
		{
			int length = EGBHPMEOOKH.GetLength(0);
			int num = 3;
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < num; j++)
				{
					ECFNDFJPPAE eCFNDFJPPAE = EGBHPMEOOKH[i][j];
					if (eCFNDFJPPAE.NIGNAOPNOIE == DONIJOKCEHD)
					{
						return eCFNDFJPPAE.ALEAIMDFCMC();
					}
				}
			}
			return false;
		}

		public bool NMGCAIIFMMD()
		{
			int length = EGBHPMEOOKH.GetLength(0);
			int num = 3;
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < num; j++)
				{
					ECFNDFJPPAE eCFNDFJPPAE = EGBHPMEOOKH[i][j];
					if (eCFNDFJPPAE.NLCEOGLCJCH != ECFNDFJPPAE.CBGHDAKDNPF.PubliceItem && eCFNDFJPPAE.ALEAIMDFCMC())
					{
						return true;
					}
				}
			}
			return false;
		}

		public int CHNAHKIMGIF(ref List<ECFNDFJPPAE> HHMLDMAPCHM)
		{
			JMOPALKOAPG(ref HHMLDMAPCHM);
			return HHMLDMAPCHM?.Count ?? 0;
		}

		public bool DENGHFNGOPB()
		{
			int length = EGBHPMEOOKH.GetLength(0);
			int num = 3;
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < num; j++)
				{
					ECFNDFJPPAE eCFNDFJPPAE = EGBHPMEOOKH[i][j];
					if (eCFNDFJPPAE.NIGNAOPNOIE != 0L && !eCFNDFJPPAE.MIAIBKHBOOM())
					{
						return false;
					}
				}
			}
			return true;
		}

		public ECFNDFJPPAE GNGLOGNENCG(long DONIJOKCEHD)
		{
			for (int i = 0; i < EGBHPMEOOKH.GetLength(0); i++)
			{
				for (int j = 0; j < 3; j++)
				{
					if (EGBHPMEOOKH[i][j].NIGNAOPNOIE == DONIJOKCEHD)
					{
						return EGBHPMEOOKH[i][j];
					}
				}
			}
			LoggerHelper.Error($"尝试查找不存在的天赋点GroupId：{DONIJOKCEHD}");
			return default;
		}
	}

	public class PPJDCJHNIHH
	{
		private readonly HashSet<uint> IMFKEGDHLFM = new HashSet<uint>();

		public bool IFJABGMAMOB(uint KOKKEMABOMA)
		{
			return IMFKEGDHLFM.Contains(KOKKEMABOMA);
		}

		public void HIEEPMPIBJD()
		{
			IMFKEGDHLFM.Clear();
		}

		public void PDNFCHDDDBL(uint KOKKEMABOMA)
		{
			IMFKEGDHLFM.Remove(KOKKEMABOMA);
		}

		public void FLHBMKCNJBL(IEnumerable<uint> BICHLBNJLDL)
		{
			foreach (uint item in BICHLBNJLDL)
			{
				IMFKEGDHLFM.Add(item);
			}
		}

		public void GKAKGENMOGH(uint KOKKEMABOMA)
		{
			IMFKEGDHLFM.Add(KOKKEMABOMA);
		}

		public IReadOnlyCollection<uint> MJBDNLBMIKG()
		{
			return IMFKEGDHLFM;
		}
	}

	public readonly struct ECFNDFJPPAE
	{
		public enum CBGHDAKDNPF
		{
			NormalAttribute = 1,
			AdvancedAttribute,
			PrivateTalentKey,
			PubliceItem,
			SupperEffectTalentKey,
			SPTalent
		}

		public enum MCFJMODMDHJ
		{
			Lock,
			PrevConditionLock,
			Unauthorized,
			Authorized
		}

		public readonly CEAEFDODDFO AFALBEJNOGK;

		public readonly long NIGNAOPNOIE;

		public readonly long LJAAKMMLEFL;

		public readonly CBGHDAKDNPF NLCEOGLCJCH;

		public readonly bool MMEHOBGBHEF;

		public uint OMPKIALFHKL
		{
			get
			{
				if (AFALBEJNOGK == null)
				{
					return 0u;
				}
				if (AFALBEJNOGK.LBPJFICJPJO == MEIMFDABNLB.Preset)
				{
					return LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AFALBEJNOGK.BJHIGAPDGBP).PMFHNCIIDAG;
				}
				return AFALBEJNOGK.BJHIGAPDGBP;
			}
		}

		public uint CBLHHMLLKCE => Singleton<IPOOJMGOLIE>.Instance.IIKKJHLJJKB(AFALBEJNOGK, NIGNAOPNOIE);

		public override string ToString()
		{
			return $"GunId:{OMPKIALFHKL}    GroupId:{NIGNAOPNOIE}    PrevGroupId:{LJAAKMMLEFL}    TalentType:{NLCEOGLCJCH}    Level:{CBLHHMLLKCE}";
		}

		public bool MIAIBKHBOOM()
		{
			return CBLHHMLLKCE != 0;
		}

		public ECFNDFJPPAE(CEAEFDODDFO AHIMLLJCLLP, long DONIJOKCEHD, long MGGFODJGNNK, bool IJEKKIPCIGI)
		{
			AFALBEJNOGK = AHIMLLJCLLP;
			NIGNAOPNOIE = DONIJOKCEHD;
			LJAAKMMLEFL = MGGFODJGNNK;
			MMEHOBGBHEF = IJEKKIPCIGI;
			MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(DONIJOKCEHD);
			NLCEOGLCJCH = (CBGHDAKDNPF)dataById.AFIBIPACKNA;
		}

		public bool ALEAIMDFCMC()
		{
			if (NIGNAOPNOIE == 0L)
			{
				return false;
			}
			if (CBLHHMLLKCE != 0)
			{
				return false;
			}
			foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.MACLPPJGCGI.GetDataById(NIGNAOPNOIE).JINKPHMFNAN)
			{
				uint key = item.Key;
				uint value = item.Value;
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L) < value)
				{
					return false;
				}
			}
			return NOPHLKALINB() == 2;
		}

		public int NOPHLKALINB()
		{
			if (NIGNAOPNOIE == 0L)
			{
				return 0;
			}
			MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(NIGNAOPNOIE);
			if (dataById == null)
			{
				LoggerHelper.Error($"天赋GroupId不存在：{NIGNAOPNOIE}");
				return 0;
			}
			if (dataById.KLOAHFAOKCP != 0 && !Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.KLOAHFAOKCP))
			{
				return 0;
			}
			if (LJAAKMMLEFL > 0)
			{
				MBFMOKFIKFI dataById2 = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(LJAAKMMLEFL);
				switch (1)
				{
				case 1:
					if (dataById2.AFCKCGOPEPP == 4)
					{
						if (!AFALBEJNOGK.LHNPJIGPEJM)
						{
							return 1;
						}
					}
					else if (Singleton<IPOOJMGOLIE>.Instance.IIKKJHLJJKB(OMPKIALFHKL, LJAAKMMLEFL) < 1)
					{
						return 1;
					}
					break;
				case 2:
					if (Singleton<IPOOJMGOLIE>.Instance.IIKKJHLJJKB(OMPKIALFHKL, LJAAKMMLEFL) != 1)
					{
						return 1;
					}
					break;
				default:
					LoggerHelper.Error($"天赋{dataById2}未知的OpenType!!!");
					return 1;
				case 0:
					break;
				}
			}
			if (CBLHHMLLKCE == 0)
			{
				return 2;
			}
			if (CBLHHMLLKCE != 0)
			{
				return 3;
			}
			LoggerHelper.Error($"TalentState获取错误 GunId: {OMPKIALFHKL}    GroupId：{NIGNAOPNOIE}");
			return -1;
		}
	}

	public enum PLDMPFDNBPI
	{
		PublicItemSkill = 1,
		PublicItemProp
	}

	public readonly Dictionary<ulong, PBABGDFGAPJ> JIMMPCFMKIA = new Dictionary<ulong, PBABGDFGAPJ>();

	private const int OFHNCPPMPFF = 3;

	private readonly List<PBABGDFGAPJ> GEKBBKEDOMN = new List<PBABGDFGAPJ>();

	private List<ECFNDFJPPAE> CNPLFHOAIIK = new List<ECFNDFJPPAE>(7);

	private List<ECFNDFJPPAE> GDHJMLFIFEB = new List<ECFNDFJPPAE>();

	private Dictionary<CEAEFDODDFO, MFAJNCPJHKD> FIIDJOOIOLM = new Dictionary<CEAEFDODDFO, MFAJNCPJHKD>();

	private Dictionary<ulong, ulong> FGFENLALLEK = new Dictionary<ulong, ulong>();

	private MapField<uint, uint> BOODCPMNPBJ = new MapField<uint, uint>();

	private List<uint> IDHEOCMFLMN = new List<uint>();

	public const int MNGLNDLHPPC = 34;

	public const int AINHPGKNNNE = 35;

	private Dictionary<uint, List<uint>> DPGEIAKGKEN = new Dictionary<uint, List<uint>>();

	private HashSet<uint> LAFDMPMEEGP = new HashSet<uint>();

	private HashSet<uint> GACBBHLDGCK = new HashSet<uint>();

	private bool IFKDEGOJEAP;

	private List<uint> MLPNFODOBHA;

	public List<uint> MFLPKCCLKMF
	{
		get
		{
			if (MLPNFODOBHA == null)
			{
				MLPNFODOBHA = new List<uint>();
				uint[] array = new uint[2] { 2u, 4u };
				foreach (uint num in array)
				{
					BNNAFKHAFPD dataById = LKPKEOCIFAI.JPHLMCPOFGO.GetDataById(num);
					if (dataById != null)
					{
						MLPNFODOBHA.AddRange(dataById.MEHKCJEJPLI);
					}
				}
			}
			return MLPNFODOBHA;
		}
		private set
		{
		}
	}

	private void KABBNJOKNJK(HIMALJJGHPD MAHCIIPLHNL)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(MAHCIIPLHNL.OMPKIALFHKL);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.GIENHLDGGNP();
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public List<PBABGDFGAPJ> LAKGLEMNPJH(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL != null)
		{
			RepeatedField<ulong> repeatedField = eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint kOKKEMABOMA = 0u;
				if (repeatedField[i] != 0L && JIMMPCFMKIA.ContainsKey(repeatedField[i]))
				{
					kOKKEMABOMA = JIMMPCFMKIA.get_Item(repeatedField[i]).KOKKEMABOMA;
				}
				list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, kOKKEMABOMA, repeatedField[i], 0uL));
			}
		}
		return list;
	}

	public bool HGNBFHHECCK(uint LHGKAOAFCJL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById == null)
		{
			return false;
		}
		return dataById.DKMJDJAMJNN == 1;
	}

	private void AIHPIBKNMCH(AGLOFKAFKHD FJIJPJEHALB)
	{
		if (FJIJPJEHALB.JEHCLFHJGLC != null)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FJIJPJEHALB.JEHCLFHJGLC.OMPKIALFHKL);
			RepeatedField<ulong> repeatedField = eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO[i] = FJIJPJEHALB.JEHCLFHJGLC.MFPHAANMIBB[i];
				eOICOPLMKAL.DHANAGEHHOM.FIBMEDLEBAH[i] = FJIJPJEHALB.JEHCLFHJGLC.OFAHKFLBKLL[i];
			}
			eOICOPLMKAL.JAPFGJIMLEF();
			eOICOPLMKAL.JBJDOJKKFHL();
		}
		if (FJIJPJEHALB.BBPNELMJDOM != null)
		{
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FJIJPJEHALB.BBPNELMJDOM.OMPKIALFHKL);
			RepeatedField<ulong> repeatedField2 = eOICOPLMKAL2.DHANAGEHHOM.MICIAEFKDCO;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				eOICOPLMKAL2.DHANAGEHHOM.MICIAEFKDCO[j] = FJIJPJEHALB.BBPNELMJDOM.MFPHAANMIBB[j];
				eOICOPLMKAL2.DHANAGEHHOM.FIBMEDLEBAH[j] = FJIJPJEHALB.BBPNELMJDOM.OFAHKFLBKLL[j];
			}
			eOICOPLMKAL2.JAPFGJIMLEF();
			eOICOPLMKAL2.JBJDOJKKFHL();
		}
		if (FJIJPJEHALB.ILLFBEAAJEO != null && JIMMPCFMKIA.ContainsKey(FJIJPJEHALB.ILLFBEAAJEO.BJHIGAPDGBP))
		{
			JDKNHMEFJGH(FJIJPJEHALB.ILLFBEAAJEO.BJHIGAPDGBP, new PBABGDFGAPJ(FJIJPJEHALB.ILLFBEAAJEO));
		}
		if (FJIJPJEHALB.FNJOCGJDOKN != null && JIMMPCFMKIA.ContainsKey(FJIJPJEHALB.FNJOCGJDOKN.BJHIGAPDGBP))
		{
			JDKNHMEFJGH(FJIJPJEHALB.FNJOCGJDOKN.BJHIGAPDGBP, new PBABGDFGAPJ(FJIJPJEHALB.FNJOCGJDOKN));
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(38001u, FJIJPJEHALB);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void OJHGDJMCBLI(HashSet<ulong> IMMMFJKCAHE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FDFKLBGIHEN fDFKLBGIHEN = new FDFKLBGIHEN();
		fDFKLBGIHEN.AILLJFKNAEJ.AddRange(IMMMFJKCAHE);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fDFKLBGIHEN, JJKNCOLEFOO);
	}

	private void PMFAAENLFLP(CEAEFDODDFO AHIMLLJCLLP, long DONIJOKCEHD)
	{
		MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		ECFNDFJPPAE eCFNDFJPPAE = PICNKOGKPLE(AHIMLLJCLLP, DONIJOKCEHD);
		if (eCFNDFJPPAE.CBLHHMLLKCE < 1)
		{
			return;
		}
		if (dataById.AFCKCGOPEPP == 3)
		{
			JANPHCABLFB jANPHCABLFB = IICGPKODGJF(eCFNDFJPPAE.NIGNAOPNOIE, eCFNDFJPPAE.CBLHHMLLKCE);
			PPJDCJHNIHH pPJDCJHNIHH = DMEOEAOANFE(AHIMLLJCLLP);
			RepeatedField<uint> repeatedField = AHIMLLJCLLP.IPBAKPFEIOL;
			bool flag = false;
			foreach (uint item in repeatedField)
			{
				if (item == jANPHCABLFB.HFECNFHCGGM)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				pPJDCJHNIHH.GKAKGENMOGH(jANPHCABLFB.HFECNFHCGGM);
			}
		}
		if (dataById.AFCKCGOPEPP != 6)
		{
			return;
		}
		JANPHCABLFB jANPHCABLFB2 = IICGPKODGJF(eCFNDFJPPAE.NIGNAOPNOIE, eCFNDFJPPAE.CBLHHMLLKCE);
		PPJDCJHNIHH pPJDCJHNIHH2 = MMFEEEPCJBA(AHIMLLJCLLP);
		RepeatedField<uint> repeatedField2 = AHIMLLJCLLP.FMJKKLNJBLA;
		bool flag2 = false;
		foreach (uint item2 in repeatedField2)
		{
			if (item2 == jANPHCABLFB2.HFECNFHCGGM)
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			pPJDCJHNIHH2.GKAKGENMOGH(jANPHCABLFB2.HFECNFHCGGM);
		}
	}

	private void KAEAEAPPLFH()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Talentpedia", KNADFCAEGDD);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
	}

	public int OFIHLOGGHHP(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return 0;
		}
		List<PBABGDFGAPJ> list = POFAKEJPDJN(GLMHFKJLMDP);
		int num = 0;
		foreach (PBABGDFGAPJ item in list)
		{
			if (item.EINHMLNLKGM == 0 && BJDADCIAGOI(item.KOKKEMABOMA, GLMHFKJLMDP))
			{
				num++;
				break;
			}
		}
		return num;
	}

	public int IIBFPBKIGIH(uint GLMHFKJLMDP, long DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return 0;
		}
		return PICNKOGKPLE(eOICOPLMKAL.DHANAGEHHOM, DONIJOKCEHD).NOPHLKALINB();
	}

	private void FOHKLKJCGDF(CEAEFDODDFO AHIMLLJCLLP)
	{
		MKABEHJONLN(AHIMLLJCLLP);
		DMEOEAOANFE(AHIMLLJCLLP);
	}

	private ulong MNLFDJMFJMN(List<CGLLDNJOFFG> EFEMECHHBMC)
	{
		if (EFEMECHHBMC == null || EFEMECHHBMC.Count > 4)
		{
			return 0uL;
		}
		ulong num = 0uL;
		int num2 = 0;
		foreach (CGLLDNJOFFG item in EFEMECHHBMC)
		{
			ulong num3 = (ulong)(int)((uint)((int)item.CKNIKBGKEMN << 8) | item.DOLJDNOALOH);
			num |= num3 << num2 * 16;
			num2++;
		}
		return num;
	}

	public uint JDDHHANJLNM(long DONIJOKCEHD)
	{
		if (DONIJOKCEHD <= 0)
		{
			return 0u;
		}
		return IICGPKODGJF(DONIJOKCEHD, 1u)?.CICBJAGANKJ ?? 0;
	}

	public Dictionary<uint, double> ABIFKDEEOJA(uint LHGKAOAFCJL, EOICOPLMKAL HFFBNOLPGEK)
	{
		Dictionary<uint, double> dictionary = new Dictionary<uint, double>();
		if (HFFBNOLPGEK.DHANAGEHHOM == null)
		{
			return dictionary;
		}
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		bool flag = true;
		if (dataById != null && dataById.KJIHEGPIOPH == 4)
		{
			foreach (uint item in HFFBNOLPGEK.DHANAGEHHOM.FIBMEDLEBAH)
			{
				if (item == LHGKAOAFCJL)
				{
					flag = false;
					break;
				}
			}
			foreach (PBABGDFGAPJ.LFILCKEGNGK item2 in new PBABGDFGAPJ((uint)HFFBNOLPGEK.CMJCEJMNODO, LHGKAOAFCJL, 0uL, 0uL).KFPPJIJGNHI)
			{
				if (flag)
				{
					if (BJDADCIAGOI(LHGKAOAFCJL, (uint)HFFBNOLPGEK.CMJCEJMNODO))
					{
						float num = KGFHPDHBDJB(HFFBNOLPGEK?.GNJKHHNHNDO?.IKFEJIEOGIP ?? 0);
						dictionary.set_Item(item2.IHCHOJFOAAJ, NLMHALJJMJO(item2.IHCHOJFOAAJ, CGEMHMDNGBH.LDDKDGBPDME((float)(item2.IDAHIFJIBNO * (1.0 + (double)num)))));
					}
					else
					{
						dictionary.set_Item(item2.IHCHOJFOAAJ, NLMHALJJMJO(item2.IHCHOJFOAAJ, item2.IDAHIFJIBNO));
					}
				}
			}
		}
		Dictionary<ulong, PBABGDFGAPJ> dictionary2 = new Dictionary<ulong, PBABGDFGAPJ>();
		if (HFFBNOLPGEK?.DHANAGEHHOM?.JPDMBBLKAOK?.ABBLKNDPPEL != null)
		{
			foreach (BLKGNMKEDLH item3 in HFFBNOLPGEK.DHANAGEHHOM.JPDMBBLKAOK.ABBLKNDPPEL)
			{
				PBABGDFGAPJ pBABGDFGAPJ = null;
				if (!dictionary2.ContainsKey(item3.BJHIGAPDGBP))
				{
					dictionary2.set_Item(item3.BJHIGAPDGBP, new PBABGDFGAPJ(item3));
				}
				pBABGDFGAPJ = dictionary2.get_Item(item3.BJHIGAPDGBP);
				if (pBABGDFGAPJ.KOKKEMABOMA != LHGKAOAFCJL)
				{
					continue;
				}
				foreach (PBABGDFGAPJ.LFILCKEGNGK item4 in pBABGDFGAPJ.KFPPJIJGNHI)
				{
					dictionary.set_Item(item4.IHCHOJFOAAJ, NLMHALJJMJO(item4.IHCHOJFOAAJ, item4.IDAHIFJIBNO));
				}
			}
		}
		else if (HFFBNOLPGEK != null && HFFBNOLPGEK.DHANAGEHHOM?.MICIAEFKDCO?.Count > 0)
		{
			foreach (ulong item5 in HFFBNOLPGEK.DHANAGEHHOM.MICIAEFKDCO)
			{
				PBABGDFGAPJ pBABGDFGAPJ2 = HDMNIKBALDO(item5);
				if (pBABGDFGAPJ2 == null)
				{
					continue;
				}
				OIJFLKHENML oIJFLKHENML = pBABGDFGAPJ2.PLFBHDDCCFG;
				if (oIJFLKHENML == null || oIJFLKHENML.IHCHOJFOAAJ != LHGKAOAFCJL)
				{
					continue;
				}
				foreach (PBABGDFGAPJ.LFILCKEGNGK item6 in pBABGDFGAPJ2.KFPPJIJGNHI)
				{
					dictionary.set_Item(item6.IHCHOJFOAAJ, NLMHALJJMJO(item6.IHCHOJFOAAJ, item6.IDAHIFJIBNO));
				}
			}
		}
		return dictionary;
	}

	private void JBPJEOMCENN(HLAFHLOABAD OMABJKBJAGL)
	{
		foreach (CEAEFDODDFO item in OMABJKBJAGL.NNLNCDFHMCM)
		{
			foreach (uint item2 in item.IPBAKPFEIOL)
			{
				if (item2 != 0)
				{
					PNMKDIGKHEO(item.BJHIGAPDGBP, item2);
				}
			}
			foreach (ulong item3 in item.MICIAEFKDCO)
			{
				if (item3 != 0L)
				{
					JKIAJKPGEMM(item3);
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1958u);
	}

	public DGKGGJCCNMH KGNNIJPIBCB(CEAEFDODDFO AHIMLLJCLLP)
	{
		return FBJHLPHOCBO(AHIMLLJCLLP).Item2;
	}

	public bool DENGHFNGOPB(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.DENGHFNGOPB() ?? false;
	}

	public bool OBOKDBGKPAL(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunTalentLvUp))
		{
			return false;
		}
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		if (!MCKALCAEJPC())
		{
			return false;
		}
		if (FNEFIGIFGAO(GLMHFKJLMDP) <= 0)
		{
			if (!ALHONOGEKPO(GLMHFKJLMDP))
			{
				return NKCFIPKEEHC(GLMHFKJLMDP);
			}
			return false;
		}
		return true;
	}

	private MFAJNCPJHKD MKABEHJONLN(CEAEFDODDFO AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP == null)
		{
			LoggerHelper.Error("Gun is null");
			return null;
		}
		if (FIIDJOOIOLM.ContainsKey(AHIMLLJCLLP))
		{
			return FIIDJOOIOLM.get_Item(AHIMLLJCLLP);
		}
		MFAJNCPJHKD mFAJNCPJHKD = new MFAJNCPJHKD(AHIMLLJCLLP);
		FIIDJOOIOLM.Add(AHIMLLJCLLP, mFAJNCPJHKD);
		return mFAJNCPJHKD;
	}

	public bool OHBNONBGLIB(CEAEFDODDFO AHIMLLJCLLP, long DONIJOKCEHD)
	{
		if (AHIMLLJCLLP == null)
		{
			return false;
		}
		if (AHIMLLJCLLP.EGJNBIMCHIK == null)
		{
			return false;
		}
		MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(DONIJOKCEHD);
		int num = (int)dataById.HCHHOCAJNAE / 32;
		if (AHIMLLJCLLP.EGJNBIMCHIK.Count < num + 1)
		{
			return false;
		}
		uint num2 = AHIMLLJCLLP.EGJNBIMCHIK[num];
		ushort num3 = (ushort)(dataById.HCHHOCAJNAE % 32);
		int num4 = 1 << (int)num3;
		return (num2 & num4) == num4;
	}

	public bool NMGCAIIFMMD(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.NMGCAIIFMMD() ?? false;
	}

	public void IADFFFCLAFA(uint GLMHFKJLMDP, uint CBJNDIILHBB, ulong CMIJCFHPPEM, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		IADFFFCLAFA(GLMHFKJLMDP, CBJNDIILHBB, (uint)CMIJCFHPPEM, LBMGENDDBAI);
	}

	public List<long> OEGJIDLNPKP(uint EGKGCKCLHHJ, ulong DONIJOKCEHD)
	{
		MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById((long)DONIJOKCEHD);
		if (dataById == null)
		{
			LoggerHelper.Error("未找到数据!!");
			return null;
		}
		GICAIAAJKCK dataById2 = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(dataById.DPJDLHKGOPE);
		if (dataById2 == null)
		{
			LoggerHelper.Error("未找到数据!!");
			return null;
		}
		if (!CLJPFOPGFAE(EGKGCKCLHHJ, dataById2))
		{
			return null;
		}
		MBFMOKFIKFI dataById3 = LKPKEOCIFAI.MACLPPJGCGI.GetDataById((long)DONIJOKCEHD);
		bool flag = NJGKCCIMAOP(EGKGCKCLHHJ, dataById3);
		List<long> list = new List<long>();
		if (!flag)
		{
			return list;
		}
		RepeatedField<long> repeatedField = dataById3.KBEHADKODKE;
		if (repeatedField.Length == 0)
		{
			foreach (uint item in dataById2.FFDENNKBLOE)
			{
				GICAIAAJKCK dataById4 = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(item);
				list.Add((long)dataById4.DHHMCAOGLEP[0]);
			}
		}
		else
		{
			list.AddRange(repeatedField);
		}
		return list;
	}

	public double NLMHALJJMJO(uint BFINOCJCHDM, double JNJDCNCFDCB)
	{
		DevelopProperty developProperty = (DevelopProperty)BFINOCJCHDM;
		DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.ToString());
		if (dOJMNCEFIOO != null && dOJMNCEFIOO.LHDBHFGNLEJ == 2)
		{
			JNJDCNCFDCB /= 10.0;
			return math.floor(JNJDCNCFDCB * 10.0 + 0.5) / 10.0;
		}
		return JNJDCNCFDCB;
	}

	public void EMICGEFAFPE(uint LHGKAOAFCJL)
	{
		GACBBHLDGCK.Add(LHGKAOAFCJL);
	}

	public bool HAPEFLNMDJO(uint LHGKAOAFCJL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById == null)
		{
			return false;
		}
		return dataById.NDGBMHBDEJO == 1;
	}

	public void NFBDOFHJEIJ(uint GLMHFKJLMDP, uint KOKKEMABOMA)
	{
		string mDODOCLDJJO = "SPTalentKeyUnread{0}{1}";
		if (PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO, 0, GLMHFKJLMDP, KOKKEMABOMA) == 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, 1, GLMHFKJLMDP, KOKKEMABOMA);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public bool IGCCDKOCOOP(uint GLMHFKJLMDP, uint DONIJOKCEHD)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunTalentLvUp))
		{
			return false;
		}
		if (!ALHONOGEKPO(GLMHFKJLMDP))
		{
			return KDKIFMILIOP(GLMHFKJLMDP, DONIJOKCEHD);
		}
		return false;
	}

	public PPJDCJHNIHH GFANLHGPIOO(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return null;
		}
		return GFANLHGPIOO(eOICOPLMKAL.DHANAGEHHOM);
	}

	public void AFEJBNCKBKM(uint GLMHFKJLMDP, uint LHGKAOAFCJL, uint JJDBINEHHEK, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		JJDBINEHHEK--;
		AHGFHONBBDC dKMPBDOFJNA = new AHGFHONBBDC
		{
			OMPKIALFHKL = GLMHFKJLMDP,
			KMNECCICJEC = LHGKAOAFCJL,
			CBLHHMLLKCE = JJDBINEHHEK
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
	}

	private void BAJBICHCEAK(PFKNDHOBKBB DJNOAOOCGAG)
	{
		foreach (BLKGNMKEDLH item in DJNOAOOCGAG.ABBLKNDPPEL)
		{
			PBABGDFGAPJ hPMIPLAPNCA = new PBABGDFGAPJ(item);
			JDKNHMEFJGH(item.BJHIGAPDGBP, hPMIPLAPNCA);
			if (item.GIAGCOPNAMB == null)
			{
				continue;
			}
			foreach (ulong item2 in item.GIAGCOPNAMB)
			{
				FGFENLALLEK.set_Item(item2, item.BJHIGAPDGBP);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
		Singleton<MessageSystemEx>.Instance.SendMessage(1957u);
	}

	public LKFJEDAGBEJ KDDMCAMJMBL(uint NLNIODAMACF, uint JJDBINEHHEK)
	{
		DOGNJHDGKKA dataById = LKPKEOCIFAI.JINPMAJNEJA.GetDataById(NLNIODAMACF);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			LKFJEDAGBEJ dataById2 = LKPKEOCIFAI.AHGBAOHHEPO.GetDataById(item);
			if (dataById2.JJDBINEHHEK == JJDBINEHHEK)
			{
				return dataById2;
			}
		}
		return null;
	}

	public void JDHEIABFGKG(uint EGKGCKCLHHJ, long DONIJOKCEHD, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		ABBHJHLCBJI(EGKGCKCLHHJ, DONIJOKCEHD, LBMGENDDBAI);
	}

	public PPJDCJHNIHH MBJDAAGONPL(CEAEFDODDFO AHIMLLJCLLP)
	{
		return DMEOEAOANFE(AHIMLLJCLLP);
	}

	public bool GBCILAAILFE(uint LHGKAOAFCJL, uint NCPBCEHJJOA)
	{
		Dictionary<uint, uint> dictionary = ODEMGLHIONO(LHGKAOAFCJL, NCPBCEHJJOA);
		bool result = true;
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(key, KAFGHMIAFED: true, 0L) < value)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public uint NHGIEOEPDCM(CEAEFDODDFO AHIMLLJCLLP)
	{
		return KGNNIJPIBCB(AHIMLLJCLLP)?.FOFDDIEMHCJ ?? 0;
	}

	public PPJDCJHNIHH GFANLHGPIOO(CEAEFDODDFO AHIMLLJCLLP)
	{
		return MMFEEEPCJBA(AHIMLLJCLLP);
	}

	public uint ENAENGCPDAH(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return 0u;
		}
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return 0u;
		}
		List<uint> list = FMFNMIKAOID(dataById.BJHIGAPDGBP);
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			GICAIAAJKCK dataById2 = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(num);
			if (dataById2.DHHMCAOGLEP != null && dataById2.DHHMCAOGLEP.Count > 0)
			{
				MBFMOKFIKFI dataById3 = LKPKEOCIFAI.MACLPPJGCGI.GetDataById((long)dataById2.DHHMCAOGLEP[0]);
				if (dataById3 != null && dataById3.AFCKCGOPEPP == 6)
				{
					return (uint)dataById3.NDOJOCLFNJM;
				}
			}
		}
		return 0u;
	}

	public float OHNLDDILOGA()
	{
		LKPKEOCIFAI.AKGCJLJGOLM.ForcePreLoadAll();
		float num = 0f;
		for (int i = 0; i < LKPKEOCIFAI.AKGCJLJGOLM.Count; i++)
		{
			NCAOJAFHLNF dataByIndex = LKPKEOCIFAI.AKGCJLJGOLM.GetDataByIndex(i);
			num = CGEMHMDNGBH.ECFJNJHLJDG(num, dataByIndex.AIJFCOCOIDE);
		}
		return num / 100f;
	}

	public uint ENLAACBENCG(uint GLMHFKJLMDP, long DONIJOKCEHD = 0L)
	{
		uint result = 0u;
		if (DONIJOKCEHD == 0L)
		{
			DONIJOKCEHD = ENAENGCPDAH(GLMHFKJLMDP);
		}
		if (DONIJOKCEHD == 0L)
		{
			return result;
		}
		if (IIBFPBKIGIH(GLMHFKJLMDP, DONIJOKCEHD) != 3)
		{
			return result;
		}
		result = 1u;
		return result + (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP)?.DHANAGEHHOM?.LPFHIBEHGEA ?? 0);
	}

	public bool CMPOPIGGAIL(ulong FJLPDJOIEAI)
	{
		PBABGDFGAPJ pBABGDFGAPJ = HDMNIKBALDO(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		if (!LEDINLBANEB(FJLPDJOIEAI))
		{
			return false;
		}
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in pBABGDFGAPJ.KFPPJIJGNHI)
		{
			if (item.IHCHOJFOAAJ != 0 && !item.PLHNNENAHCJ)
			{
				return true;
			}
			if (item.JJDBINEHHEK > item.JPFLBHOMKFA)
			{
				return true;
			}
		}
		return GHACIEHDNMB(FJLPDJOIEAI);
	}

	public List<PBABGDFGAPJ> CEJGGNLIELC(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		RepeatedField<ulong> repeatedField = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).DHANAGEHHOM.LMKMLHHMKJL;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint kOKKEMABOMA = 0u;
			if (repeatedField[i] != 0L && JIMMPCFMKIA.ContainsKey(repeatedField[i]))
			{
				kOKKEMABOMA = JIMMPCFMKIA.get_Item(repeatedField[i]).KOKKEMABOMA;
			}
			list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, kOKKEMABOMA, repeatedField[i], 0uL));
		}
		if (list.Count <= 0)
		{
			list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, 0u, 0uL, 0uL));
		}
		return list;
	}

	public bool JKKCCLKKBHO(uint GLMHFKJLMDP)
	{
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP);
		return Singleton<MGBNOPPFPEK>.Instance.DMHEKKHNCIP(dataById.BICGOLDEOPG)?.ANCLLGMIGPE ?? false;
	}

	public bool MMEHOBGBHEF(uint GLMHFKJLMDP, long DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.MMEHOBGBHEF(DONIJOKCEHD) ?? false;
	}

	public PBABGDFGAPJ HDMNIKBALDO(ulong FJLPDJOIEAI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7.011866E-07f;
		/*Error near IL_0007: Invalid branch target*/;
	}

	public List<uint> JADHMHFDPGL(uint GLMHFKJLMDP)
	{
		if (DPGEIAKGKEN.TryGetValue(GLMHFKJLMDP, out var value))
		{
			return value;
		}
		List<int> list = new List<int> { 34, 35 };
		int num = 0;
		value = new List<uint>(new uint[list.Count]);
		foreach (uint item in MFLPKCCLKMF)
		{
			if (!BJDADCIAGOI(item, GLMHFKJLMDP))
			{
				continue;
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item);
			if (string.IsNullOrEmpty(dataById?.JEBLGNEJBOK))
			{
				continue;
			}
			string[] array = dataById.JEBLGNEJBOK.Split(',');
			if (array.Length == 0 || array[0] == "")
			{
				continue;
			}
			EBGLLDNOAOO dataById2 = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(int.Parse(array[0]));
			if (dataById2 == null)
			{
				continue;
			}
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = list.get_Item(i);
				if (dataById2.NLCEOGLCJCH == num2)
				{
					if (value.get_Item(i) != 0)
					{
						LoggerHelper.Error($"重复添加共键: ii:[{i}] former:[{value.get_Item(i)}] currnet:[{item}]");
						continue;
					}
					value.set_Item(i, item);
					num++;
				}
			}
			if (num >= list.Count)
			{
				break;
			}
		}
		DPGEIAKGKEN.set_Item(GLMHFKJLMDP, value);
		return value;
	}

	public bool HNGKDAPPMPG(uint LHGKAOAFCJL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		return dataById.OONPJKNBDIN == 2;
	}

	public void JKIAJKPGEMM(ulong FJLPDJOIEAI)
	{
		string mDODOCLDJJO = "PublicTalentKeyUnread{0}";
		if (PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO, 0, FJLPDJOIEAI) == 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, 1, FJLPDJOIEAI);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public bool LMBDKOPPAJE(uint LHGKAOAFCJL)
	{
		if (!KDCDMMDJDBH(LHGKAOAFCJL))
		{
			return false;
		}
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById == null)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = dataById.KOPEKKOAHAD;
		uint gLMHFKJLMDP = ((repeatedField.Count > 0) ? repeatedField[0] : 0u);
		uint num = ENLAACBENCG(gLMHFKJLMDP, 0L);
		uint num2 = PMEOIOFIBKD(LHGKAOAFCJL);
		if (num >= num2)
		{
			return false;
		}
		if (num == 0)
		{
			uint num3 = ENAENGCPDAH(gLMHFKJLMDP);
			if (num3 == 0)
			{
				return false;
			}
			switch ((ECFNDFJPPAE.MCFJMODMDHJ)IIBFPBKIGIH(gLMHFKJLMDP, num3))
			{
			case ECFNDFJPPAE.MCFJMODMDHJ.Lock:
			case ECFNDFJPPAE.MCFJMODMDHJ.PrevConditionLock:
				return false;
			case ECFNDFJPPAE.MCFJMODMDHJ.Unauthorized:
				return GBCILAAILFE(LHGKAOAFCJL, 1u);
			default:
				return true;
			}
		}
		uint nCPBCEHJJOA = num + 1;
		foreach (KeyValuePair<uint, uint> item in ODEMGLHIONO(LHGKAOAFCJL, nCPBCEHJJOA))
		{
			uint key = item.Key;
			uint value = item.Value;
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L) < value)
			{
				return false;
			}
		}
		return true;
	}

	public bool GHACIEHDNMB(ulong FJLPDJOIEAI)
	{
		PBABGDFGAPJ pBABGDFGAPJ = HDMNIKBALDO(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		if (!LEDINLBANEB(FJLPDJOIEAI))
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(pBABGDFGAPJ.KOKKEMABOMA);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		uint iFMLAMPPHOI = (uint)oIJFLKHENML.LLHOLOLDGHL;
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in pBABGDFGAPJ.KFPPJIJGNHI)
		{
			if (item.JJDBINEHHEK < NAKFFPPMLNA(iFMLAMPPHOI))
			{
				return false;
			}
		}
		uint num = CEKHPEDKAAK(iFMLAMPPHOI);
		if (pBABGDFGAPJ.KFPPJIJGNHI.Count < num)
		{
			return false;
		}
		return true;
	}

	public uint CEKHPEDKAAK(uint IFMLAMPPHOI)
	{
		return LKPKEOCIFAI.BHODANCMMFG.GetDataById(IFMLAMPPHOI)?.LMNELBIOPMA ?? 0;
	}

	private bool MCKALCAEJPC()
	{
		foreach (OFANEEEBAND item in LKPKEOCIFAI.PPCDBNFINAM.GetList())
		{
			if (item.BJHIGAPDGBP == 7 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item.AKJFLNJEBCF))
			{
				return true;
			}
		}
		return false;
	}

	public PBABGDFGAPJ GLEKINMFAAA(ulong HMGLJLNFOOC)
	{
		return CEOCDAPKNGM(HMGLJLNFOOC);
	}

	public bool NOPLLGLDGGM(ulong FJLPDJOIEAI)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("PublicTalentKeyUnread{0}", FJLPDJOIEAI) == 0)
		{
			return true;
		}
		return false;
	}

	public bool MDLPLDJJBKD(uint GLMHFKJLMDP, uint DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.MDLPLDJJBKD(DONIJOKCEHD) ?? false;
	}

	public unsafe List<PBABGDFGAPJ> POFAKEJPDJN(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		int num = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).KHPNDKKKENF.NLICOIEBJDC;
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(jIMMPCFMKIum.Value.KOKKEMABOMA);
			if (dataById != null && (dataById.KFOBIHMEGCI == 0 || dataById.KFOBIHMEGCI == num) && dataById.KJIHEGPIOPH == 4)
			{
				list.Add(jIMMPCFMKIum.Value);
			}
		}
		list.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/>> 6)
			{
				if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0009: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_003e: Stack underflow*/ = /*Error near IL_003e: Stack underflow*/;
			/*Error near IL_003e: Unknown opcode: 0xCB*/;
		});
		return list;
	}

	public void GKNLKPLHINO(ulong FJLPDJOIEAI)
	{
		if (!JIMMPCFMKIA.Remove(FJLPDJOIEAI))
		{
			LoggerHelper.Error($"共享背包里没有uid: {FJLPDJOIEAI}的道具!");
		}
	}

	public ulong BEMOKHJJBCB(uint EGKGCKCLHHJ)
	{
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			if (jIMMPCFMKIum.Value.KOKKEMABOMA == EGKGCKCLHHJ)
			{
				return jIMMPCFMKIum.Key;
			}
		}
		return 0uL;
	}

	public IList<uint> HADAMGIPHKM(uint GLMHFKJLMDP)
	{
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		return LKPKEOCIFAI.BFNMCHEFMLB.GetDataById(dataById.JIMCJLJGFLK).BJHIGAPDGBP;
	}

	public int OIFJJABNAKM(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return 0;
		}
		List<PBABGDFGAPJ> list = ECKJJADAGKG(GLMHFKJLMDP);
		int num = 0;
		foreach (PBABGDFGAPJ item in list)
		{
			if (item.EINHMLNLKGM == 0)
			{
				num++;
			}
		}
		return num;
	}

	public DGKGGJCCNMH KGNNIJPIBCB(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return null;
		}
		return FBJHLPHOCBO(eOICOPLMKAL.DHANAGEHHOM).Item2;
	}

	public static bool BJDADCIAGOI(uint LHGKAOAFCJL, uint GLMHFKJLMDP)
	{
		uint num = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById == null)
		{
			return false;
		}
		return dataById.HCMNDPOFEKL == num;
	}

	public int CHNAHKIMGIF(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return 0;
		}
		MFAJNCPJHKD mFAJNCPJHKD = MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM);
		if (mFAJNCPJHKD == null)
		{
			return 0;
		}
		CNPLFHOAIIK.Clear();
		mFAJNCPJHKD.CHNAHKIMGIF(ref CNPLFHOAIIK);
		int count = CNPLFHOAIIK.Count;
		CNPLFHOAIIK.Clear();
		return count;
	}

	public bool KDKIFMILIOP(uint GLMHFKJLMDP, uint DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.KDKIFMILIOP(DONIJOKCEHD) ?? false;
	}

	public double MIAFJDDFDHM(EOICOPLMKAL HFFBNOLPGEK)
	{
		double num = 0.0;
		if (HFFBNOLPGEK?.DHANAGEHHOM?.IPBAKPFEIOL != null)
		{
			RepeatedField<uint> repeatedField = HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num2 = repeatedField[i];
				if (num2 != 0)
				{
					num += (double)(LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num2)?.JOBCFNKCIEJ ?? 0);
				}
			}
		}
		if (HFFBNOLPGEK?.DHANAGEHHOM?.FIBMEDLEBAH != null)
		{
			RepeatedField<uint> repeatedField2 = HFFBNOLPGEK.DHANAGEHHOM.FIBMEDLEBAH;
			for (int j = 0; j < repeatedField2.Count; j++)
			{
				uint num3 = repeatedField2[j];
				if (num3 != 0)
				{
					NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num3);
					if (dataById != null && dataById.KJIHEGPIOPH != 4)
					{
						num += (double)dataById.JOBCFNKCIEJ;
					}
				}
			}
		}
		if (HFFBNOLPGEK?.DHANAGEHHOM?.FMJKKLNJBLA != null)
		{
			RepeatedField<uint> repeatedField3 = HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA;
			for (int k = 0; k < repeatedField3.Count; k++)
			{
				uint num4 = repeatedField3[k];
				if (num4 != 0)
				{
					uint num5 = ENLAACBENCG((uint)HFFBNOLPGEK.CMJCEJMNODO, 0L);
					num = ((num5 <= 1) ? (num + (double)(LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num4)?.JOBCFNKCIEJ ?? 0)) : (num + (double)(KJAPCBIJKHP(num4, num5)?.JOBCFNKCIEJ ?? 0)));
				}
			}
		}
		if (HFFBNOLPGEK?.DHANAGEHHOM?.NEBNEDNGIJN != null)
		{
			foreach (uint item in HFFBNOLPGEK.DHANAGEHHOM.NEBNEDNGIJN)
			{
				if (item != 0)
				{
					num += (double)(LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item)?.JOBCFNKCIEJ ?? 0);
				}
			}
		}
		return num;
	}

	private bool NKCFIPKEEHC(uint GLMHFKJLMDP)
	{
		if (!NMGCAIIFMMD(GLMHFKJLMDP) && !CDAEMMFEBGK(GLMHFKJLMDP))
		{
			return BLGEEOAHLAB(GLMHFKJLMDP);
		}
		return true;
	}

	public bool NMHCDCIANIJ(uint LHGKAOAFCJL)
	{
		return GACBBHLDGCK.Contains(LHGKAOAFCJL);
	}

	private void EEAEFDDBALN(KBEDFHHECAE IHIJNGMLPPK)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IHIJNGMLPPK.OMPKIALFHKL);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.DHANAGEHHOM.LPFHIBEHGEA = IHIJNGMLPPK.CBLHHMLLKCE;
			eOICOPLMKAL.JAPFGJIMLEF();
			eOICOPLMKAL.JBJDOJKKFHL();
		}
	}

	public ECFNDFJPPAE PICNKOGKPLE(CEAEFDODDFO AHIMLLJCLLP, long DONIJOKCEHD)
	{
		if (AHIMLLJCLLP == null)
		{
			return default;
		}
		return MKABEHJONLN(AHIMLLJCLLP).GNGLOGNENCG(DONIJOKCEHD);
	}

	private PPJDCJHNIHH DMEOEAOANFE(CEAEFDODDFO AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP == null)
		{
			return null;
		}
		PPJDCJHNIHH pPJDCJHNIHH = new PPJDCJHNIHH();
		MFAJNCPJHKD mFAJNCPJHKD = MKABEHJONLN(AHIMLLJCLLP);
		CNPLFHOAIIK.Clear();
		mFAJNCPJHKD.JMOPALKOAPG(ref CNPLFHOAIIK);
		foreach (ECFNDFJPPAE item in CNPLFHOAIIK)
		{
			JANPHCABLFB jANPHCABLFB = IICGPKODGJF(item.NIGNAOPNOIE, item.CBLHHMLLKCE);
			if (jANPHCABLFB != null && !AHIMLLJCLLP.IPBAKPFEIOL.Contains(jANPHCABLFB.HFECNFHCGGM))
			{
				pPJDCJHNIHH.GKAKGENMOGH(jANPHCABLFB.HFECNFHCGGM);
			}
		}
		CNPLFHOAIIK.Clear();
		return pPJDCJHNIHH;
	}

	public void IADFFFCLAFA(uint GLMHFKJLMDP, uint CBJNDIILHBB, uint CMIJCFHPPEM, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		BKAJMMJGGHO bKAJMMJGGHO = new BKAJMMJGGHO();
		bKAJMMJGGHO.OMPKIALFHKL = GLMHFKJLMDP;
		bKAJMMJGGHO.DMNFLGOJGPC = CBJNDIILHBB;
		bKAJMMJGGHO.KMNECCICJEC = CMIJCFHPPEM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKAJMMJGGHO, LBMGENDDBAI);
	}

	public void PNMKDIGKHEO(uint GLMHFKJLMDP, uint KOKKEMABOMA)
	{
		string mDODOCLDJJO = "PrivateTalentKeyUnread{0}{1}";
		if (PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO, 0, GLMHFKJLMDP, KOKKEMABOMA) == 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, 1, GLMHFKJLMDP, KOKKEMABOMA);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public bool PGIGFFLELKN(uint EGKGCKCLHHJ)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<JANPHCABLFB> CEIJBNIOFIH(CEAEFDODDFO AHIMLLJCLLP)
	{
		List<JANPHCABLFB> result = new List<JANPHCABLFB>();
		LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(AHIMLLJCLLP.BJHIGAPDGBP);
		return result;
	}

	public bool JAMOMGFNONO(uint LHGKAOAFCJL)
	{
		if (BHGAAELCDKD(LHGKAOAFCJL))
		{
			return true;
		}
		if (NMHCDCIANIJ(LHGKAOAFCJL))
		{
			return true;
		}
		return false;
	}

	public void CGIFHMCBNBP(OEIGPAMPCLF IHIJNGMLPPK)
	{
		PBABGDFGAPJ hPMIPLAPNCA = FFGNEILPBCG(IHIJNGMLPPK.BJHIGAPDGBP, IHIJNGMLPPK.ACBFBOKJLEB);
		JDKNHMEFJGH(IHIJNGMLPPK.ACBFBOKJLEB, hPMIPLAPNCA);
		FGFENLALLEK.set_Item(IHIJNGMLPPK.ACBFBOKJLEB, IHIJNGMLPPK.BJHIGAPDGBP);
		Singleton<MessageSystemEx>.Instance.SendMessage(38003u, null, new List<ulong> { IHIJNGMLPPK.BJHIGAPDGBP, IHIJNGMLPPK.ACBFBOKJLEB });
	}

	public uint HCEGCNDCCKC(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP)?.AFAHJOMKMIK ?? 0;
	}

	public void KCMHOKAIIHA(CEAEFDODDFO AHIMLLJCLLP, List<uint> FBALCCPOKGO)
	{
		MKABEHJONLN(AHIMLLJCLLP).LOOLMMHNCEI(FBALCCPOKGO);
	}

	public GICAIAAJKCK GGGMNNHIHHA(uint IHCHOJFOAAJ)
	{
		GICAIAAJKCK result = null;
		uint num = PJCOHIPKNNH(IHCHOJFOAAJ);
		if (num != 0)
		{
			result = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(num);
		}
		return result;
	}

	public List<ulong> HBMKCOHEKJI(ulong DHOLBPDKLMG)
	{
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, ulong> item in FGFENLALLEK)
		{
			if (item.Value == DHOLBPDKLMG)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public Dictionary<uint, uint> MOIJFHENFAI(uint NLNIODAMACF, uint BEOCHHNCGCI, uint NCPBCEHJJOA)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		DOGNJHDGKKA dataById = LKPKEOCIFAI.JINPMAJNEJA.GetDataById(NLNIODAMACF);
		if (dataById == null)
		{
			return dictionary;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			LKFJEDAGBEJ dataById2 = LKPKEOCIFAI.AHGBAOHHEPO.GetDataById(item);
			if (BEOCHHNCGCI >= dataById2.JJDBINEHHEK || dataById2.JJDBINEHHEK > NCPBCEHJJOA || MFOJJCADFLK.FNGCCMMKDEK(dataById2.HJIEKEMOAPE))
			{
				continue;
			}
			string[] array = dataById2.HJIEKEMOAPE.Split(';');
			if (array.Length == 0)
			{
				continue;
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (MFOJJCADFLK.FNGCCMMKDEK(text))
				{
					continue;
				}
				string[] array3 = text.Split(',');
				if (array3.Length == 0)
				{
					continue;
				}
				string[] array4 = array3;
				foreach (string text2 in array4)
				{
					if (MFOJJCADFLK.FNGCCMMKDEK(text2))
					{
						continue;
					}
					string[] array5 = text2.Split(':');
					if (array5.Length == 0)
					{
						continue;
					}
					uint num = uint.Parse(array5[0]);
					uint num2 = uint.Parse(array5[1]);
					if (num != 0)
					{
						if (!dictionary.ContainsKey(num))
						{
							dictionary.Add(num, 0u);
						}
						dictionary.get_Item(num) += num2;
					}
				}
			}
		}
		return dictionary;
	}

	public bool KFHOHBLCJPO(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		foreach (PBABGDFGAPJ item in POFAKEJPDJN(GLMHFKJLMDP))
		{
			if (PPCKFNAFBEL(item.HMGLJLNFOOC))
			{
				return true;
			}
		}
		return false;
	}

	private void FHFJBGNJFFL(JCDGPBDDLFJ DJNOAOOCGAG)
	{
		JIMMPCFMKIA.Remove(DJNOAOOCGAG.BJHIGAPDGBP);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public DGKGGJCCNMH BNDPIFDNJPC(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return null;
		}
		return FBJHLPHOCBO(eOICOPLMKAL.DHANAGEHHOM).Item1;
	}

	private PPJDCJHNIHH MMFEEEPCJBA(CEAEFDODDFO AHIMLLJCLLP)
	{
		if (AHIMLLJCLLP == null)
		{
			return null;
		}
		PPJDCJHNIHH pPJDCJHNIHH = new PPJDCJHNIHH();
		MFAJNCPJHKD mFAJNCPJHKD = MKABEHJONLN(AHIMLLJCLLP);
		GDHJMLFIFEB.Clear();
		mFAJNCPJHKD.HHNNDCGCNOH(ref GDHJMLFIFEB);
		foreach (ECFNDFJPPAE item in GDHJMLFIFEB)
		{
			JANPHCABLFB jANPHCABLFB = IICGPKODGJF(item.NIGNAOPNOIE, item.CBLHHMLLKCE);
			if (jANPHCABLFB != null && !AHIMLLJCLLP.FMJKKLNJBLA.Contains(jANPHCABLFB.HFECNFHCGGM))
			{
				pPJDCJHNIHH.GKAKGENMOGH(jANPHCABLFB.HFECNFHCGGM);
			}
		}
		GDHJMLFIFEB.Clear();
		return pPJDCJHNIHH;
	}

	private void JBPJEOMCENN(IList<EOICOPLMKAL> CCIHMFCHFHP)
	{
		foreach (EOICOPLMKAL item in CCIHMFCHFHP)
		{
			FOHKLKJCGDF(item.DHANAGEHHOM);
		}
	}

	private void KOFPDFPAOML(CEAEFDODDFO AHIMLLJCLLP, long DONIJOKCEHD)
	{
		PMFAAENLFLP(AHIMLLJCLLP, DONIJOKCEHD);
	}

	public bool ICBMKMIKNAN(uint GLMHFKJLMDP, uint KOKKEMABOMA)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) == null)
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("SPTalentKeyUnread{0}{1}", GLMHFKJLMDP, KOKKEMABOMA) == 0)
		{
			return true;
		}
		return false;
	}

	private void KHHDKGILLBP(ABDDLFEOJJG IHIJNGMLPPK)
	{
		PBABGDFGAPJ pBABGDFGAPJ = CEOCDAPKNGM(IHIJNGMLPPK.BJHIGAPDGBP);
		if (pBABGDFGAPJ == null)
		{
			return;
		}
		PBABGDFGAPJ.NMPBCCNLKED(IHIJNGMLPPK.MGCIMBFOPEC, pBABGDFGAPJ.KFPPJIJGNHI, pBABGDFGAPJ.ABJOPOGLIHG);
		pBABGDFGAPJ.JPIENCCLBOI(IHIJNGMLPPK.MGCIMBFOPEC);
		if (pBABGDFGAPJ.EINHMLNLKGM != 0)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(pBABGDFGAPJ.EINHMLNLKGM);
			if (eOICOPLMKAL != null)
			{
				eOICOPLMKAL.JAPFGJIMLEF();
				eOICOPLMKAL.JBJDOJKKFHL();
			}
		}
	}

	public void JHBNNFFNLNF(uint GLMHFKJLMDP, uint ILBDGKBBHDO, List<uint> FLMNAEFGKGJ)
	{
		if (ILBDGKBBHDO == 0)
		{
			foreach (uint item in LKPKEOCIFAI.PKBCBDHAMFB.GetDataById(GLMHFKJLMDP).BJHIGAPDGBP)
			{
				GIIMHGCGMOP dataById = LKPKEOCIFAI.NHMLDFICNGG.GetDataById(item);
				if (dataById.EMCJAECHMIJ == 2 && dataById.CJPONMMDNBO != 0)
				{
					ILBDGKBBHDO = dataById.BJHIGAPDGBP;
				}
			}
		}
		Singleton<AccountNetCmdHandler>.Instance.LLBOBMOOPNH(GLMHFKJLMDP, ILBDGKBBHDO);
		BOODCPMNPBJ[GLMHFKJLMDP] = ILBDGKBBHDO;
		IDHEOCMFLMN = FLMNAEFGKGJ;
	}

	public List<uint> FMFNMIKAOID(uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.EMLNAANJFNA.Count; i++)
		{
			uint num = (uint)dataById.EMLNAANJFNA[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.SquadTalent))
			{
				list.Add(num);
			}
		}
		return list;
	}

	public bool CDAEMMFEBGK(uint GLMHFKJLMDP)
	{
		if (DENGHFNGOPB(GLMHFKJLMDP))
		{
			return !Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).ONEEIDFCMPI;
		}
		return false;
	}

	public FDNCKJIPEBA KJAPCBIJKHP(uint LHGKAOAFCJL, uint JJDBINEHHEK)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HCBLIEJJDLD.GetDataById(LHGKAOAFCJL).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			FDNCKJIPEBA dataById = LKPKEOCIFAI.OPEOJLNNACI.GetDataById(repeatedField[i]);
			if (dataById.JJDBINEHHEK + 1 == JJDBINEHHEK)
			{
				return dataById;
			}
		}
		return null;
	}

	public bool KNGNKOBDJAK(uint GLMHFKJLMDP, uint EGKGCKCLHHJ)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(EGKGCKCLHHJ);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.KJIHEGPIOPH == 4 && BJDADCIAGOI(EGKGCKCLHHJ, GLMHFKJLMDP))
		{
			return true;
		}
		if (IFMHAAACHCJ(GLMHFKJLMDP) == 0)
		{
			return false;
		}
		GIIMHGCGMOP dataById2 = LKPKEOCIFAI.NHMLDFICNGG.GetDataById(IFMHAAACHCJ(GLMHFKJLMDP));
		if (dataById2 == null)
		{
			return false;
		}
		IDHEOCMFLMN = dataById2.HFECNFHCGGM.ToList();
		if (IDHEOCMFLMN.Count == 0)
		{
			return false;
		}
		return IDHEOCMFLMN.Contains(EGKGCKCLHHJ);
	}

	private void LFIFCNGABON(BPDMDDCDCFE FJIJPJEHALB)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FJIJPJEHALB.OMPKIALFHKL);
		PPJDCJHNIHH pPJDCJHNIHH = MBJDAAGONPL(eOICOPLMKAL.DHANAGEHHOM);
		foreach (uint item in eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL)
		{
			if (item != 0 && !pPJDCJHNIHH.IFJABGMAMOB(item))
			{
				pPJDCJHNIHH.GKAKGENMOGH(item);
			}
		}
		for (int i = 0; i < FJIJPJEHALB.AIFPEMCBDCI.Count; i++)
		{
			uint num = FJIJPJEHALB.AIFPEMCBDCI[i];
			if (num != 0 && pPJDCJHNIHH.IFJABGMAMOB(num))
			{
				pPJDCJHNIHH.PDNFCHDDDBL(num);
			}
			eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL[i] = num;
		}
		PPJDCJHNIHH pPJDCJHNIHH2 = GFANLHGPIOO(eOICOPLMKAL.DHANAGEHHOM);
		foreach (uint item2 in eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA)
		{
			if (item2 != 0 && !pPJDCJHNIHH2.IFJABGMAMOB(item2))
			{
				pPJDCJHNIHH2.GKAKGENMOGH(item2);
			}
		}
		for (int j = 0; j < FJIJPJEHALB.PFNFBOIJGNN.Count; j++)
		{
			uint num2 = FJIJPJEHALB.PFNFBOIJGNN[j];
			if (num2 != 0 && pPJDCJHNIHH2.IFJABGMAMOB(num2))
			{
				pPJDCJHNIHH2.PDNFCHDDDBL(num2);
			}
			if (eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.Count < j + 1)
			{
				eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.Add(num2);
			}
			else
			{
				eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA[j] = num2;
			}
		}
		eOICOPLMKAL.JAPFGJIMLEF();
		eOICOPLMKAL.JBJDOJKKFHL();
		Singleton<MessageSystemEx>.Instance.SendMessage(39000u, FJIJPJEHALB);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public bool OCPCPAPOHFG(ulong FJLPDJOIEAI)
	{
		return HDMNIKBALDO(FJLPDJOIEAI)?.INKLLJLDMCA ?? false;
	}

	public PPJDCJHNIHH MBJDAAGONPL(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return null;
		}
		return MBJDAAGONPL(eOICOPLMKAL.DHANAGEHHOM);
	}

	public PBABGDFGAPJ CEOCDAPKNGM(ulong HMGLJLNFOOC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7.011866E-07f;
		/*Error near IL_0007: Invalid branch target*/;
	}

	public void ABBHJHLCBJI(uint EGKGCKCLHHJ, long DONIJOKCEHD, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		BPJMBHFBBNP dKMPBDOFJNA = new BPJMBHFBBNP
		{
			FFEKGHBPMJC = EGKGCKCLHHJ,
			NIGNAOPNOIE = (ulong)DONIJOKCEHD
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
	}

	public uint LOLJLANAIAB(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.GMEPNCFOAKD ?? 0;
	}

	public int KNADFCAEGDD(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe List<PBABGDFGAPJ> PIGNCDBJNBB(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		IReadOnlyCollection<uint> readOnlyCollection = eOICOPLMKAL.PCAKOLLKIBN();
		RepeatedField<uint> repeatedField = eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA;
		if (readOnlyCollection != null)
		{
			foreach (uint item in readOnlyCollection)
			{
				list.Add(new PBABGDFGAPJ(0u, item, 0uL, 0uL));
			}
		}
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i] != 0)
				{
					list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, repeatedField[i], 0uL, 0uL));
				}
			}
		}
		list.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			//IL_003c: Invalid comparison between Unknown and I4
			//IL_003f: Invalid comparison between Unknown and Obj
			//IL_0048: Invalid comparison between Unknown and Obj
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Invalid comparison between Unknown and F4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if ((long)/*Error near IL_0004: Stack underflow*/ <= 5L)
			{
				if (/*Error near IL_003a: Stack underflow*/ <= /*Error near IL_003a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003e: Stack underflow*/ <= 38)
				{
					/*Error: Invalid branch target*/;
				}
				OIJFLKHENML oIJFLKHENML = default;
				if ((object)/*Error near IL_0044: Stack underflow*/ == oIJFLKHENML)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ < /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0047: Stack underflow*/ = /*Error near IL_0047: Stack underflow*/;
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_004d: Stack underflow*/) > Unsafe.As<OIJFLKHENML, UIntPtr>(ref oIJFLKHENML))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004f: Stack underflow*/ <= /*Error near IL_004f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0054: Stack underflow*/ < /*Error near IL_0054: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ > /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005b: Stack underflow*/ == /*Error near IL_005b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_005f: Stack underflow*/ <= (float)(/*Error near IL_005c: Stack underflow*/ / /*Error near IL_005c: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0064: Stack underflow*/ >= /*Error near IL_0064: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0065: Stack underflow*/ <= /*Error near IL_0065: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
			{
				_ = /*Error near IL_000c: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
				/*Error near IL_000c: Unknown opcode: 0x24*/;
			}
			if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0042: Invalid branch target*/;
		});
		return list;
	}

	public uint IIKKJHLJJKB(CEAEFDODDFO AHIMLLJCLLP, long DONIJOKCEHD)
	{
		if (AHIMLLJCLLP == null)
		{
			return 0u;
		}
		if (OHBNONBGLIB(AHIMLLJCLLP, DONIJOKCEHD))
		{
			return 1u;
		}
		return 0u;
	}

	public uint PMEOIOFIBKD(uint LHGKAOAFCJL)
	{
		if (LEGFIJMAMCP(LHGKAOAFCJL))
		{
			NCPGKEIOPNM dataById = LKPKEOCIFAI.HCBLIEJJDLD.GetDataById(LHGKAOAFCJL, ignoreEmpty: true);
			if (dataById != null)
			{
				List<FDNCKJIPEBA> list = new List<FDNCKJIPEBA>();
				foreach (uint item in dataById.BJHIGAPDGBP)
				{
					FDNCKJIPEBA dataById2 = LKPKEOCIFAI.OPEOJLNNACI.GetDataById(item);
					if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.SpTalentKey))
					{
						list.Add(dataById2);
					}
				}
				uint num = 0u;
				list.Sort((FDNCKJIPEBA a, FDNCKJIPEBA b) => a.JJDBINEHHEK.CompareTo(b.JJDBINEHHEK));
				using (List<FDNCKJIPEBA>.Enumerator enumerator2 = list.GetEnumerator())
				{
					while (enumerator2.MoveNext() && enumerator2.Current.JJDBINEHHEK <= num + 1)
					{
						num++;
					}
				}
				return num + 1;
			}
		}
		return 0u;
	}

	public Sprite CAANCDOBAJO(uint IHCHOJFOAAJ)
	{
		uint num = PJCOHIPKNNH(IHCHOJFOAAJ);
		string text = ((num == 0) ? "Icon_ChrTalent_0" : LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(num).HJANMMINPGN);
		if (text == "")
		{
			return null;
		}
		return APCFNMEIDEM.CAANCDOBAJO(text);
	}

	public void GNNEJAMMAMN(ulong FJLPDJOIEAI, bool OLNJLCGMCGL, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		PMBENFCAOJA dKMPBDOFJNA = new PMBENFCAOJA
		{
			AILLJFKNAEJ = { FJLPDJOIEAI },
			AEKKIFDNCHB = OLNJLCGMCGL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
	}

	public bool DKFPJLOCKPK(uint PICIEMLFGEL)
	{
		return false;
	}

	private void JDKNHMEFJGH(ulong FJLPDJOIEAI, PBABGDFGAPJ HPMIPLAPNCA, bool DOHJJJMBJDA = false)
	{
		JIMMPCFMKIA.set_Item(FJLPDJOIEAI, HPMIPLAPNCA);
	}

	public bool LEDINLBANEB(ulong FJLPDJOIEAI)
	{
		PBABGDFGAPJ pBABGDFGAPJ = HDMNIKBALDO(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		return pBABGDFGAPJ.GBPEAPADEMG?.DKMJDJAMJNN == 1;
	}

	public bool ABOHPALDHKG(ulong FJLPDJOIEAI)
	{
		if (!DGNFHLBIGKF())
		{
			return false;
		}
		PBABGDFGAPJ pBABGDFGAPJ = CEOCDAPKNGM(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		if (EEBALJBFGDE(FJLPDJOIEAI))
		{
			return false;
		}
		return BKIILNNLLPD(pBABGDFGAPJ.KOKKEMABOMA);
	}

	private void IDBKKGFGNPL(EMEFCJJMCAL IHIJNGMLPPK)
	{
		GACBBHLDGCK.Clear();
		RepeatedField<uint> repeatedField = IHIJNGMLPPK.CKFFBGOHEDF?.CPMMANCCAEB;
		if (repeatedField == null)
		{
			return;
		}
		foreach (uint item in repeatedField)
		{
			GACBBHLDGCK.Add(item);
		}
	}

	public void LLIPAGCKIOI(ulong FJLPDJOIEAI, MIKNPJBKPHM GBIDLLLDJGL, List<CGLLDNJOFFG> EFEMECHHBMC, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		ulong iMBDBDFDNLH = MNLFDJMFJMN(EFEMECHHBMC);
		FLKDJLLDOAM dKMPBDOFJNA = new FLKDJLLDOAM
		{
			BJHIGAPDGBP = FJLPDJOIEAI,
			NLCEOGLCJCH = GBIDLLLDJGL,
			MGCIMBFOPEC = iMBDBDFDNLH
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
	}

	public bool GDCOGOHLLII(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.GDCOGOHLLII() ?? false;
	}

	public bool MECCAHBAOAK(ulong FJLPDJOIEAI)
	{
		PBABGDFGAPJ pBABGDFGAPJ = HDMNIKBALDO(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		NDODIDCKCDK nDODIDCKCDK = pBABGDFGAPJ.GBPEAPADEMG;
		if (nDODIDCKCDK == null || nDODIDCKCDK.KJIHEGPIOPH != 4)
		{
			return false;
		}
		if (pBABGDFGAPJ.EINHMLNLKGM == 0)
		{
			return false;
		}
		foreach (ulong item in Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(pBABGDFGAPJ.EINHMLNLKGM).DHANAGEHHOM.LMKMLHHMKJL)
		{
			if (FJLPDJOIEAI == item)
			{
				return true;
			}
		}
		return false;
	}

	public uint IIKKJHLJJKB(uint GLMHFKJLMDP, long DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return 0u;
		}
		if (eOICOPLMKAL.DHANAGEHHOM == null)
		{
			LoggerHelper.Error("gunCmdData.mGun is null!");
			return 0u;
		}
		if (OHBNONBGLIB(eOICOPLMKAL, DONIJOKCEHD))
		{
			return 1u;
		}
		return 0u;
	}

	public void OJOPMKHOMGL(uint GLMHFKJLMDP, bool POAAELKFHKN)
	{
		if (NKCFIPKEEHC(GLMHFKJLMDP))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("EnteredTalentPanel{0}", POAAELKFHKN ? 1 : 0, GLMHFKJLMDP);
		}
	}

	private bool CLJPFOPGFAE(ulong EGKGCKCLHHJ, GICAIAAJKCK DPCGKHFMKID)
	{
		if (DPCGKHFMKID == null)
		{
			LoggerHelper.Error("data is null!!");
			return false;
		}
		switch (DPCGKHFMKID.FEFPCADDDLG)
		{
		case 0u:
			return true;
		case 1u:
			foreach (ulong item in DPCGKHFMKID.DHHMCAOGLEP)
			{
				if (IIKKJHLJJKB((uint)EGKGCKCLHHJ, (uint)item) >= 1)
				{
					return true;
				}
			}
			return false;
		case 2u:
			foreach (ulong item2 in DPCGKHFMKID.DHHMCAOGLEP)
			{
				LKPKEOCIFAI.MACLPPJGCGI.GetDataById((long)item2);
				if (IIKKJHLJJKB((uint)EGKGCKCLHHJ, (uint)item2) < 1)
				{
					return false;
				}
			}
			return true;
		default:
			LoggerHelper.Error("未知类型!!!");
			return false;
		}
	}

	public bool ALHONOGEKPO(uint GLMHFKJLMDP)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("EnteredTalentPanel{0}", 0, GLMHFKJLMDP) == 1;
	}

	public bool OHBNONBGLIB(EOICOPLMKAL ADDLLOOGOEO, long DONIJOKCEHD)
	{
		if (ADDLLOOGOEO == null)
		{
			return false;
		}
		if (ADDLLOOGOEO.DHANAGEHHOM == null)
		{
			return false;
		}
		return OHBNONBGLIB(ADDLLOOGOEO.DHANAGEHHOM, DONIJOKCEHD);
	}

	public void IBPLMPCJICB(uint GLMHFKJLMDP, uint LIIAEDJDEMG, ulong NOOHHPFHGDC, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		BADGEIPJGPA bADGEIPJGPA = new BADGEIPJGPA();
		bADGEIPJGPA.OMPKIALFHKL = GLMHFKJLMDP;
		bADGEIPJGPA.DMNFLGOJGPC = LIIAEDJDEMG;
		bADGEIPJGPA.KGECKFIDGOJ = NOOHHPFHGDC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bADGEIPJGPA, LBMGENDDBAI);
	}

	public ECFNDFJPPAE.CBGHDAKDNPF HEFAIKCBOOH(uint GLMHFKJLMDP, long DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return ECFNDFJPPAE.CBGHDAKDNPF.NormalAttribute;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM)?.EHDNNEELLOF(DONIJOKCEHD) ?? ECFNDFJPPAE.CBGHDAKDNPF.NormalAttribute;
	}

	public int HBMJNAPLJLG(ulong FJLPDJOIEAI)
	{
		return HBMKCOHEKJI(FJLPDJOIEAI).Count;
	}

	public bool BLGEEOAHLAB(uint GLMHFKJLMDP)
	{
		uint num = ENAENGCPDAH(GLMHFKJLMDP);
		if (num == 0)
		{
			return false;
		}
		uint num2 = JDDHHANJLNM(num);
		if (num2 == 0)
		{
			return false;
		}
		return LMBDKOPPAJE(num2);
	}

	public bool KDCDMMDJDBH(uint LHGKAOAFCJL)
	{
		return PMEOIOFIBKD(LHGKAOAFCJL) > 1;
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LPMCCMKHJHE>(AFKDMDMGOAJ.MsgScGunTalentLvUp, NLOPDMJENBN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BPDMDDCDCFE>(AFKDMDMGOAJ.MsgScGunPrivateTalentSkillItemBelong2, LFIFCNGABON);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AGLOFKAFKHD>(AFKDMDMGOAJ.MsgScGunPublicTalentSkillItemBelong2, AIHPIBKNMCH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CANHLCCADFL>(AFKDMDMGOAJ.MsgScGunLoveTalentSkillItemBelong, NNPDCIGBJMJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HLAFHLOABAD>(AFKDMDMGOAJ.MsgScGuns, JBPJEOMCENN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ANLECAGJKEE>(AFKDMDMGOAJ.MsgScNewPublicTalentSkillItem, IENIPPBEDNC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PFKNDHOBKBB>(AFKDMDMGOAJ.MsgScNewPublicTalentSkillItem, BAJBICHCEAK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JCDGPBDDLFJ>(AFKDMDMGOAJ.MsgScRemovePublicSkillItem, FHFJBGNJFFL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HIMALJJGHPD>(AFKDMDMGOAJ.MsgScGetGunPublicSkillItem, KABBNJOKNJK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DCKLPOEFCEL>(AFKDMDMGOAJ.MsgScGunTalnetAllUnlock, IKJDBJCPJLK);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ABDDLFEOJJG>(AFKDMDMGOAJ.MsgScPublicTalentItemLevelUp, KHHDKGILLBP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KBEDFHHECAE>(AFKDMDMGOAJ.MsgScGunSpTalentLvUp, EEAEFDDBALN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JMMDBNPGEND>(AFKDMDMGOAJ.MsgScLockGunPublicTalentItem, JEEBONOECDO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EMEFCJJMCAL>(AFKDMDMGOAJ.MsgScGetDelTalentSkillItems, IDBKKGFGNPL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OEIGPAMPCLF>(AFKDMDMGOAJ.MsgScPublicTalentSkillItemCopy, CGIFHMCBNBP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
	}

	public void JEEBONOECDO(JMMDBNPGEND IHIJNGMLPPK)
	{
		foreach (ulong item in IHIJNGMLPPK.AILLJFKNAEJ)
		{
			HDMNIKBALDO(item).INKLLJLDMCA = IHIJNGMLPPK.AEKKIFDNCHB;
			Singleton<MessageSystemEx>.Instance.SendMessage(29025u, null, item);
		}
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(IHIJNGMLPPK.AEKKIFDNCHB ? 592010 : 592011));
	}

	public bool EFIPPBEFJAE(uint GLMHFKJLMDP, uint KOKKEMABOMA)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) == null)
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("PrivateTalentKeyUnread{0}{1}", GLMHFKJLMDP, KOKKEMABOMA) == 0)
		{
			return true;
		}
		return false;
	}

	public bool EEBALJBFGDE(ulong FJLPDJOIEAI)
	{
		if (!DGNFHLBIGKF())
		{
			return false;
		}
		return FGFENLALLEK.ContainsKey(FJLPDJOIEAI);
	}

	private PBABGDFGAPJ FFGNEILPBCG(ulong DHOLBPDKLMG, ulong FBCPOGFJIEF)
	{
		PBABGDFGAPJ pBABGDFGAPJ = CEOCDAPKNGM(DHOLBPDKLMG);
		return new PBABGDFGAPJ(0u, pBABGDFGAPJ.KOKKEMABOMA, FBCPOGFJIEF, 0uL);
	}

	public Sprite DOLMHNMBLFE(uint GLMHFKJLMDP, uint GHKHAMODJHJ)
	{
		if (GHKHAMODJHJ <= 1)
		{
			return null;
		}
		GHKHAMODJHJ--;
		uint num = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP).PIHIEJGKPIK * 1000 + GHKHAMODJHJ;
		string text = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(num).HJANMMINPGN;
		if (text == "")
		{
			return null;
		}
		return APCFNMEIDEM.CAANCDOBAJO(text);
	}

	private MFAJNCPJHKD MKABEHJONLN(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return null;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM);
	}

	private void CEADMLBIACC()
	{
	}

	public bool OMGACHCEOFN(uint GLMHFKJLMDP)
	{
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return false;
		}
		switch (dataById.OIDEFMDNNDI)
		{
		case 1u:
		{
			uint num = dataById.IDFIBFNELBG;
			if (num != 0)
			{
				return Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(num);
			}
			return true;
		}
		case 2u:
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
			if (eOICOPLMKAL == null)
			{
				return false;
			}
			return eOICOPLMKAL.DHANAGEHHOM?.BBKKODBGECB ?? false;
		}
		default:
			LoggerHelper.Error($"SquadTalentGun表unlock_sheet字段中存在未定义的解锁类型：{dataById.OIDEFMDNNDI}");
			return false;
		}
	}

	public PBABGDFGAPJ NHAEHLDNCLP(ulong KOKKEMABOMA)
	{
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			if (jIMMPCFMKIum.Value.KOKKEMABOMA == KOKKEMABOMA)
			{
				return jIMMPCFMKIum.Value;
			}
		}
		return null;
	}

	public int NAGHKAHFLIA(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return 0;
		}
		List<PBABGDFGAPJ> list = PIGNCDBJNBB(GLMHFKJLMDP);
		int num = 0;
		foreach (PBABGDFGAPJ item in list)
		{
			if (item.EINHMLNLKGM == 0)
			{
				num++;
			}
		}
		return num;
	}

	private void KHAIOKIPOKJ(uint[] MMLNDKNAAEC)
	{
	}

	public bool BDDAJPJNGPP(uint GLMHFKJLMDP)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) == null)
		{
			return false;
		}
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		foreach (PBABGDFGAPJ item in PIGNCDBJNBB(GLMHFKJLMDP))
		{
			if (ICBMKMIKNAN(GLMHFKJLMDP, item.KOKKEMABOMA))
			{
				return true;
			}
		}
		return false;
	}

	public uint ABOBFNEFJHG(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById.JEBLGNEJBOK == "")
		{
			return uint.MaxValue;
		}
		string[] array = dataById.JEBLGNEJBOK.Split(',');
		if (array.Length == 0 || array[0] == "")
		{
			return uint.MaxValue;
		}
		return (uint)(((int?)LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(int.Parse(array[0]), ignoreEmpty: true)?.NLCEOGLCJCH) ?? (-1));
	}

	public List<PBABGDFGAPJ> FBGJHMAOIOL(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		RepeatedField<uint> repeatedField = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).DHANAGEHHOM.IPBAKPFEIOL;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, repeatedField[i], 0uL, 0uL));
		}
		return list;
	}

	private bool NJGKCCIMAOP(ulong EGKGCKCLHHJ, MBFMOKFIKFI AGABPEHJPNL)
	{
		if (AGABPEHJPNL == null)
		{
			LoggerHelper.Error("data is null!!!");
			return false;
		}
		if (AGABPEHJPNL.KLOAHFAOKCP != 0 && !Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(AGABPEHJPNL.KLOAHFAOKCP))
		{
			return false;
		}
		switch (1)
		{
		case 1:
			if (IIKKJHLJJKB((uint)EGKGCKCLHHJ, (uint)AGABPEHJPNL.NDOJOCLFNJM) < 1)
			{
				return false;
			}
			break;
		case 2:
			if (IIKKJHLJJKB((uint)EGKGCKCLHHJ, (uint)AGABPEHJPNL.NDOJOCLFNJM) != 1)
			{
				return false;
			}
			break;
		default:
			LoggerHelper.Error("未知类型!!!");
			return false;
		case 0:
			break;
		}
		return true;
	}

	public Dictionary<uint, uint> NHLHPFDMOEE(ulong FJLPDJOIEAI)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		PBABGDFGAPJ pBABGDFGAPJ = HDMNIKBALDO(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return dictionary;
		}
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in pBABGDFGAPJ.KFPPJIJGNHI)
		{
			dictionary.set_Item(item.IHCHOJFOAAJ, item.JJDBINEHHEK);
		}
		return dictionary;
	}

	public void HIEEPMPIBJD()
	{
		GEKBBKEDOMN.Clear();
		JIMMPCFMKIA.Clear();
		CNPLFHOAIIK.Clear();
		GDHJMLFIFEB.Clear();
		FIIDJOOIOLM.Clear();
		DPGEIAKGKEN?.Clear();
		LAFDMPMEEGP?.Clear();
		GACBBHLDGCK?.Clear();
		FGFENLALLEK.Clear();
		IFKDEGOJEAP = false;
	}

	public bool HDFFGLNCGHE(uint GLMHFKJLMDP)
	{
		if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) == null)
		{
			return false;
		}
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		foreach (PBABGDFGAPJ item in HCPMLIJNLKP(GLMHFKJLMDP))
		{
			if (EFIPPBEFJAE(GLMHFKJLMDP, item.KOKKEMABOMA))
			{
				return true;
			}
		}
		return false;
	}

	public int PDGOJGBGJKO(ulong FJLPDJOIEAI, uint KOKKEMABOMA, uint GLMHFKJLMDP)
	{
		int result = 100;
		if (GLMHFKJLMDP == 0)
		{
			return result;
		}
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return result;
		}
		JALGLMNONBI jALGLMNONBI = (JALGLMNONBI)dataById.KJIHEGPIOPH;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		int num = 1;
		if (jALGLMNONBI == JALGLMNONBI.Public || jALGLMNONBI == JALGLMNONBI.Love)
		{
			RepeatedField<ulong> repeatedField = ((jALGLMNONBI == JALGLMNONBI.Public) ? eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO : eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL);
			num = 1;
			foreach (ulong item in repeatedField)
			{
				if (item == FJLPDJOIEAI)
				{
					return num;
				}
				num++;
			}
			num = 1;
			if (jALGLMNONBI == JALGLMNONBI.Love)
			{
				foreach (ulong item2 in eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO)
				{
					if (item2 == FJLPDJOIEAI)
					{
						return num;
					}
				}
			}
		}
		else
		{
			RepeatedField<uint> repeatedField2 = ((jALGLMNONBI == JALGLMNONBI.Private) ? Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).DHANAGEHHOM.IPBAKPFEIOL : Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).DHANAGEHHOM.FMJKKLNJBLA);
			num = 1;
			foreach (uint item3 in repeatedField2)
			{
				if (item3 == KOKKEMABOMA)
				{
					return num;
				}
				num++;
			}
		}
		return result;
	}

	public uint NDNACCHCJHJ()
	{
		uint num = uint.MaxValue;
		LKPKEOCIFAI.BHODANCMMFG.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.BHODANCMMFG.Count; i++)
		{
			EEJMFIOIMPJ dataByIndex = LKPKEOCIFAI.BHODANCMMFG.GetDataByIndex(i);
			num = Math.Min(num, dataByIndex.LMNELBIOPMA);
		}
		return num;
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		List<EOICOPLMKAL> cCIHMFCHFHP = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
		JBPJEOMCENN(cCIHMFCHFHP);
	}

	private void NNPDCIGBJMJ(CANHLCCADFL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.JEHCLFHJGLC != null)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FJIJPJEHALB.JEHCLFHJGLC.OMPKIALFHKL);
			for (int i = 0; i < FJIJPJEHALB.JEHCLFHJGLC.MFPHAANMIBB.Count; i++)
			{
				if (eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL.Count < i + 1)
				{
					eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL.Add(FJIJPJEHALB.JEHCLFHJGLC.MFPHAANMIBB[i]);
				}
				else
				{
					eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL[i] = FJIJPJEHALB.JEHCLFHJGLC.MFPHAANMIBB[i];
				}
				if (eOICOPLMKAL.DHANAGEHHOM.NEBNEDNGIJN.Count < i + 1)
				{
					eOICOPLMKAL.DHANAGEHHOM.NEBNEDNGIJN.Add(FJIJPJEHALB.JEHCLFHJGLC.OFAHKFLBKLL[i]);
				}
				else
				{
					eOICOPLMKAL.DHANAGEHHOM.NEBNEDNGIJN[i] = FJIJPJEHALB.JEHCLFHJGLC.OFAHKFLBKLL[i];
				}
			}
			eOICOPLMKAL.JAPFGJIMLEF();
			eOICOPLMKAL.JBJDOJKKFHL();
		}
		if (FJIJPJEHALB.BBPNELMJDOM != null)
		{
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FJIJPJEHALB.BBPNELMJDOM.OMPKIALFHKL);
			RepeatedField<ulong> repeatedField = eOICOPLMKAL2.DHANAGEHHOM.LMKMLHHMKJL;
			for (int j = 0; j < repeatedField.Count; j++)
			{
				eOICOPLMKAL2.DHANAGEHHOM.LMKMLHHMKJL[j] = FJIJPJEHALB.BBPNELMJDOM.MFPHAANMIBB[j];
				eOICOPLMKAL2.DHANAGEHHOM.NEBNEDNGIJN[j] = FJIJPJEHALB.BBPNELMJDOM.OFAHKFLBKLL[j];
			}
			eOICOPLMKAL2.JAPFGJIMLEF();
			eOICOPLMKAL2.JBJDOJKKFHL();
		}
		if (FJIJPJEHALB.ILLFBEAAJEO != null && JIMMPCFMKIA.ContainsKey(FJIJPJEHALB.ILLFBEAAJEO.BJHIGAPDGBP))
		{
			JDKNHMEFJGH(FJIJPJEHALB.ILLFBEAAJEO.BJHIGAPDGBP, new PBABGDFGAPJ(FJIJPJEHALB.ILLFBEAAJEO));
		}
		if (FJIJPJEHALB.FNJOCGJDOKN != null && JIMMPCFMKIA.ContainsKey(FJIJPJEHALB.FNJOCGJDOKN.BJHIGAPDGBP))
		{
			JDKNHMEFJGH(FJIJPJEHALB.FNJOCGJDOKN.BJHIGAPDGBP, new PBABGDFGAPJ(FJIJPJEHALB.FNJOCGJDOKN));
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(38002u, FJIJPJEHALB);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public void DOOOMLHMEEG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GIEOEALKECO dKMPBDOFJNA = new GIEOEALKECO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint IGGAHHKKLLE(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP)?.OBHCFPFHJMD ?? 0;
	}

	public JANPHCABLFB IICGPKODGJF(long DONIJOKCEHD, uint JJDBINEHHEK)
	{
		MBFMOKFIKFI dataById = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		if (JJDBINEHHEK < 1)
		{
			JJDBINEHHEK = 1u;
		}
		RepeatedField<ulong> repeatedField = dataById.ENDDHAGGNMD;
		if (repeatedField.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			ulong id = repeatedField[i];
			JANPHCABLFB dataById2 = LKPKEOCIFAI.CACKBNBMHKO.GetDataById((long)id);
			if (dataById2 != null && dataById2.CBLHHMLLKCE == JJDBINEHHEK)
			{
				return dataById2;
			}
		}
		LoggerHelper.Error("GroupId: " + DONIJOKCEHD + " Level: " + JJDBINEHHEK + " Gene数据未找到!!!");
		return null;
	}

	public uint NAKFFPPMLNA(uint IFMLAMPPHOI)
	{
		return LKPKEOCIFAI.BHODANCMMFG.GetDataById(IFMLAMPPHOI)?.NPHKKFCKDII ?? 0;
	}

	public List<PBABGDFGAPJ> KMPCDHOCGAN(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		RepeatedField<uint> repeatedField = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).DHANAGEHHOM.FMJKKLNJBLA;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, repeatedField[i], 0uL, 0uL));
		}
		return list;
	}

	public bool LEGFIJMAMCP(uint LHGKAOAFCJL)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		return dataById.KJIHEGPIOPH == 3;
	}

	public unsafe List<PBABGDFGAPJ> ECKJJADAGKG(uint GLMHFKJLMDP, bool GFEICNEJFKL = false)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		int num = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP).KHPNDKKKENF.NLICOIEBJDC;
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(jIMMPCFMKIum.Value.KOKKEMABOMA);
			if (dataById != null && (dataById.KFOBIHMEGCI == 0 || dataById.KFOBIHMEGCI == num) && dataById.KJIHEGPIOPH != 4)
			{
				list.Add(jIMMPCFMKIum.Value);
			}
		}
		list.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/>> 6)
			{
				if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0009: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_003e: Stack underflow*/ = /*Error near IL_003e: Stack underflow*/;
			/*Error near IL_003e: Unknown opcode: 0xCB*/;
		});
		return list;
	}

	public uint PJCOHIPKNNH(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return 0u;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.SquadTalent))
		{
			return 0u;
		}
		MFAJNCPJHKD mFAJNCPJHKD = MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM);
		if (mFAJNCPJHKD == null)
		{
			return 0u;
		}
		ECFNDFJPPAE eCFNDFJPPAE = mFAJNCPJHKD.DLGJEKFKEMG();
		if (eCFNDFJPPAE.NIGNAOPNOIE == 0L)
		{
			return 0u;
		}
		return LKPKEOCIFAI.MACLPPJGCGI.GetDataById(eCFNDFJPPAE.NIGNAOPNOIE)?.DPJDLHKGOPE ?? 0;
	}

	public bool NKJAMMFMEPK(EOICOPLMKAL HFFBNOLPGEK, uint LHGKAOAFCJL)
	{
		if (LHGKAOAFCJL == 0)
		{
			return false;
		}
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
		if (dataById == null)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		switch ((JALGLMNONBI)dataById.KJIHEGPIOPH)
		{
		case JALGLMNONBI.Public:
			repeatedField = HFFBNOLPGEK.DHANAGEHHOM.FIBMEDLEBAH;
			break;
		case JALGLMNONBI.Love:
			repeatedField = HFFBNOLPGEK.DHANAGEHHOM.NEBNEDNGIJN;
			break;
		case JALGLMNONBI.Private:
			repeatedField = HFFBNOLPGEK.DHANAGEHHOM.IPBAKPFEIOL;
			break;
		case JALGLMNONBI.Sp:
			repeatedField = HFFBNOLPGEK.DHANAGEHHOM.FMJKKLNJBLA;
			break;
		}
		return repeatedField.Contains(LHGKAOAFCJL);
	}

	public void KLANNLCIKIC(ulong FJLPDJOIEAI)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("LoveTalentKeyUnread{0}", 1, FJLPDJOIEAI);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	public bool IAPDOEGIHNA()
	{
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			if (!PGIGFFLELKN(jIMMPCFMKIum.Value.KOKKEMABOMA))
			{
				return true;
			}
		}
		return false;
	}

	public int MAKOCNPNBNG(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return 0;
		}
		List<PBABGDFGAPJ> list = HCPMLIJNLKP(GLMHFKJLMDP);
		int num = 0;
		foreach (PBABGDFGAPJ item in list)
		{
			if (item.EINHMLNLKGM == 0)
			{
				num++;
			}
		}
		return num;
	}

	public bool FPGNAOPHPIO(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		foreach (PBABGDFGAPJ item in ECKJJADAGKG(GLMHFKJLMDP))
		{
			if (NOPLLGLDGGM(item.HMGLJLNFOOC))
			{
				return true;
			}
		}
		return false;
	}

	public float KGFHPDHBDJB(uint FPCNONMLGJO)
	{
		return (((float?)LKPKEOCIFAI.AKGCJLJGOLM.GetDataById(FPCNONMLGJO, ignoreEmpty: true)?.AIJFCOCOIDE) ?? 0f) / 100f;
	}

	public void IIHMHIJNCCB(uint GLMHFKJLMDP, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		JJBOKHOOOML dKMPBDOFJNA = new JJBOKHOOOML
		{
			OMPKIALFHKL = GLMHFKJLMDP
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
	}

	public List<PBABGDFGAPJ> BGMHHKNBEPM(uint BDGFOHHAONG = 0u)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			list.Add(jIMMPCFMKIum.Value);
		}
		if (BDGFOHHAONG == 0)
		{
			return list;
		}
		List<PBABGDFGAPJ> list2 = new List<PBABGDFGAPJ>();
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum2 in JIMMPCFMKIA)
		{
			if (jIMMPCFMKIum2.Value.GBPEAPADEMG.GBABEDNGHHC == BDGFOHHAONG)
			{
				list2.Add(jIMMPCFMKIum2.Value);
			}
		}
		return list2;
	}

	private void NLOPDMJENBN(LPMCCMKHJHE EMEBJEIFECK)
	{
		uint num = EMEBJEIFECK.FFEKGHBPMJC;
		ulong num2 = EMEBJEIFECK.NIGNAOPNOIE;
		uint jJDBINEHHEK = EMEBJEIFECK.CBLHHMLLKCE;
		RepeatedField<uint> kOIJJDKOLDK = EMEBJEIFECK.DJNGLPLAJHI;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error("gunCmdData is null!");
			return;
		}
		eOICOPLMKAL.BKNFIGPOANP((long)num2, jJDBINEHHEK, kOIJJDKOLDK);
		Singleton<IPOOJMGOLIE>.Instance.KOFPDFPAOML(eOICOPLMKAL.DHANAGEHHOM, (long)num2);
		Singleton<MessageSystemEx>.Instance.SendMessage(301079u, num, (long)num2);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
	}

	private void IENIPPBEDNC(ANLECAGJKEE ENAEEKEGCIP)
	{
		BLKGNMKEDLH bLKGNMKEDLH = ENAEEKEGCIP.OFAHKFLBKLL;
		JDKNHMEFJGH(bLKGNMKEDLH.BJHIGAPDGBP, new PBABGDFGAPJ(bLKGNMKEDLH));
		if (bLKGNMKEDLH.GIAGCOPNAMB != null)
		{
			foreach (ulong item in bLKGNMKEDLH.GIAGCOPNAMB)
			{
				FGFENLALLEK.set_Item(item, bLKGNMKEDLH.BJHIGAPDGBP);
			}
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
	}

	public int FNEFIGIFGAO(uint GLMHFKJLMDP)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return 0;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.SquadTalent))
		{
			return 0;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return 0;
		}
		RepeatedField<uint> repeatedField = eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL;
		RepeatedField<ulong> repeatedField2 = eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO;
		RepeatedField<uint> repeatedField3 = eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA;
		RepeatedField<ulong> repeatedField4 = eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL;
		int num = MAKOCNPNBNG(GLMHFKJLMDP);
		int num2 = OIFJJABNAKM(GLMHFKJLMDP);
		int num3 = NAGHKAHFLIA(GLMHFKJLMDP);
		int num4 = OFIHLOGGHHP(GLMHFKJLMDP);
		int num5 = 0;
		foreach (uint item in repeatedField)
		{
			if (item == 0 && num > 0)
			{
				num5++;
			}
		}
		foreach (ulong item2 in repeatedField2)
		{
			if (item2 == 0L && num2 > 0)
			{
				num5++;
			}
		}
		foreach (uint item3 in repeatedField3)
		{
			if (item3 == 0 && num3 > 0)
			{
				num5++;
			}
		}
		if (repeatedField4.Count <= 0)
		{
			if (num4 > 0)
			{
				num5++;
			}
		}
		else
		{
			foreach (ulong item4 in repeatedField4)
			{
				if (item4 == 0L && num4 > 0)
				{
					num5++;
				}
			}
		}
		return num5;
	}

	public bool BHGAAELCDKD(uint EGKGCKCLHHJ)
	{
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(EGKGCKCLHHJ);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.KJIHEGPIOPH != 2 && dataById.KJIHEGPIOPH != 4)
		{
			return false;
		}
		foreach (KeyValuePair<ulong, PBABGDFGAPJ> jIMMPCFMKIum in JIMMPCFMKIA)
		{
			if (jIMMPCFMKIum.Value.KOKKEMABOMA == EGKGCKCLHHJ)
			{
				return true;
			}
		}
		return false;
	}

	public static HashSet<string> OJAJJCELBOE(uint GLMHFKJLMDP)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP, ignoreEmpty: true)?.CAKLKCDIPOC.Clone();
		HashSet<string> hashSet = new HashSet<string>();
		if (repeatedField != null)
		{
			foreach (uint item in repeatedField)
			{
				DOJMNCEFIOO dataById = LKPKEOCIFAI.GFJAIFMDLKN.GetDataById(item);
				dataById.MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE);
				hashSet.Add(EFKLPICPEEE.ToString());
				hashSet.Add(HOMJKCMHFCE.NJFDELLOGCM(dataById.MGAHHAMNLIM).ToString());
			}
		}
		return hashSet;
	}

	public PBABGDFGAPJ KDEPOIIAKHK(uint EINHMLNLKGM, uint KOKKEMABOMA, ulong HMGLJLNFOOC = 0uL)
	{
		return new PBABGDFGAPJ(EINHMLNLKGM, KOKKEMABOMA, HMGLJLNFOOC, 0uL);
	}

	public uint IFMHAAACHCJ(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			return 0u;
		}
		if (BOODCPMNPBJ.Count == 0)
		{
			BOODCPMNPBJ = Singleton<AccountNetCmdHandler>.Instance.AEHAIBAJLAC();
		}
		if (BOODCPMNPBJ.ContainsKey(GLMHFKJLMDP))
		{
			return BOODCPMNPBJ[GLMHFKJLMDP];
		}
		EHIGBFKMAAH dataById = LKPKEOCIFAI.PKBCBDHAMFB.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			GIIMHGCGMOP dataById2 = LKPKEOCIFAI.NHMLDFICNGG.GetDataById(item);
			if (dataById2.EMCJAECHMIJ == 2 && dataById2.CJPONMMDNBO != 0)
			{
				return dataById2.BJHIGAPDGBP;
			}
		}
		return 0u;
	}

	public bool PPCKFNAFBEL(ulong FJLPDJOIEAI)
	{
		if (!Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.TalentSkillItemBelong))
		{
			return false;
		}
		if (PGCDLFJOLEL.OOCOIBFDPPE("LoveTalentKeyUnread{0}", FJLPDJOIEAI) == 0)
		{
			return true;
		}
		return false;
	}

	public static bool DGNFHLBIGKF()
	{
		return HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.TalentCopy);
	}

	public void OBAEMHAOJLN(ulong FJLPDJOIEAI, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		GPEJDIPGGDC dKMPBDOFJNA = new GPEJDIPGGDC
		{
			BJHIGAPDGBP = FJLPDJOIEAI
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
	}

	public void BEPCMHFMMFB(uint GLMHFKJLMDP, uint LIIAEDJDEMG, ulong NOOHHPFHGDC, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		DHJIEFJJACP dHJIEFJJACP = new DHJIEFJJACP();
		dHJIEFJJACP.OMPKIALFHKL = GLMHFKJLMDP;
		dHJIEFJJACP.DMNFLGOJGPC = LIIAEDJDEMG;
		dHJIEFJJACP.KGECKFIDGOJ = NOOHHPFHGDC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dHJIEFJJACP, LBMGENDDBAI);
	}

	public ECFNDFJPPAE PICNKOGKPLE(uint GLMHFKJLMDP, long DONIJOKCEHD)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return default;
		}
		return MKABEHJONLN(eOICOPLMKAL.DHANAGEHHOM).GNGLOGNENCG(DONIJOKCEHD);
	}

	public unsafe List<PBABGDFGAPJ> HCPMLIJNLKP(uint GLMHFKJLMDP)
	{
		List<PBABGDFGAPJ> list = new List<PBABGDFGAPJ>();
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		IReadOnlyCollection<uint> readOnlyCollection = eOICOPLMKAL.KJGNOBCAPLE();
		RepeatedField<uint> repeatedField = eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL;
		if (readOnlyCollection != null)
		{
			foreach (uint item in readOnlyCollection)
			{
				list.Add(new PBABGDFGAPJ(0u, item, 0uL, 0uL));
			}
		}
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (repeatedField[i] != 0)
				{
					list.Add(new PBABGDFGAPJ(GLMHFKJLMDP, repeatedField[i], 0uL, 0uL));
				}
			}
		}
		list.Sort((PBABGDFGAPJ a, PBABGDFGAPJ b) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			//IL_003c: Invalid comparison between Unknown and I4
			//IL_003f: Invalid comparison between Unknown and Obj
			//IL_0048: Invalid comparison between Unknown and Obj
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Invalid comparison between Unknown and F4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if ((long)/*Error near IL_0004: Stack underflow*/ <= 5L)
			{
				if (/*Error near IL_003a: Stack underflow*/ <= /*Error near IL_003a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003e: Stack underflow*/ <= 38)
				{
					/*Error: Invalid branch target*/;
				}
				OIJFLKHENML oIJFLKHENML = default;
				if ((object)/*Error near IL_0044: Stack underflow*/ == oIJFLKHENML)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0046: Stack underflow*/ < /*Error near IL_0046: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0047: Stack underflow*/ = /*Error near IL_0047: Stack underflow*/;
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_004d: Stack underflow*/) > Unsafe.As<OIJFLKHENML, UIntPtr>(ref oIJFLKHENML))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004f: Stack underflow*/ <= /*Error near IL_004f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0054: Stack underflow*/ < /*Error near IL_0054: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ > /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005b: Stack underflow*/ == /*Error near IL_005b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_005f: Stack underflow*/ <= (float)(/*Error near IL_005c: Stack underflow*/ / /*Error near IL_005c: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0064: Stack underflow*/ >= /*Error near IL_0064: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0065: Stack underflow*/ <= /*Error near IL_0065: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
			{
				_ = /*Error near IL_000c: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
				/*Error near IL_000c: Unknown opcode: 0x24*/;
			}
			if (/*Error near IL_0042: Stack underflow*/ < /*Error near IL_0042: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0042: Invalid branch target*/;
		});
		return list;
	}

	public void GJODNKEHNDI(FPMEMJGMAJF LBMGENDDBAI = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new OKIIBHHGNIH(), LBMGENDDBAI);
	}

	public Dictionary<uint, uint> ODEMGLHIONO(uint LHGKAOAFCJL, uint NCPBCEHJJOA)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (NCPBCEHJJOA == 1)
		{
			NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL);
			if (dataById == null)
			{
				return dictionary;
			}
			uint num = ((dataById.KOPEKKOAHAD.Count > 0) ? dataById.KOPEKKOAHAD[0] : 0u);
			if (num == 0)
			{
				return dictionary;
			}
			uint num2 = ENAENGCPDAH(num);
			if (num2 == 0)
			{
				return dictionary;
			}
			{
				foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.MACLPPJGCGI.GetDataById(num2).HJIEKEMOAPE)
				{
					dictionary.set_Item(item.Key, item.Value);
				}
				return dictionary;
			}
		}
		foreach (uint item2 in LKPKEOCIFAI.HCBLIEJJDLD.GetDataById(LHGKAOAFCJL).BJHIGAPDGBP)
		{
			FDNCKJIPEBA dataById2 = LKPKEOCIFAI.OPEOJLNNACI.GetDataById(item2);
			if (dataById2.JJDBINEHHEK + 1 != NCPBCEHJJOA)
			{
				continue;
			}
			string[] array = dataById2.HJIEKEMOAPE.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length == 0)
				{
					continue;
				}
				string[] array3 = array2;
				for (int j = 0; j < array3.Length; j++)
				{
					string[] array4 = array3[j].Split(':');
					if (array4.Length != 0)
					{
						uint key = uint.Parse(array4[0]);
						uint num3 = uint.Parse(array4[1]);
						if (!dictionary.ContainsKey(key))
						{
							dictionary.Add(key, num3);
						}
						else
						{
							dictionary.get_Item(key) += num3;
						}
					}
				}
			}
		}
		return dictionary;
	}

	public bool DLLIGMIIIFG(ulong FJLPDJOIEAI)
	{
		PBABGDFGAPJ pBABGDFGAPJ = HDMNIKBALDO(FJLPDJOIEAI);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		return pBABGDFGAPJ.GBPEAPADEMG?.NDGBMHBDEJO == 1;
	}

	public (DGKGGJCCNMH, DGKGGJCCNMH) FBJHLPHOCBO(CEAEFDODDFO AHIMLLJCLLP)
	{
		MFAJNCPJHKD mFAJNCPJHKD = MKABEHJONLN(AHIMLLJCLLP);
		PNFKKDCFCEH dataById = LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(AHIMLLJCLLP.BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById == null)
		{
			return (null, null);
		}
		CDFPPOELCPE dataById2 = LKPKEOCIFAI.BFNMCHEFMLB.GetDataById(dataById.JIMCJLJGFLK);
		if (dataById2 == null)
		{
			return (null, null);
		}
		CNPLFHOAIIK.Clear();
		mFAJNCPJHKD.JMOPALKOAPG(ref CNPLFHOAIIK);
		List<DGKGGJCCNMH> list = new List<DGKGGJCCNMH>();
		foreach (uint item2 in dataById2.BJHIGAPDGBP)
		{
			DGKGGJCCNMH dataById3 = LKPKEOCIFAI.MLOFPJNKNAO.GetDataById(item2);
			if (dataById3 != null)
			{
				list.Add(dataById3);
			}
		}
		list.Sort((DGKGGJCCNMH l, DGKGGJCCNMH r) => (int)(r.OLAFMNFHOMM - l.ACCKFBHMHNN));
		DGKGGJCCNMH item = null;
		DGKGGJCCNMH dGKGGJCCNMH = null;
		foreach (DGKGGJCCNMH item3 in list)
		{
			if (dGKGGJCCNMH != null)
			{
				item = item3;
				break;
			}
			if (CNPLFHOAIIK.Count >= item3.OLAFMNFHOMM)
			{
				dGKGGJCCNMH = item3;
			}
		}
		CNPLFHOAIIK.Clear();
		return (item, dGKGGJCCNMH);
	}

	public uint LFLFCFEJOEI(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return 0u;
		}
		return NHGIEOEPDCM(eOICOPLMKAL.DHANAGEHHOM);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LPMCCMKHJHE>(AFKDMDMGOAJ.MsgScGunTalentLvUp, NLOPDMJENBN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BPDMDDCDCFE>(AFKDMDMGOAJ.MsgScGunPrivateTalentSkillItemBelong2, LFIFCNGABON);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AGLOFKAFKHD>(AFKDMDMGOAJ.MsgScGunPublicTalentSkillItemBelong2, AIHPIBKNMCH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CANHLCCADFL>(AFKDMDMGOAJ.MsgScGunLoveTalentSkillItemBelong, NNPDCIGBJMJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HLAFHLOABAD>(AFKDMDMGOAJ.MsgScGuns, JBPJEOMCENN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ANLECAGJKEE>(AFKDMDMGOAJ.MsgScNewPublicTalentSkillItem, IENIPPBEDNC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PFKNDHOBKBB>(AFKDMDMGOAJ.MsgScPublicTalentSkillItems, BAJBICHCEAK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JCDGPBDDLFJ>(AFKDMDMGOAJ.MsgScRemovePublicSkillItem, FHFJBGNJFFL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HIMALJJGHPD>(AFKDMDMGOAJ.MsgScGetGunPublicSkillItem, KABBNJOKNJK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DCKLPOEFCEL>(AFKDMDMGOAJ.MsgScGunTalnetAllUnlock, IKJDBJCPJLK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ABDDLFEOJJG>(AFKDMDMGOAJ.MsgScPublicTalentItemLevelUp, KHHDKGILLBP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KBEDFHHECAE>(AFKDMDMGOAJ.MsgScGunSpTalentLvUp, EEAEFDDBALN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JMMDBNPGEND>(AFKDMDMGOAJ.MsgScLockGunPublicTalentItem, JEEBONOECDO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EMEFCJJMCAL>(AFKDMDMGOAJ.MsgScGetDelTalentSkillItems, IDBKKGFGNPL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEIGPAMPCLF>(AFKDMDMGOAJ.MsgScPublicTalentSkillItemCopy, CGIFHMCBNBP);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
		KAEAEAPPLFH();
	}

	private void IKJDBJCPJLK(DCKLPOEFCEL IJAEHMDPKFN)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IJAEHMDPKFN.OMPKIALFHKL);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.DHANAGEHHOM.BBKKODBGECB = true;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
		}
	}

	public static bool BKIILNNLLPD(uint LHGKAOAFCJL)
	{
		if (!DGNFHLBIGKF())
		{
			return false;
		}
		return LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LHGKAOAFCJL)?.MLFOICKDENE ?? false;
	}

	private string NCADMAOOLOK()
	{
		return Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "-Public-Talents-Checked";
	}

	public uint INFJEKFNNBM(uint GLMHFKJLMDP)
	{
		return LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(GLMHFKJLMDP)?.ILLGLFEDFPB ?? 0;
	}

	public int BJHLNCDLDHL(uint EGKGCKCLHHJ)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(EGKGCKCLHHJ);
		if (dataById == null)
		{
			return 0;
		}
		string[] array = dataById.OANPEGLCBNJ.Split(',');
		if (array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			return 0;
		}
		return int.Parse(array[0]);
	}

	public static uint DPEDHEMHCJA(uint LHGKAOAFCJL)
	{
		return LKPKEOCIFAI.AFLIEBEAILG.GetDataById(LHGKAOAFCJL)?.INBEPFFJIJG ?? 0;
	}

	public void INOKEFJKBOA(uint EGKGCKCLHHJ)
	{
	}
}
