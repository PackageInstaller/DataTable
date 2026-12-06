using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using ProtoObject;

public class OABLAMIGJOL : JIIDFEPFEID
{
	public List<GGMFPBIDELM> DPDINPFLAEH;

	private MICJOAPKCJA ADGLINAMCNP;

	private void NKNPGKDLMIA()
	{
		if (ADGLINAMCNP != null)
		{
			SLGInfo hLPFBCFMBNI = ADGLINAMCNP.HLPFBCFMBNI;
			bool flag = hLPFBCFMBNI.BattleType == MEJLCHINNMA.DzBattleTypePlayer;
			int item = ((!flag) ? 1 : 0);
			Tuple<int, bool, bool, bool> lCHDHKPOFMB = ((hLPFBCFMBNI.StartParams == null) ? new Tuple<int, bool, bool, bool>(item, item2: false, item3: false, item4: false) : new Tuple<int, bool, bool, bool>(item, hLPFBCFMBNI.StartParams.BKIIGONJEHH != 0, hLPFBCFMBNI.StartParams.CLHPNMHFABA != 0, hLPFBCFMBNI.StartParams.IINBGHLAGCI != 0));
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(hLPFBCFMBNI.StageId);
			if (dataById != null)
			{
				CHHOOHDEHFI(dataById.LNJDKNAAIAJ, "DZ_BattleMusicState", flag ? "Active" : "Passive");
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(846, lCHDHKPOFMB);
		}
	}

	protected override void HEDCNIKFCDC()
	{
		ADGLINAMCNP = DMAIBPDOCDD.NODFGGCKOLL.AAAPEKDGIPO;
		foreach (GGMFPBIDELM item in DPDINPFLAEH)
		{
			switch (item)
			{
			case GGMFPBIDELM.CloseAttackUI:
				DFOIFBIHHNE();
				break;
			case GGMFPBIDELM.OpenAttackUI:
				NKNPGKDLMIA();
				break;
			case GGMFPBIDELM.CloseMainPanel:
				EGLAEDGENLB();
				break;
			case GGMFPBIDELM.ShowDefenderHpUI:
				IPMDLDOOJFM();
				break;
			case GGMFPBIDELM.CloseDefenderHpUI:
				HHBHOODHLFK();
				break;
			}
		}
	}

	private void CHHOOHDEHFI(int IHCHOJFOAAJ, string JKHGACPNEMP, string NKBLLIDEIHL)
	{
		if (IHCHOJFOAAJ == 0)
		{
			return;
		}
		DPPCEEFOKPG dataById = LKPKEOCIFAI.HOMCOAOACPP.GetDataById(IHCHOJFOAAJ);
		if (dataById != null && dataById.OALBLBHCHJH.Length > 0)
		{
			PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.OALBLBHCHJH[0]);
			if (dataById2 != null)
			{
				CGBMGEDJEOK.PEFGABHKBJH(dataById2.OALBLBHCHJH, (int)dataById.OFEAMDIDEMG, JKHGACPNEMP, NKBLLIDEIHL);
			}
		}
	}

	private void EGLAEDGENLB()
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110080u, null, true);
		}
	}

	public OABLAMIGJOL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void DFOIFBIHHNE()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(846, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
	}

	private void IPMDLDOOJFM()
	{
		switch (HPEIKBOCHAI.CJFMKBOELMI.EOOGFICNNAN)
		{
		case CCPAMCMKACC.Character:
		case CCPAMCMKACC.Monster:
		case CCPAMCMKACC.Car:
			HPEIKBOCHAI.CJFMKBOELMI.LIFAOOOJAKP.KHDONKCMHDL(KGLHBNLBMMA: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000004u, HPEIKBOCHAI.CJFMKBOELMI);
			break;
		case CCPAMCMKACC.InteractObj:
			HPEIKBOCHAI.CJFMKBOELMI.DIMLPEDMIBI.BLLHJBNHJEN.KHDONKCMHDL(KGLHBNLBMMA: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(2000053u, HPEIKBOCHAI.CJFMKBOELMI);
			break;
		case CCPAMCMKACC.None:
			break;
		}
	}

	private void HHBHOODHLFK()
	{
		if (HPEIKBOCHAI.CJFMKBOELMI != null)
		{
			PLPFJHHHODC.HDKLOGKOANF(HPEIKBOCHAI.CJFMKBOELMI);
		}
	}
}
