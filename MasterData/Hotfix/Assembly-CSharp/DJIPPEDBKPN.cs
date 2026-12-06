using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using CommonFrameWork;
using Framework.Runtime;
using LogEngine;
using StaticTable;
using UnityEngine;

public class DJIPPEDBKPN
{
	private readonly GBDPDBMBIHC JKENNFEHHCF = new GBDPDBMBIHC();

	private string HKJABDNMBNG;

	private const int PGPJNOKHNOK = 5;

	private Queue<OBOJLHAINBO> CDAMOFNMLGG = new Queue<OBOJLHAINBO>();

	private Dictionary<int, OBOJLHAINBO> CFEKKFKCCMA = new Dictionary<int, OBOJLHAINBO>();

	private Dictionary<string, int> LDMNBGDONHI = new Dictionary<string, int>();

	private Dictionary<int, MPMPHOOPMFP> ADCBAGAGDPJ = new Dictionary<int, MPMPHOOPMFP>();

	private List<MPMPHOOPMFP> ELOOIIFAJJL = new List<MPMPHOOPMFP>();

	private bool AHCJJOMEBMD;

	private JBMGDGGGIDD BGFPPHIAAMD;

	private bool NJGKICPJIHN;

	private bool FOIGLJFCNJI;

	[CompilerGenerated]
	private long OCAAKGBNIGN__BackingField;

	private long OOLEFEBMBLM;

	public long MHJCBJMOKAC
	{
		[CompilerGenerated]
		get
		{
			return OCAAKGBNIGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OCAAKGBNIGN__BackingField = value;
		}
	}

	public long PBHJOKJHEIF => MHJCBJMOKAC - OOLEFEBMBLM;

	private void PIMOHFGMGNE(object KLEKEKBHFIK, OKFFFBBGEJI FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			MPMPHOOPMFP value2 = value;
			value2.EPFEINIJADM = FJOHFBDLKDH.IKEMJHFGGOA;
			ADCBAGAGDPJ.set_Item(FJOHFBDLKDH.ADKKCCMNPCJ, value2);
		}
	}

	private void CMHFBMJEHGA()
	{
		if (OOLEFEBMBLM != 0L && ResUtils.PGMMPLOMAHH() && !ResUtils.MNEAMPHDGCL)
		{
			AHCJJOMEBMD = true;
			FANBMNGPLKC();
			ResUtils.LBFEOLIAHPE((object BPHHALPPCME) =>
			{
				AHCJJOMEBMD = false;
				ResUtils.MNEAMPHDGCL = true;
				EKELMLFAEFL();
			}, (object BPHHALPPCME) =>
			{
				FOIGLJFCNJI = true;
				AHCJJOMEBMD = false;
			}, (ulong)OOLEFEBMBLM);
		}
	}

	public void PHGNFJJBOFH()
	{
		long num = 0L;
		long num2 = 0L;
		foreach (OBOJLHAINBO item in CDAMOFNMLGG)
		{
			num += item.EPFEHJOOPNG;
		}
		foreach (KeyValuePair<int, OBOJLHAINBO> item2 in CFEKKFKCCMA)
		{
			num += item2.Value.EPFEHJOOPNG;
		}
		foreach (KeyValuePair<int, MPMPHOOPMFP> item3 in ADCBAGAGDPJ)
		{
			num2 += item3.Value.CLHLDHJBMIK.EPFEHJOOPNG - item3.Value.EPFEINIJADM;
		}
		OOLEFEBMBLM = num + num2;
	}

	private void LOPJPBNANGG(object KLEKEKBHFIK, ADFCBOHJHDB FJOHFBDLKDH)
	{
		LoggerHelper.Info(" DownloadFileError " + FJOHFBDLKDH.HLJNMHALGDL);
		if (!ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			return;
		}
		ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
		if (LDMNBGDONHI.TryGetValue(value.CLHLDHJBMIK.BPOBEPCMNIC, out var value2))
		{
			value2++;
			LoggerHelper.Info($" downloadfile {value.CLHLDHJBMIK.BPOBEPCMNIC} count {value2}   errormsg {FJOHFBDLKDH.HLJNMHALGDL}");
			if (value2 <= 3 || (FJOHFBDLKDH.HLJNMHALGDL.Contains("Timeout") && value2 < 10))
			{
				IHOCPNJPALG(value.CLHLDHJBMIK);
				LDMNBGDONHI.set_Item(value.CLHLDHJBMIK.BPOBEPCMNIC, value2);
			}
			else
			{
				LDMNBGDONHI.set_Item(value.CLHLDHJBMIK.BPOBEPCMNIC, 0);
				MOAPBPBHLDL();
			}
		}
		else
		{
			LoggerHelper.Info(" downloadfile " + value.CLHLDHJBMIK.BPOBEPCMNIC + " count  " + FJOHFBDLKDH.HLJNMHALGDL);
			LDMNBGDONHI.Add(value.CLHLDHJBMIK.BPOBEPCMNIC, 1);
			IHOCPNJPALG(value.CLHLDHJBMIK);
		}
	}

	private void BEPBIBFBOHC()
	{
		if (CDAMOFNMLGG.Count > 0)
		{
			OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	private void KDMOOPENHBA(MPMPHOOPMFP IJIACAFDKKG)
	{
		if (BGFPPHIAAMD != null)
		{
			if (IJIACAFDKKG.CLHLDHJBMIK.EGENFPPNOPC)
			{
				BGFPPHIAAMD.BCIONBEEPJC(IJIACAFDKKG.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(IJIACAFDKKG.CLHLDHJBMIK.NEIDNKFENOL.DHJJFJMHEAJ));
			}
			else
			{
				BGFPPHIAAMD.BCIONBEEPJC(IJIACAFDKKG.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(IJIACAFDKKG.DHJJFJMHEAJ));
			}
		}
	}

	private void EFKKJILNHHJ(object KLEKEKBHFIK, KKLHGHOHIFL FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			JKENNFEHHCF.ADGGLKKKMBD(value);
			BEPBIBFBOHC();
		}
	}

	private void FDPDAKJBCLF(Queue<OBOJLHAINBO> KONBIEMMDPB)
	{
		CDAMOFNMLGG = KONBIEMMDPB;
		NIFFBGAIGGE(CDAMOFNMLGG);
		int num = ((CDAMOFNMLGG.Count > 5) ? 5 : CDAMOFNMLGG.Count);
		for (int i = 0; i < num; i++)
		{
			OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	private void AKDKGKBFKDK()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= EFKKJILNHHJ;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= LOPJPBNANGG;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE -= EEBILBAFPJM;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= PIMOHFGMGNE;
	}

	[CompilerGenerated]
	private void OKNJAMFHNII(object BPHHALPPCME)
	{
		AHCJJOMEBMD = false;
		FOIGLJFCNJI = true;
	}

	[CompilerGenerated]
	private void FKGGKACLGCE(object BPHHALPPCME)
	{
		FOIGLJFCNJI = true;
		AHCJJOMEBMD = false;
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public void Start(List<OBOJLHAINBO> BCPEIMDHLLO)
	{
		MPCNKJNKGOL();
		Queue<OBOJLHAINBO> queue = new Queue<OBOJLHAINBO>();
		for (int i = 0; i < BCPEIMDHLLO.Count; i++)
		{
			OBOJLHAINBO item = BCPEIMDHLLO.get_Item(i);
			if (item.EGENFPPNOPC)
			{
				item.NEIDNKFENOL.GOKPNPOEGEA = string.Format(item.BPOBEPCMNIC, HKJABDNMBNG) + "_diff";
			}
			else
			{
				item.ILGALCAHIDL = string.Format(item.BPOBEPCMNIC, HKJABDNMBNG);
			}
			queue.Enqueue(item);
		}
		FDPDAKJBCLF(queue);
	}

	public void EKELMLFAEFL()
	{
		EBBABHHACCA();
	}

	public void FANBMNGPLKC()
	{
		COKCCMIBCIG();
	}

	public void GCOIBHGFMOC()
	{
		AKDKGKBFKDK();
		COKCCMIBCIG();
		CDAMOFNMLGG.Clear();
		if (BGFPPHIAAMD != null)
		{
			try
			{
				EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>()?.EHELIGCLBBL(BGFPPHIAAMD, JPBKGJINIHD: false);
				BGFPPHIAAMD = null;
			}
			catch (Exception ex)
			{
				Debug.LogError("Release m_DownloadPreResVersionIndex error " + ex.Message);
			}
		}
		NJGKICPJIHN = false;
	}

	private void OEBPFPGPADC(MPMPHOOPMFP IJIACAFDKKG)
	{
		OBOJLHAINBO cLHLDHJBMIK = IJIACAFDKKG.CLHLDHJBMIK;
		if (CFEKKFKCCMA.Count < 5)
		{
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(cLHLDHJBMIK.GOKPNPOEGEA, cLHLDHJBMIK.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, cLHLDHJBMIK);
		}
		else
		{
			CDAMOFNMLGG.Enqueue(cLHLDHJBMIK);
		}
	}

	private void IHOCPNJPALG(OBOJLHAINBO EAEPGOEEHOH)
	{
		int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(EAEPGOEEHOH.GOKPNPOEGEA, EAEPGOEEHOH.AEBLALNFAHP);
		CFEKKFKCCMA.Add(key, EAEPGOEEHOH);
	}

	private void CAKEEHJGEMJ(MPMPHOOPMFP IJIACAFDKKG)
	{
		KDMOOPENHBA(IJIACAFDKKG);
	}

	[CompilerGenerated]
	private void DNDEIBBECCJ(object BPHHALPPCME)
	{
		AHCJJOMEBMD = false;
		ResUtils.MNEAMPHDGCL = true;
		EKELMLFAEFL();
	}

	private void EEBILBAFPJM(object KLEKEKBHFIK, CDJHLGGEBIP FJOHFBDLKDH)
	{
		if (CFEKKFKCCMA.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			CFEKKFKCCMA.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			ADCBAGAGDPJ.Add(FJOHFBDLKDH.ADKKCCMNPCJ, new MPMPHOOPMFP(FJOHFBDLKDH.ADKKCCMNPCJ, value));
		}
	}

	private void EBBABHHACCA()
	{
		int num = ((CDAMOFNMLGG.Count > 5) ? 5 : CDAMOFNMLGG.Count);
		for (int i = 0; i < num; i++)
		{
			OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	public void Update()
	{
		if (!AHCJJOMEBMD && !FOIGLJFCNJI && !NJGKICPJIHN)
		{
			CMHFBMJEHGA();
			PHGNFJJBOFH();
			MNBLKGPLHKI();
			ONMKLCNBEIG();
		}
	}

	private void NIFFBGAIGGE(Queue<OBOJLHAINBO> KONBIEMMDPB)
	{
		MHJCBJMOKAC = 0L;
		foreach (OBOJLHAINBO item in KONBIEMMDPB)
		{
			MHJCBJMOKAC += item.EPFEHJOOPNG;
		}
	}

	private void MPCNKJNKGOL()
	{
		FOIGLJFCNJI = false;
		NJGKICPJIHN = false;
		HKJABDNMBNG = ResUtils.CJKFDPLKFIL();
		if (!Directory.Exists(HKJABDNMBNG))
		{
			Directory.CreateDirectory(HKJABDNMBNG);
		}
		try
		{
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("LocalDownloadPreResVersion"));
			string fileName = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
			string text = Path.Combine(ResUtils.CJKFDPLKFIL(), fileName);
			FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
			if (File.Exists(text))
			{
				BGFPPHIAAMD = fileSystemComponent.CHNGNFIBBGG(text, EGBIDPMOOIH.ReadWrite);
			}
			else
			{
				BGFPPHIAAMD = fileSystemComponent.PGGGLEJCDLD(text, EGBIDPMOOIH.ReadWrite, 30720, 30720);
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("InitData error " + ex.Message);
		}
		BBKAFKBNBFL();
	}

	private void MNBLKGPLHKI()
	{
		ELOOIIFAJJL.Clear();
		JKENNFEHHCF.KOBMOFCIPGB(ELOOIIFAJJL);
		foreach (MPMPHOOPMFP item in ELOOIIFAJJL)
		{
			if (GOIPPGOAGEM(item))
			{
				CAKEEHJGEMJ(item);
			}
			else
			{
				OEBPFPGPADC(item);
			}
		}
	}

	private void COKCCMIBCIG()
	{
		foreach (KeyValuePair<int, OBOJLHAINBO> item in CFEKKFKCCMA)
		{
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item.Key);
			CDAMOFNMLGG.Enqueue(item.Value);
		}
		CFEKKFKCCMA.Clear();
		foreach (KeyValuePair<int, MPMPHOOPMFP> item2 in ADCBAGAGDPJ)
		{
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item2.Key);
			CDAMOFNMLGG.Enqueue(item2.Value.CLHLDHJBMIK);
		}
		ADCBAGAGDPJ.Clear();
	}

	private void BBKAFKBNBFL()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += EFKKJILNHHJ;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += LOPJPBNANGG;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE += EEBILBAFPJM;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += PIMOHFGMGNE;
	}

	private bool GOIPPGOAGEM(MPMPHOOPMFP IJIACAFDKKG)
	{
		if (IJIACAFDKKG.CLHLDHJBMIK.EGENFPPNOPC)
		{
			if (IJIACAFDKKG.DHJJFJMHEAJ == IJIACAFDKKG.CLHLDHJBMIK.NEIDNKFENOL.DHJJFJMHEAJ)
			{
				return true;
			}
		}
		else if (IJIACAFDKKG.DHJJFJMHEAJ == IJIACAFDKKG.CLHLDHJBMIK.DHJJFJMHEAJ)
		{
			return true;
		}
		return false;
	}

	public bool PMJDMEGEPDK()
	{
		return FOIGLJFCNJI;
	}

	private void MOAPBPBHLDL()
	{
		FANBMNGPLKC();
		AHCJJOMEBMD = true;
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(108L), null, (object BPHHALPPCME) =>
		{
			AHCJJOMEBMD = false;
			EKELMLFAEFL();
		}, (object BPHHALPPCME) =>
		{
			AHCJJOMEBMD = false;
			FOIGLJFCNJI = true;
		});
	}

	private void ONMKLCNBEIG()
	{
		if (ADCBAGAGDPJ.Count == 0 && CFEKKFKCCMA.Count == 0 && CDAMOFNMLGG.Count == 0 && JKENNFEHHCF != null && JKENNFEHHCF.ACICCCDGLIF())
		{
			NJGKICPJIHN = true;
		}
	}

	public void FLKHFKCODLD()
	{
		GCOIBHGFMOC();
	}

	[CompilerGenerated]
	private void MJPKIKBOLEH(object BPHHALPPCME)
	{
		AHCJJOMEBMD = false;
		EKELMLFAEFL();
	}
}
