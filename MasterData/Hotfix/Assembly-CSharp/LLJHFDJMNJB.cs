using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class LLJHFDJMNJB : ICloneable
{
	private CMDAPDGHJKG CEHIPNJDGOD;

	[CompilerGenerated]
	private BDMBBEEBBJP GBIJFBLKKJO__BackingField;

	[CompilerGenerated]
	private IAJJCPPMILO JDKNIHCENKB__BackingField;

	[CompilerGenerated]
	private string BPIGNHDJJLN__BackingField;

	[CompilerGenerated]
	private List<uint> POAHIDDNGIO__BackingField = new List<uint>(2);

	[CompilerGenerated]
	private bool JHLPPHMEFNA__BackingField;

	[CompilerGenerated]
	private uint BEAKACOENAB__BackingField;

	public int DEFOFFAIHPM;

	public bool NDOJEOGDCIG = true;

	private MGDKDFAOOAG KHOHOLDNPBE;

	private Vector3 AHKLGLNKDPL;

	private Vector3 IOGJPNGHPFJ = new Vector3(0f, 0f, -45f);

	private bool IGLIJGJAPLO = true;

	[CompilerGenerated]
	private uint PODCBBBFBJM__BackingField;

	private Action<fixV3, Vector3> EIKONGBFDLK;

	public bool MIDLFHPKOCA;

	private bool BGCPIBCJAOO;

	private HOMOEOCDEBP GMJCJKPIJHO = HOMOEOCDEBP.ActiveAndEnable;

	public BDMBBEEBBJP LNKJCPAPCKK
	{
		[CompilerGenerated]
		get
		{
			return GBIJFBLKKJO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GBIJFBLKKJO__BackingField = value;
		}
	}

	public IAJJCPPMILO INNMEIDPAPA
	{
		[CompilerGenerated]
		get
		{
			return JDKNIHCENKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDKNIHCENKB__BackingField = value;
		}
	}

	public string CJCKOKJLBBL
	{
		[CompilerGenerated]
		get
		{
			return BPIGNHDJJLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPIGNHDJJLN__BackingField = value;
		}
	}

	public List<uint> BBFDEOAHJCP
	{
		[CompilerGenerated]
		get
		{
			return POAHIDDNGIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POAHIDDNGIO__BackingField = value;
		}
	}

	public bool PHMLKANFHOP
	{
		[CompilerGenerated]
		get
		{
			return JHLPPHMEFNA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHLPPHMEFNA__BackingField = value;
		}
	}

	public uint HPBMEAHPKOB
	{
		[CompilerGenerated]
		get
		{
			return BEAKACOENAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEAKACOENAB__BackingField = value;
		}
	}

	public int MFCNHLOJDDH
	{
		get
		{
			return DEFOFFAIHPM;
		}
		set
		{
			if (DEFOFFAIHPM != value)
			{
				DEFOFFAIHPM = value;
				OAAGAJGJBEC();
			}
		}
	}

	public bool DGOEGBDFKAF
	{
		get
		{
			return NDOJEOGDCIG;
		}
		set
		{
			if (NDOJEOGDCIG != value)
			{
				NDOJEOGDCIG = value;
				OAAGAJGJBEC();
			}
		}
	}

	public bool AHHAFKMBENN => KHOHOLDNPBE.JNPAFHNJLIN;

	public uint DFDGKMDANKK => KHOHOLDNPBE.MECGLHMMMGN;

	public bool HBJBFBIAOIO
	{
		get
		{
			return IGLIJGJAPLO;
		}
		set
		{
			if (IGLIJGJAPLO != value)
			{
				IGLIJGJAPLO = value;
				OAAGAJGJBEC();
			}
		}
	}

	public uint EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PODCBBBFBJM__BackingField = value;
		}
	}

	public Vector3 DMEBABJANAD
	{
		get
		{
			return IOGJPNGHPFJ;
		}
		set
		{
			IOGJPNGHPFJ = value;
			GOKMFIOOJHP?.Invoke(this, new PropertyChangedEventArgs("UIRotation"));
		}
	}

	public Vector3 IDGOFIIAHHD
	{
		get
		{
			return AHKLGLNKDPL;
		}
		set
		{
			AHKLGLNKDPL = value;
			GOKMFIOOJHP?.Invoke(this, new PropertyChangedEventArgs("UIPosition"));
		}
	}

	public bool GHBBPPICJHA
	{
		get
		{
			return BGCPIBCJAOO;
		}
		set
		{
			BGCPIBCJAOO = value;
			GOKMFIOOJHP?.Invoke(this, new PropertyChangedEventArgs("Visible"));
		}
	}

	public HOMOEOCDEBP FECAHMOIFMO
	{
		get
		{
			return GMJCJKPIJHO;
		}
		set
		{
			if (GMJCJKPIJHO != value)
			{
				GMJCJKPIJHO = value;
				MDOMFOCKJJA?.Invoke(GMJCJKPIJHO);
			}
		}
	}

	public event Action<HOMOEOCDEBP> MDOMFOCKJJA;

	public event Action<object, PropertyChangedEventArgs> GOKMFIOOJHP;

	public void CADBCNJHOLL(bool HAMJCPFIONN)
	{
		DGOEGBDFKAF = HAMJCPFIONN;
		OAAGAJGJBEC();
		CIPNDGNFCLE();
	}

	private void LGHBJKPJLFG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint hAPMKBGFOEP = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		BBFJACMOBOC(hAPMKBGFOEP, LNKJCPAPCKK);
		OAAGAJGJBEC();
	}

	public void GCOIBHGFMOC()
	{
		if (LNKJCPAPCKK != null)
		{
			MGJJOHEJFHF(LNKJCPAPCKK);
		}
		EIKONGBFDLK = null;
	}

	private void AFCENICCHAA()
	{
		PMGDNBGNODK pMGDNBGNODK = LNKJCPAPCKK.EECLMFDFDOC.JKHMLMIAGKA;
		if ((uint)(pMGDNBGNODK - 26) <= 1u)
		{
			FECAHMOIFMO = CEHIPNJDGOD.DHIHBJODJLA();
		}
	}

	private void MPCNKJNKGOL(Vector3 MJKKFAGFKPA, IAJJCPPMILO OLHENONLIMO)
	{
		INNMEIDPAPA = OLHENONLIMO;
		IDGOFIIAHHD = EEKJLPLKNHP.KPBPBMKMLJE(MJKKFAGFKPA);
		MGDKDFAOOAG dataById = LKPKEOCIFAI.PNJLKOGILBG.GetDataById((long)OLHENONLIMO);
		CJCKOKJLBBL = dataById.HJANMMINPGN;
		BBFDEOAHJCP = new List<uint>(2)
		{
			dataById.JNEMDNJIAJJ[0],
			dataById.JNEMDNJIAJJ[1]
		};
		PHMLKANFHOP = dataById.FHLDMEDHGAF;
		KHOHOLDNPBE = dataById;
	}

	public void LGJCDLEFAKL(bool HAMJCPFIONN)
	{
		HBJBFBIAOIO = HAMJCPFIONN;
		OAAGAJGJBEC();
	}

	private void MGJJOHEJFHF(BDMBBEEBBJP PLJIMODMACH)
	{
		if (PLJIMODMACH.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
		{
			PMGDNBGNODK pMGDNBGNODK = PLJIMODMACH.EECLMFDFDOC.JKHMLMIAGKA;
			if ((uint)(pMGDNBGNODK - 26) <= 1u)
			{
				CEHIPNJDGOD?.JPNOPOCODEK();
				CEHIPNJDGOD = null;
			}
		}
	}

	public LLJHFDJMNJB(Vector3 HIBJHKBGELE, IAJJCPPMILO OLHENONLIMO)
	{
		MPCNKJNKGOL(HIBJHKBGELE, OLHENONLIMO);
	}

	public object Clone()
	{
		LLJHFDJMNJB lLJHFDJMNJB = MemberwiseClone() as LLJHFDJMNJB;
		if (lLJHFDJMNJB.LNKJCPAPCKK != null)
		{
			BIAFLIFJJIN(lLJHFDJMNJB.LNKJCPAPCKK);
		}
		return lLJHFDJMNJB;
	}

	public void NBOGPPFHNJD()
	{
		if (!MIDLFHPKOCA)
		{
			EIKONGBFDLK?.Invoke(fixV3.MEKONCAOKFG(IDGOFIIAHHD), LNKJCPAPCKK.COAJIAIFHLN.NNIKPDKALCI);
		}
	}

	public void POJEGHADPCO(bool JMIBAFKJDJF)
	{
		DGOEGBDFKAF = JMIBAFKJDJF;
	}

	public void EEMDCHAEPEF()
	{
		if (EEKPIJAHOFK != 0)
		{
			DMAIBPDOCDD.PBKBLLLCGDI.DACGDBFFHNN(EEKPIJAHOFK);
		}
		DMAIBPDOCDD.PBKBLLLCGDI.AFAGDECCIDL(LNKJCPAPCKK?.JIKEGFMPGMP ?? 0);
		Singleton<MessageSystemEx>.Instance.SendMessage(110091u, this);
	}

	public LLJHFDJMNJB(BDMBBEEBBJP PLJIMODMACH, IAJJCPPMILO OLHENONLIMO)
	{
		LNKJCPAPCKK = PLJIMODMACH;
		HPBMEAHPKOB = LNKJCPAPCKK.JIKEGFMPGMP;
		Vector3 mJKKFAGFKPA = LNKJCPAPCKK.COAJIAIFHLN.NNIKPDKALCI;
		MPCNKJNKGOL(mJKKFAGFKPA, OLHENONLIMO);
		if (PLJIMODMACH != null)
		{
			bool flag = true;
			if (PLJIMODMACH.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
			{
				if (PLJIMODMACH.EECLMFDFDOC.NMDDKOLKCLD.IDAAGJDKFKA == 0)
				{
					flag = !PLJIMODMACH.ILBCCJGNAGL;
				}
				global::ADHEAPEAPHH<uint> iMBDBDFDNLH = PLJIMODMACH.EFNIKCHMADF.BFNMHCFDELN;
				PLJIMODMACH.EECLMFDFDOC.OMONPKEONDC.AFKIMPKFFBF.TryGetValue(global::ADHEAPEAPHH<uint>.MEKONCAOKFG(iMBDBDFDNLH), out var value);
				NDOJEOGDCIG = value == 1;
			}
			else if (PLJIMODMACH.EOOGFICNNAN == CCPAMCMKACC.Monster && !DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.ELOAFFGENEI.DPOFEHALAEF.Contains(PLJIMODMACH.DHBLNIGEOCI.CAPFJNDIMAF))
			{
				flag = !PLJIMODMACH.ILBCCJGNAGL;
			}
			HBJBFBIAOIO = !PLJIMODMACH.ENAACEAGMPF & flag;
			BIAFLIFJJIN(PLJIMODMACH);
		}
		OAAGAJGJBEC();
		CIPNDGNFCLE();
	}

	public void IKFEKJOELCN(DGDGLHGLCLC IAIFFMAPALJ)
	{
		IDGOFIIAHHD = EEKJLPLKNHP.KPBPBMKMLJE(IAIFFMAPALJ.NNIKPDKALCI);
		if (INNMEIDPAPA == IAJJCPPMILO.OtherPlayer || INNMEIDPAPA == IAJJCPPMILO.SelfPlayer)
		{
			int num = IAIFFMAPALJ.DHGMFPJDFNG * -1;
			DMEBABJANAD = new Vector3(0f, 0f, num);
		}
		if (GHBBPPICJHA)
		{
			DMAIBPDOCDD.PBKBLLLCGDI.DMIABNDGNLJ(this);
		}
	}

	private void BIAFLIFJJIN(BDMBBEEBBJP PLJIMODMACH)
	{
		if (PLJIMODMACH.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
		{
			switch (PLJIMODMACH.EECLMFDFDOC.JKHMLMIAGKA)
			{
			case PMGDNBGNODK.TeleportPoint:
				CEHIPNJDGOD = new NDGDGKMMOMD(PLJIMODMACH, IIJOHACNEMK);
				break;
			case PMGDNBGNODK.RevivePoint:
				CEHIPNJDGOD = new CHAIBNCPGLL(PLJIMODMACH, IIJOHACNEMK);
				break;
			}
		}
	}

	private void IIJOHACNEMK(HOMOEOCDEBP DCNCKLOKFJM)
	{
		FECAHMOIFMO = DCNCKLOKFJM;
	}

	public void KBMPIDCLMHE(int NCKJEFLCKJB)
	{
		MFCNHLOJDDH = NCKJEFLCKJB;
	}

	public void BHKCGFLNAOM(Action<fixV3, Vector3> EKKHGACDHMG)
	{
		EIKONGBFDLK = (Action<fixV3, Vector3>)Delegate.Combine(EIKONGBFDLK, EKKHGACDHMG);
	}

	private void BBFJACMOBOC(uint HAPMKBGFOEP, BDMBBEEBBJP IFJMKAIPNDD)
	{
		if (IFJMKAIPNDD.EECLMFDFDOC.OMONPKEONDC.CLNHJJCBNHI == HAPMKBGFOEP)
		{
			KBMPIDCLMHE(1);
		}
		else
		{
			KBMPIDCLMHE(-1);
		}
	}

	public void JDIFBOCFHBG(uint IHCHOJFOAAJ)
	{
		EEKPIJAHOFK = IHCHOJFOAAJ;
	}

	private void CIPNDGNFCLE()
	{
		CCPAMCMKACC cCPAMCMKACC = LNKJCPAPCKK.EOOGFICNNAN;
		if (cCPAMCMKACC == CCPAMCMKACC.InteractObj)
		{
			AFCENICCHAA();
		}
	}

	public void OAAGAJGJBEC()
	{
		if (MFCNHLOJDDH == -1)
		{
			GHBBPPICJHA = false;
		}
		else if (MFCNHLOJDDH == 1)
		{
			GHBBPPICJHA = true;
		}
		else
		{
			GHBBPPICJHA = HBJBFBIAOIO && DGOEGBDFKAF && AHHAFKMBENN;
		}
	}
}
