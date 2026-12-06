using CommonFrameWork;
using GF2.Message;

public class NBAMAPPAEJO : DCMHGCFPOID
{
	public override void NALMLFBHNBK()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((int)DKMPBDOFJNA.NGKDJOAJPGD == 11249)
		{
			MHIOJJOMPLN();
		}
	}

	protected override void HPEMFOAJBLD()
	{
		if (!Singleton<OILGONAIODM>.Instance.EMHPMJEOEDK(PCCOADKMDPB.JKBFIAPPDKF.ODFNNDKHJOC, PCCOADKMDPB.JKBFIAPPDKF.KJIFLBLPAIC))
		{
			Singleton<BKIBOJKMDGF>.Instance.PNMNCBGBPBL(PCCOADKMDPB);
			MHIOJJOMPLN();
			return;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(PCCOADKMDPB.JKBFIAPPDKF.AOMCNIGLHCH);
		if (lDLDDKKCPLH == null || (lDLDDKKCPLH != null && lDLDDKKCPLH.NGIAOPAAMNG()))
		{
			MHIOJJOMPLN();
			return;
		}
		if (lDLDDKKCPLH != null && !lDLDDKKCPLH.NFMJLLHLHJE())
		{
			Singleton<BKIBOJKMDGF>.Instance.PNMNCBGBPBL(PCCOADKMDPB);
			MHIOJJOMPLN();
			return;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
		Singleton<BKIBOJKMDGF>.Instance.ODPIBPOALJI(11249u, 1u);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPushPackageDialog, PCCOADKMDPB.JKBFIAPPDKF);
		GameSettingConfig.SetULong($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}PushSystem_PushId_{PCCOADKMDPB.JKBFIAPPDKF.AOMCNIGLHCH}", DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public override bool IKPHNMFMKJD()
	{
		if (!Singleton<OILGONAIODM>.Instance.EMHPMJEOEDK(PCCOADKMDPB.JKBFIAPPDKF.ODFNNDKHJOC, PCCOADKMDPB.JKBFIAPPDKF.KJIFLBLPAIC))
		{
			return false;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(PCCOADKMDPB.JKBFIAPPDKF.AOMCNIGLHCH);
		if (lDLDDKKCPLH == null || (lDLDDKKCPLH != null && lDLDDKKCPLH.NGIAOPAAMNG()))
		{
			return false;
		}
		if (lDLDDKKCPLH != null && !lDLDDKKCPLH.NFMJLLHLHJE())
		{
			return false;
		}
		return true;
	}

	public NBAMAPPAEJO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override void GCOIBHGFMOC()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}
}
