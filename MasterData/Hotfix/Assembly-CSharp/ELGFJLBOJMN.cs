using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Interact;
using UnityEngine;

public class ELGFJLBOJMN
{
	public EKFEIILACBC LLAFIOMCEOA;

	public GameObject GLJNNIENOBL;

	public GameObject PDMDNOLFHJA;

	public LimitedInteractBinding EIKKHMPKPNA;

	public INJIAMBDPFO OFHGNHNADGG;

	private MCMAIMLKOCP MBPKHLGGANK;

	private void LOLNBGLNOLC()
	{
		if (!(GLJNNIENOBL == null))
		{
			GameObject gameObject = new GameObject("InteractPoint");
			gameObject.transform.parent = GLJNNIENOBL.transform;
			gameObject.transform.localPosition = new Vector3(0f, 1f, 0f);
			gameObject.transform.localEulerAngles = Vector3.zero;
			PDMDNOLFHJA = Singleton<JIHMNDGPNMF>.Instance.CNAFAPODFNF(LLAFIOMCEOA.DHFDLIIJLKP);
			if (!(PDMDNOLFHJA == null))
			{
				PDMDNOLFHJA.transform.SetParent(GLJNNIENOBL.transform, worldPositionStays: false);
			}
		}
	}

	public ELGFJLBOJMN()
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

	public void EKAIALCAEOO()
	{
		if (OFHGNHNADGG != null)
		{
			OFHGNHNADGG.BGEOHDGJPOC();
		}
		OFHGNHNADGG = new INJIAMBDPFO();
		OFHGNHNADGG.LPGHBBNLIFA(this);
		IDLGIOCPGGO(JMIBAFKJDJF: true);
	}

	private void EMBKFIMDKDO()
	{
		if (LLAFIOMCEOA != null && LLAFIOMCEOA.GINCOJIAGKC > 0)
		{
			MBPKHLGGANK = Singleton<GIFAMAJJIJH>.Instance.JFAHMKEFADA(LLAFIOMCEOA.GINCOJIAGKC, (object NAPOICNDPCB) =>
			{
				GCOIBHGFMOC();
			});
		}
	}

	public void Update()
	{
		if (OFHGNHNADGG != null)
		{
			OFHGNHNADGG.Update();
		}
	}

	public void EJJINKKHECJ()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < LLAFIOMCEOA.ACFFDNHHDGH || num > LLAFIOMCEOA.GINCOJIAGKC)
		{
			GCOIBHGFMOC();
		}
	}

	public void GCOIBHGFMOC()
	{
		MBPKHLGGANK?.OFCHJEBIIKP();
		MBPKHLGGANK = null;
		if (PDMDNOLFHJA != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PDMDNOLFHJA);
			PDMDNOLFHJA = null;
		}
		if (EIKKHMPKPNA != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(EIKKHMPKPNA);
			Object.Destroy(EIKKHMPKPNA.gameObject);
			EIKKHMPKPNA = null;
		}
		if (OFHGNHNADGG != null)
		{
			OFHGNHNADGG.BGEOHDGJPOC();
			OFHGNHNADGG = null;
		}
	}

	[CompilerGenerated]
	private void PBKBCIGGALI(object NAPOICNDPCB)
	{
		GCOIBHGFMOC();
	}

	public void LPGHBBNLIFA(uint HEPKCKOBNEP)
	{
		LLAFIOMCEOA = LKPKEOCIFAI.DPGMMJLMJDK.GetDataById(HEPKCKOBNEP);
		if (LLAFIOMCEOA != null)
		{
			GLJNNIENOBL = new GameObject($"LimitedInteract_{LLAFIOMCEOA.DFIEAENAOEP}_{HEPKCKOBNEP}");
			GLJNNIENOBL.transform.position = new Vector3((float)LLAFIOMCEOA.CIFGCLAPDHI[0], (float)LLAFIOMCEOA.CIFGCLAPDHI[1], (float)LLAFIOMCEOA.CIFGCLAPDHI[2]);
			GLJNNIENOBL.transform.eulerAngles = new Vector3((float)LLAFIOMCEOA.LLKOLAIIBDB[0], (float)LLAFIOMCEOA.LLKOLAIIBDB[1], (float)LLAFIOMCEOA.LLKOLAIIBDB[2]);
			GLJNNIENOBL.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.GAKOGNJOLLG.transform, worldPositionStays: true);
			LOLNBGLNOLC();
			EKAIALCAEOO();
			EIKKHMPKPNA = GLJNNIENOBL.AddComponent<LimitedInteractBinding>();
			EIKKHMPKPNA.PKBKGFGNFBL(this);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(EIKKHMPKPNA);
			EMBKFIMDKDO();
		}
	}

	public void IDLGIOCPGGO(bool JMIBAFKJDJF)
	{
		if (OFHGNHNADGG != null)
		{
			OFHGNHNADGG.PHGOAMJKHEP(JMIBAFKJDJF);
		}
	}
}
