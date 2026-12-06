using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class NMHIMGJJDFL : KJHCBGLKHPJ, DAOMBDEIFKC, HJMBKBNJAML
{
	[CompilerGenerated]
	private bool JOFJIJJPMBP__BackingField;

	private Dictionary<GDMIFPMBKHP, FINLDMHGPLB> NKFNFNMFFLM = new Dictionary<GDMIFPMBKHP, FINLDMHGPLB>();

	private FINLDMHGPLB MDANELKCGJM;

	public bool GCKEKIHDCJN
	{
		[CompilerGenerated]
		get
		{
			return JOFJIJJPMBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOFJIJJPMBP__BackingField = value;
		}
	}

	public override void Init()
	{
		GCKEKIHDCJN = false;
		NKFNFNMFFLM.Add(GDMIFPMBKHP.InteractiveObject, new OIIHCONJKBE());
		NKFNFNMFFLM.Add(GDMIFPMBKHP.Ladder, new OIIHCONJKBE());
		NKFNFNMFFLM.Add(GDMIFPMBKHP.Monster, new GNDONMEJGAK());
		NKFNFNMFFLM.Add(GDMIFPMBKHP.PlayerCharacter, new GNDONMEJGAK());
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	protected void HEIOIBOCHLK()
	{
		if (NKFNFNMFFLM.TryGetValue(LPKECGBIBPP.GDMIFPMBKHP, out MDANELKCGJM))
		{
			MDANELKCGJM.HEIOIBOCHLK(DIMLPEDMIBI);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD($"没有该类型的死亡表演, UnitType：{LPKECGBIBPP.GDMIFPMBKHP}");
		}
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		GCKEKIHDCJN = false;
		if (MDANELKCGJM != null)
		{
			MDANELKCGJM.CMDIPCEEPHO();
			MDANELKCGJM = null;
		}
	}

	public void NHNJBHECNBB()
	{
		GCKEKIHDCJN = false;
		INABELFAFKF();
		DIMLPEDMIBI.MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.DzUnitPerformBeforeDestroyEnd, KBCCFPEPHBO.MEKONCAOKFG(DIMLPEDMIBI.MAOHHLJACDI.JIKEGFMPGMP)));
	}

	public bool DCKJFOOFMOF()
	{
		if (GCKEKIHDCJN)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"死亡表演重复播放!!! uid：{DIMLPEDMIBI.MAOHHLJACDI.EJNJEKKMDMC}");
			return false;
		}
		GCKEKIHDCJN = true;
		HEIOIBOCHLK();
		return true;
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
	}

	protected void INABELFAFKF()
	{
		MDANELKCGJM.INABELFAFKF();
		MDANELKCGJM = null;
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (GCKEKIHDCJN && MDANELKCGJM.KNPLAOBJHMM())
		{
			NHNJBHECNBB();
		}
	}
}
