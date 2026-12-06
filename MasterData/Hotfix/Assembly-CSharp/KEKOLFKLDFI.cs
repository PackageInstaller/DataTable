using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KEKOLFKLDFI
{
	public readonly uint FPFGDLHHJLN;

	[CompilerGenerated]
	private DPEFBEKENHE PBPJPENMMEC__BackingField = new DPEFBEKENHE();

	public List<BDNMKOMGJCE> COBIGFECNEL = new List<BDNMKOMGJCE>();

	[CompilerGenerated]
	private BAICNJEFMEH FFOFOBKPMKD__BackingField;

	private Dictionary<uint, BDNMKOMGJCE> OBIJJHMHINJ = new Dictionary<uint, BDNMKOMGJCE>();

	private Dictionary<uint, int> OMHEHCJHKEH = new Dictionary<uint, int>();

	public DPEFBEKENHE OMIBMHHMEMM
	{
		[CompilerGenerated]
		get
		{
			return PBPJPENMMEC__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PBPJPENMMEC__BackingField = value;
		}
	}

	public BAICNJEFMEH BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public static KEKOLFKLDFI NFKLMBECEBB(BDNMKOMGJCE JBMFNALODFH)
	{
		PEOJLDELLEO pEOJLDELLEO = JBMFNALODFH.ICELJPLCFOI<PEOJLDELLEO>();
		if (pEOJLDELLEO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("CreateStageQuest 创建场景任务失败 DzGroupQuest 缺乏任务修饰器 DzStageQuestDeco");
			return null;
		}
		KEKOLFKLDFI kEKOLFKLDFI = new KEKOLFKLDFI(JBMFNALODFH.NIGNAOPNOIE);
		kEKOLFKLDFI.OMIBMHHMEMM.MEGBENKDIPG(pEOJLDELLEO.DLIOGPHHGBC.HGBIHEGJKLA.EFBNCCHMFCE);
		kEKOLFKLDFI.OMIBMHHMEMM.CEJLOKCKGEN(LEGMADIIOEP.None);
		kEKOLFKLDFI.MKMDPCLEGDN(JBMFNALODFH);
		return kEKOLFKLDFI;
	}

	private int IEHIOEDNFAH(BDNMKOMGJCE ACCGGGPIHAM, BDNMKOMGJCE FMDHHEJLPML)
	{
		int value = 9999;
		int value2 = 9999;
		if (!OMHEHCJHKEH.TryGetValue(ACCGGGPIHAM.ILPFBONJBCK, out value))
		{
			value = (int)ACCGGGPIHAM.ILPFBONJBCK;
		}
		if (!OMHEHCJHKEH.TryGetValue(FMDHHEJLPML.ILPFBONJBCK, out value2))
		{
			value2 = (int)ACCGGGPIHAM.ILPFBONJBCK;
		}
		return value.CompareTo(value2);
	}

	public KEKOLFKLDFI(uint FPFGDLHHJLN)
	{
		this.FPFGDLHHJLN = FPFGDLHHJLN;
		OMHEHCJHKEH.Clear();
		DJHMCBKNEHA dataById = LKPKEOCIFAI.CAHMMFFLNEI.GetDataById(FPFGDLHHJLN);
		if (dataById == null || dataById.NANMNJOCJPM == null)
		{
			return;
		}
		for (int i = 0; i < dataById.NANMNJOCJPM.Length; i++)
		{
			if (!OMHEHCJHKEH.ContainsKey(dataById.NANMNJOCJPM[i]))
			{
				OMHEHCJHKEH.Add(dataById.NANMNJOCJPM[i], i);
			}
		}
	}

	public void MKMDPCLEGDN(BDNMKOMGJCE JBMFNALODFH)
	{
		uint key = JBMFNALODFH.ILPFBONJBCK;
		if (!OBIJJHMHINJ.TryGetValue(key, out var value))
		{
			OBIJJHMHINJ.Add(key, JBMFNALODFH);
			COBIGFECNEL.Add(JBMFNALODFH);
		}
		else if (value != JBMFNALODFH)
		{
			COBIGFECNEL.Remove(value);
			COBIGFECNEL.Add(JBMFNALODFH);
			OBIJJHMHINJ.set_Item(key, JBMFNALODFH);
		}
		BFNMHCFDELN = ((COBIGFECNEL.Count > 0) ? BAICNJEFMEH.Complete : BAICNJEFMEH.None);
		OMIBMHHMEMM.GEHEJEKGCGI = COBIGFECNEL.Count;
		OMIBMHHMEMM.GPBFNMIBNGM = OMIBMHHMEMM.GEHEJEKGCGI;
		foreach (BDNMKOMGJCE item in COBIGFECNEL)
		{
			if (item.BFNMHCFDELN == BAICNJEFMEH.Active)
			{
				BFNMHCFDELN = BAICNJEFMEH.Active;
				OMIBMHHMEMM.GPBFNMIBNGM--;
			}
		}
		COBIGFECNEL.Sort(IEHIOEDNFAH);
	}
}
