using CommonFrameWork;
using UnityEngine;

public class JGIEPDDNIBK : CNCPOPCHHJH
{
	private uint NPHPMPPEIMM;

	public void MGMCLPCMJNM(GPDCPOHFKPD KKJNOCOJFFI)
	{
		NPHPMPPEIMM = Singleton<ELCLECKEIGP>.Instance.LMHDMIIJAPK(KKJNOCOJFFI.GHOANJEJADK, out var _);
	}

	private void DLINBHONOFN()
	{
		if (HLMOFAMOPEF == null)
		{
			Transform kNPKFEEOGDJ = KKJNOCOJFFI.FMNOBCJOIOC.EDMBEPIGOKE(PIMILFHPNJI.NameplateNode);
			KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyRosterStoryTipItem.prefab", kNPKFEEOGDJ, new Vector3(0f, 180f, 0f)).name = $"LobbyRosterStoryTipItem_{KKJNOCOJFFI.GHOANJEJADK}";
		}
	}

	public override void Update()
	{
		base.Update();
		if ((KKJNOCOJFFI.CJGMPBIJDOL == BMBAMAFMGMP.Lobby || KKJNOCOJFFI.HKGODKKOHGL()) && NPHPMPPEIMM != 0)
		{
			DLINBHONOFN();
			PHGOAMJKHEP(JMIBAFKJDJF: true);
		}
		else
		{
			PHGOAMJKHEP(JMIBAFKJDJF: false);
		}
	}

	public override void LPGHBBNLIFA(GPDCPOHFKPD KKJNOCOJFFI)
	{
		base.LPGHBBNLIFA(KKJNOCOJFFI);
		if (!(KKJNOCOJFFI.FMNOBCJOIOC == null))
		{
			NPHPMPPEIMM = Singleton<ELCLECKEIGP>.Instance.LMHDMIIJAPK(KKJNOCOJFFI.GHOANJEJADK, out var _);
			if (NPHPMPPEIMM != 0)
			{
				DLINBHONOFN();
			}
			PHGOAMJKHEP(JMIBAFKJDJF: false);
		}
	}
}
