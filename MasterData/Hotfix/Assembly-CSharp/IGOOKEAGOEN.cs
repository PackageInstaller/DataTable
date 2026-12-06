internal static class IGOOKEAGOEN
{
	public static string NOAICJKAOJO(GHAKKNHFJLF MLIFPOFBLAD)
	{
		return MLIFPOFBLAD switch
		{
			GHAKKNHFJLF.Equip => EBKIANCIKLJ.GMBACJEEACH(2002021), 
			GHAKKNHFJLF.BindQuickBar => EBKIANCIKLJ.GMBACJEEACH(2030012), 
			GHAKKNHFJLF.Transfer => EBKIANCIKLJ.GMBACJEEACH(2002019), 
			GHAKKNHFJLF.Unload => EBKIANCIKLJ.GMBACJEEACH(2002018), 
			GHAKKNHFJLF.Pickup => EBKIANCIKLJ.GMBACJEEACH(2002017), 
			_ => string.Empty, 
		};
	}

	public static string NLEMOAHICMK(HMHABPDEHMH CLPIBAHMDDP)
	{
		return EBKIANCIKLJ.GMBACJEEACH(ILKEEGLJHAC(CLPIBAHMDDP));
	}

	public static int ILKEEGLJHAC(HMHABPDEHMH CLPIBAHMDDP)
	{
		switch (CLPIBAHMDDP)
		{
		case HMHABPDEHMH.TaskItemCannotMove:
			return 2001046;
		case HMHABPDEHMH.TaskItemCannotDiscard:
			return 2001047;
		case HMHABPDEHMH.TargetSpaceInsufficient:
			return 2002008;
		case HMHABPDEHMH.AmmoOverflowNoSpace:
			return 2002047;
		case HMHABPDEHMH.EquipmentRequired:
			return 2012005;
		case HMHABPDEHMH.WeaponAttachmentIncompatible:
			return 2002058;
		case HMHABPDEHMH.AttachmentIncompatible:
		case HMHABPDEHMH.AttachmentExchangeIncompatible:
			return 2012006;
		case HMHABPDEHMH.ItemLocked:
			return 2002053;
		case HMHABPDEHMH.TargetSlotLocked:
		case HMHABPDEHMH.TargetSlotIncompatible:
		case HMHABPDEHMH.ExchangeNotAllowed:
		case HMHABPDEHMH.QuickBarItemNotBindable:
		case HMHABPDEHMH.WeaponSlotIncompatible:
		case HMHABPDEHMH.AmmoIncompatible:
		case HMHABPDEHMH.PluginSlotIncompatible:
		case HMHABPDEHMH.TaskItemRestricted:
			return 2002007;
		default:
			return 0;
		}
	}
}
