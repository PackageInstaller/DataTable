using System;

internal sealed class FNDELNPLAFC : PBIJIHAGHLO
{
	private static bool OHDOLLHGHML(AEMMAGNNCEO NAALIKDNMLM)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	public void FPAPOHKMACF(OBKKFMJNPNJ IPOOHDCBDBG, uint KOKKEMABOMA)
	{
		if (IPOOHDCBDBG == OBKKFMJNPNJ.None || KOKKEMABOMA == 0)
		{
			return;
		}
		try
		{
			BCIDMEPMAIE bCIDMEPMAIE = LKPKEOCIFAI.FILDPFFGOPC?.GetDataById(KOKKEMABOMA);
			if (bCIDMEPMAIE != null)
			{
				uint num = POJBCJGPAAI(bCIDMEPMAIE, IPOOHDCBDBG);
				if (num != 0)
				{
					CGBMGEDJEOK.GIHGGCIHBLK((int)num);
				}
			}
		}
		catch (Exception arg)
		{
			BBPAEBCFJHG.HCACLDKOOCC("Audio", $"Playback failed. itemId={KOKKEMABOMA}, cue={IPOOHDCBDBG}, exception={arg}");
		}
	}

	private static bool ENJDNKLKPJI(KMFPCHDNGGL EKKHGACDHMG)
	{
		if (EKKHGACDHMG.BLJPNBFNBPB == AEMMAGNNCEO.TempBag)
		{
			return EKKHGACDHMG.KKGEHCPMFDC.ENADOCEEBKN != AEMMAGNNCEO.TempBag;
		}
		return false;
	}

	public void NILCOJBALGE(KMFPCHDNGGL EKKHGACDHMG)
	{
		FPAPOHKMACF(EPOFFBFAFDH(EKKHGACDHMG), EKKHGACDHMG.BPALELNKPLE.KOKKEMABOMA);
	}

	public OBKKFMJNPNJ EPOFFBFAFDH(KMFPCHDNGGL EKKHGACDHMG)
	{
		switch (EKKHGACDHMG.HPJHGCMDJAB)
		{
		case MBIMBJGPBPH.Use:
			return OBKKFMJNPNJ.None;
		case MBIMBJGPBPH.Split:
			return OBKKFMJNPNJ.Split;
		case MBIMBJGPBPH.Discard:
		case MBIMBJGPBPH.DiscardWeaponAmmo:
			return OBKKFMJNPNJ.Discard;
		case MBIMBJGPBPH.EquipAttachment:
		case MBIMBJGPBPH.InstallWeaponPlugin:
		case MBIMBJGPBPH.ReplaceWeaponPlugin:
			return OBKKFMJNPNJ.Equip;
		case MBIMBJGPBPH.TransferWeaponPlugin:
			return OBKKFMJNPNJ.Transfer;
		case MBIMBJGPBPH.MoveWeaponAttachment:
			if (!BFMLCBGMPNE(EKKHGACDHMG.KKGEHCPMFDC.ENADOCEEBKN))
			{
				return OBKKFMJNPNJ.Takeoff;
			}
			return OBKKFMJNPNJ.Equip;
		case MBIMBJGPBPH.MoveToTarget:
		case MBIMBJGPBPH.BulletAutoTransfer:
			if (BFMLCBGMPNE(EKKHGACDHMG.KKGEHCPMFDC.ENADOCEEBKN))
			{
				return OBKKFMJNPNJ.Equip;
			}
			if (!ENJDNKLKPJI(EKKHGACDHMG))
			{
				if (!OHDOLLHGHML(EKKHGACDHMG.BLJPNBFNBPB))
				{
					return OBKKFMJNPNJ.Transfer;
				}
				return OBKKFMJNPNJ.Takeoff;
			}
			return OBKKFMJNPNJ.Get;
		case MBIMBJGPBPH.MoveQuickBarItem:
		case MBIMBJGPBPH.LockSlot:
		case MBIMBJGPBPH.UnlockSlot:
		case MBIMBJGPBPH.UnbindQuickBar:
		case MBIMBJGPBPH.QuickBarMappingExchange:
			return OBKKFMJNPNJ.Transfer;
		case MBIMBJGPBPH.UnloadWeaponItem:
		case MBIMBJGPBPH.UnloadWeaponPlugin:
			return OBKKFMJNPNJ.Takeoff;
		default:
			return OBKKFMJNPNJ.None;
		}
	}

	private static bool BFMLCBGMPNE(AEMMAGNNCEO NAALIKDNMLM)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	public FNDELNPLAFC()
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

	private static uint POJBCJGPAAI(BCIDMEPMAIE KFLOCINDAAA, OBKKFMJNPNJ IPOOHDCBDBG)
	{
		return IPOOHDCBDBG switch
		{
			OBKKFMJNPNJ.Get => KFLOCINDAAA.GCOMOELLLIF, 
			OBKKFMJNPNJ.Use => KFLOCINDAAA.EJBDNEOOOBL, 
			OBKKFMJNPNJ.Split => KFLOCINDAAA.JPMMILICPHG, 
			OBKKFMJNPNJ.Discard => KFLOCINDAAA.PLLMDJIMHBK, 
			OBKKFMJNPNJ.Find => KFLOCINDAAA.MOOEFFBJFDK, 
			OBKKFMJNPNJ.Search => KFLOCINDAAA.ICIAGOEBPPD, 
			OBKKFMJNPNJ.Drag => KFLOCINDAAA.LPCPGKDEKFB, 
			OBKKFMJNPNJ.Release => KFLOCINDAAA.FJEDODFHKPJ, 
			OBKKFMJNPNJ.Equip => KFLOCINDAAA.ONBLMBBMPLD, 
			OBKKFMJNPNJ.Takeoff => KFLOCINDAAA.DPNNLHEOGGL, 
			OBKKFMJNPNJ.Transfer => KFLOCINDAAA.NFBBBBHICIN, 
			_ => 0u, 
		};
	}
}
