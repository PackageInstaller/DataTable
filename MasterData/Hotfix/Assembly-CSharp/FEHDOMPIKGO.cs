using System.Collections.Generic;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEHDOMPIKGO : CJJDIKOABOG
{
	private DFOIFJAPJLD PFCFBMGOGMH;

	private IEIKKIAMDII HGFMHNIMMDL;

	private NAHADAKFLOF EDHICPCGGGO;

	private HIIPMCCGABE BKMNOJEFEKD;

	private CCAGAOCHNBE FEHFJCMGNLF;

	private CDMCAFHLLCG PFBMHOKEIFP;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>(96);

	private uint HCDMIACOOHH;

	private bool JDEEIAAEGJK;

	private const float BGHLGOBPMIE = 54f;

	private const float GKFCJCKKPPM = 12f;

	private const uint MLONFNPMBJN = 0u;

	private const uint BIBGIOIHEMG = 1u;

	private const uint PCNJJKGAEJL = 0u;

	private const uint MAKNBDBHCKF = 0u;

	private const uint FHKMPAIPIKC = 0u;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollRect CAIECOMPLCA;

	private SuperChatScrollerController OCEJIAPNLPF;

	private uint DLLNHEHNJLO
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void PHJNOONAKID(DNPKFIHHJJF DONIJOKCEHD)
	{
		uint num = FOLBEJIGNMM(DONIJOKCEHD);
		if (num != 0 && !JDEEIAAEGJK && PFCFBMGOGMH != null)
		{
			if (OCJJGAOBAFC.gameObject.activeInHierarchy)
			{
				PFCFBMGOGMH.IJDMJKECGOC(num);
			}
			else
			{
				HCDMIACOOHH = num;
			}
		}
	}

	public override void OOBMAFNFHCM()
	{
		if (!JDEEIAAEGJK && PFCFBMGOGMH != null)
		{
			HGFMHNIMMDL.PCPEGGNLDLG();
			EDHICPCGGGO.PCPEGGNLDLG();
			BKMNOJEFEKD.PCPEGGNLDLG();
			FEHFJCMGNLF.PCPEGGNLDLG();
			PFBMHOKEIFP.PCPEGGNLDLG();
			PFCFBMGOGMH.LHJOGKCFBBF();
		}
	}

	public FEHDOMPIKGO(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JLKODOKJPJH pDFHJOCFOHM = new JLKODOKJPJH
		{
			PBACLEGONIP = 66f,
			FPMFKFJGAOF = Mathf.FloorToInt(108f),
			GOMMLKDBJKC = Mathf.FloorToInt(108f),
			CAEACJCOCNL = Mathf.FloorToInt(81f),
			MPBHDGCLCLB = Mathf.FloorToInt(81f)
		};
		PFCFBMGOGMH = new DFOIFJAPJLD(OCEJIAPNLPF, CIKOMNEDFOD as OOKFJGMHLJB, pDFHJOCFOHM);
		HGFMHNIMMDL = new IEIKKIAMDII();
		EDHICPCGGGO = new NAHADAKFLOF(PFCFBMGOGMH);
		BKMNOJEFEKD = new HIIPMCCGABE(PFCFBMGOGMH);
		FEHFJCMGNLF = new CCAGAOCHNBE(PFCFBMGOGMH);
		PFBMHOKEIFP = new CDMCAFHLLCG(PFCFBMGOGMH);
		JBGDPHPCAAL();
		Singleton<MessageSystemEx>.Instance.AddListener(5010u, MMNDBIBDNPC);
	}

	private uint FOLBEJIGNMM(DNPKFIHHJJF FGHHPIMCHHK)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0002: ldarg 2 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: ldloca 47 (out-of-bounds)*/;
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void JBGDPHPCAAL()
	{
		AFNGPMOHCIG.Clear();
		HGFMHNIMMDL.LCDPGLOIAGK(AFNGPMOHCIG, 0u);
		EDHICPCGGGO.LCDPGLOIAGK(AFNGPMOHCIG, 1u);
		BKMNOJEFEKD.LCDPGLOIAGK(AFNGPMOHCIG, 0u);
		FEHFJCMGNLF.LCDPGLOIAGK(AFNGPMOHCIG, 0u);
		PFBMHOKEIFP.LCDPGLOIAGK(AFNGPMOHCIG, 0u);
		CAGGKNLIGLH.GHKMKEMEILM(AFNGPMOHCIG, DLLNHEHNJLO);
		PFCFBMGOGMH.OBFAONABLCH(AFNGPMOHCIG);
	}

	protected override void JCIJBBHKLCP()
	{
	}

	private void MMNDBIBDNPC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JDEEIAAEGJK || PFCFBMGOGMH == null)
		{
			return;
		}
		EGEBICHCFIF eGEBICHCFIF = DOIAAKIFOEE.DFAGEAKKMCP((uint)IHIJNGMLPPK.NGKDJOAJPGD);
		if (eGEBICHCFIF != null)
		{
			AMNFKBNDFOA aMNFKBNDFOA = PFCFBMGOGMH.DONPFNIKPPP((int)eGEBICHCFIF.IHCHOJFOAAJ);
			if (aMNFKBNDFOA?.JMMIOGKNOAD != null)
			{
				aMNFKBNDFOA.JMMIOGKNOAD.IMBDBDFDNLH = MOLJFGOOGKM.GBEKPNAIODO(eGEBICHCFIF);
				PFCFBMGOGMH.HIOEGHOIIOD((int)eGEBICHCFIF.IHCHOJFOAAJ);
			}
		}
	}

	protected override UniTask ABFGFMNBKDO()
	{
		PFCFBMGOGMH.CLHAGDDCMCF();
		return base.ABFGFMNBKDO();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CAIECOMPLCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		OCEJIAPNLPF = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_Options");
	}

	protected override UniTask HAPIHHEIADM()
	{
		return base.HAPIHHEIADM();
	}

	protected override void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
		base.MOMDEMJBBCE(JPPCPLHNDAK, IFBAPAGJAPD);
		if (IFBAPAGJAPD && !JDEEIAAEGJK && PFCFBMGOGMH != null)
		{
			PFCFBMGOGMH.GBEAJJBJIEI();
			if (HCDMIACOOHH != 0)
			{
				PFCFBMGOGMH.IJDMJKECGOC(HCDMIACOOHH);
				HCDMIACOOHH = 0u;
			}
			EDHICPCGGGO.ICILOKCDBIF();
		}
	}

	protected override void IBFLLHDMMKE()
	{
		JDEEIAAEGJK = true;
		Singleton<MessageSystemEx>.Instance.RemoveListener(5010u, MMNDBIBDNPC);
		PFCFBMGOGMH?.GCOIBHGFMOC();
		PFCFBMGOGMH = null;
		base.IBFLLHDMMKE();
	}

	public void LIBJFNOMMCE(bool NMBFAHLNFFF)
	{
		PFCFBMGOGMH?.LIBJFNOMMCE(NMBFAHLNFFF);
	}
}
