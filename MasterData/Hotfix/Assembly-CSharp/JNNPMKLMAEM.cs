using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class JNNPMKLMAEM : IHAJHKNEJLN.GCEEOBPEALE
{
	private BLOBNPIIHGI NAADJMENNKP;

	private void GMCLLBHDDGA(IMHOCDOPHBO MKNJOJLENFF)
	{
		NAADJMENNKP = MKNJOJLENFF as BLOBNPIIHGI;
	}

	public void EDFLJAJIHEJ()
	{
		uint num = Singleton<NAPNGFEDADM>.Instance.NPIHFANDIDC(OABCBKACBDC.ActivityDarkzone, Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI);
		GBLPPLNNJKP dataById = LKPKEOCIFAI.ADOMOOMLOKK.GetDataById(num);
		if (dataById == null)
		{
			Debug.LogError("gameplayData为空");
			return;
		}
		RepeatedField<double> repeatedField = dataById.COHGGDOACKJ;
		if (repeatedField.Count < 6)
		{
			Debug.LogError("位置异常");
			return;
		}
		Vector3 oPADFCOKLIM = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
		Vector3 lLKOLAIIBDB = new Vector3((float)repeatedField[3], (float)repeatedField[4], (float)repeatedField[5]);
		NAADJMENNKP?.DCEEFKOOPPB(oPADFCOKLIM, lLKOLAIIBDB);
		if (repeatedField.Count > 6)
		{
			float lNCKHOIOCCK = (float)repeatedField[6];
			NAADJMENNKP?.MJMBNMJNGPA(lNCKHOIOCCK);
		}
	}

	protected override bool HPEMFOAJBLD()
	{
		if (DOIAAKIFOEE.GNCOLGJOLCJ())
		{
			return true;
		}
		NAADJMENNKP = null;
		Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN(OPAIOHOAACK.DarkZoneMachineryRepository, GMCLLBHDDGA, JMJGIJNECIN: false);
		return true;
	}

	public void GCOIBHGFMOC()
	{
		NAADJMENNKP?.GCOIBHGFMOC();
	}

	public void DCEEFKOOPPB()
	{
		uint num = Singleton<NAPNGFEDADM>.Instance.NPIHFANDIDC(OABCBKACBDC.ActivityDarkzone, Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI);
		GBLPPLNNJKP dataById = LKPKEOCIFAI.ADOMOOMLOKK.GetDataById(num);
		if (dataById == null)
		{
			Debug.LogError("gameplayData为空");
			return;
		}
		RepeatedField<double> repeatedField = dataById.JHCKEBDPMKE;
		if (repeatedField.Count < 6)
		{
			Debug.LogError("位置异常");
			return;
		}
		Vector3 oPADFCOKLIM = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
		Vector3 lLKOLAIIBDB = new Vector3((float)repeatedField[3], (float)repeatedField[4], (float)repeatedField[5]);
		NAADJMENNKP?.DCEEFKOOPPB(oPADFCOKLIM, lLKOLAIIBDB);
		if (repeatedField.Count > 6)
		{
			float lNCKHOIOCCK = (float)repeatedField[6];
			NAADJMENNKP?.MJMBNMJNGPA(lNCKHOIOCCK);
		}
	}

	public JNNPMKLMAEM()
	{
		JFOIFGNFLPH = "系统矿车资源预加载";
	}

	public void KLBILGKHGMO(bool NMBFAHLNFFF)
	{
		NAADJMENNKP?.KLBILGKHGMO(NMBFAHLNFFF);
	}

	protected override bool MLGPBBBLFPD()
	{
		return DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzCar;
	}

	protected override bool ICAOIJDCJDO()
	{
		return NAADJMENNKP != null;
	}
}
