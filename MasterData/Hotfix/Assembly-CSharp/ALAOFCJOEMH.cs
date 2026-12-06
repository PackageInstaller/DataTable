using System;

internal sealed class ALAOFCJOEMH
{
	private readonly MNIPMAJMEDJ NEEBPPIPBBP;

	private readonly BOCDOFLIAII EGMCDJBNJLD;

	private bool FPNKPDPBMKI(int BGDOLMNJGOA, MEIPFEEBMBE EFOPHMNABJL, out MNACOGJNEJK OPADFCOKLIM)
	{
		OPADFCOKLIM = default;
		if (!EGMCDJBNJLD.JOLPNEKAHIL(BGDOLMNJGOA, out var GLMHFKJLMDP))
		{
			return false;
		}
		switch (EFOPHMNABJL)
		{
		case MEIPFEEBMBE.GunWeapon:
			OPADFCOKLIM = new MNACOGJNEJK(IIMIJKPMDCF.ModBag, BGDOLMNJGOA, GLMHFKJLMDP);
			return true;
		case MEIPFEEBMBE.Ammo:
			OPADFCOKLIM = new MNACOGJNEJK(IIMIJKPMDCF.BulletBag, 0, GLMHFKJLMDP);
			return true;
		default:
		{
			if (!PABELFHAFMA.NGMCCKJNFLA(EFOPHMNABJL, out var EMIODLNLOAI))
			{
				return false;
			}
			OPADFCOKLIM = new MNACOGJNEJK(IIMIJKPMDCF.ModBag, EMIODLNLOAI, GLMHFKJLMDP);
			return true;
		}
		}
	}

	public bool JFLINFKDKOM(IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, MEIPFEEBMBE HKDEECIGINJ, out MNACOGJNEJK OPADFCOKLIM)
	{
		OPADFCOKLIM = default;
		if (MFKPKHGPOCK < 0)
		{
			return false;
		}
		switch (CHKEMPKIOCP)
		{
		case IFMPPNOEGIK.Backpack:
			OPADFCOKLIM = new MNACOGJNEJK(IIMIJKPMDCF.PlayerBag, MFKPKHGPOCK, 0u);
			return true;
		case IFMPPNOEGIK.SafeBox:
			OPADFCOKLIM = new MNACOGJNEJK(IIMIJKPMDCF.PlayerLockBag, MFKPKHGPOCK, 0u);
			return true;
		case IFMPPNOEGIK.Equipment:
		{
			if (!NEEBPPIPBBP.NEEBCBABJNE(MFKPKHGPOCK, out var KMGKMBGJOCK))
			{
				return false;
			}
			OPADFCOKLIM = new MNACOGJNEJK(IIMIJKPMDCF.EquipBag, (int)KMGKMBGJOCK, 0u);
			return true;
		}
		case IFMPPNOEGIK.Weapon:
			return FPNKPDPBMKI(MFKPKHGPOCK, HKDEECIGINJ, out OPADFCOKLIM);
		default:
			return false;
		}
	}

	public ALAOFCJOEMH(MNIPMAJMEDJ DMLAAAJAFLL, BOCDOFLIAII GHKBODMCNCP)
	{
		NEEBPPIPBBP = DMLAAAJAFLL ?? throw new ArgumentNullException("data");
		EGMCDJBNJLD = GHKBODMCNCP ?? throw new ArgumentNullException("sync");
	}
}
