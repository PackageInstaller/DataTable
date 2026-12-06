using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public class EPJBEABFMDJ : KODADNOCELN
{
	private bool CEKAFPAFLKP;

	public override void PJGMCHGLMAD()
	{
		if (!CEKAFPAFLKP)
		{
			CEKAFPAFLKP = true;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: true);
			Singleton<ELCLECKEIGP>.Instance.HHHHMHEAAHG = JNDFOMBONDE;
			Singleton<ELCLECKEIGP>.Instance.EIIHFHAJMCL((int BPHHALPPCME) =>
			{
				CEKAFPAFLKP = false;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40038);
			});
		}
	}

	public EPJBEABFMDJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BBLLFDBGIAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	[CompilerGenerated]
	private void MPIJAJONLIL(int BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40038);
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		if (list.IndexOf(904u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 904u)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 604u)
		};
	}
}
