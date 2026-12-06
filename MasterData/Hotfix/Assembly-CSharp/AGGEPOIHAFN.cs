using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using LogEngine;
using UnityEngine;

public abstract class AGGEPOIHAFN : BLGADEKLELK, MDCBNMIPCGE
{
	private bool JAFJDFKPBJH;

	public bool JLKJNEGGAFK = true;

	public bool JKCOFNDNCDI = true;

	[CompilerGenerated]
	private bool OLGAAPIMHIK__BackingField;

	[CompilerGenerated]
	private bool AIFNKIJINBP__BackingField;

	public string BEDLNMOFOIA;

	[CompilerGenerated]
	private GameObject PCJGBOMCFBA__BackingField;

	private Action<FPMAOCPFJND> AJJCAOELKNP;

	public bool CEGLHPJPGDC
	{
		[CompilerGenerated]
		get
		{
			return OLGAAPIMHIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLGAAPIMHIK__BackingField = value;
		}
	}

	public bool HKIAHPPIIPP
	{
		[CompilerGenerated]
		get
		{
			return AIFNKIJINBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIFNKIJINBP__BackingField = value;
		}
	}

	protected GameObject ENIBDIEHGGO
	{
		[CompilerGenerated]
		get
		{
			return PCJGBOMCFBA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCJGBOMCFBA__BackingField = value;
		}
	}

	protected virtual bool LHLHGHCAKGB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual float KFFJPGBCAGE
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool HCGADDJLGDG => JAFJDFKPBJH;

	protected abstract void CPEILANIBLM(GameObject LLJMDMEOLKJ);

	protected virtual void BHIBONAEDFM(GameObject LLJMDMEOLKJ)
	{
	}

	public void BACGNJEFFDB(bool KOIOGLNOFPH = false, bool OIJPMBJHPAO = false)
	{
		if (JAFJDFKPBJH && !KOIOGLNOFPH)
		{
			return;
		}
		JAFJDFKPBJH = true;
		if (HKIAHPPIIPP || !(ENIBDIEHGGO == null))
		{
			try
			{
				MHEEICBDOEE();
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
			HKIAHPPIIPP = false;
			if ((bool)ENIBDIEHGGO)
			{
				DMAIBPDOCDD.JPOHKHIBACO?.HDELDOOIKHG(ENIBDIEHGGO, BEDLNMOFOIA);
				ENIBDIEHGGO = null;
			}
		}
	}

	public virtual bool FPNPPHIPMGF(bool HAMJCPFIONN)
	{
		if (!HKIAHPPIIPP || null == ENIBDIEHGGO)
		{
			return false;
		}
		ENIBDIEHGGO.SetActive(HAMJCPFIONN);
		return true;
	}

	public virtual bool PCBBFPHFMNJ(bool HAMJCPFIONN)
	{
		return FPNPPHIPMGF(HAMJCPFIONN);
	}

	protected virtual bool PMAACPLOILG()
	{
		if (string.IsNullOrEmpty(BEDLNMOFOIA))
		{
			ICGIBJMKKJL.HCACLDKOOCC("SceneViewHandler assetsPath is null");
			return false;
		}
		if (CEGLHPJPGDC)
		{
			return false;
		}
		if (HKIAHPPIIPP)
		{
			return false;
		}
		return true;
	}

	public void ILPMNIADPKN(Action<FPMAOCPFJND> LBMGENDDBAI)
	{
		AJJCAOELKNP = LBMGENDDBAI;
	}

	public virtual void BGEOHDGJPOC()
	{
		BACGNJEFFDB();
	}

	public bool MPLBMOBPADA(out GameObject BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ = ENIBDIEHGGO;
		return HKIAHPPIIPP;
	}

	protected abstract void MHEEICBDOEE();

	public bool DDKIJEEJJIM()
	{
		if (null == ENIBDIEHGGO)
		{
			return false;
		}
		return ENIBDIEHGGO.activeInHierarchy;
	}

	public Task<bool> CBBBACEDFIK()
	{
		return CBBBACEDFIK(BEDLNMOFOIA);
	}

	public async Task<bool> CBBBACEDFIK(string LJOKKHADJFE)
	{
		if (HKIAHPPIIPP && (bool)ENIBDIEHGGO)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			BEDLNMOFOIA = LJOKKHADJFE;
		}
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return false;
		}
		JAFJDFKPBJH = false;
		if (!PMAACPLOILG())
		{
			return false;
		}
		if (null != ENIBDIEHGGO)
		{
			CPEILANIBLM(ENIBDIEHGGO);
			return false;
		}
		CEGLHPJPGDC = true;
		GameObject gameObject = null;
		try
		{
			gameObject = ((!JKCOFNDNCDI) ? DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(BEDLNMOFOIA, null, AJJCAOELKNP) : (await DMAIBPDOCDD.JPOHKHIBACO.KJECGMJALAA(BEDLNMOFOIA, null, AJJCAOELKNP, LHLHGHCAKGB ? this : null)));
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		CEGLHPJPGDC = false;
		if (gameObject == null)
		{
			return false;
		}
		ENIBDIEHGGO = gameObject;
		if (JAFJDFKPBJH)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.BulletTrace))
			{
				Debug.LogWarning("[DkBulletTrace][LoadCancelledAfterComplete] path=" + BEDLNMOFOIA + " go=" + ENIBDIEHGGO.name);
			}
			BACGNJEFFDB(KOIOGLNOFPH: true);
			return false;
		}
		HKIAHPPIIPP = true;
		BHIBONAEDFM(ENIBDIEHGGO);
		FPNPPHIPMGF(JLKJNEGGAFK);
		CPEILANIBLM(ENIBDIEHGGO);
		return true;
	}
}
