using StaticTable;

public class JEIFEEOBOCC : JCOLJOKIMOK
{
	public enum PJEJIJKNDLK
	{
		None,
		ReadyDownTipStep,
		NotWifiTips,
		Wait,
		Finish
	}

	private ANMBJPNCFOB NJKOELJKOJL;

	public PJEJIJKNDLK DNGKFEIIPPF;

	public override void Start()
	{
		base.Start();
		DNGKFEIIPPF = PJEJIJKNDLK.ReadyDownTipStep;
	}

	private void AJNDHJPIIPB(object BPHHALPPCME)
	{
		DNGKFEIIPPF = PJEJIJKNDLK.NotWifiTips;
	}

	private void MPLBCNBGKNN(MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD)
	{
		string arg = ResUtils.PAPCJAMLOBH(NJKOELJKOJL.NEJBAFCJDJP());
		string content = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(104302), arg);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, GJLMBIAACPN, BJCDOJOJFDD);
	}

	public override void Update()
	{
		base.Update();
		switch (DNGKFEIIPPF)
		{
		case PJEJIJKNDLK.ReadyDownTipStep:
			AIMEABENILJ();
			break;
		case PJEJIJKNDLK.NotWifiTips:
			NKKLMLIPEDN();
			break;
		case PJEJIJKNDLK.Finish:
			NJGKICPJIHN = true;
			break;
		case PJEJIJKNDLK.Wait:
			break;
		}
	}

	private void LBFEOLIAHPE(MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD)
	{
		string arg = ResUtils.PAPCJAMLOBH(NJKOELJKOJL.NEJBAFCJDJP());
		string content = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(104303), arg);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, GJLMBIAACPN, BJCDOJOJFDD);
	}

	private void GKJEJMFKBJB(object BPHHALPPCME)
	{
		NJKOELJKOJL.FLKHFKCODLD();
	}

	private void AIMEABENILJ()
	{
		if (NJKOELJKOJL.EPIAJHEGNKJ)
		{
			MPLBCNBGKNN(AJNDHJPIIPB, GKJEJMFKBJB);
			DNGKFEIIPPF = PJEJIJKNDLK.Wait;
		}
		else
		{
			DNGKFEIIPPF = PJEJIJKNDLK.NotWifiTips;
		}
	}

	private void OHBOJBCCBCF(object BPHHALPPCME)
	{
		DNGKFEIIPPF = PJEJIJKNDLK.Finish;
		NJKOELJKOJL.COGEDLDLOHH = true;
	}

	private void NKKLMLIPEDN()
	{
		if (ResUtils.PGMMPLOMAHH())
		{
			LBFEOLIAHPE(OHBOJBCCBCF, GKJEJMFKBJB);
			DNGKFEIIPPF = PJEJIJKNDLK.Wait;
		}
		else
		{
			DNGKFEIIPPF = PJEJIJKNDLK.Finish;
		}
	}

	public JEIFEEOBOCC(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}
}
