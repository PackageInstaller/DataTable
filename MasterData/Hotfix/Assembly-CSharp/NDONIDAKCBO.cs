using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class NDONIDAKCBO : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private IIGGAODNBHF AJFFIPEEMKH;

	private const int BJDGKEBDDPA = 2;

	private int FEGNFNGPGNF;

	private List<Tuple<uint, uint>> JJDEBDKGKCM;

	private Dictionary<uint, int> AIFBMGNFOKP;

	private Dictionary<uint, int> ICPIINMLLCE;

	private List<uint> LBLIBFDCMJO;

	private void INJNJLEJAHD(FEJPFCACMMI JDPMMFNPPLD, EOICOPLMKAL HFFBNOLPGEK, uint AFGIIBLMMGI)
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JDPMMFNPPLD.BJHIGAPDGBP, MDNIILLFDAD: false, 0L);
		AIFBMGNFOKP.TryGetValue(JDPMMFNPPLD.IHCHOJFOAAJ, out var value);
		if (num > value)
		{
			return;
		}
		new FGHHOEEDNHB(UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Supply/SupplyBoxBuyItem.prefab", MOAEJIFDJCF: false), AJFFIPEEMKH.ONCLCAIBHNB, worldPositionStays: false).transform).PKBKGFGNFBL((uint)HFFBNOLPGEK.IHCHOJFOAAJ, JDPMMFNPPLD, ICPIINMLLCE);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AFGIIBLMMGI);
		if (oIJFLKHENML != null)
		{
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(oIJFLKHENML.CGAJBPEBJML);
			if (dataById != null)
			{
				FEGNFNGPGNF += (int)dataById.IAFBGHFNOMM * ICPIINMLLCE.get_Item(AFGIIBLMMGI) * (int)JDPMMFNPPLD.DLJDAGICBAK;
			}
			JJDEBDKGKCM.Add(Tuple.Create(oIJFLKHENML.CGAJBPEBJML, JDPMMFNPPLD.DLJDAGICBAK));
		}
	}

	private void HOLNGGADBOO()
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(2u, MDNIILLFDAD: false, 0L);
		if (FEGNFNGPGNF > num)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80315L).EIMFKKINHMG));
			return;
		}
		foreach (Tuple<uint, uint> item in JJDEBDKGKCM)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(item.Item1, (ushort)item.Item2, OBJDJIMFGIO);
		}
	}

	private void MPCNKJNKGOL(bool DOOFHBMLODO)
	{
		int num = (int)((!DOOFHBMLODO) ? 1 : LKPKEOCIFAI.FNDKCHDODEH.DAAFICOGIBK);
		foreach (uint item in LBLIBFDCMJO)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item);
			if (eOICOPLMKAL == null)
			{
				continue;
			}
			uint num2 = eOICOPLMKAL.OKPIFHHGFAN;
			FEJPFCACMMI dataById = LKPKEOCIFAI.BGHJFEJJFNB.GetDataById(num2);
			if (dataById != null && !dataById.IDLBBPIBMEO)
			{
				if (AIFBMGNFOKP.TryGetValue(dataById.IHCHOJFOAAJ, out var _))
				{
					AIFBMGNFOKP.set_Item(dataById.IHCHOJFOAAJ, AIFBMGNFOKP.get_Item(dataById.IHCHOJFOAAJ) + num);
				}
				else
				{
					AIFBMGNFOKP.set_Item(dataById.IHCHOJFOAAJ, num);
				}
				int num3 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById.IHCHOJFOAAJ, MDNIILLFDAD: false, 0L);
				if (num3 < AIFBMGNFOKP.get_Item(dataById.IHCHOJFOAAJ))
				{
					ICPIINMLLCE.set_Item(dataById.IHCHOJFOAAJ, AIFBMGNFOKP.get_Item(dataById.IHCHOJFOAAJ) - num3);
				}
			}
		}
		foreach (uint item2 in LBLIBFDCMJO)
		{
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item2);
			if (eOICOPLMKAL2 != null)
			{
				uint num4 = eOICOPLMKAL2.OKPIFHHGFAN;
				FEJPFCACMMI dataById2 = LKPKEOCIFAI.BGHJFEJJFNB.GetDataById(num4);
				if (dataById2 != null && !dataById2.IDLBBPIBMEO)
				{
					INJNJLEJAHD(dataById2, eOICOPLMKAL2, num4);
				}
			}
		}
		if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(2u, MDNIILLFDAD: false, 0L) < FEGNFNGPGNF)
		{
			AJFFIPEEMKH.LBFIFONDBJF.text = $"<color=#FF5E41>{FEGNFNGPGNF}</color>";
		}
		else
		{
			AJFFIPEEMKH.LBFIFONDBJF.text = FEGNFNGPGNF.ToString();
		}
	}

	private void OBJDJIMFGIO(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80313L).EIMFKKINHMG));
			FEDEEEMEKGJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(101130u, this);
		}
	}

	public NDONIDAKCBO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Not a type handle*/;
	}

	protected override void INBCAKGPCNG()
	{
	}

	private void JOLABLNNLPK()
	{
		Singleton<AccountNetCmdHandler>.Instance.PNHGHLHGKFJ(2u);
		FEDEEEMEKGJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(101130u, this);
	}

	private void FEDEEEMEKGJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		MODICEEOPPK();
		base.FALCDMCOLAO();
		LBLIBFDCMJO = null;
		AIFBMGNFOKP = null;
		ICPIINMLLCE = null;
		JJDEBDKGKCM = null;
	}

	private void BKLNOBHICGJ()
	{
		AJFFIPEEMKH.PJMPPHACKOG.onClick.AddListener(FEDEEEMEKGJ);
		AJFFIPEEMKH.GHHOGAGJKKM.onClick.AddListener(HOLNGGADBOO);
		AJFFIPEEMKH.FBJCPGILIEG.onClick.AddListener(JOLABLNNLPK);
	}

	protected override void FAGHHFMMNLH()
	{
		AJFFIPEEMKH = new IIGGAODNBHF(KMJIHGABOMM);
		object[] array = MDOEPDEILIN as object[];
		LBLIBFDCMJO = (List<uint>)array[0];
		bool dOOFHBMLODO = (bool)array[1];
		JJDEBDKGKCM = new List<Tuple<uint, uint>>();
		AIFBMGNFOKP = new Dictionary<uint, int>();
		ICPIINMLLCE = new Dictionary<uint, int>();
		BKLNOBHICGJ();
		MPCNKJNKGOL(dOOFHBMLODO);
		CGLLHCLOKML();
	}

	private void CGLLHCLOKML()
	{
		if (HFAKLOGEFPC == KOOODOBOGBA.OFPKOLFGBEM.Default)
		{
			AJFFIPEEMKH.NMEKBPHPFCJ.text = HOMJKCMHFCE.OEFJKLGKDEC(903290);
			AJFFIPEEMKH.IIIECBFBPJB.text = HOMJKCMHFCE.OEFJKLGKDEC(903291);
		}
	}

	private void MODICEEOPPK()
	{
		AJFFIPEEMKH.PJMPPHACKOG.onClick.RemoveListener(FEDEEEMEKGJ);
		AJFFIPEEMKH.GHHOGAGJKKM.onClick.RemoveListener(HOLNGGADBOO);
		AJFFIPEEMKH.FBJCPGILIEG.onClick.RemoveListener(JOLABLNNLPK);
	}
}
