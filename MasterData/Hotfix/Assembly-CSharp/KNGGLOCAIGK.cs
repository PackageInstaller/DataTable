using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KNGGLOCAIGK
{
	public class IKHCLOADAIO
	{
		[CompilerGenerated]
		private uint HPODAKAPOGJ__BackingField;

		[CompilerGenerated]
		private int IHLLAFPFKAJ__BackingField;

		[CompilerGenerated]
		private uint OMPLPEOJOML__BackingField;

		[CompilerGenerated]
		private int FJDIOPDNGLK__BackingField;

		public uint MNLCJPENFGD
		{
			[CompilerGenerated]
			get
			{
				return HPODAKAPOGJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HPODAKAPOGJ__BackingField = value;
			}
		}

		public int DACFAIGLHCL
		{
			[CompilerGenerated]
			get
			{
				return IHLLAFPFKAJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IHLLAFPFKAJ__BackingField = value;
			}
		}

		public uint KKIHGMALMHL
		{
			[CompilerGenerated]
			get
			{
				return OMPLPEOJOML__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OMPLPEOJOML__BackingField = value;
			}
		}

		public int BLACAKBIEGJ
		{
			[CompilerGenerated]
			get
			{
				return FJDIOPDNGLK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FJDIOPDNGLK__BackingField = value;
			}
		}

		public IKHCLOADAIO(uint NJPHODFHEKG, int JLGLJIFPHJK, uint KOFMMFJDGEL, int IPIMPONNMBD)
		{
			MNLCJPENFGD = NJPHODFHEKG;
			DACFAIGLHCL = JLGLJIFPHJK;
			KKIHGMALMHL = KOFMMFJDGEL;
			BLACAKBIEGJ = IPIMPONNMBD;
		}
	}

	private IKNJDCOHGPN NEEBPPIPBBP;

	[CompilerGenerated]
	private KOCGJLLLBNO PONGCECFPAI__BackingField;

	[CompilerGenerated]
	private HAMDIOKCGCD KCDFBKBDCDE__BackingField;

	[CompilerGenerated]
	private JOINEEFKECC ICDNFONEGFH__BackingField;

	[CompilerGenerated]
	private HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG LIKOHIPHPHM__BackingField;

	private bool KPMKCBDHEED;

	[CompilerGenerated]
	private readonly KFBGFGGEFOE BLDHIPBJNKA__BackingField;

	[CompilerGenerated]
	private EKHEIDDEGML PECBBLOKLHO__BackingField;

	private Dictionary<uint, uint> OKGJFALKIGM = new Dictionary<uint, uint>();

	private uint MNLCJPENFGD;

	private Dictionary<uint, IKHCLOADAIO> NKJNMAGHGDE = new Dictionary<uint, IKHCLOADAIO>();

	public KOCGJLLLBNO DBGOLOGCEBL
	{
		[CompilerGenerated]
		get
		{
			return PONGCECFPAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PONGCECFPAI__BackingField = value;
		}
	}

	public HAMDIOKCGCD GBAHOHHICCB
	{
		[CompilerGenerated]
		get
		{
			return KCDFBKBDCDE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCDFBKBDCDE__BackingField = value;
		}
	}

	public JOINEEFKECC NNJELAHPNIH
	{
		[CompilerGenerated]
		get
		{
			return ICDNFONEGFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICDNFONEGFH__BackingField = value;
		}
	}

	public HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG APDEAGJFCDI
	{
		[CompilerGenerated]
		get
		{
			return LIKOHIPHPHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIKOHIPHPHM__BackingField = value;
		}
	}

	public KFBGFGGEFOE EJCBONLLKJL
	{
		[CompilerGenerated]
		get
		{
			return BLDHIPBJNKA__BackingField;
		}
	}

	public EKHEIDDEGML GKOCPPCFGLO
	{
		[CompilerGenerated]
		get
		{
			return PECBBLOKLHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PECBBLOKLHO__BackingField = value;
		}
	}

	public KNGGLOCAIGK(IKNJDCOHGPN DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		BLDHIPBJNKA__BackingField = new KFBGFGGEFOE(NEEBPPIPBBP);
		DBGOLOGCEBL = new KOCGJLLLBNO(NEEBPPIPBBP.CEFEFBPFNEF.DBGOLOGCEBL);
	}

	public List<uint> HONBAKKNELI()
	{
		List<uint> list = new List<uint>(2);
		if (OKGJFALKIGM.TryGetValue(1u, out var value))
		{
			list.Add(NEEBPPIPBBP.AKFBPHIKGDJ.IBDPDPOHGDH(1u, (int)(value - 1)));
		}
		else
		{
			list.Add(0u);
		}
		if (OKGJFALKIGM.TryGetValue(2u, out value))
		{
			list.Add(NEEBPPIPBBP.AKFBPHIKGDJ.IBDPDPOHGDH(2u, (int)(value - 1)));
		}
		else
		{
			list.Add(0u);
		}
		return list;
	}

	private void MIPNMNKCBFL(string MHOKFANOKPG)
	{
		string[] array = MHOKFANOKPG.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			if (array2.Length != 2)
			{
				ICGIBJMKKJL.HCACLDKOOCC("解析副流派解锁条件时候出错, 配置: " + array[i]);
				continue;
			}
			string[] array3 = array2[0].Split(':');
			bool flag = true;
			flag &= uint.TryParse(array3[0], out var result);
			flag &= int.TryParse(array3[1], out var result2);
			array3 = array2[1].Split(':');
			flag &= uint.TryParse(array3[0], out var result3);
			if (!(flag & int.TryParse(array3[1], out var result4)))
			{
				ICGIBJMKKJL.HCACLDKOOCC("解析副流派解锁条件时候出错, 配置: " + array[i]);
				continue;
			}
			IKHCLOADAIO value = new IKHCLOADAIO(result, result2, result3, result4);
			NKJNMAGHGDE.Add(result3, value);
		}
	}

	public void DAEMENFMJJM(DMPPHNAHLFH OHLLHOPBMBI)
	{
		switch (OHLLHOPBMBI.BPIKNFFNDBC)
		{
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffAddition:
			if (OHLLHOPBMBI.CENEPLBPAEH != null)
			{
				DAEMENFMJJM(OHLLHOPBMBI.CENEPLBPAEH);
			}
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffCountUpdate:
			if (OHLLHOPBMBI.JMAGOKPACPF != null)
			{
				DAEMENFMJJM(OHLLHOPBMBI.JMAGOKPACPF.BDLBLCAEKGM, OHLLHOPBMBI.JMAGOKPACPF.FLEJAHLLJLE, OHLLHOPBMBI.JMAGOKPACPF.PLOJGEPEHHL, NFOPALPLDKI: false);
			}
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffDelete:
			if (OHLLHOPBMBI.JDHODBNNNJO != null)
			{
				DAEMENFMJJM(OHLLHOPBMBI.JDHODBNNNJO, NFOPALPLDKI: true);
			}
			break;
		}
	}

	private void DAEMENFMJJM(MFBDLPIDKCB OCHPJOOGPJG, bool NFOPALPLDKI = false)
	{
		DAEMENFMJJM(OCHPJOOGPJG.BDLBLCAEKGM, OCHPJOOGPJG.FLEJAHLLJLE, OCHPJOOGPJG.PLOJGEPEHHL, NFOPALPLDKI);
	}

	public bool NLEBMAKAKJI(uint MDBGKGEPCJF)
	{
		return NKJNMAGHGDE.ContainsKey(MDBGKGEPCJF);
	}

	public void NIJCKENBIHJ()
	{
		EJCBONLLKJL.NIJCKENBIHJ();
		GKOCPPCFGLO = null;
		OKGJFALKIGM.Clear();
		DBGOLOGCEBL.NIJCKENBIHJ();
	}

	private void JCFLPPKDDDO(KHEAHIPIION BPPGFOMCOOJ, uint FJLPDJOIEAI, int CCFNJIAIHMB)
	{
		if (string.IsNullOrEmpty(BPPGFOMCOOJ.CCNKHOAEILO))
		{
			return;
		}
		string[] array = BPPGFOMCOOJ.CCNKHOAEILO.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (!uint.TryParse(array[i], out var result))
			{
				continue;
			}
			if (!DBGOLOGCEBL.KBJPCBGAOCI.TryGetValue(result, out var value))
			{
				value = new Dictionary<uint, int>();
				DBGOLOGCEBL.KBJPCBGAOCI.Add(result, value);
			}
			if (CCFNJIAIHMB == 0)
			{
				if (value.ContainsKey(FJLPDJOIEAI))
				{
					value.Remove(FJLPDJOIEAI);
				}
			}
			else
			{
				value.set_Item(FJLPDJOIEAI, CCFNJIAIHMB);
			}
			if (value.Count == 0)
			{
				DBGOLOGCEBL.KBJPCBGAOCI.Remove(result);
			}
		}
	}

	public void IJHFAOAOBNE(HAMDIOKCGCD BMMAPDMPOBK, JOINEEFKECC EGDBNFCGDDA, bool CHJDGFDBAOH)
	{
		GBAHOHHICCB = BMMAPDMPOBK;
		NNJELAHPNIH = EGDBNFCGDDA;
		APDEAGJFCDI = BMMAPDMPOBK?.APDEAGJFCDI ?? HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.None;
		KPMKCBDHEED = CHJDGFDBAOH;
	}

	public uint OCKGAEBLGKH(uint LDIHPMLFLFA)
	{
		uint result = 0u;
		foreach (uint item in LKPKEOCIFAI.JFAJFNOCONN.GetDataById(MNLCJPENFGD).KAPIAFCKDFL)
		{
			if (LDIHPMLFLFA < item)
			{
				result = item - LDIHPMLFLFA;
				break;
			}
		}
		return result;
	}

	public bool KIEELHCOLAO(uint MDBGKGEPCJF)
	{
		return MDBGKGEPCJF == MNLCJPENFGD;
	}

	private void DAEMENFMJJM(uint MKECHOHIFMD, uint DPPJFGLOLAL, uint GCIKAONGPHG, bool NFOPALPLDKI)
	{
		GLAEOGBHDCN dataById = LKPKEOCIFAI.JOLCLIENINI.GetDataById(DPPJFGLOLAL);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.PAPJDGEPNMB;
		if (num != 2 || !uint.TryParse(dataById.BLBAOLKJKLI, out var result))
		{
			return;
		}
		KHEAHIPIION dataById2 = LKPKEOCIFAI.KPJAKBIANHC.GetDataById(result);
		num = dataById2.PAPJDGEPNMB;
		if (num != 14)
		{
			return;
		}
		if (NFOPALPLDKI)
		{
			JCFLPPKDDDO(dataById2, MKECHOHIFMD, 0);
			return;
		}
		int cCFNJIAIHMB = (int)GCIKAONGPHG;
		if (dataById.DADDFKBKHGG == 1 || dataById.DADDFKBKHGG == 2)
		{
			cCFNJIAIHMB = -1;
		}
		JCFLPPKDDDO(dataById2, MKECHOHIFMD, cCFNJIAIHMB);
	}

	public uint FJIGIBEMGFF(uint PAPJDGEPNMB)
	{
		if (NEEBPPIPBBP.GKOCPPCFGLO != null && NEEBPPIPBBP.GKOCPPCFGLO.GBAHOHHICCB != null && NEEBPPIPBBP.GKOCPPCFGLO.GBAHOHHICCB.NNKDMPDBBEI != null && NEEBPPIPBBP.GKOCPPCFGLO.GBAHOHHICCB.NNKDMPDBBEI.Count > 0)
		{
			List<uint> list = NEEBPPIPBBP.AKFBPHIKGDJ.KCFJGOGNLNM(PAPJDGEPNMB);
			for (int i = 0; i < list.Count; i++)
			{
				if (NEEBPPIPBBP.GKOCPPCFGLO.GBAHOHHICCB.NNKDMPDBBEI.Contains(list.get_Item(i)))
				{
					return (uint)(i + 1);
				}
			}
		}
		return 0u;
	}

	public uint IFOIIEDEGLE(uint PAPJDGEPNMB)
	{
		OKGJFALKIGM.TryGetValue(PAPJDGEPNMB, out var value);
		return value;
	}

	public void JBPKCCPHNCO(EKHEIDDEGML DMLAAAJAFLL, bool CHJDGFDBAOH)
	{
		GKOCPPCFGLO = DMLAAAJAFLL;
		if (DMLAAAJAFLL != null)
		{
			IJHFAOAOBNE(DMLAAAJAFLL.GBAHOHHICCB, DMLAAAJAFLL.NNJELAHPNIH, CHJDGFDBAOH);
			if (DMLAAAJAFLL.ANFKPNGPCAG == null || DMLAAAJAFLL.ANFKPNGPCAG.Count <= 0)
			{
				return;
			}
			{
				foreach (MFBDLPIDKCB value in DMLAAAJAFLL.ANFKPNGPCAG.Values)
				{
					DAEMENFMJJM(value);
				}
				return;
			}
		}
		GBAHOHHICCB = null;
		DBGOLOGCEBL.NIJCKENBIHJ();
	}

	public void CCHNFCCDCCF(uint PAPJDGEPNMB, uint JJDBINEHHEK)
	{
		OKGJFALKIGM.set_Item(PAPJDGEPNMB, JJDBINEHHEK);
	}

	public uint IFOIIEDEGLE()
	{
		uint num = 0u;
		if (GBAHOHHICCB != null && GBAHOHHICCB.MMDABBJGEAC != 0 && LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(GBAHOHHICCB.MMDABBJGEAC).CGBPBKEOHLI < 5)
		{
			return num;
		}
		foreach (uint value in OKGJFALKIGM.Values)
		{
			num += value;
		}
		return num;
	}

	public bool IHPPHDNAJBJ()
	{
		return KPMKCBDHEED;
	}

	public void ONKJLEMGCNM()
	{
		NKJNMAGHGDE.Clear();
	}

	public void BAALNBHJLJK(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != MNLCJPENFGD)
		{
			ONKJLEMGCNM();
			MNLCJPENFGD = IHCHOJFOAAJ;
			if (MNLCJPENFGD != 0)
			{
				EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(MNLCJPENFGD);
				MIPNMNKCBFL(dataById.MHOKFANOKPG);
			}
		}
	}
}
