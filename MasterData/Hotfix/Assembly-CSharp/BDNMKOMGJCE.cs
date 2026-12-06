using System.Runtime.CompilerServices;

public class BDNMKOMGJCE : global::GAIFINKMADM<AOGHKBBKKJA>
{
	[CompilerGenerated]
	private AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC INFNLFJOGDD__BackingField;

	[CompilerGenerated]
	private readonly global::GENBBHIBOKB<HKMCFMJALIP> JCLLINAANMB__BackingField = new global::GENBBHIBOKB<HKMCFMJALIP>();

	[CompilerGenerated]
	private uint LCEDFAGFGBK__BackingField;

	public AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC HIFHPLNLIGM
	{
		[CompilerGenerated]
		get
		{
			return INFNLFJOGDD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			INFNLFJOGDD__BackingField = value;
		}
	}

	public global::GENBBHIBOKB<HKMCFMJALIP> BECGPGAINKJ
	{
		[CompilerGenerated]
		get
		{
			return JCLLINAANMB__BackingField;
		}
	}

	public uint NIGNAOPNOIE
	{
		[CompilerGenerated]
		get
		{
			return LCEDFAGFGBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LCEDFAGFGBK__BackingField = value;
		}
	}

	public static BDNMKOMGJCE FOCLMAONKKE(AOGHKBBKKJA GHKBODMCNCP)
	{
		BDNMKOMGJCE bDNMKOMGJCE = new BDNMKOMGJCE(GHKBODMCNCP.BJHIGAPDGBP);
		bDNMKOMGJCE.COLDJCAAFOG(GHKBODMCNCP, MPKKEBMHDEP: true);
		return bDNMKOMGJCE;
	}

	public override string ToString()
	{
		return $"state = {BFNMHCFDELN}  currentCount = {OMIBMHHMEMM.GPBFNMIBNGM} targetCount = {OMIBMHHMEMM.GEHEJEKGCGI}";
	}

	public BDNMKOMGJCE(uint IHCHOJFOAAJ)
		: base(IHCHOJFOAAJ)
	{
	}

	protected void ALCMNAHAEHJ(AOGHKBBKKJA.NFJBICJFHHL.GLKHHCDNLIJ PKLHLHFFCLD)
	{
		switch (PKLHLHFFCLD)
		{
		case AOGHKBBKKJA.NFJBICJFHHL.GLKHHCDNLIJ.Doing:
			BFNMHCFDELN = BAICNJEFMEH.Active;
			break;
		case AOGHKBBKKJA.NFJBICJFHHL.GLKHHCDNLIJ.Finished:
			BFNMHCFDELN = BAICNJEFMEH.Complete;
			break;
		case AOGHKBBKKJA.NFJBICJFHHL.GLKHHCDNLIJ.None:
			BFNMHCFDELN = BAICNJEFMEH.None;
			break;
		}
	}

	protected sealed override bool LIFCLICIDCF(AOGHKBBKKJA GHKBODMCNCP)
	{
		NIGNAOPNOIE = GHKBODMCNCP.NIGNAOPNOIE;
		ALCMNAHAEHJ(GHKBODMCNCP.OFCHBADIANN);
		OMIBMHHMEMM.JFFCAMKFAMO(GHKBODMCNCP);
		HIFHPLNLIGM = GHKBODMCNCP.GKKGIDAEMFK;
		DNNAOMONJKA = PCCJHCJDFCD.GroupTask;
		if (OMIBMHHMEMM.GPBFNMIBNGM >= OMIBMHHMEMM.GEHEJEKGCGI)
		{
			BFNMHCFDELN = BAICNJEFMEH.Complete;
		}
		return true;
	}

	protected override void JHBCJPEIMAH()
	{
		switch (HIFHPLNLIGM)
		{
		case AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC.Quest:
			AGBBKODHDAC(new PEOJLDELLEO(this));
			break;
		case AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC.RoomNotice:
			AGBBKODHDAC(new KMBIIMNIHCA(this));
			break;
		}
	}
}
