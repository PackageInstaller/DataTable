using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FBMDKDFNHGM : NNOCOMOKKFG, OGOOAPNGNEF
{
	[CompilerGenerated]
	private PPAEFAOFABP BBAJPFOFICB__BackingField;

	public readonly global::GENBBHIBOKB<JDHFEOIGKOI> FPIOIHDBDNE = new global::GENBBHIBOKB<JDHFEOIGKOI>();

	private NMPBACJCKGI JKDIHAKEFKK;

	private AHJNCGLKFNJ OBLHMBELAPB;

	[CompilerGenerated]
	private bool EAHBNBAJLHJ__BackingField;

	public PPAEFAOFABP HONHLOHHEBI
	{
		[CompilerGenerated]
		get
		{
			return BBAJPFOFICB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBAJPFOFICB__BackingField = value;
		}
	}

	public bool BDNPKEKMODL
	{
		[CompilerGenerated]
		get
		{
			return EAHBNBAJLHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EAHBNBAJLHJ__BackingField = value;
		}
	}

	public void FLEEKHBILKG()
	{
		FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.InDzGame);
	}

	public void NICOKPIEMHN()
	{
		FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.InDzGame);
		HONHLOHHEBI = PPAEFAOFABP.Stop;
		Singleton<MessageSystemEx>.Instance.RemoveListener(4011u, IMPIACOEJDM);
		LPODCIIGHID.GGBAEPMBPOH<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, NOEHEAMEOKI, FPDPCLKGMJF.Main);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110088u, KPPLOLKLIHE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100021u, MILECFIJANB);
		FPIOIHDBDNE.PIBEJPHFOJI();
	}

	public void HHLBIMBMJAP(string GFNKLLBLKLK)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDzRebuildDebug))
		{
			NKPCJIMOOLG.HCACLDKOOCC(GFNKLLBLKLK);
		}
	}

	private void IMPIACOEJDM(object KLNFKBICIJF)
	{
		MILGLBMEHJF();
	}

	private void NOEHEAMEOKI(DHIAMOMOGMN FJIJPJEHALB)
	{
	}

	public void BPJGNJGMCLG()
	{
		if (HONHLOHHEBI == PPAEFAOFABP.Disconnect)
		{
			HHLBIMBMJAP($"切换State Current = {HONHLOHHEBI} next = DzGameWorkState.DisconnectToNormal");
			HONHLOHHEBI = PPAEFAOFABP.DisconnectToNormal;
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDzRebuildDebug))
		{
			PFNDJPGHJKN();
		}
		if (FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzGame))
		{
			switch (HONHLOHHEBI)
			{
			case PPAEFAOFABP.DisconnectToNormal:
				HONHLOHHEBI = PPAEFAOFABP.Normal;
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.DzDisconnectToNormal, null, null);
				break;
			case PPAEFAOFABP.NormalToDisconnect:
				DMAIBPDOCDD.LJDOEGJAKGD.KGCHEJIENOC();
				DMAIBPDOCDD.DBHMFICPLEC.HHLBIMBMJAP("标记所有单位失活");
				HONHLOHHEBI = PPAEFAOFABP.Disconnect;
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.DzNormal2Disconnect, null, null);
				break;
			case PPAEFAOFABP.Stop:
			case PPAEFAOFABP.Normal:
			case PPAEFAOFABP.Disconnect:
				break;
			}
		}
	}

	protected override void OONPKLNIDAK()
	{
		LPODCIIGHID.GGBAEPMBPOH<KGOOHCKBGOF>(AFKDMDMGOAJ.MsgScDarkZoneGmOperation, DIFLNLDHCJA, FPDPCLKGMJF.Main);
	}

	public bool DPNKNGCHECH()
	{
		return HONHLOHHEBI == PPAEFAOFABP.Normal;
	}

	public void KPPLOLKLIHE(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		if (FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsSendBuryPointMsg))
		{
			FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.IsSendBuryPointMsg);
			bool flag = FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle);
			long gOABFOMAKED = (flag ? DMAIBPDOCDD.BOIIKMNADAJ.IEPCHPLIGJL : 0);
			uint num = LKPKEOCIFAI.FNDKCHDODEH.PAOIMHLOGHG;
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
			NODFEJPDEFA hOEMBIBGEPF = DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF;
			uint fGGOFDJBDKM = (uint)DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.GIHJMENPCML();
			uint lHDMOBJBFMM = 1u;
			int hOLGLJJKALN = (flag ? DMAIBPDOCDD.BOIIKMNADAJ.MBLIHEOJLEC : 0);
			long dJAADHDCAFA = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.LNLDCGMCFBL;
			uint lLMKJKKMNAL = DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO;
			BADJKKJLKNN bADJKKJLKNN = new BADJKKJLKNN(gOABFOMAKED, dataById.IHCHOJFOAAJ, (IPJEBGDPLAL)dataById.PAPJDGEPNMB, hOEMBIBGEPF, fGGOFDJBDKM, lHDMOBJBFMM, hOLGLJJKALN, dJAADHDCAFA, lLMKJKKMNAL);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.ReconnectToDarkZone, null, bADJKKJLKNN);
		}
	}

	public void OBPADEFFOAM()
	{
		BDNPKEKMODL = false;
	}

	public void GHPCAEGMIMN()
	{
		HONHLOHHEBI = PPAEFAOFABP.Normal;
		Singleton<MessageSystemEx>.Instance.AddListener(4011u, IMPIACOEJDM);
		LPODCIIGHID.LAJFHCIHOJL<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, NOEHEAMEOKI, FPDPCLKGMJF.Main);
		Singleton<MessageSystemEx>.Instance.AddListener(110088u, KPPLOLKLIHE);
		Singleton<MessageSystemEx>.Instance.AddListener(1100021u, MILECFIJANB);
	}

	private void MILGLBMEHJF()
	{
		DMAIBPDOCDD.DBHMFICPLEC.HHLBIMBMJAP($"切换State Last = {HONHLOHHEBI} current = DzGameWorkState.NormalToStop");
		HONHLOHHEBI = PPAEFAOFABP.NormalToDisconnect;
	}

	public void IIKAEOHBFFD()
	{
		BDNPKEKMODL = true;
	}

	private void DIFLNLDHCJA(KGOOHCKBGOF FJIJPJEHALB)
	{
		if (FJIJPJEHALB.LBJKOIOJLIC != KGOOHCKBGOF.MPFCKFBEOBG.Items)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("所有道具详情：");
		foreach (KeyValuePair<uint, int> item in FJIJPJEHALB.OLDCFFCHHMK.GPKNPHMNDLE)
		{
			uint key = item.Key;
			int value = item.Value;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(key, GCKPICGHAPN: true);
			if (oIJFLKHENML == null)
			{
				stringBuilder.AppendLine($"ItemId : {key}, 该Id找不到ItemData, 请检查配置!");
			}
			else
			{
				stringBuilder.AppendLine($"ItemId : {key}, ItemNum : {value}, ItemName : {oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE}");
			}
		}
		Debug.LogError(stringBuilder.ToString());
	}

	public override void FAGHHFMMNLH()
	{
		LPODCIIGHID.LAJFHCIHOJL<KGOOHCKBGOF>(AFKDMDMGOAJ.MsgScDarkZoneGmOperation, DIFLNLDHCJA, FPDPCLKGMJF.Main);
	}

	private void MILECFIJANB(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		if (FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsReconnectDzGame))
		{
			FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.IsReconnectDzGame);
			Singleton<MessageSystemEx>.Instance.SendMessage(2000062u, null);
		}
		if (FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsSendBuryPointMsg) && !FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			KPPLOLKLIHE();
		}
	}

	private void PFNDJPGHJKN()
	{
		if (Input.GetKeyUp(KeyCode.F7))
		{
			NKPCJIMOOLG.HCACLDKOOCC("闪断暗区");
		}
	}
}
