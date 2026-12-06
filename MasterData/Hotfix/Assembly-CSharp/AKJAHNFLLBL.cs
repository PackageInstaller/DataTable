using System.Text;
using CommonFrameWork;
using UnityEngine;

public class AKJAHNFLLBL : MDOOOEFIHNC, DCGFONBNBAC
{
	public uint MGOBOLANHOA;

	public MIDCHPOCOAJ NMHPJGKAJGK;

	public LNAFADIDGAP OHOBGIGFMNL;

	public GameObject KHPLONBLAMO;

	public GameObject ENAKNAIKLCI;

	public uint JJHIEGJDPCP => DLPLGNHPJKE.ENAGBDAAGFE(MGOBOLANHOA, CCIBFPNNJGO.DPHOOGGCOIN);

	public override void FAGHHFMMNLH()
	{
		IIHMKDNGOAA.gameObject.name = "Tile-" + JJHIEGJDPCP;
		DLPLGNHPJKE.FNMGCMJEDGE(JJHIEGJDPCP, out var MDLJCPCEJCM, out var JNMGEKPDOCF);
		float num = 0.9f;
		float num2 = 1.03923f;
		float num3 = num * 3f;
		float num4 = num2 * ((CCIBFPNNJGO.DPHOOGGCOIN == ALCDBCBMEFF.M33) ? (-4f) : (-3.5f));
		if (JNMGEKPDOCF % 2 == 0)
		{
			num4 += 0.5f;
		}
		IIHMKDNGOAA.position = new Vector3(num4 + num2 * (float)MDLJCPCEJCM, 0f, num3 - num * (float)JNMGEKPDOCF);
	}

	public void LFDOPFOJFNM(StringBuilder PPONOKJECGK)
	{
		PPONOKJECGK.Append($"地格 Id:{MGOBOLANHOA} key:{JJHIEGJDPCP} 占用单位:{NMHPJGKAJGK?.MOLMKCBPIAH}");
		KOLKCGIIHIP kOLKCGIIHIP = HFDJAMHIMAA<KOLKCGIIHIP>();
		if (kOLKCGIIHIP != null && kOLKCGIIHIP.OPNLDJDHLHI > 0)
		{
			Singleton<CCIBFPNNJGO>.Instance.ILIBBEBCDEH(PPONOKJECGK, kOLKCGIIHIP);
		}
	}

	public void IMPHIKGPAIN(LNAFADIDGAP OHOBGIGFMNL)
	{
		this.OHOBGIGFMNL = OHOBGIGFMNL;
		if (OHOBGIGFMNL.OJBAJGOJJJA == 2)
		{
			if (KHPLONBLAMO == null)
			{
				string lJOKKHADJFE = CCIBFPNNJGO.IAODALOHIHI.HIBEBMKDCCD;
				KHPLONBLAMO = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
				KHPLONBLAMO.transform.SetParent(IIHMKDNGOAA);
				KHPLONBLAMO.transform.MDCAEBBOIKK();
			}
			KHPLONBLAMO.SetActive(value: true);
		}
		else
		{
			KHPLONBLAMO?.SetActive(value: false);
		}
	}

	public override void ALFEAOLLACP()
	{
		ENAKNAIKLCI?.SetActive(value: false);
	}

	public override void EPAEMFLAKDN()
	{
		NMHPJGKAJGK = null;
	}

	public override void NEDOHJNOELF()
	{
		if (OHOBGIGFMNL.GAIPDBJLKGI == 1)
		{
			if (ENAKNAIKLCI == null)
			{
				string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Chess/Com_buff/chess_role_put_cell.prefab";
				ENAKNAIKLCI = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
				if (ENAKNAIKLCI == null)
				{
					return;
				}
				ENAKNAIKLCI.transform.SetParent(IIHMKDNGOAA);
				ENAKNAIKLCI.transform.MDCAEBBOIKK();
				ENAKNAIKLCI.transform.localScale = Vector3.one;
			}
			ENAKNAIKLCI.SetActive(value: true);
		}
		else
		{
			ENAKNAIKLCI?.SetActive(value: false);
		}
	}

	public override void PPDFDNHBAIB()
	{
		if (ENAKNAIKLCI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ENAKNAIKLCI);
		}
		if (KHPLONBLAMO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KHPLONBLAMO);
		}
	}

	public override void EEOPEAFLOCC()
	{
		KDKIIMDDIBM<KOLKCGIIHIP>();
		KDKIIMDDIBM<EFEOGLDKDEB>();
	}
}
