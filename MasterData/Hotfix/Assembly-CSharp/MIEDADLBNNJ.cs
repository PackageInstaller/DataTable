using StaticTable;

public class MIEDADLBNNJ : JCOLJOKIMOK
{
	private CDBNACFAIOK NJKOELJKOJL;

	private string BIBACIMAGNB;

	private void MPLBCNBGKNN(MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD)
	{
		string bIBACIMAGNB = BIBACIMAGNB;
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), bIBACIMAGNB, null, GJLMBIAACPN, BJCDOJOJFDD);
	}

	private void IKNLBDLMNAM(object BPHHALPPCME)
	{
		NJGKICPJIHN = true;
	}

	private void GKJEJMFKBJB(object BPHHALPPCME)
	{
		NJKOELJKOJL.FLKHFKCODLD();
	}

	public override void Start()
	{
		base.Start();
		MPLBCNBGKNN(IKNLBDLMNAM, GKJEJMFKBJB);
	}

	public MIEDADLBNNJ(CDBNACFAIOK IIHMKDNGOAA, string FCMKJABEDAA)
	{
		BIBACIMAGNB = FCMKJABEDAA;
		NJKOELJKOJL = IIHMKDNGOAA;
	}
}
