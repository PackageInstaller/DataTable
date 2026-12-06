internal static class CKEEIJFAEIM
{
	public static bool GPINJKGCFKN(MELNFCGJEBN BACILMHKPHB, PALJNICKNKO MGECHKNIMJO)
	{
		JJBIPDIFJAP jJBIPDIFJAP = BFHNJOHEMDK.BEPHKBFMLCJ;
		if (jJBIPDIFJAP == JJBIPDIFJAP.None)
		{
			return false;
		}
		return (jJBIPDIFJAP & LGGBLADHMDC(BACILMHKPHB, MGECHKNIMJO)) != 0;
	}

	private static JJBIPDIFJAP LGGBLADHMDC(MELNFCGJEBN BACILMHKPHB, PALJNICKNKO MGECHKNIMJO)
	{
		switch (BACILMHKPHB)
		{
		case MELNFCGJEBN.Discard:
			return JJBIPDIFJAP.Discard;
		case MELNFCGJEBN.DragDrop:
			return JJBIPDIFJAP.DragDrop;
		case MELNFCGJEBN.DoubleClick:
			if (MGECHKNIMJO != PALJNICKNKO.QuickTransferKey)
			{
				return JJBIPDIFJAP.DoubleClick;
			}
			return JJBIPDIFJAP.OtherActions;
		default:
			return JJBIPDIFJAP.OtherActions;
		}
	}

	public static bool AGANGLFOGOE()
	{
		return BFHNJOHEMDK.GCMEBJMCLBO(JJBIPDIFJAP.DragDrop);
	}
}
