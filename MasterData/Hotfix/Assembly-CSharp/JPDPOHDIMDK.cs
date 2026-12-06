using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class JPDPOHDIMDK : PFHGLKPKIMA
{
	[CompilerGenerated]
	private uint PIACFMJBPNO__BackingField;

	private LCCDCNKMNAE HFIGBAGFAHG;

	public uint EKOGLCCPAPK
	{
		[CompilerGenerated]
		get
		{
			return PIACFMJBPNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIACFMJBPNO__BackingField = value;
		}
	}

	protected override void JHOBEDKPBIO()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(HFIGBAGFAHG);
		HFIGBAGFAHG = null;
	}

	public JPDPOHDIMDK(uint LCOENBNFJBE, uint KOKKEMABOMA, GameObject PJIBLJBPEAO, uint CJJKMPMJOGB)
		: base(LCOENBNFJBE, PJIBLJBPEAO)
	{
		EKOGLCCPAPK = CJJKMPMJOGB;
		HFIGBAGFAHG = new LCCDCNKMNAE();
		HFIGBAGFAHG.PKBKGFGNFBL(this);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(HFIGBAGFAHG);
		NLANFLIILIK = new DLEOGHBDLKE();
		NLANFLIILIK.LPGHBBNLIFA(AMGEEMKONGM, OMLLHNECHED, KOKKEMABOMA, 515u);
	}
}
