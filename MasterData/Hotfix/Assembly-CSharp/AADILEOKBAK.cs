using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class AADILEOKBAK : PFHGLKPKIMA
{
	[CompilerGenerated]
	private uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private bool MFBENEEEHNB__BackingField;

	private CNHPMEBOKJK HFIGBAGFAHG;

	private GameObject HOPFLKKLKHJ;

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHMKNKEHHPN__BackingField = value;
		}
	}

	public bool NOLHKMOOKEI
	{
		[CompilerGenerated]
		get
		{
			return MFBENEEEHNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MFBENEEEHNB__BackingField = value;
		}
	}

	public CNHPMEBOKJK BBGNPLHACDB => HFIGBAGFAHG;

	protected override void JHOBEDKPBIO()
	{
		if (HFIGBAGFAHG != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(HFIGBAGFAHG);
			HFIGBAGFAHG = null;
		}
		if (HOPFLKKLKHJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HOPFLKKLKHJ);
		}
	}

	public AADILEOKBAK(uint LCOENBNFJBE, uint KOKKEMABOMA, GameObject PJIBLJBPEAO, bool ALNHMLCPNBP, bool ABGIHLELNFI)
		: base(LCOENBNFJBE, PJIBLJBPEAO)
	{
		HFECNFHCGGM = KOKKEMABOMA;
		NOLHKMOOKEI = ABGIHLELNFI;
		if (ALNHMLCPNBP)
		{
			HOPFLKKLKHJ = Singleton<JIHMNDGPNMF>.Instance.CNAFAPODFNF("Lobby_Party_Task_Item");
			HOPFLKKLKHJ.transform.parent = AMGEEMKONGM.transform.parent;
			HOPFLKKLKHJ.transform.localPosition = AMGEEMKONGM.transform.localPosition;
		}
	}

	public void GOJPDHDJBDI(uint PEHAAICBIDH)
	{
		HFIGBAGFAHG = new CNHPMEBOKJK();
		HFIGBAGFAHG.PKBKGFGNFBL(this, PEHAAICBIDH);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(HFIGBAGFAHG);
		NLANFLIILIK = new DLEOGHBDLKE();
		NLANFLIILIK.LPGHBBNLIFA(AMGEEMKONGM, OMLLHNECHED, HFECNFHCGGM, PEHAAICBIDH);
		HNKAGICKODD();
	}

	public override void GEGMMJHKJMP()
	{
		if (HFIGBAGFAHG != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(HFIGBAGFAHG);
		}
		HFIGBAGFAHG = null;
		base.GEGMMJHKJMP();
	}

	protected override void HNKAGICKODD()
	{
		base.HNKAGICKODD();
		HOPFLKKLKHJ.KJKHOEOBEPE(NFPCBJLKFBL);
	}

	public void CDIHMOADEBH(bool IDJOLHPECMD)
	{
		if (NLANFLIILIK != null)
		{
			NLANFLIILIK.PHGOAMJKHEP(IDJOLHPECMD);
		}
	}
}
