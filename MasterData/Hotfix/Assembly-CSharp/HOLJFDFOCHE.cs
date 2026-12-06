using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class HOLJFDFOCHE : AGGEPOIHAFN
{
	private KLEJAKJNEKA KOKFKDIKNLF;

	private LineRenderer CDKHIHMIEJD;

	private string LNMHJEHDMMF;

	private GameObject DJHPHAHIKOE;

	public override void LPGHBBNLIFA()
	{
	}

	private void FOPEKBDPEEF(GameObject PJIBLJBPEAO)
	{
		if (!(PJIBLJBPEAO == null))
		{
			Transform transform = KOKFKDIKNLF?.FMFKPIGFEJD;
			if (transform != null)
			{
				PJIBLJBPEAO.transform.SetParent(transform, worldPositionStays: false);
				PJIBLJBPEAO.transform.localPosition = Vector3.zero;
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		if (MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			BPNAMLNEDMJ.transform.SetParent(null);
		}
		CDKHIHMIEJD = null;
		DNBICEMJCOO(null);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(FPMAOCPFJND PLDNADKNAIA)
	{
		FOPEKBDPEEF(PLDNADKNAIA.GMBKEIFHFIC);
	}

	private void DNBICEMJCOO(string NMEFOBEDGNH)
	{
		if (!(LNMHJEHDMMF == NMEFOBEDGNH))
		{
			if (DJHPHAHIKOE != null)
			{
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(DJHPHAHIKOE, LNMHJEHDMMF);
				DJHPHAHIKOE = null;
			}
			LNMHJEHDMMF = NMEFOBEDGNH;
			if (!string.IsNullOrEmpty(NMEFOBEDGNH))
			{
				DJHPHAHIKOE = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(NMEFOBEDGNH, KOKFKDIKNLF?.FMFKPIGFEJD);
				DJHPHAHIKOE?.SetActive(value: false);
			}
		}
	}

	public override bool FPNPPHIPMGF(bool HAMJCPFIONN)
	{
		bool result = base.FPNPPHIPMGF(HAMJCPFIONN);
		if (!HAMJCPFIONN)
		{
			if (DJHPHAHIKOE != null)
			{
				DJHPHAHIKOE.SetActive(value: false);
			}
			if (CDKHIHMIEJD != null)
			{
				CDKHIHMIEJD.positionCount = 0;
			}
		}
		return result;
	}

	public HOLJFDFOCHE(KLEJAKJNEKA APNOCJCNMKF)
	{
		KOKFKDIKNLF = APNOCJCNMKF;
		JKCOFNDNCDI = false;
		JLKJNEGGAFK = false;
		ILPMNIADPKN((FPMAOCPFJND PLDNADKNAIA) =>
		{
			FOPEKBDPEEF(PLDNADKNAIA.GMBKEIFHFIC);
		});
	}

	protected override void CPEILANIBLM(GameObject PJIBLJBPEAO)
	{
		FOPEKBDPEEF(PJIBLJBPEAO);
		CDKHIHMIEJD = PJIBLJBPEAO.GetComponentInChildren<LineRenderer>();
		if (CDKHIHMIEJD != null)
		{
			CDKHIHMIEJD.useWorldSpace = true;
			CDKHIHMIEJD.positionCount = 0;
		}
	}

	public void PPBBKKPLMDP(Vector3 LNBDHLMMAIF, Vector3 EJBCFMABPMG, bool LGAMNCIBLDB)
	{
		if (!HKIAHPPIIPP || CDKHIHMIEJD == null)
		{
			return;
		}
		CDKHIHMIEJD.positionCount = 2;
		CDKHIHMIEJD.SetPosition(0, LNBDHLMMAIF);
		CDKHIHMIEJD.SetPosition(1, EJBCFMABPMG);
		if (!(DJHPHAHIKOE != null))
		{
			return;
		}
		if (LGAMNCIBLDB)
		{
			if (!DJHPHAHIKOE.activeSelf)
			{
				DJHPHAHIKOE.SetActive(value: true);
			}
			DJHPHAHIKOE.transform.position = EJBCFMABPMG;
		}
		else if (DJHPHAHIKOE.activeSelf)
		{
			DJHPHAHIKOE.SetActive(value: false);
		}
	}

	public override void GCOIBHGFMOC()
	{
	}

	public void FLPMKNDIEFA(string HBDKFJNLNOM)
	{
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(HBDKFJNLNOM))
		{
			string[] array = HBDKFJNLNOM.Split(',');
			text = ((array.Length == 0) ? null : array[0]?.Trim());
			text2 = ((array.Length <= 1) ? null : array[1]?.Trim());
		}
		text = (string.IsNullOrEmpty(text) ? null : Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(text));
		text2 = (string.IsNullOrEmpty(text2) ? null : Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(text2));
		if (BEDLNMOFOIA != text)
		{
			BACGNJEFFDB();
			BEDLNMOFOIA = text;
			if (!string.IsNullOrEmpty(text))
			{
				CBBBACEDFIK();
			}
		}
		DNBICEMJCOO(text2);
	}
}
