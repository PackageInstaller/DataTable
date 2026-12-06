using System.Collections.Generic;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMGPIFHMCDA : CJJDIKOABOG
{
	private const float BGHLGOBPMIE = 54f;

	private const float GKFCJCKKPPM = 12f;

	private DFOIFJAPJLD PFCFBMGOGMH;

	private ENFIOAKMCCJ DIKNMMFLOBG;

	private NPEGAJGEEPN CDGBAEPALBG;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>(48);

	private uint HCDMIACOOHH;

	private bool JDEEIAAEGJK;

	private const uint EICHCGEOEKJ = 0u;

	private const uint HCGBILICAMO = 0u;

	private const uint COHIHPHDFNJ = 0u;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollRect CAIECOMPLCA;

	private SuperChatScrollerController OCEJIAPNLPF;

	private uint DLLNHEHNJLO
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override UniTask ABFGFMNBKDO()
	{
		PFCFBMGOGMH.CLHAGDDCMCF();
		return base.ABFGFMNBKDO();
	}

	protected override void JCIJBBHKLCP()
	{
	}

	private void EKCABJAEPLL(EDIICGIBCKP OIAPNLFMIFI, AMNFKBNDFOA MBGNAOPMGKG)
	{
		if (MBGNAOPMGKG.BJHIGAPDGBP == 21)
		{
			OIAPNLFMIFI.CCHKDJLOIGI();
		}
	}

	private void JBGDPHPCAAL()
	{
		AFNGPMOHCIG.Clear();
		DIKNMMFLOBG.LCDPGLOIAGK(AFNGPMOHCIG, 0u);
		CDGBAEPALBG.LCDPGLOIAGK(AFNGPMOHCIG, 0u, 0u);
		CAGGKNLIGLH.GHKMKEMEILM(AFNGPMOHCIG, DLLNHEHNJLO);
		PFCFBMGOGMH.OBFAONABLCH(AFNGPMOHCIG);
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
				aMNFKBNDFOA.JMMIOGKNOAD.IMBDBDFDNLH = DOIAAKIFOEE.NCHKIAGPHFK(eGEBICHCFIF.PEPBEAFNFPJ);
				PFCFBMGOGMH.HIOEGHOIIOD((int)eGEBICHCFIF.IHCHOJFOAAJ);
			}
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

	protected override UniTask HAPIHHEIADM()
	{
		return base.HAPIHHEIADM();
	}

	public void LIBJFNOMMCE(bool NMBFAHLNFFF)
	{
		PFCFBMGOGMH?.LIBJFNOMMCE(NMBFAHLNFFF);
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
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CAIECOMPLCA = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect");
		OCEJIAPNLPF = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_Options");
	}

	public override void OOBMAFNFHCM()
	{
		if (!JDEEIAAEGJK && PFCFBMGOGMH != null)
		{
			DIKNMMFLOBG.PCPEGGNLDLG();
			CDGBAEPALBG.PCPEGGNLDLG();
			PFCFBMGOGMH.LHJOGKCFBBF();
		}
	}

	public GMGPIFHMCDA(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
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
		PFCFBMGOGMH.ILOHKODCKFD = EKCABJAEPLL;
		DIKNMMFLOBG = new ENFIOAKMCCJ(PFCFBMGOGMH);
		CDGBAEPALBG = new NPEGAJGEEPN(PFCFBMGOGMH);
		DIKNMMFLOBG.ANJPDGACMLO = CDGBAEPALBG.CHMHOGFNKGD;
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
}
