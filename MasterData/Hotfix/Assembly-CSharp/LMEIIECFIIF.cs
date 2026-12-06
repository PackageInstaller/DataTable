using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Framework.Runtime;

public class LMEIIECFIIF
{
	protected string OBCDNMKDLKB;

	protected string FECPOGMBBIK;

	protected string MOHDBNGJDJN;

	protected string LHMKPBFNBDG;

	protected string OKEKBCHPKAL;

	protected string INDIIKJDNKN;

	private Dictionary<string, OBOJLHAINBO> PFKMEOOAHCM = new Dictionary<string, OBOJLHAINBO>(2048);

	[CompilerGenerated]
	private HHAMNODDPIJ PPLOAHCGDKB__BackingField;

	protected KKCLODAPGED KBKCDKDILHO;

	private volatile bool NJGKICPJIHN;

	private CancellationTokenSource DHMIKGOMCNN;

	public HHAMNODDPIJ KELMLJEAMBN
	{
		[CompilerGenerated]
		get
		{
			return PPLOAHCGDKB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PPLOAHCGDKB__BackingField = value;
		}
	}

	public void Start()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(LPJKODEMDFM, DHMIKGOMCNN.Token);
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public Queue<OBOJLHAINBO> BABDOFJJGGE()
	{
		return KBKCDKDILHO.IIECBIBAEFF();
	}

	public void FLKHFKCODLD()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN?.Cancel();
		DHMIKGOMCNN = null;
	}

	public virtual void LPGHBBNLIFA()
	{
		OBCDNMKDLKB = FFHMEDHDOCG.AFCJHBHEIOE();
		MOHDBNGJDJN = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{ClientConfig.ResVersion.Res}";
		LHMKPBFNBDG = FFHMEDHDOCG.BHGBKIDALJL() + FFHMEDHDOCG.MKPLGHLIBOA;
		FECPOGMBBIK = Path.Combine(OBCDNMKDLKB, FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		INDIIKJDNKN = Path.Combine(OBCDNMKDLKB, "Version_D1.txt");
		OKEKBCHPKAL = Path.Combine(OBCDNMKDLKB, "Version_D.txt");
		FileSystemComponent dJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		KELMLJEAMBN = new HHAMNODDPIJ();
		KELMLJEAMBN.EJJHLOPMGLG = FFHMEDHDOCG.MKPLGHLIBOA;
		KELMLJEAMBN.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
		KBKCDKDILHO = new KKCLODAPGED();
		KBKCDKDILHO.EJJHLOPMGLG = FFHMEDHDOCG.MKPLGHLIBOA;
		KBKCDKDILHO.LPGHBBNLIFA(dJHPIELCLFK, FECPOGMBBIK);
	}

	public Dictionary<string, OBOJLHAINBO> MINDBLCMANE()
	{
		return PFKMEOOAHCM;
	}

	public virtual void GCOIBHGFMOC()
	{
		DHMIKGOMCNN?.Cancel();
		DHMIKGOMCNN = null;
		KELMLJEAMBN?.GCOIBHGFMOC();
		KELMLJEAMBN = null;
		KBKCDKDILHO?.GCOIBHGFMOC();
		KBKCDKDILHO = null;
	}

	private void NHGOEMJBGAA(CancellationToken FLJLLILPOHI)
	{
		if (!FLJLLILPOHI.IsCancellationRequested)
		{
			KELMLJEAMBN.KKLOBPJDPKO();
			KBKCDKDILHO.KKLOBPJDPKO();
		}
	}

	private void LPJKODEMDFM(object BPHHALPPCME)
	{
		CancellationToken fLJLLILPOHI = (CancellationToken)BPHHALPPCME;
		if (!fLJLLILPOHI.IsCancellationRequested)
		{
			NDIBBOCHBPG();
			MPPMDBPKEKK(fLJLLILPOHI);
			NHGOEMJBGAA(fLJLLILPOHI);
			GMCLLBHDDGA(fLJLLILPOHI);
			NJGKICPJIHN = true;
		}
	}

	public Queue<OBOJLHAINBO> DONEGLCKHFN()
	{
		return KELMLJEAMBN.IIECBIBAEFF();
	}

	protected virtual void GMCLLBHDDGA(CancellationToken FLJLLILPOHI)
	{
		if (!FLJLLILPOHI.IsCancellationRequested)
		{
			KELMLJEAMBN?.GMCLLBHDDGA();
			KBKCDKDILHO?.GMCLLBHDDGA();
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
		if (FLJLLILPOHI.IsCancellationRequested)
		{
			return;
		}
		if (File.Exists(INDIIKJDNKN))
		{
			foreach (string item2 in File.ReadLines(INDIIKJDNKN))
			{
				if (FLJLLILPOHI.IsCancellationRequested)
				{
					break;
				}
				string[] array2 = item2.Split(FOLNGIKNDAM.MGNBHHBDMLM);
				if (array2.Length >= 3)
				{
					OBOJLHAINBO.COPIBFDNLLC nEIDNKFENOL = default;
					string text4 = array2[0];
					nEIDNKFENOL.AEBLALNFAHP = string.Format(text4, MOHDBNGJDJN);
					nEIDNKFENOL.BPOBEPCMNIC = text4;
					nEIDNKFENOL.GOKPNPOEGEA = string.Format(text4, FECPOGMBBIK) + "_diff";
					nEIDNKFENOL.EPFEHJOOPNG = long.Parse(array2[2]);
					nEIDNKFENOL.DHJJFJMHEAJ = array2[1];
					string fileName2 = Path.GetFileName(text4);
					if (PFKMEOOAHCM.TryGetValue(fileName2, out var value3))
					{
						value3.NEIDNKFENOL = nEIDNKFENOL;
						PFKMEOOAHCM.set_Item(fileName2, value3);
					}
				}
			}
		}
		foreach (KeyValuePair<string, OBOJLHAINBO> item3 in PFKMEOOAHCM)
		{
			if (FLJLLILPOHI.IsCancellationRequested)
			{
				break;
			}
			string key = item3.Key;
			OBOJLHAINBO value4 = item3.Value;
			KELMLJEAMBN.FBPLJHHBNAL(key, value4);
			KBKCDKDILHO.FBPLJHHBNAL(key, value4);
		}
	}

	private void NDIBBOCHBPG()
	{
		DDDLCOPCDDI dDDLCOPCDDI = new DDDLCOPCDDI();
		dDDLCOPCDDI.MPCNKJNKGOL(OBCDNMKDLKB, ResUtils.CGCMFKDBFJI);
		KELMLJEAMBN.ADLDIBAGEKP(dDDLCOPCDDI);
		KBKCDKDILHO.ADLDIBAGEKP(dDDLCOPCDDI);
	}
}
