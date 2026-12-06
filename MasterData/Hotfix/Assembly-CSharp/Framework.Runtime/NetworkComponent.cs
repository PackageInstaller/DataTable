using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Framework.Runtime;

[DisallowMultipleComponent]
public sealed class NetworkComponent : FrameworkComponent
{
	private KLJDCKDNBAN IBNHICDPLOB;

	private EventComponent KKKFKGHONJE;

	public int BLHOANNODII => IBNHICDPLOB.BLHOANNODII;

	private void PNOLCFCCOBC(object KLEKEKBHFIK, DINEJKGLFBF ILCDDLDDHCM)
	{
		KKKFKGHONJE.MGKGKLHBNBM(this, ALAEJLBAKAF.CPHAJOBJLKL(ILCDDLDDHCM));
	}

	public EMPGHOMAFPH HHDIBFIFEBP(string LOFOELMBDBM)
	{
		return IBNHICDPLOB.HHDIBFIFEBP(LOFOELMBDBM);
	}

	public bool EAGFPEHNLMF(string LOFOELMBDBM)
	{
		return IBNHICDPLOB.EAGFPEHNLMF(LOFOELMBDBM);
	}

	private void FFHKNJFFLJM(object KLEKEKBHFIK, DOICDPIDJIC ILCDDLDDHCM)
	{
		KKKFKGHONJE.MGKGKLHBNBM(this, EEKHLLMLCPF.CPHAJOBJLKL(ILCDDLDDHCM));
	}

	public EMPGHOMAFPH[] MFEALLPNLDE()
	{
		return IBNHICDPLOB.MFEALLPNLDE();
	}

	protected override void Awake()
	{
		base.Awake();
		IBNHICDPLOB = Singleton<IMNEKPAMOBK>.Instance;
		if (IBNHICDPLOB == null)
		{
			LoggerHelper.Error("Network manager is invalid.");
			return;
		}
		IBNHICDPLOB.FIGIGBCBPEA += PNOLCFCCOBC;
		IBNHICDPLOB.NKAHAHFDEBF += FFHKNJFFLJM;
		IBNHICDPLOB.ELMAABPJNJE += IOLDNFILMDB;
		IBNHICDPLOB.DKCOMPPBDOJ += LHLHCAALFIL;
		IBNHICDPLOB.FEENDCOEKBJ += LFODNKJGGEM;
	}

	private void LHLHCAALFIL(object KLEKEKBHFIK, OJHHOJHJOIF ILCDDLDDHCM)
	{
		KKKFKGHONJE.MGKGKLHBNBM(this, GCLEDLFPGDD.CPHAJOBJLKL(ILCDDLDDHCM));
	}

	public unsafe NetworkComponent()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void IOLDNFILMDB(object KLEKEKBHFIK, LEKDAACFOJB ILCDDLDDHCM)
	{
		KKKFKGHONJE.MGKGKLHBNBM(this, PMKGEOKHGPG.CPHAJOBJLKL(ILCDDLDDHCM));
	}

	private void LFODNKJGGEM(object KLEKEKBHFIK, MOHEENPEFKN ILCDDLDDHCM)
	{
		KKKFKGHONJE.MGKGKLHBNBM(this, KDNPIBJCPIB.CPHAJOBJLKL(ILCDDLDDHCM));
	}

	public EMPGHOMAFPH DOILNDICIJM(string LOFOELMBDBM, EGBMLAMKGJF DMNIDNJNJEF, OJPIPNNBJPN CIMGGGIIILF)
	{
		return IBNHICDPLOB.DOILNDICIJM(LOFOELMBDBM, DMNIDNJNJEF, CIMGGGIIILF);
	}

	public bool MPGDFOICDLH(string LOFOELMBDBM)
	{
		return IBNHICDPLOB.MPGDFOICDLH(LOFOELMBDBM);
	}

	public void MFEALLPNLDE(List<EMPGHOMAFPH> JNPKKNPHAOK)
	{
		IBNHICDPLOB.MFEALLPNLDE(JNPKKNPHAOK);
	}

	private void Start()
	{
		KKKFKGHONJE = GameRoot.Instance.GetComponentInChildren<EventComponent>();
		if (KKKFKGHONJE == null)
		{
			LoggerHelper.Error("Event component is invalid.");
		}
	}
}
