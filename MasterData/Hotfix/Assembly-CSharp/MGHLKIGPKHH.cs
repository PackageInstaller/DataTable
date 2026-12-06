using System;
using System.Linq;
using System.Text.RegularExpressions;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class MGHLKIGPKHH
{
	public readonly MeshResBase.MeshResItem PIKBCDJGMEB;

	public readonly string IIMMHPPFGCD = string.Empty;

	public Mesh FBLFMDFCBEN;

	private RoleMeshRes.BPAPECOEPIP OHJAHILLDPN;

	private global::CPFGEBAMIBM<bool, MGHLKIGPKHH> HEOJINBAGIF = new global::CPFGEBAMIBM<bool, MGHLKIGPKHH>();

	public readonly string KFNIHCBNLIF;

	public readonly string BMOLEMMNHDP;

	private bool ACGENNOBIBO;

	private bool DHBGLLGMPDB;

	private bool LLKCOBKPGIG;

	private bool GELFINOKJHJ;

	private static int CPHIFOPJLLM = 0;

	private int CJPDIFKLPEO;

	private static readonly Regex KAGBEBBCNGB = new Regex("_P\\d+_", RegexOptions.Compiled);

	public string BJHFBCPDCNJ => PIKBCDJGMEB.MeshResPath;

	public void FKBEHNIDJED()
	{
		GCOIBHGFMOC();
		HEOJINBAGIF.CLKGDNFMIEO();
	}

	private void PHBCODFMMOO(UnityEngine.Object BPNAMLNEDMJ)
	{
		switch (OHJAHILLDPN)
		{
		case RoleMeshRes.BPAPECOEPIP.Normal:
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BPNAMLNEDMJ);
			break;
		case RoleMeshRes.BPAPECOEPIP.DarkZone:
			CKABOMNFOLJ.DEAGFOOGAHP(BPNAMLNEDMJ);
			break;
		}
	}

	public bool EFPIIBJIGCB()
	{
		if (ACGENNOBIBO)
		{
			return !LLKCOBKPGIG;
		}
		return false;
	}

	public override string ToString()
	{
		return $"{GetType()} | {BJHFBCPDCNJ} |  id:{CJPDIFKLPEO} TransformPath = {KFNIHCBNLIF}";
	}

	private void CFBKNJLMLMO<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		switch (OHJAHILLDPN)
		{
		case RoleMeshRes.BPAPECOEPIP.Normal:
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
			break;
		case RoleMeshRes.BPAPECOEPIP.DarkZone:
			CKABOMNFOLJ.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
			break;
		}
	}

	private void GKJAHAJGHCA()
	{
		if (GELFINOKJHJ)
		{
			return;
		}
		try
		{
			FBMDKDFNHGM fBMDKDFNHGM = DMAIBPDOCDD.DBHMFICPLEC;
			if (fBMDKDFNHGM != null && fBMDKDFNHGM.BDNPKEKMODL)
			{
				OHJAHILLDPN = RoleMeshRes.BPAPECOEPIP.DarkZone;
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		GELFINOKJHJ = true;
	}

	private void BKCPGPGDKCK()
	{
		HEOJINBAGIF.KPOBJBNKLJP(JLLCLAIJBLO: false, this);
	}

	public MGHLKIGPKHH(string KEJEPKLEMKP, MeshResBase.MeshResItem FMDBAPMHMOL)
	{
		CJPDIFKLPEO = CPHIFOPJLLM++;
		PIKBCDJGMEB = FMDBAPMHMOL;
		IIMMHPPFGCD = KEJEPKLEMKP;
		KFNIHCBNLIF = PIKBCDJGMEB.TransfromPath.Replace("\\", "/");
		string[] source = KFNIHCBNLIF.Split('/');
		BMOLEMMNHDP = source.Last();
	}

	public void GCOIBHGFMOC()
	{
		LLKCOBKPGIG = true;
		if (!DHBGLLGMPDB && ACGENNOBIBO)
		{
			ACGENNOBIBO = false;
			if (null != FBLFMDFCBEN)
			{
				PHBCODFMMOO(FBLFMDFCBEN);
				FBLFMDFCBEN = null;
			}
		}
	}

	public Transform FKDHDPCECOL(Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		if (KFNIHCBNLIF.Contains("/") || !KAGBEBBCNGB.IsMatch(KFNIHCBNLIF))
		{
			return IIHMKDNGOAA.Find(KFNIHCBNLIF);
		}
		int num = KFNIHCBNLIF.LastIndexOf("_lod", StringComparison.OrdinalIgnoreCase);
		if (num <= 0)
		{
			string n = KFNIHCBNLIF + "/" + KFNIHCBNLIF;
			Transform transform = IIHMKDNGOAA.Find(n);
			if ((bool)transform)
			{
				return transform;
			}
			return IIHMKDNGOAA.Find(KFNIHCBNLIF);
		}
		int i = num + 4;
		if (i < KFNIHCBNLIF.Length)
		{
			if (KFNIHCBNLIF.get_Chars(i) == 'm')
			{
				i++;
			}
			for (; i < KFNIHCBNLIF.Length && char.IsDigit(KFNIHCBNLIF.get_Chars(i)); i++)
			{
			}
		}
		string n2 = KFNIHCBNLIF.Remove(num, i - num);
		Transform transform2 = IIHMKDNGOAA.Find(n2);
		if (transform2 == null)
		{
			return null;
		}
		return transform2.Find(KFNIHCBNLIF);
	}

	private void FFEICONDEPD()
	{
		HEOJINBAGIF.KPOBJBNKLJP(JLLCLAIJBLO: true, this);
	}

	public void DFIMECALNMG(global::EGKIFDODHGM<bool, MGHLKIGPKHH> DHBIHMIPGLH)
	{
		HEOJINBAGIF.NBGMEACMBDG(DHBIHMIPGLH);
	}

	public bool BIHEJGCNEJG()
	{
		if (LLKCOBKPGIG)
		{
			return false;
		}
		if (!DHBGLLGMPDB && !ACGENNOBIBO)
		{
			return false;
		}
		return true;
	}

	private void OCHEGDKLJOA(string DAHFGBJIGNM, UnityEngine.Object DMHANOLKFPB, object LCHDHKPOFMB)
	{
		DHBGLLGMPDB = false;
		ACGENNOBIBO = true;
		FBLFMDFCBEN = DMHANOLKFPB as Mesh;
		if (LLKCOBKPGIG)
		{
			GCOIBHGFMOC();
			BKCPGPGDKCK();
		}
		else
		{
			FFEICONDEPD();
		}
	}

	public bool HFDNMPEBACM()
	{
		GKJAHAJGHCA();
		LLKCOBKPGIG = false;
		if (DHBGLLGMPDB)
		{
			return false;
		}
		if (ACGENNOBIBO)
		{
			FFEICONDEPD();
			return false;
		}
		DHBGLLGMPDB = true;
		LLKCOBKPGIG = false;
		CFBKNJLMLMO<Mesh>(BJHFBCPDCNJ, OCHEGDKLJOA);
		return true;
	}

	public void CMJPAOGLDAC(global::EGKIFDODHGM<bool, MGHLKIGPKHH> DHBIHMIPGLH)
	{
		HEOJINBAGIF.MODICEEOPPK(DHBIHMIPGLH);
	}
}
