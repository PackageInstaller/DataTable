using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class LAIDCGHDHBO
{
	[CompilerGenerated]
	private sealed class HNGCCMBCKPG
	{
		public uint dishId;

		public int rank;

		public HNGCCMBCKPG()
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

		internal bool KKMLMFOFOHN(CKIOEKAGNNF dish)
		{
			if (dish.DHEJJEENMJE == dishId)
			{
				return dish.CBLHHMLLKCE == rank;
			}
			return false;
		}
	}

	private List<FOBLDKDDFDH> HNEGCANDLIG = new List<FOBLDKDDFDH>();

	private List<CKIOEKAGNNF> DPLGFEAADDP = new List<CKIOEKAGNNF>();

	private Dictionary<uint, FOBLDKDDFDH> BOOIFIAPHPF = new Dictionary<uint, FOBLDKDDFDH>();

	private Dictionary<ulong, FOBLDKDDFDH> HOJGBDPNFPH = new Dictionary<ulong, FOBLDKDDFDH>();

	private uint CPLAGGCEIDN;

	private uint CPMNBHEACOO;

	private uint OMJBPPJGODE;

	public List<ENHANIIMJNA> FBPFCCGHCOE = new List<ENHANIIMJNA>();

	private ENHANIIMJNA BHCHFKDNDPK;

	public bool BMLCEHJNMJD;

	private bool GNBHLLABBPN;

	public List<ENHANIIMJNA> FCLKJKJOHIH = new List<ENHANIIMJNA>();

	public Dictionary<int, List<ENHANIIMJNA>> ABDLGNAKEOH = new Dictionary<int, List<ENHANIIMJNA>>();

	private global::CBJBMMNFNCJ<ENHANIIMJNA> LADGAGJBGJF = new global::CBJBMMNFNCJ<ENHANIIMJNA>(20);

	private List<ENHANIIMJNA> OAFNKJKBKLA;

	private void HCHCANBJHBK(FOBLDKDDFDH HOCDMGDHDMO, ref List<ENHANIIMJNA> GIPLACFKNLM)
	{
		uint num = 0u;
		if (FOBLDKDDFDH.LBEALJMLKEJ(HOCDMGDHDMO.CDIPFANGEPI))
		{
			num = (uint)Mathf.CeilToInt((float)HOCDMGDHDMO.INBEPFFJIJG / (float)HOCDMGDHDMO.IDNDECCMBDA);
		}
		if (num == 0)
		{
			ENHANIIMJNA eNHANIIMJNA = LADGAGJBGJF.KIOMHMGBHLJ();
			eNHANIIMJNA.PKBKGFGNFBL(HOCDMGDHDMO.DOIGOCDGIPI, (int)HOCDMGDHDMO.INBEPFFJIJG, HOCDMGDHDMO.DONPEJMPFFA);
			GIPLACFKNLM.Add(eNHANIIMJNA);
			return;
		}
		uint num2 = num - 1;
		for (int i = 0; i < num; i++)
		{
			ENHANIIMJNA eNHANIIMJNA2 = LADGAGJBGJF.KIOMHMGBHLJ();
			uint num3 = 0u;
			eNHANIIMJNA2.PKBKGFGNFBL(INBEPFFJIJG: (int)((i != num2) ? HOCDMGDHDMO.IDNDECCMBDA : (HOCDMGDHDMO.INBEPFFJIJG - HOCDMGDHDMO.IDNDECCMBDA * i)), IHCHOJFOAAJ: HOCDMGDHDMO.DOIGOCDGIPI, DONPEJMPFFA: HOCDMGDHDMO.DONPEJMPFFA);
			GIPLACFKNLM.Add(eNHANIIMJNA2);
		}
	}

	public void CPHBJDAMEMD()
	{
		GNBHLLABBPN = false;
	}

	public List<ENHANIIMJNA> JOFKLKCPEJB()
	{
		return OAFNKJKBKLA;
	}

	public uint KAHINPMCNNC()
	{
		return OMJBPPJGODE;
	}

	public bool KKNAOAGOKKI(uint PCLAANFNHBN)
	{
		return OMJBPPJGODE >= PCLAANFNHBN;
	}

	private void JJEIIEJMBHF(FOBLDKDDFDH KLOKLOKGHNH, bool FLAMEJAMMIM = false)
	{
		HNEGCANDLIG.Add(KLOKLOKGHNH);
		CPLAGGCEIDN += KLOKLOKGHNH.COBPIJPHPMC();
		CPMNBHEACOO += KLOKLOKGHNH.MEGFLJPPJMC;
		OMJBPPJGODE += KLOKLOKGHNH.FKJADLLFECC();
		if (KLOKLOKGHNH.AJDEIELLOLG)
		{
			HOJGBDPNFPH.Add(KLOKLOKGHNH.NJPMDAPHGNJ, KLOKLOKGHNH);
		}
		else
		{
			BOOIFIAPHPF.Add(KLOKLOKGHNH.DOIGOCDGIPI, KLOKLOKGHNH);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(110022u, this);
	}

	public void MOJKAAJGKNC(ulong NJPMDAPHGNJ)
	{
		if (BKGCLAJCFLK(NJPMDAPHGNJ, out var KLOKLOKGHNH))
		{
			JHIKPPMLCNN(KLOKLOKGHNH);
		}
		else
		{
			Debug.LogError($"删除了不存在背包的item,onlyID：{NJPMDAPHGNJ} !!");
		}
	}

	private void OLEGNIKHEKF(FOBLDKDDFDH HOCDMGDHDMO, ref List<ENHANIIMJNA> GIPLACFKNLM)
	{
		for (int i = 0; i < HOCDMGDHDMO.INBEPFFJIJG; i++)
		{
			ENHANIIMJNA eNHANIIMJNA = LADGAGJBGJF.KIOMHMGBHLJ();
			eNHANIIMJNA.PKBKGFGNFBL(HOCDMGDHDMO.DOIGOCDGIPI, 1, HOCDMGDHDMO.DONPEJMPFFA);
			GIPLACFKNLM.Add(eNHANIIMJNA);
		}
	}

	private bool MBDAEBMDCCP(uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		if (DPLFDIGFBJP(KOKKEMABOMA, out var KLOKLOKGHNH))
		{
			CPLAGGCEIDN -= KLOKLOKGHNH.COBPIJPHPMC();
			CPMNBHEACOO -= KLOKLOKGHNH.MEGFLJPPJMC;
			OMJBPPJGODE -= KLOKLOKGHNH.FKJADLLFECC();
			KLOKLOKGHNH.CBHNBBGNINH(KKNJLNOCKJM);
			CPLAGGCEIDN += KLOKLOKGHNH.COBPIJPHPMC();
			CPMNBHEACOO += KLOKLOKGHNH.MEGFLJPPJMC;
			OMJBPPJGODE += KLOKLOKGHNH.FKJADLLFECC();
			Singleton<MessageSystemEx>.Instance.SendMessage(110022u, this);
			return true;
		}
		return false;
	}

	private bool BKGCLAJCFLK(ulong GBILKGGIPGG, out FOBLDKDDFDH KLOKLOKGHNH)
	{
		return HOJGBDPNFPH.TryGetValue(GBILKGGIPGG, out KLOKLOKGHNH);
	}

	private bool EECLCHAMPBP(ENHANIIMJNA MMNCDDEBCFE)
	{
		if (!MMNCDDEBCFE.OPFOHFOCANE)
		{
			return true;
		}
		return fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(OMJBPPJGODE), FPBFKNMHPJF.HJDOGMMOIGF.AMNPHCPLPPJ);
	}

	public List<ENHANIIMJNA> NBNGMFJNEJP()
	{
		NHJHLNOONNE(FCLKJKJOHIH);
		foreach (FOBLDKDDFDH item in HNEGCANDLIG)
		{
			EPHONGLELGJ(item, ref FCLKJKJOHIH);
		}
		return FCLKJKJOHIH;
	}

	public CKIOEKAGNNF KHBKJKLOAMF(uint ELNHKFKOEJG, int LLHOLOLDGHL)
	{
		HNGCCMBCKPG CS_0024_003C_003E8__locals4 = new HNGCCMBCKPG();
		CS_0024_003C_003E8__locals4.dishId = ELNHKFKOEJG;
		CS_0024_003C_003E8__locals4.rank = LLHOLOLDGHL;
		return DPLGFEAADDP.Find((CKIOEKAGNNF dish) => dish.DHEJJEENMJE == CS_0024_003C_003E8__locals4.dishId && dish.CBLHHMLLKCE == CS_0024_003C_003E8__locals4.rank);
	}

	public uint JOMNHGCPBGE()
	{
		return CPLAGGCEIDN;
	}

	public void GKHNHLGMOGA(MapField<uint, uint> DBBKMPFPCAD)
	{
		if (DBBKMPFPCAD == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in DBBKMPFPCAD)
		{
			uint key = item.Key;
			uint value = item.Value;
			FOBLDKDDFDH kLOKLOKGHNH = new FOBLDKDDFDH(key, value);
			JJEIIEJMBHF(kLOKLOKGHNH, FLAMEJAMMIM: true);
		}
	}

	private void JHIKPPMLCNN(FOBLDKDDFDH KLOKLOKGHNH)
	{
		HNEGCANDLIG.Remove(KLOKLOKGHNH);
		CPLAGGCEIDN -= KLOKLOKGHNH.COBPIJPHPMC();
		CPMNBHEACOO -= KLOKLOKGHNH.MEGFLJPPJMC;
		OMJBPPJGODE -= KLOKLOKGHNH.FKJADLLFECC();
		if (KLOKLOKGHNH.AJDEIELLOLG)
		{
			HOJGBDPNFPH.Remove(KLOKLOKGHNH.NJPMDAPHGNJ);
		}
		else
		{
			BOOIFIAPHPF.Remove(KLOKLOKGHNH.DOIGOCDGIPI);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(110022u, this);
	}

	public void OBNPAAIMBNH(AAOGAKBJMDP PKLKEAKBAFM)
	{
		HNEGCANDLIG.Clear();
		BOOIFIAPHPF.Clear();
		HOJGBDPNFPH.Clear();
		CPLAGGCEIDN = 0u;
		CPMNBHEACOO = 0u;
		OMJBPPJGODE = 0u;
		if (BMLCEHJNMJD)
		{
			DMAIBPDOCDD.HNONMLLAKCE.PLCACGLMFEA(PKLKEAKBAFM);
		}
		if (PKLKEAKBAFM != null)
		{
			HPIPEEBJMGB(PKLKEAKBAFM.ILPHFBAEMLG);
			GKHNHLGMOGA(PKLKEAKBAFM.AINLKIFCIBG);
		}
	}

	public void BIAKBDMKDEO(uint DOIGOCDGIPI)
	{
		if (DPLFDIGFBJP(DOIGOCDGIPI, out var KLOKLOKGHNH))
		{
			JHIKPPMLCNN(KLOKLOKGHNH);
		}
		else
		{
			Debug.LogError($"删除了不存在背包的item,Id：{DOIGOCDGIPI} !!");
		}
	}

	public void JDAJJEELHDF(uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		if (INBEPFFJIJG > 0)
		{
			BHCHFKDNDPK.PKBKGFGNFBL(IHCHOJFOAAJ, INBEPFFJIJG);
			Singleton<MessageSystemEx>.Instance.SendMessage(1100001u, BHCHFKDNDPK);
		}
	}

	public void ANLFPJDBEGF(CNBHDHJFNKP LDMBDLEOABA, bool HANNLJPLMMF = false)
	{
		DPLGFEAADDP.Clear();
		foreach (KeyValuePair<uint, CNBHDHJFNKP.PEOCHLMMPCB.LNDNDEGDBOP> item in LDMBDLEOABA.KOGFPKJFJMG)
		{
			uint key = item.Key;
			foreach (KeyValuePair<uint, CNBHDHJFNKP.PEOCHLMMPCB.HJJBEMBKFIA> item2 in item.Value.NOHBAMKFEMK)
			{
				uint key2 = item2.Key;
				foreach (KeyValuePair<uint, uint> item3 in item2.Value.OJIINIMNNCL)
				{
					if (item3.Value != 0)
					{
						uint key3 = item3.Key;
						uint value = item3.Value;
						CKIOEKAGNNF cKIOEKAGNNF = new CKIOEKAGNNF(key, key3, key2);
						cKIOEKAGNNF.DLNMMODBIIJ = value;
						DPLGFEAADDP.Add(cKIOEKAGNNF);
					}
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(2000074u, HANNLJPLMMF && DPLGFEAADDP.Count > 0 && GNBHLLABBPN);
	}

	public void IDACEIBJAMJ(MapField<uint, uint> ODAMKHFMIIC)
	{
		OAFNKJKBKLA = new List<ENHANIIMJNA>();
		foreach (KeyValuePair<uint, uint> item in ODAMKHFMIIC)
		{
			ENHANIIMJNA eNHANIIMJNA = LADGAGJBGJF.KIOMHMGBHLJ();
			eNHANIIMJNA.PKBKGFGNFBL(item.Key, (int)item.Value);
			OAFNKJKBKLA.Add(eNHANIIMJNA);
		}
	}

	public void KJPFHMHLOLH(uint AICMEPIPLBN, int LLHOLOLDGHL)
	{
		for (int i = 0; i < DPLGFEAADDP.Count; i++)
		{
			if (DPLGFEAADDP.get_Item(i).DHEJJEENMJE == AICMEPIPLBN && DPLGFEAADDP.get_Item(i).CBLHHMLLKCE == LLHOLOLDGHL)
			{
				if (DPLGFEAADDP.get_Item(i).DLNMMODBIIJ > 1)
				{
					DPLGFEAADDP.get_Item(i).DLNMMODBIIJ--;
				}
				else
				{
					DPLGFEAADDP.RemoveAt(i);
				}
				break;
			}
		}
	}

	public void HPIPEEBJMGB(MapField<ulong, CCPFEBAFIBB> HAPEJGEOKCN)
	{
		if (HAPEJGEOKCN == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, CCPFEBAFIBB> item in HAPEJGEOKCN)
		{
			KPICKPKILKB(item.Value, FLAMEJAMMIM: true);
		}
	}

	public void KPICKPKILKB(CCPFEBAFIBB DKCCIKDMMLJ, bool FLAMEJAMMIM = false)
	{
		if (DKCCIKDMMLJ.MGELNDAFOJK != null)
		{
			Debug.LogError("预期之外的装备数据，不该存在的 !!");
		}
		if (DKCCIKDMMLJ.ODCFGINCCNG != null)
		{
			ulong num = DKCCIKDMMLJ.ODCFGINCCNG.BJHIGAPDGBP;
			if (HOJGBDPNFPH.ContainsKey(num))
			{
				Debug.LogError($"添加唯一物品的时候出现了id重复的情况, onlyId:{num}!!");
				return;
			}
			FOBLDKDDFDH kLOKLOKGHNH = new FOBLDKDDFDH(DKCCIKDMMLJ.ODCFGINCCNG);
			JJEIIEJMBHF(kLOKLOKGHNH, FLAMEJAMMIM);
		}
	}

	private void EPHONGLELGJ(FOBLDKDDFDH HOCDMGDHDMO, ref List<ENHANIIMJNA> GIPLACFKNLM)
	{
		uint num = HOCDMGDHDMO.COBPIJPHPMC();
		if (num != 0 || HOCDMGDHDMO.OPFOHFOCANE)
		{
			uint num2 = num - 1;
			for (int i = 0; i < num; i++)
			{
				ENHANIIMJNA eNHANIIMJNA = LADGAGJBGJF.KIOMHMGBHLJ();
				uint num3 = 0u;
				eNHANIIMJNA.PKBKGFGNFBL(INBEPFFJIJG: (int)((i != num2) ? HOCDMGDHDMO.IDNDECCMBDA : (HOCDMGDHDMO.INBEPFFJIJG - HOCDMGDHDMO.IDNDECCMBDA * i)), IHCHOJFOAAJ: HOCDMGDHDMO.DOIGOCDGIPI, DONPEJMPFFA: HOCDMGDHDMO.DONPEJMPFFA);
				GIPLACFKNLM.Add(eNHANIIMJNA);
			}
		}
	}

	public LAIDCGHDHBO(bool BMLCEHJNMJD)
	{
		this.BMLCEHJNMJD = BMLCEHJNMJD;
		BHCHFKDNDPK = new ENHANIIMJNA();
	}

	public string CMHFCBLMKEL()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"当前背包容量：({CPLAGGCEIDN}/{FPBFKNMHPJF.HJDOGMMOIGF.AMNPHCPLPPJ})");
		stringBuilder.Append("\n");
		foreach (FOBLDKDDFDH item in HNEGCANDLIG)
		{
			stringBuilder.Append($"道具Id：{item.DOIGOCDGIPI},军需物资：{item.OPFOHFOCANE}, 道具类型：({(LGKMAACCKOO)item.CDIPFANGEPI},{item.CDIPFANGEPI})道具唯一Id：{item.NJPMDAPHGNJ},道具数量：{item.INBEPFFJIJG}," + $"道具堆叠上限:{item.IDNDECCMBDA},占格子数量：{item.COBPIJPHPMC()}");
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	public bool JFFKGPFNJJG()
	{
		return fix64.EMJMCILLGIE(fix64.MEKONCAOKFG(CPLAGGCEIDN), FPBFKNMHPJF.HJDOGMMOIGF.AMNPHCPLPPJ);
	}

	public List<ENHANIIMJNA> BAIFIDKDPOD(int JFDBEBMJNEE, uint PAPJDGEPNMB)
	{
		if (!ABDLGNAKEOH.TryGetValue(JFDBEBMJNEE, out var value))
		{
			value = new List<ENHANIIMJNA>();
			ABDLGNAKEOH.Add(JFDBEBMJNEE, value);
		}
		else
		{
			NHJHLNOONNE(value);
		}
		foreach (FOBLDKDDFDH item in HNEGCANDLIG)
		{
			if (PAPJDGEPNMB == 1 && item.OPFOHFOCANE)
			{
				OLEGNIKHEKF(item, ref value);
			}
			else if (PAPJDGEPNMB == 2 && !item.OPFOHFOCANE)
			{
				HCHCANBJHBK(item, ref value);
			}
		}
		value.Sort((ENHANIIMJNA left, ENHANIIMJNA right) => (left.DMDHNFMPFJG != null && right.DMDHNFMPFJG != null) ? right.DMDHNFMPFJG.BJHIGAPDGBP.CompareTo(left.DMDHNFMPFJG.BJHIGAPDGBP) : 0);
		return value;
	}

	public bool FJCIAPNBCPP(ENHANIIMJNA MMNCDDEBCFE)
	{
		if (DEGBPPOGGFE.IJGAOEKLJHK())
		{
			return EECLCHAMPBP(MMNCDDEBCFE);
		}
		if (!FOBLDKDDFDH.LBEALJMLKEJ(MMNCDDEBCFE.MLHNGINNNPC()))
		{
			return true;
		}
		if (!JFFKGPFNJJG())
		{
			return true;
		}
		if (MMNCDDEBCFE.AJDEIELLOLG)
		{
			return false;
		}
		if (DPLFDIGFBJP(MMNCDDEBCFE.DOIGOCDGIPI, out var KLOKLOKGHNH) && KLOKLOKGHNH.GCHPOGABPMD())
		{
			return true;
		}
		return false;
	}

	private bool DPLFDIGFBJP(uint KOKKEMABOMA, out FOBLDKDDFDH KLOKLOKGHNH)
	{
		return BOOIFIAPHPF.TryGetValue(KOKKEMABOMA, out KLOKLOKGHNH);
	}

	private void GOKDDGEBPLN(CKIOEKAGNNF LPNGADEJLMM, ref List<ENHANIIMJNA> GIPLACFKNLM)
	{
		ENHANIIMJNA eNHANIIMJNA = LADGAGJBGJF.KIOMHMGBHLJ();
		eNHANIIMJNA.PKBKGFGNFBL(LPNGADEJLMM.DHEJJEENMJE, (int)LPNGADEJLMM.DLNMMODBIIJ, null, 0u, LPNGADEJLMM.CBLHHMLLKCE);
		GIPLACFKNLM.Add(eNHANIIMJNA);
	}

	public List<ENHANIIMJNA> KFHGMLGBFLK(int JFDBEBMJNEE, IEnumerable<uint> NMCHHCKKFKA)
	{
		if (!ABDLGNAKEOH.TryGetValue(JFDBEBMJNEE, out var value))
		{
			value = new List<ENHANIIMJNA>();
			ABDLGNAKEOH.Add(JFDBEBMJNEE, value);
		}
		else
		{
			NHJHLNOONNE(value);
		}
		foreach (FOBLDKDDFDH item in HNEGCANDLIG)
		{
			if (NMCHHCKKFKA.Contains((uint)item.MLHNGINNNPC()))
			{
				EPHONGLELGJ(item, ref value);
			}
		}
		foreach (FOBLDKDDFDH value2 in HOJGBDPNFPH.Values)
		{
			if (NMCHHCKKFKA.Contains((uint)value2.MLHNGINNNPC()))
			{
				EPHONGLELGJ(value2, ref value);
			}
		}
		foreach (CKIOEKAGNNF item2 in DPLGFEAADDP)
		{
			if (NMCHHCKKFKA.Contains(174u))
			{
				GOKDDGEBPLN(item2, ref value);
			}
		}
		value.Sort((ENHANIIMJNA left, ENHANIIMJNA right) =>
		{
			int num = left.DMDHNFMPFJG.PAPJDGEPNMB;
			int num2 = right.DMDHNFMPFJG.PAPJDGEPNMB;
			if (num == 174 && num2 != 174)
			{
				return -1;
			}
			if (num != 174 && num2 == 174)
			{
				return 1;
			}
			int num3 = left.DMDHNFMPFJG.IILPPJKCLIO;
			int num4 = right.DMDHNFMPFJG.IILPPJKCLIO;
			if (num3 > num4)
			{
				return -1;
			}
			if (num3 < num4)
			{
				return 1;
			}
			int num5 = left.DMDHNFMPFJG.PAPJDGEPNMB;
			int num6 = right.DMDHNFMPFJG.PAPJDGEPNMB;
			if (num5 > num6)
			{
				return -1;
			}
			return (int)((num5 < num6) ? 1 : (right.DOIGOCDGIPI - left.DOIGOCDGIPI));
		});
		return value;
	}

	private void NHJHLNOONNE(List<ENHANIIMJNA> CEEPPPEFLOI)
	{
		foreach (ENHANIIMJNA item in CEEPPPEFLOI)
		{
			LADGAGJBGJF.GCOIBHGFMOC(item);
		}
		CEEPPPEFLOI.Clear();
	}

	public void GLIDDMKGJAB(CKNBAEMJBAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			uint num = FAGMGGJEEDO.BJHIGAPDGBP;
			uint num2 = FAGMGGJEEDO.DLNMMODBIIJ;
			if (!MBDAEBMDCCP(num, num2))
			{
				FOBLDKDDFDH kLOKLOKGHNH = new FOBLDKDDFDH(num, num2);
				JJEIIEJMBHF(kLOKLOKGHNH);
			}
		}
	}
}
