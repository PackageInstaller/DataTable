using System.Collections.Generic;
using System.IO;
using System.Threading;
using Framework.Runtime;

public class DLEPOEDNCIM : JCOLJOKIMOK
{
	private string OBCDNMKDLKB;

	private string FECPOGMBBIK;

	private string MOHDBNGJDJN;

	private string LHMKPBFNBDG;

	private string OKEKBCHPKAL;

	private string INDIIKJDNKN;

	private Dictionary<string, OBOJLHAINBO> PFKMEOOAHCM = new Dictionary<string, OBOJLHAINBO>(2048);

	private PCOHBDIKMPE KBKCDKDILHO;

	private DEPLDDGEGJN KELMLJEAMBN;

	private new volatile bool NJGKICPJIHN;

	private CancellationTokenSource DHMIKGOMCNN;

	private ANMBJPNCFOB NJKOELJKOJL;

	private void LPJKODEMDFM(object BPHHALPPCME)
	{
		CancellationToken fLJLLILPOHI = (CancellationToken)BPHHALPPCME;
		if (!fLJLLILPOHI.IsCancellationRequested)
		{
			MPPMDBPKEKK(fLJLLILPOHI);
			NHGOEMJBGAA(fLJLLILPOHI);
			BKEGBEPDHHM(fLJLLILPOHI);
		}
	}

	private void MPPMDBPKEKK(CancellationToken FLJLLILPOHI)
	{
		if (FLJLLILPOHI.IsCancellationRequested)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(8);
		foreach (string item in File.ReadLines(OKEKBCHPKAL))
		{
			if (FLJLLILPOHI.IsCancellationRequested)
			{
				break;
			}
			string[] array = item.Split(FOLNGIKNDAM.MGNBHHBDMLM);
			string text = array[0];
			long lAFMMFKCGPP = long.Parse(array[2]);
			OBOJLHAINBO value = default;
			string arg = MOHDBNGJDJN;
			if (array.Length >= 4)
			{
				string text2 = array[3];
				if (!dictionary.TryGetValue(text2, out var value2))
				{
					value2 = LHMKPBFNBDG + text2;
					dictionary.Add(text2, value2);
				}
				arg = value2;
			}
			string hDFJHJGLEGA = string.Format(text, arg);
			string text3 = string.Format(text, FECPOGMBBIK);
			value.HDFJHJGLEGA = hDFJHJGLEGA;
			value.BPOBEPCMNIC = text;
			value.ILGALCAHIDL = text3;
			value.LAFMMFKCGPP = lAFMMFKCGPP;
			value.DHJJFJMHEAJ = array[1];
			string fileName = Path.GetFileName(text3);
			PFKMEOOAHCM.Add(fileName, value);
		}
		foreach (KeyValuePair<string, OBOJLHAINBO> item2 in PFKMEOOAHCM)
		{
			if (FLJLLILPOHI.IsCancellationRequested)
			{
				break;
			}
			string key = item2.Key;
			OBOJLHAINBO value3 = item2.Value;
			KELMLJEAMBN?.FBPLJHHBNAL(key, value3);
			KBKCDKDILHO?.FBPLJHHBNAL(key, value3);
		}
	}

	public void KHPAAKJENMG()
	{
		FileSystemComponent dJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		KBKCDKDILHO = new PCOHBDIKMPE();
		KBKCDKDILHO.BDIADAMEEDL = PCOHBDIKMPE.FNHOKMNEGFO.VoiceType;
		if (NJKOELJKOJL is JHADPENEBJO jHADPENEBJO)
		{
			KBKCDKDILHO.KMMKJIJNEHA = jHADPENEBJO.GEADCPFGLDB;
			KBKCDKDILHO.BMMGBOGMLKI = jHADPENEBJO.KGGDKODDBPK();
		}
		KBKCDKDILHO.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
	}

	public Queue<OBOJLHAINBO> EBHEINDKDOK()
	{
		Queue<OBOJLHAINBO> queue = new Queue<OBOJLHAINBO>();
		if (KELMLJEAMBN != null)
		{
			foreach (OBOJLHAINBO item in KELMLJEAMBN.IIECBIBAEFF())
			{
				queue.Enqueue(item);
			}
		}
		if (KBKCDKDILHO != null)
		{
			foreach (OBOJLHAINBO item2 in KBKCDKDILHO.IIECBIBAEFF())
			{
				queue.Enqueue(item2);
			}
		}
		return queue;
	}

	public override void FANBMNGPLKC()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN?.Cancel();
		DHMIKGOMCNN = null;
	}

	public void IPPAFMDBMGM()
	{
		FileSystemComponent dJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		KELMLJEAMBN = new DEPLDDGEGJN();
		List<string> iMBDBDFDNLH = NJKOELJKOJL.MPLFBBBPGGE();
		KELMLJEAMBN.CACBHFDOLCO = iMBDBDFDNLH;
		KELMLJEAMBN.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
	}

	private void CBCCHLKNBFH()
	{
		if (NJKOELJKOJL.DPCMKELPGFE == ANMBJPNCFOB.DIIJJEMBOJK.DownloadCriware)
		{
			KHPAAKJENMG();
		}
		else if (NJKOELJKOJL.DPCMKELPGFE == ANMBJPNCFOB.DIIJJEMBOJK.DownloadBarrackAnim)
		{
			IPPAFMDBMGM();
		}
		else if (NJKOELJKOJL.DPCMKELPGFE == ANMBJPNCFOB.DIIJJEMBOJK.DownloadStoryChapter)
		{
			KDGBKBPNJNK();
		}
		else if (NJKOELJKOJL.DPCMKELPGFE == ANMBJPNCFOB.DIIJJEMBOJK.DownloadAll)
		{
			LFFNPCOHINC();
		}
	}

	public void LFFNPCOHINC()
	{
		FileSystemComponent dJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		if (NJKOELJKOJL is KGDDHPAALHE kGDDHPAALHE)
		{
			List<string> iMBDBDFDNLH = kGDDHPAALHE.FMACGFDPPOH();
			KELMLJEAMBN = new DEPLDDGEGJN();
			KELMLJEAMBN.CACBHFDOLCO = iMBDBDFDNLH;
			KELMLJEAMBN.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
			KBKCDKDILHO = new PCOHBDIKMPE();
			KBKCDKDILHO.BDIADAMEEDL = PCOHBDIKMPE.FNHOKMNEGFO.All;
			KBKCDKDILHO.KMMKJIJNEHA = kGDDHPAALHE.GEADCPFGLDB;
			KBKCDKDILHO.EJHOFFMLLEP = kGDDHPAALHE.BDIIJLNKHFH();
			KBKCDKDILHO.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
		}
	}

	private void BKEGBEPDHHM(CancellationToken FLJLLILPOHI)
	{
		Queue<OBOJLHAINBO> mNAMDMFBPIF = EBHEINDKDOK();
		KELMLJEAMBN?.GMCLLBHDDGA();
		KBKCDKDILHO?.GMCLLBHDDGA();
		NJKOELJKOJL.EJMKLEDEAGM(mNAMDMFBPIF);
		NJGKICPJIHN = true;
	}

	public override void Start()
	{
		NJGKICPJIHN = false;
		string path = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		OKEKBCHPKAL = Path.Combine(path, "Version_CustomDownload.txt");
		OBCDNMKDLKB = FFHMEDHDOCG.AFCJHBHEIOE();
		MOHDBNGJDJN = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{ClientConfig.ResVersion.Res}";
		LHMKPBFNBDG = FFHMEDHDOCG.BHGBKIDALJL() + FFHMEDHDOCG.MKPLGHLIBOA;
		FECPOGMBBIK = Path.Combine(OBCDNMKDLKB, FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		CBCCHLKNBFH();
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(LPJKODEMDFM, DHMIKGOMCNN.Token);
	}

	public void KDGBKBPNJNK()
	{
		FileSystemComponent dJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		KBKCDKDILHO = new PCOHBDIKMPE();
		KBKCDKDILHO.BDIADAMEEDL = PCOHBDIKMPE.FNHOKMNEGFO.Chapter;
		KBKCDKDILHO.EJHOFFMLLEP = (NJKOELJKOJL as EMBCLCCNIJC).BDIIJLNKHFH();
		KBKCDKDILHO.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
	}

	public override void GCOIBHGFMOC()
	{
		DHMIKGOMCNN?.Cancel();
		DHMIKGOMCNN = null;
		KELMLJEAMBN?.GCOIBHGFMOC();
		KELMLJEAMBN = null;
		KBKCDKDILHO?.GCOIBHGFMOC();
		KBKCDKDILHO = null;
	}

	public override void EKELMLFAEFL()
	{
	}

	private void NHGOEMJBGAA(CancellationToken FLJLLILPOHI)
	{
		if (!FLJLLILPOHI.IsCancellationRequested)
		{
			KBKCDKDILHO?.KKLOBPJDPKO();
			KELMLJEAMBN?.KKLOBPJDPKO();
		}
	}

	public DLEPOEDNCIM(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}

	public override bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}
}
