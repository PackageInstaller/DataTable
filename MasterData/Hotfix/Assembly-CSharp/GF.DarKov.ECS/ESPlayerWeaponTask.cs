using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace GF.DarKov.ECS;

public class ESPlayerWeaponTask : GKAIIDMNPMN
{
	[CompilerGenerated]
	private sealed class ENLCNAAPOIJ
	{
		public ESPlayerWeaponTask _003C_003E4__this;

		public JFIFDPGICMO weaponVH;

		internal void IIBPFOFNNPE(bool success)
		{
			if (!_003C_003E4__this.PGKKAAKJDPI && _003C_003E4__this.GHBKLDAEBGN == weaponVH)
			{
				if (success && _003C_003E4__this.AKFGHJGMHHL())
				{
					weaponVH.FPNPPHIPMGF(HAMJCPFIONN: true);
					return;
				}
				ICGIBJMKKJL.JDBICMFCDPD($"[DarKovSkill] Temporary weapon mesh unavailable, weaponId={_003C_003E4__this.HOHEFNPLCLH}");
				_003C_003E4__this.MJLCFIFECPN();
			}
		}

		public ENLCNAAPOIJ()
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

	public uint HOHEFNPLCLH;

	private NOIBENINIII GDLEOKDBOJD;

	private KLEJAKJNEKA FEICIGNOMID;

	private GameObject LPNFECEIIOK;

	private HLFJFFGAHIC AKOLGEHMBIM;

	private GameObject HIFMHCJMOPB;

	private bool IBLPEFEGKMM;

	private JFIFDPGICMO GHBKLDAEBGN;

	private IDisposable POFJLHLDHEJ;

	private bool PGKKAAKJDPI;

	protected override void HEDCNIKFCDC()
	{
		if (HOHEFNPLCLH == 0)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.PCEENLDJAOB || nOIBENINIII.HBGBMHBDPGK == null || nOIBENINIII.KDNGOJBGBPC == null || nOIBENINIII.DIMLPEDMIBI == null || !nOIBENINIII.DIMLPEDMIBI.MPLBMOBPADA(out var BPNAMLNEDMJ) || BPNAMLNEDMJ == null)
		{
			return;
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(HOHEFNPLCLH, ignoreEmpty: true);
		if (dataById == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[DarKovSkill] Weapon model config not found, weaponId={HOHEFNPLCLH}");
			return;
		}
		MBOJDGNMEIC mBOJDGNMEIC = new MBOJDGNMEIC(dataById.BJHIGAPDGBP);
		if (string.IsNullOrEmpty(dataById.JOKHGFMKLHL))
		{
			EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(dataById.BJHIGAPDGBP, GCKPICGHAPN: true);
			if (eJNIMGOPKGL != null)
			{
				mBOJDGNMEIC.IBCBOAOGLLO(new HGMCBKNLAEM(eJNIMGOPKGL.BJHIGAPDGBP));
			}
		}
		string text = mBOJDGNMEIC.KDILHCGDOAC();
		if (string.IsNullOrEmpty(text))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[DarKovSkill] Weapon model path is empty, weaponId={HOHEFNPLCLH}");
			return;
		}
		GDLEOKDBOJD = nOIBENINIII;
		FEICIGNOMID = nOIBENINIII.DIMLPEDMIBI;
		LPNFECEIIOK = BPNAMLNEDMJ;
		AKOLGEHMBIM = nOIBENINIII.HBGBMHBDPGK.JLKJKILKOAF;
		POFJLHLDHEJ = AKOLGEHMBIM?.HKCDNOJILOK();
		GHBKLDAEBGN = new JFIFDPGICMO(FEICIGNOMID)
		{
			BEDLNMOFOIA = text,
			JKCOFNDNCDI = nOIBENINIII.KDNGOJBGBPC.IODODMBCHPI
		};
		KPBMIKECGNI(GHBKLDAEBGN, mBOJDGNMEIC);
	}

	private async Task KPBMIKECGNI(JFIFDPGICMO JLKJKILKOAF, MBOJDGNMEIC OEOKDLCHBEC)
	{
		ENLCNAAPOIJ CS_0024_003C_003E8__locals13 = new ENLCNAAPOIJ();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.weaponVH = JLKJKILKOAF;
		try
		{
			bool loaded = await CS_0024_003C_003E8__locals13.weaponVH.CBBBACEDFIK();
			while (!PGKKAAKJDPI && AKFGHJGMHHL() && (AKOLGEHMBIM?.CEGLHPJPGDC ?? false))
			{
				await Task.Yield();
			}
			if (PGKKAAKJDPI || GHBKLDAEBGN != CS_0024_003C_003E8__locals13.weaponVH)
			{
				return;
			}
			if (!loaded || !AKFGHJGMHHL() || !CS_0024_003C_003E8__locals13.weaponVH.MPLBMOBPADA(out var BPNAMLNEDMJ))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DarKovSkill] Temporary weapon model unavailable, weaponId={HOHEFNPLCLH}");
				MJLCFIFECPN();
				return;
			}
			if (AKOLGEHMBIM != null)
			{
				IBLPEFEGKMM = AKOLGEHMBIM.MPLBMOBPADA(out HIFMHCJMOPB);
			}
			if (OEOKDLCHBEC.HGMCBKNLAEM != null)
			{
				WeaponAssembler component = BPNAMLNEDMJ.GetComponent<WeaponAssembler>();
				if (component == null)
				{
					throw new InvalidOperationException("Temporary weapon model has no WeaponAssembler.");
				}
				component.EMLMAJEFOJL(OEOKDLCHBEC.HGMCBKNLAEM);
			}
			if (!CS_0024_003C_003E8__locals13.weaponVH.MCFCIMDABED(LPNFECEIIOK, (bool success) =>
			{
				if (!CS_0024_003C_003E8__locals13._003C_003E4__this.PGKKAAKJDPI && CS_0024_003C_003E8__locals13._003C_003E4__this.GHBKLDAEBGN == CS_0024_003C_003E8__locals13.weaponVH)
				{
					if (success && CS_0024_003C_003E8__locals13._003C_003E4__this.AKFGHJGMHHL())
					{
						CS_0024_003C_003E8__locals13.weaponVH.FPNPPHIPMGF(HAMJCPFIONN: true);
					}
					else
					{
						ICGIBJMKKJL.JDBICMFCDPD($"[DarKovSkill] Temporary weapon mesh unavailable, weaponId={CS_0024_003C_003E8__locals13._003C_003E4__this.HOHEFNPLCLH}");
						CS_0024_003C_003E8__locals13._003C_003E4__this.MJLCFIFECPN();
					}
				}
			}))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[DarKovSkill] Temporary weapon binding failed, weaponId={HOHEFNPLCLH}");
				MJLCFIFECPN();
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarKovSkill] Temporary weapon model failed, weaponId={HOHEFNPLCLH}, error={arg}");
			MJLCFIFECPN();
		}
	}

	protected override void LCJPHCHEHGO()
	{
		MJLCFIFECPN();
	}

	private bool AKFGHJGMHHL()
	{
		if (GDLEOKDBOJD != null && !GDLEOKDBOJD.PCEENLDJAOB && LPNFECEIIOK != null && GDLEOKDBOJD.DIMLPEDMIBI == FEICIGNOMID && GDLEOKDBOJD.HBGBMHBDPGK?.JLKJKILKOAF == AKOLGEHMBIM && FEICIGNOMID.MPLBMOBPADA(out var BPNAMLNEDMJ) && BPNAMLNEDMJ == LPNFECEIIOK)
		{
			if (IBLPEFEGKMM)
			{
				if (AKOLGEHMBIM.MPLBMOBPADA(out var BPNAMLNEDMJ2) && BPNAMLNEDMJ2 != null)
				{
					return BPNAMLNEDMJ2 == HIFMHCJMOPB;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void MJLCFIFECPN()
	{
		if (PGKKAAKJDPI)
		{
			return;
		}
		PGKKAAKJDPI = true;
		try
		{
			GHBKLDAEBGN?.ACOFDDBLBMI();
		}
		finally
		{
			POFJLHLDHEJ?.Dispose();
			POFJLHLDHEJ = null;
			GHBKLDAEBGN = null;
			AKOLGEHMBIM = null;
			HIFMHCJMOPB = null;
			IBLPEFEGKMM = false;
			LPNFECEIIOK = null;
			FEICIGNOMID = null;
			GDLEOKDBOJD = null;
		}
	}

	protected override void MHEEICBDOEE()
	{
		MJLCFIFECPN();
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!PGKKAAKJDPI && GDLEOKDBOJD != null && !AKFGHJGMHHL())
		{
			MJLCFIFECPN();
		}
	}

	protected override void MGLMFCAKBCJ(string[] DMLAAAJAFLL)
	{
		HOHEFNPLCLH = FFLEAKKDJEJ(DMLAAAJAFLL, 0);
	}

	protected override void GHNPBJBDBLI()
	{
		MJLCFIFECPN();
	}
}
