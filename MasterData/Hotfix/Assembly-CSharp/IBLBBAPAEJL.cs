using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class IBLBBAPAEJL
{
	public enum CGAINOBLPPD
	{
		None = -1,
		Idle,
		Running,
		Error
	}

	[CompilerGenerated]
	private uint LCEDFAGFGBK__BackingField;

	[CompilerGenerated]
	private GNAAAIAHIPG PKECLLIDLLM__BackingField;

	private MLGCBFDMNPA PEIMNEINELE;

	private CGAINOBLPPD AMDENPJBNDF = CGAINOBLPPD.None;

	private List<uint> GLEBGDBODGI;

	private List<uint> FHPDJPFIPIB;

	private List<Animator> NKGDBHCILKB = new List<Animator>();

	private List<GNAAAIAHIPG> CEHCMMMOAFF = new List<GNAAAIAHIPG>();

	private List<DCDGFNLILCJ> BLPDDCJLJIN = new List<DCDGFNLILCJ>();

	private Action ACOMHBOCJJH;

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

	public GNAAAIAHIPG FJALFJMNFHG
	{
		[CompilerGenerated]
		get
		{
			return PKECLLIDLLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKECLLIDLLM__BackingField = value;
		}
	}

	public IBLBBAPAEJL(uint DONIJOKCEHD, MLGCBFDMNPA LBAGFFMFJLC)
	{
		NIGNAOPNOIE = DONIJOKCEHD;
		PEIMNEINELE = LBAGFFMFJLC;
	}

	private void IIKEAKFOKGH()
	{
		if (GLEBGDBODGI == null)
		{
			GLEBGDBODGI = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			GLEBGDBODGI.Add(FJALFJMNFHG.BHHDFGNPJGE.GPNEDNDNELJ);
			if (CEHCMMMOAFF.Count > 1)
			{
				GNAAAIAHIPG gNAAAIAHIPG = CEHCMMMOAFF.get_Item(1);
				if (gNAAAIAHIPG != null)
				{
					GLEBGDBODGI.Add(gNAAAIAHIPG.BHHDFGNPJGE.GPNEDNDNELJ);
				}
			}
		}
		if (FHPDJPFIPIB != null)
		{
			return;
		}
		FHPDJPFIPIB = new List<uint>();
		foreach (GNAAAIAHIPG item in CEHCMMMOAFF)
		{
			if (!GLEBGDBODGI.Contains(item.BHHDFGNPJGE.GPNEDNDNELJ))
			{
				FHPDJPFIPIB.Add(item.BHHDFGNPJGE.GPNEDNDNELJ);
			}
		}
	}

	private void LPPAJJGAGKC(CGAINOBLPPD BLDCAGLHICC)
	{
		if (AMDENPJBNDF == BLDCAGLHICC)
		{
			return;
		}
		foreach (Animator item in NKGDBHCILKB)
		{
			item.SetInteger("state", (int)BLDCAGLHICC);
		}
		AMDENPJBNDF = BLDCAGLHICC;
	}

	public void CDDIIKKOFHM(IReadOnlyList<CPLDBCPDIDO> JNPKKNPHAOK, Action JJKNCOLEFOO)
	{
		float gMLNMKJCLGK = 3.35f;
		if (DOIAAKIFOEE.AJMJMLOJEIL == DOIAAKIFOEE.JEIFNAKHAIM.BattleTwiceSpeed)
		{
			gMLNMKJCLGK = 3.3f;
		}
		else if (DOIAAKIFOEE.AJMJMLOJEIL == DOIAAKIFOEE.JEIFNAKHAIM.BattleThriceSpeed)
		{
			gMLNMKJCLGK = 3.5f;
		}
		BLPDDCJLJIN.Clear();
		ACOMHBOCJJH = JJKNCOLEFOO;
		foreach (CPLDBCPDIDO item in JNPKKNPHAOK)
		{
			HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(item.IEBJBCIMBDM);
			if (!hCMEGELGGDA.LADOMFNPHAO)
			{
				BLPDDCJLJIN.Add(hCMEGELGGDA.BEBAEGFKLFI(item, gMLNMKJCLGK));
			}
		}
		LPPAJJGAGKC(CGAINOBLPPD.Running);
	}

	public void GCOIBHGFMOC()
	{
		FJALFJMNFHG = null;
		CEHCMMMOAFF.Clear();
		NKGDBHCILKB.Clear();
		if (GLEBGDBODGI != null)
		{
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(GLEBGDBODGI);
			GLEBGDBODGI = null;
		}
		if (ACOMHBOCJJH != null)
		{
			BLPDDCJLJIN.Clear();
			ACOMHBOCJJH = null;
		}
	}

	public void LPGHBBNLIFA()
	{
		LPPAJJGAGKC(CGAINOBLPPD.Running);
	}

	public void FHBAKIIFOHH(GNAAAIAHIPG ADAMEAFPAAN)
	{
		if (ADAMEAFPAAN.FJEPJGLIGNL())
		{
			FJALFJMNFHG = ADAMEAFPAAN;
		}
		CEHCMMMOAFF.Add(ADAMEAFPAAN);
		Animator animator = ADAMEAFPAAN.AEMIODFJKKJ.EDKDAPFBELC<Animator>();
		if (animator != null)
		{
			NKGDBHCILKB.Add(animator);
		}
	}

	public void Update()
	{
		if (AMDENPJBNDF == CGAINOBLPPD.Running)
		{
			foreach (DCDGFNLILCJ item in BLPDDCJLJIN)
			{
				if (!item.EJDNGDNKGOK())
				{
					return;
				}
			}
			BLPDDCJLJIN.Clear();
			ACOMHBOCJJH?.Invoke();
			ACOMHBOCJJH = null;
		}
		LPPAJJGAGKC(GLFBEICCEKJ() ? CGAINOBLPPD.Error : CGAINOBLPPD.Idle);
	}

	private bool GLFBEICCEKJ()
	{
		IIKEAKFOKGH();
		foreach (uint item in FHPDJPFIPIB)
		{
			long bJHIGAPDGBP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM.HIHGMJKGBID(item);
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.EPNMLFLMPJF(bJHIGAPDGBP);
			if (hCMEGELGGDA != null && hCMEGELGGDA.AENAHKGIEBP > 1)
			{
				return true;
			}
		}
		for (int i = 0; i < GLEBGDBODGI.Count; i++)
		{
			if (!PEIMNEINELE.PHOLBPNDNGM.BEPLNHDONMN(GLEBGDBODGI.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}
}
