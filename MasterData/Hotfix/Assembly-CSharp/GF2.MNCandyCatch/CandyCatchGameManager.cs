using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace GF2.MNCandyCatch;

public class CandyCatchGameManager : MonoSingleton<CandyCatchGameManager>
{
	[CompilerGenerated]
	private sealed class COLBEMNDBOK
	{
		public CandyCatchGameManager _003C_003E4__this;

		public HHKNBGNFBKK type;

		public GameObject go;

		internal void LMJCHINFOCD(object o)
		{
			_003C_003E4__this.OJPKJKGGLJI.NFAEEEELIDE(type, go);
		}

		public COLBEMNDBOK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public Transform mPlayerRoot;

	public Transform mNpcRoot;

	public Camera mCamera;

	public Camera mUICamera;

	private List<CJOFIMEDGMP> BJBGGEBNIGP = new List<CJOFIMEDGMP>();

	[CompilerGenerated]
	private HPNOFCDPDOL PEDBEHKEJKL__BackingField;

	[CompilerGenerated]
	private CCPlayer IMPIPGMKLMN__BackingField;

	[CompilerGenerated]
	private List<CCNpc> PDHOGMMOEBD__BackingField;

	[CompilerGenerated]
	private Transform HLBFILGDADP__BackingField;

	private AJKNCHEJGEA OAEENCIHHJD;

	private AJKNCHEJGEA IOPJCDMJDKI;

	private AJKNCHEJGEA BFLPMIBIHPL;

	private AJKNCHEJGEA KKIIALJNHAH;

	public bool IsDoublePoint;

	public bool IsDoubleDrop;

	public uint DoubleDropRate;

	public bool IsMagnetWork;

	public uint MagnetWorkRange;

	public bool IsInvincible;

	public bool HurtInvincible;

	public HPNOFCDPDOL OJPKJKGGLJI
	{
		[CompilerGenerated]
		get
		{
			return PEDBEHKEJKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDBEHKEJKL__BackingField = value;
		}
	}

	public CCPlayer AIBHJGACMFL
	{
		[CompilerGenerated]
		get
		{
			return IMPIPGMKLMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMPIPGMKLMN__BackingField = value;
		}
	}

	public List<CCNpc> LOHDGOKPDII
	{
		[CompilerGenerated]
		get
		{
			return PDHOGMMOEBD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDHOGMMOEBD__BackingField = value;
		}
	}

	public Transform KODONBFHEOP
	{
		[CompilerGenerated]
		get
		{
			return HLBFILGDADP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HLBFILGDADP__BackingField = value;
		}
	}

	[CompilerGenerated]
	private void LIKKJMONBCK(object BPHHALPPCME)
	{
		IsInvincible = false;
		DBNCPILBMEF(HHKNBGNFBKK.Invincibility);
	}

	public void DBNCPILBMEF(HHKNBGNFBKK PAPJDGEPNMB, GameObject BPNAMLNEDMJ = null)
	{
		OJPKJKGGLJI.NFAEEEELIDE(PAPJDGEPNMB, BPNAMLNEDMJ);
	}

	public void GCOIBHGFMOC()
	{
		foreach (CJOFIMEDGMP item in BJBGGEBNIGP)
		{
			item.GCOIBHGFMOC();
		}
		BJBGGEBNIGP.Clear();
		if (OJPKJKGGLJI != null)
		{
			OJPKJKGGLJI.GCOIBHGFMOC();
			OJPKJKGGLJI = null;
		}
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
			OAEENCIHHJD = null;
		}
		if (IOPJCDMJDKI != null)
		{
			IOPJCDMJDKI.OFCHJEBIIKP();
			IOPJCDMJDKI = null;
		}
		if (BFLPMIBIHPL != null)
		{
			BFLPMIBIHPL.OFCHJEBIIKP();
			BFLPMIBIHPL = null;
		}
		if (KKIIALJNHAH != null)
		{
			KKIIALJNHAH.OFCHJEBIIKP();
			KKIIALJNHAH = null;
		}
	}

	[CompilerGenerated]
	private void MHBFGBEKDMB(object BPHHALPPCME)
	{
		AIBHJGACMFL.HFHJOOJBOOI();
		HurtInvincible = false;
	}

	public override void Awake()
	{
		base.Awake();
		mPlayerRoot = transform.Find("Player");
		mNpcRoot = transform.Find("Npc");
	}

	public void PHPLKMBOAKN(uint MKLGCENPBKL)
	{
		if (KKIIALJNHAH != null)
		{
			KKIIALJNHAH.OFCHJEBIIKP();
			KKIIALJNHAH = null;
		}
		if (!IsInvincible)
		{
			ALKPHMHCNPG(HHKNBGNFBKK.Invincibility, AIBHJGACMFL.transform, FFLBFMHNFIJ: true);
		}
		IsInvincible = true;
		KKIIALJNHAH = Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(MKLGCENPBKL, (object BPHHALPPCME) =>
		{
			IsInvincible = false;
			DBNCPILBMEF(HHKNBGNFBKK.Invincibility);
		});
	}

	[CompilerGenerated]
	private void JMMLDPMJAAL(object BPHHALPPCME)
	{
		IsMagnetWork = false;
		MagnetWorkRange = 0u;
		DBNCPILBMEF(HHKNBGNFBKK.Magnet);
	}

	public void KBECHKOOGKI()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnGameStart, null, null);
		AIBHJGACMFL.GGEDAFGGFOG(KCILNKKMMAA: false);
		foreach (CCNpc item in LOHDGOKPDII)
		{
			item.GGEDAFGGFOG(KCILNKKMMAA: false);
			item.HMJHLNNPMPD();
		}
		Singleton<HLABMHNEGHL>.Instance.EKELMLFAEFL();
	}

	public void CDENMHKCFAN(uint MKLGCENPBKL)
	{
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
			OAEENCIHHJD = null;
		}
		IsDoublePoint = true;
		OAEENCIHHJD = Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(MKLGCENPBKL, (object BPHHALPPCME) =>
		{
			IsDoublePoint = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnDoublePointShow, IsDoublePoint, null);
		});
		Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnDoublePointShow, IsDoublePoint, null);
	}

	public GameObject ALKPHMHCNPG(HHKNBGNFBKK PAPJDGEPNMB, Transform HIBJHKBGELE, bool FFLBFMHNFIJ = false, bool GJOMELBPHEB = false, bool FBLKFLFEGKO = false)
	{
		COLBEMNDBOK CS_0024_003C_003E8__locals14 = new COLBEMNDBOK();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals14.go = OJPKJKGGLJI.DKIJBNAAINI(CS_0024_003C_003E8__locals14.type);
		if (FFLBFMHNFIJ)
		{
			CS_0024_003C_003E8__locals14.go.transform.SetParent(HIBJHKBGELE);
			CS_0024_003C_003E8__locals14.go.transform.localPosition = Vector3.zero;
		}
		else
		{
			CS_0024_003C_003E8__locals14.go.transform.position = HIBJHKBGELE.position;
		}
		CS_0024_003C_003E8__locals14.go.transform.localScale = Vector3.one;
		CS_0024_003C_003E8__locals14.go.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (GJOMELBPHEB)
		{
			Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(1f, (object o) =>
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.OJPKJKGGLJI.NFAEEEELIDE(CS_0024_003C_003E8__locals14.type, CS_0024_003C_003E8__locals14.go);
			});
		}
		if (FBLKFLFEGKO)
		{
			CS_0024_003C_003E8__locals14.go.transform.localScale.KCLNMEODEMN(-1f);
		}
		return CS_0024_003C_003E8__locals14.go;
	}

	public void LPGHBBNLIFA()
	{
		if (OJPKJKGGLJI == null)
		{
			OJPKJKGGLJI = new HPNOFCDPDOL();
		}
		FAPFADJDPNN(Singleton<BKGMHCPCPKN>.Instance);
	}

	public void AICKGNCGOHG()
	{
		ALKPHMHCNPG(HHKNBGNFBKK.Invincibility2, AIBHJGACMFL.transform, FFLBFMHNFIJ: true, GJOMELBPHEB: true);
	}

	[CompilerGenerated]
	private void MEIJGLKAJHL(object BPHHALPPCME)
	{
		AIBHJGACMFL.GGEDAFGGFOG(KCILNKKMMAA: false);
	}

	public void DGCOGCFCDML()
	{
		AIBHJGACMFL.GGEDAFGGFOG(KCILNKKMMAA: false);
		foreach (CCNpc item in LOHDGOKPDII)
		{
			item.GGEDAFGGFOG(KCILNKKMMAA: false);
		}
		Singleton<HLABMHNEGHL>.Instance.EKELMLFAEFL();
	}

	public void PALCIMPGHGF(uint MKLGCENPBKL, uint FMDDONDECMJ)
	{
		if (BFLPMIBIHPL != null)
		{
			BFLPMIBIHPL.OFCHJEBIIKP();
			BFLPMIBIHPL = null;
		}
		if (!IsMagnetWork)
		{
			ALKPHMHCNPG(HHKNBGNFBKK.Magnet, AIBHJGACMFL.transform, FFLBFMHNFIJ: true);
		}
		IsMagnetWork = true;
		MagnetWorkRange = FMDDONDECMJ;
		BFLPMIBIHPL = Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(MKLGCENPBKL, (object BPHHALPPCME) =>
		{
			IsMagnetWork = false;
			MagnetWorkRange = 0u;
			DBNCPILBMEF(HHKNBGNFBKK.Magnet);
		});
	}

	public void MEGPADEFCNM(uint MKLGCENPBKL, uint AIJFCOCOIDE)
	{
		if (IOPJCDMJDKI != null)
		{
			IOPJCDMJDKI.OFCHJEBIIKP();
			IOPJCDMJDKI = null;
		}
		if (!IsDoubleDrop)
		{
			foreach (CCNpc item in LOHDGOKPDII)
			{
				ALKPHMHCNPG(HHKNBGNFBKK.DoubleDrop, item.transform, FFLBFMHNFIJ: true, GJOMELBPHEB: false, !item.orientationLeft);
				item.CIODABHFLNB(HBFIOEDMGFI: true);
			}
		}
		IsDoubleDrop = true;
		DoubleDropRate = AIJFCOCOIDE;
		IOPJCDMJDKI = Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(MKLGCENPBKL, (object BPHHALPPCME) =>
		{
			IsDoubleDrop = false;
			DoubleDropRate = 0u;
			DBNCPILBMEF(HHKNBGNFBKK.DoubleDrop);
			foreach (CCNpc item2 in LOHDGOKPDII)
			{
				item2.CIODABHFLNB(HBFIOEDMGFI: false);
			}
		});
	}

	public void AKJDHHJDOIG(GameObject FOKCCMBPPMC, List<GameObject> HODOMOOCLBM)
	{
		if (FOKCCMBPPMC != null)
		{
			AIBHJGACMFL = FOKCCMBPPMC.GGIKAPJFCNL<CCPlayer>();
			KODONBFHEOP = AIBHJGACMFL.GetComponent<GFSpine>()?.AIJDBFHKCBJ("Ui_Upper")?.transform;
		}
		if (HODOMOOCLBM != null && HODOMOOCLBM.Count > 0)
		{
			LOHDGOKPDII = new List<CCNpc>();
			bool flag = KDENLFDGBAL.DCNIOJIMHCP();
			for (int i = 0; i < HODOMOOCLBM.Count; i++)
			{
				CCNpc cCNpc = HODOMOOCLBM.get_Item(i).GGIKAPJFCNL<CCNpc>();
				cCNpc.orientationLeft = flag;
				float initPosX = ((HODOMOOCLBM.Count != 1) ? KDENLFDGBAL.MNHLJGBKJFI((i == 0) ? LAKBOGLJOCL.MHFMKDBFFCB : 0, (i != 0) ? LAKBOGLJOCL.NBAHGOLKKAF : 0) : 0);
				cCNpc.initPosX = initPosX;
				cCNpc.offset = ((i == 1) ? 10000 : 0);
				LOHDGOKPDII.Add(cCNpc);
				flag = !flag;
			}
		}
	}

	public void DAGDEHJPIOI(uint EACPLOIONIC)
	{
		BPFLPDBCAJM.IMEHFOJFKKB.KKPOBJNOGGM += EACPLOIONIC;
		Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnPlayerGetHurt, null, null);
		GameObject gameObject = ALKPHMHCNPG(HHKNBGNFBKK.Debuff, AIBHJGACMFL.transform, FFLBFMHNFIJ: true, GJOMELBPHEB: true);
		gameObject.transform.localPosition = new Vector3(0.04f, 1.23f, -0.03f);
		gameObject.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
		if (BPFLPDBCAJM.IMEHFOJFKKB.KKPOBJNOGGM >= BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.DFEOLOMNKLF)
		{
			AIBHJGACMFL.JCAGGFOAOOJ(LEFCOKCAGJA.Die);
			Singleton<DMDLBCIBNFF>.Instance.EPBEHHGDLNI<DFPDLEICCNG>(IGGDOFFBCIN.LifeOver);
			return;
		}
		AIBHJGACMFL.GGEDAFGGFOG(KCILNKKMMAA: true);
		AIBHJGACMFL.JCAGGFOAOOJ(LEFCOKCAGJA.Hurt);
		Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			AIBHJGACMFL.GGEDAFGGFOG(KCILNKKMMAA: false);
		});
		AIBHJGACMFL.PDGKCFJKAMM();
		HurtInvincible = true;
		Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(LAKBOGLJOCL.CFDBDJAFDDO, (object BPHHALPPCME) =>
		{
			AIBHJGACMFL.HFHJOOJBOOI();
			HurtInvincible = false;
		});
	}

	public void DABBBDDCCJN(uint CFPDINLKEEA, bool HBFIOEDMGFI)
	{
		BPFLPDBCAJM.IMEHFOJFKKB.GPCIMFOKOFB += CFPDINLKEEA;
		Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnPlayerGetPoint, CFPDINLKEEA, HBFIOEDMGFI);
	}

	[CompilerGenerated]
	private void MFDILENBDFF(object BPHHALPPCME)
	{
		IsDoubleDrop = false;
		DoubleDropRate = 0u;
		DBNCPILBMEF(HHKNBGNFBKK.DoubleDrop);
		foreach (CCNpc item in LOHDGOKPDII)
		{
			item.CIODABHFLNB(HBFIOEDMGFI: false);
		}
	}

	private void Update()
	{
		foreach (CJOFIMEDGMP item in BJBGGEBNIGP)
		{
			item.Update();
		}
	}

	private void FAPFADJDPNN(CJOFIMEDGMP EJEPJBLGALE)
	{
		if (BJBGGEBNIGP.IndexOf(EJEPJBLGALE) > 0)
		{
			Debug.LogError("Duplicate Register System：" + EJEPJBLGALE.GetType());
			return;
		}
		BJBGGEBNIGP.Add(EJEPJBLGALE);
		EJEPJBLGALE.LPGHBBNLIFA();
	}

	public void HJKBGIBHMPG()
	{
		AIBHJGACMFL.GGEDAFGGFOG(KCILNKKMMAA: true);
		foreach (CCNpc item in LOHDGOKPDII)
		{
			item.GGEDAFGGFOG(KCILNKKMMAA: true);
		}
		Singleton<HLABMHNEGHL>.Instance.FANBMNGPLKC();
	}

	public void CFPLPPJHHFG(Camera NBKOHMKKJII)
	{
		mCamera = NBKOHMKKJII;
		mUICamera = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	[CompilerGenerated]
	private void NAHIGBLBFFE(object BPHHALPPCME)
	{
		IsDoublePoint = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnDoublePointShow, IsDoublePoint, null);
	}
}
