using System.Linq;
using CommonFrameWork;
using GF2.Message;

public class AGKFBEKKAEA : ECBEDNOMCAB
{
	private uint OPGAKCOEDJN;

	private uint HLAEGOOALIF;

	private void GJKGOFPHBGB()
	{
		OPGAKCOEDJN++;
		if (OPGAKCOEDJN > 3)
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(64), "重新连接失败", null, null, (object o) =>
			{
				Singleton<HNODGCDADKL>.Instance.EMCHLGBDLPF();
			});
		}
		else
		{
			Singleton<HNODGCDADKL>.Instance.DLFIBHJKLPK(DIAELOEIFAJ);
		}
	}

	private void DIAELOEIFAJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO != -1000001)
		{
			GJKGOFPHBGB();
			return;
		}
		Singleton<KMLMIFNHHKP>.Instance.GLNDJLFAIOP();
		Singleton<HAPJHGJPHMA>.Instance.LNHFJOLMMGG();
		LJPGJDCBBJL lJPGJDCBBJL = new LJPGJDCBBJL(Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP());
		Singleton<GAHOKFNCHNN>.Instance.OBOONDNMPED<FOJGAHAEECE>(lJPGJDCBBJL);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowActivityTourMainPanel, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
		FFFGAJGEOLP.OBOONDNMPED<EOEOJJOFCKB>(true);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		OPGAKCOEDJN = 0u;
		Singleton<JPEAOPCAEDK>.Instance.OFKAKPDFFAI();
		Singleton<HAPJHGJPHMA>.Instance.FFJJFPHHKED();
		foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item in Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).DBALCHDINCE().Reverse())
		{
			if (item.LLODOHKONNJ.NHKPCEKHMKG == 11217)
			{
				break;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(item.LLODOHKONNJ.NHKPCEKHMKG);
		}
		HLAEGOOALIF = Singleton<HNODGCDADKL>.Instance.CALMBONCKAC;
		Singleton<HNODGCDADKL>.Instance.AILNNJPIGBK();
		GJKGOFPHBGB();
	}
}
