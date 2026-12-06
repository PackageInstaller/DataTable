using UnityEngine;
using UnityEngine.UI;

public class FCAHPLHIFJG
{
	private Transform BANOMKHODHG;

	private Transform CEEBAEKLCKH;

	private SmoothMask DBAMCOKFLMP;

	private SmoothMask PMNOBCDCPDK;

	private SmoothMask EEHMBFAIMCE;

	private Image GKPCINCNADO;

	private Text FGCEPDEFENJ;

	private Text JLCMFHMJDCE;

	public void LPGHBBNLIFA(float DGHEHAMJDCI, float CCDKLNJCLGA, float EDCPOMEGPDA, float KCBAMLJIBHK, string LOFOELMBDBM, Sprite HJANMMINPGN, bool KCEECDCLLJA)
	{
		BANOMKHODHG.gameObject.SetActive(KCEECDCLLJA);
		CEEBAEKLCKH.gameObject.SetActive(!KCEECDCLLJA);
		FGCEPDEFENJ.text = KCBAMLJIBHK.ToString();
		JLCMFHMJDCE.text = LOFOELMBDBM;
		if (KCEECDCLLJA)
		{
			EEHMBFAIMCE.FillAmount = CCDKLNJCLGA;
			DBAMCOKFLMP.FillAmount = EDCPOMEGPDA;
		}
		else
		{
			DBAMCOKFLMP.FillAmount = EDCPOMEGPDA;
			PMNOBCDCPDK.FillAmount = DGHEHAMJDCI;
		}
		GKPCINCNADO.sprite = HJANMMINPGN;
	}

	public FCAHPLHIFJG(Transform PJIBLJBPEAO)
	{
		BANOMKHODHG = PJIBLJBPEAO.Find("Root/GrpBar/Trans_ReduceLight");
		CEEBAEKLCKH = PJIBLJBPEAO.Find("Root/GrpBar/Trans_IncreaseLight");
		DBAMCOKFLMP = BJELBPNBMGF.HFDJAMHIMAA<SmoothMask>(PJIBLJBPEAO, "Root/GrpBar/Trans_ReduceLight");
		PMNOBCDCPDK = BJELBPNBMGF.HFDJAMHIMAA<SmoothMask>(PJIBLJBPEAO, "Root/GrpBar/Trans_IncreaseLight");
		GKPCINCNADO = BJELBPNBMGF.HFDJAMHIMAA<Image>(PJIBLJBPEAO, "Root/GrpInfo/GrpIcon/Img_Icon");
		FGCEPDEFENJ = BJELBPNBMGF.HFDJAMHIMAA<Text>(PJIBLJBPEAO, "Root/GrpInfo/Text_Num");
		JLCMFHMJDCE = BJELBPNBMGF.HFDJAMHIMAA<Text>(PJIBLJBPEAO, "Root/GrpInfo/Text_Name");
		EEHMBFAIMCE = BJELBPNBMGF.HFDJAMHIMAA<SmoothMask>(PJIBLJBPEAO, "Root/GrpBar/Grp_Fill");
	}
}
