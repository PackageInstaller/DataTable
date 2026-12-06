using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPHJDJMCNGL
{
	private MNLCOEFAPKJ JKLMLNPNGKI;

	private PNKNHPBGGFG NHKIJGDPKLJ;

	private RectTransform FGEEBCJFJGA;

	private Vector3 JECMCMLEGAO;

	private Transform CGALHNDBCOK;

	private RectTransform EDCCLABFKIF;

	private Image OPNJEHDDJCO;

	private Image DEBPOEODFLB;

	private Text AGJPLNGDACD;

	public GameObject MEEDMDMIPFM;

	private bool IHJGKHGLAHH;

	private bool FNABAHACJLJ = true;

	public MNLCOEFAPKJ KKGEHCPMFDC => JKLMLNPNGKI;

	public void GCOIBHGFMOC()
	{
		if (CGALHNDBCOK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CGALHNDBCOK.gameObject);
			CGALHNDBCOK = null;
		}
	}

	public void PKCIKMMAODB(Camera NKAPEHMHMDB, bool PEFHFIHFKCH, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC)
	{
		JEMOHMDKCNI jEMOHMDKCNI = JKLMLNPNGKI?.JOPHHGNACBO;
		if (JKLMLNPNGKI != null && jEMOHMDKCNI != null)
		{
			if (NHKIJGDPKLJ == null)
			{
				NHKIJGDPKLJ = jEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
			}
			if ((NHKIJGDPKLJ != null) & PEFHFIHFKCH)
			{
				Vector3 vector = NKKIJGDCLGA.NKAPEHMHMDB.WorldToViewportPoint(NHKIJGDPKLJ.OPADFCOKLIM);
				FNABAHACJLJ = vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f && vector.z > 0f;
			}
			if (NHKIJGDPKLJ != null && NHKIJGDPKLJ.MLLNNPOCEDM != null && NHKIJGDPKLJ.MLLNNPOCEDM.activeInHierarchy && FNABAHACJLJ)
			{
				CGALHNDBCOK.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (PEFHFIHFKCH || IHJGKHGLAHH != NHKIJGDPKLJ.MLLNNPOCEDM.activeInHierarchy || (NHKIJGDPKLJ.OPADFCOKLIM - JECMCMLEGAO).magnitude > 0.01f)
				{
					IKFEKJOELCN(NHKIJGDPKLJ.OPADFCOKLIM, NKAPEHMHMDB, CHDILGJOOFN, HIGLIEHAPOC);
					JECMCMLEGAO = NHKIJGDPKLJ.OPADFCOKLIM;
				}
				FANJFGBMDJN(NKAPEHMHMDB);
			}
			else
			{
				CGALHNDBCOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			CGALHNDBCOK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (NHKIJGDPKLJ?.MLLNNPOCEDM != null)
		{
			IHJGKHGLAHH = NHKIJGDPKLJ.MLLNNPOCEDM.activeInHierarchy;
		}
	}

	public GPHJDJMCNGL(Transform CJPMFDCMOME, EOOIKNCODAC IEELGIJIDAL)
	{
		CGALHNDBCOK = CJPMFDCMOME;
		MEEDMDMIPFM = CJPMFDCMOME.gameObject;
		FGEEBCJFJGA = CJPMFDCMOME.GetComponent<RectTransform>();
		EDCCLABFKIF = CGALHNDBCOK.parent.GetComponent<RectTransform>();
		LuaBindingNew component = CJPMFDCMOME.GetComponent<LuaBindingNew>();
		OPNJEHDDJCO = component.GMBACJEEACH<Image>("mIconStage");
		DEBPOEODFLB = component.GMBACJEEACH<Image>("mImgNum");
		AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
		if (IEELGIJIDAL != null)
		{
			JKLMLNPNGKI = IEELGIJIDAL.FGHIOHCPJCF;
			AGJPLNGDACD.text = IEELGIJIDAL.FENKHJDMABL.ToString();
			DEBPOEODFLB.color = FOPLKIKKCGG.KIDEBJAEFNN(IEELGIJIDAL.FENKHJDMABL);
		}
	}

	protected void IKFEKJOELCN(Vector3 HIBJHKBGELE, Camera NKAPEHMHMDB, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC)
	{
		if (FGEEBCJFJGA != null && CHDILGJOOFN != null && EDCCLABFKIF != null)
		{
			if (HIGLIEHAPOC != null)
			{
				HNPDKPBBNJF.FEKOJFEJNMA(CHDILGJOOFN, HIBJHKBGELE, HIGLIEHAPOC.transform as RectTransform, FGEEBCJFJGA, NKAPEHMHMDB);
			}
		}
		else if (NKAPEHMHMDB != null)
		{
			CGALHNDBCOK.position = NKAPEHMHMDB.WorldToScreenPoint(HIBJHKBGELE);
		}
	}

	protected void FANJFGBMDJN(Camera NKAPEHMHMDB)
	{
		float num = Math.Abs(1.5f - NKAPEHMHMDB.transform.position.y);
		if (num < 1f)
		{
			num = 1f;
		}
		float num2 = 12f / num;
		if ((double)num2 > 1.1)
		{
			num2 = 1.1f;
		}
		else if ((double)num2 < 0.9)
		{
			num2 = 0.9f;
		}
		CGALHNDBCOK.localScale = Vector3.one * num2;
	}
}
