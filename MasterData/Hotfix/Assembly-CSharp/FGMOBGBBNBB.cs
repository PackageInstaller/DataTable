using System;
using CommonFrameWork;
using GF2.Message;

public class FGMOBGBBNBB : Singleton<FGMOBGBBNBB>
{
	private bool MBDPCMCCMPP;

	private void EPACOOADBEH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBDPCMCCMPP = false;
		NDLPBGGFIIO.IHMEJCGAIDA();
	}

	private void JAOAACADJPO()
	{
		switch (NDLPBGGFIIO.EAMOIBPNNFD())
		{
		case NKFPKMBFENG.Gamepad:
			if (MBDPCMCCMPP && !KBEBLHEANKM.JMCMDBIOGOP())
			{
				if (!NDLPBGGFIIO.GOMHEDIDMLM())
				{
					MessageBox.MLHFPCCOMFM(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(710029), null, KOOODOBOGBA.OFPKOLFGBEM.Default);
				}
				else
				{
					MessageBox.ENGADFKMDHK();
				}
			}
			break;
		case NKFPKMBFENG.Keyboard:
			if (MBDPCMCCMPP && NDLPBGGFIIO.GOMHEDIDMLM())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(710030));
			}
			break;
		}
	}

	private void IJPODGDABOP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBDPCMCCMPP = true;
		NDLPBGGFIIO.IHMEJCGAIDA(LDANIOHHOLC: true);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, EPACOOADBEH);
		NDLPBGGFIIO.JAOAACADJPO = (Action)Delegate.Combine(NDLPBGGFIIO.JAOAACADJPO, new Action(JAOAACADJPO));
	}
}
