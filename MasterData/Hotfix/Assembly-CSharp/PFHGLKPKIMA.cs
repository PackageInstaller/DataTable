using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public abstract class PFHGLKPKIMA
{
	[CompilerGenerated]
	private uint NHBGEHGGCPB__BackingField;

	[CompilerGenerated]
	private GameObject GKMLJDIMHDN__BackingField;

	protected DLEOGHBDLKE NLANFLIILIK;

	private bool NEOOIANDAOK = true;

	private bool KJJNIFOKAOD = true;

	private uint ACJCNAEDBAE;

	public uint OMLLHNECHED
	{
		[CompilerGenerated]
		get
		{
			return NHBGEHGGCPB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NHBGEHGGCPB__BackingField = value;
		}
	}

	public GameObject AMGEEMKONGM
	{
		[CompilerGenerated]
		get
		{
			return GKMLJDIMHDN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			GKMLJDIMHDN__BackingField = value;
		}
	}

	public DLEOGHBDLKE PMIMGMNDPCG => NLANFLIILIK;

	protected bool NFPCBJLKFBL
	{
		get
		{
			if (NEOOIANDAOK)
			{
				return KJJNIFOKAOD;
			}
			return false;
		}
	}

	protected bool FPNLKKMEJCO => KJJNIFOKAOD;

	public void MMLAALGKDPO()
	{
		if (ACJCNAEDBAE != 0)
		{
			AIEDLIEOKEG((MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.LobbySceneManager)?.OKDEINLHNMG(ACJCNAEDBAE) ?? false);
		}
	}

	protected virtual void JHOBEDKPBIO()
	{
	}

	protected virtual void HNKAGICKODD()
	{
		AMGEEMKONGM.KJKHOEOBEPE(NFPCBJLKFBL);
		if (NLANFLIILIK != null)
		{
			NLANFLIILIK.PHGOAMJKHEP(NFPCBJLKFBL);
		}
	}

	protected PFHGLKPKIMA(uint LCOENBNFJBE, GameObject PJIBLJBPEAO)
	{
		OMLLHNECHED = LCOENBNFJBE;
		AMGEEMKONGM = PJIBLJBPEAO;
	}

	public virtual void Update()
	{
		if (NLANFLIILIK != null)
		{
			NLANFLIILIK.Update();
		}
	}

	public void MMGEIPNGGIL(uint FGGOFDJBDKM)
	{
		ACJCNAEDBAE = FGGOFDJBDKM;
		MMLAALGKDPO();
	}

	public virtual void AIEDLIEOKEG(bool IDJOLHPECMD)
	{
		if (KJJNIFOKAOD != IDJOLHPECMD)
		{
			KJJNIFOKAOD = IDJOLHPECMD;
			HNKAGICKODD();
		}
	}

	public virtual void GEGMMJHKJMP()
	{
		if (NLANFLIILIK != null)
		{
			NLANFLIILIK.BGEOHDGJPOC();
		}
		NLANFLIILIK = null;
		if (AMGEEMKONGM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AMGEEMKONGM);
		}
		JHOBEDKPBIO();
	}

	public virtual void JNHPDEIPAOO(bool IDJOLHPECMD)
	{
		NEOOIANDAOK = IDJOLHPECMD;
		HNKAGICKODD();
	}
}
