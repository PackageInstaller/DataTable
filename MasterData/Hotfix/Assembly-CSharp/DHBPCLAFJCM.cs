using System.Collections.Generic;

internal sealed class DHBPCLAFJCM
{
	private readonly Dictionary<uint, AHLHMLDPFNL> FGAPEIJOAGE = new Dictionary<uint, AHLHMLDPFNL>();

	public bool EHGJGCALHOI(uint PAPNJOHELJJ, IReadOnlyList<GAOOFLGBMEG> EGDBNFCGDDA, AHLHMLDPFNL LFINFBDFFJP)
	{
		GAOOFLGBMEG gAOOFLGBMEG = KPHLJIBOOHP.JICBBPKPFFC(EGDBNFCGDDA, LFINFBDFFJP);
		if (gAOOFLGBMEG == null || !gAOOFLGBMEG.MJAMAPCOICO)
		{
			return false;
		}
		FGAPEIJOAGE.set_Item(PAPNJOHELJJ, LFINFBDFFJP);
		return true;
	}

	public void NIJCKENBIHJ()
	{
		FGAPEIJOAGE.Clear();
	}

	public AHLHMLDPFNL JLMICOGNMBA(uint PAPNJOHELJJ, IReadOnlyList<GAOOFLGBMEG> EGDBNFCGDDA, uint EJAJKENAAMF)
	{
		bool flag = FGAPEIJOAGE.TryGetValue(PAPNJOHELJJ, out var value) && value.HPJHGCMDJAB != BBPIJINCIDA.None;
		value = KPHLJIBOOHP.JLMICOGNMBA(EGDBNFCGDDA, value, (!flag) ? EJAJKENAAMF : 0u);
		FGAPEIJOAGE.set_Item(PAPNJOHELJJ, value);
		return value;
	}
}
