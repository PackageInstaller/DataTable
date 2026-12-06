using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public abstract class ACLOOMKNCEL : KKBCHFJNKJO
{
	public class DCBHCPEOAFA
	{
		public struct FBFDFHDMLMN(DCBHCPEOAFA PKIDNMFEDKI, float KFOAFEBBGMM) : IDisposable
		{
			private readonly DCBHCPEOAFA ANGPGCKJFIB = PKIDNMFEDKI;

			private readonly float IEDAKHPCCEN = KFOAFEBBGMM;

			private readonly float DCAPNIDPBNK = Time.unscaledTime;

			public void Dispose()
			{
				ANGPGCKJFIB.GCOIBHGFMOC(this);
			}

			public bool FFLPOHGNOJL()
			{
				GameObject EHINKEJEODJ;
				return MPLBMOBPADA(out EHINKEJEODJ);
			}

			public bool MPLBMOBPADA(out GameObject EHINKEJEODJ)
			{
				EHINKEJEODJ = null;
				if (!AFFJPPPMDLD())
				{
					return false;
				}
				if (!ANGPGCKJFIB.PCHAGIPNEMG.HKIAHPPIIPP)
				{
					return false;
				}
				EHINKEJEODJ = ANGPGCKJFIB.PCHAGIPNEMG.ENIBDIEHGGO;
				return null != EHINKEJEODJ;
			}

			public float ANIDPEEOGKB()
			{
				float num = Time.unscaledTime - DCAPNIDPBNK;
				return Mathf.Max(0f, IEDAKHPCCEN - num);
			}

			public bool AFFJPPPMDLD()
			{
				return fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(Time.unscaledTime - DCAPNIDPBNK), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(IEDAKHPCCEN), DMAIBPDOCDD.CNEGNMJOJDI.HOBGCEDDOFM));
			}
		}

		private readonly ACLOOMKNCEL NOPFJPEFCNC;

		private readonly List<FBFDFHDMLMN> EAKPNCJOOFA = new List<FBFDFHDMLMN>();

		private readonly object KCMNGOIOAKL = new object();

		public ACLOOMKNCEL PCHAGIPNEMG => NOPFJPEFCNC;

		public DCBHCPEOAFA(ACLOOMKNCEL KOHDODFFCGN)
		{
			NOPFJPEFCNC = KOHDODFFCGN;
		}

		private void PFKIEIMDCNC()
		{
			lock (KCMNGOIOAKL)
			{
				EAKPNCJOOFA.RemoveAll((FBFDFHDMLMN handle) => !handle.AFFJPPPMDLD());
				_ = EAKPNCJOOFA.Count;
			}
		}

		private void GCOIBHGFMOC(FBFDFHDMLMN CBFDFEGPHDG)
		{
			lock (KCMNGOIOAKL)
			{
				EAKPNCJOOFA.Remove(CBFDFEGPHDG);
			}
			PFKIEIMDCNC();
		}

		public bool ACPMLJMIAFK(FBFDFHDMLMN CBFDFEGPHDG)
		{
			lock (KCMNGOIOAKL)
			{
				return EAKPNCJOOFA.Contains(CBFDFEGPHDG);
			}
		}

		public async Task<FBFDFHDMLMN> HEICKODMEBK(float KFOAFEBBGMM = 15f)
		{
			FBFDFHDMLMN handle = new FBFDFHDMLMN(this, KFOAFEBBGMM);
			lock (KCMNGOIOAKL)
			{
				EAKPNCJOOFA.Add(handle);
			}
			if (!(await NOPFJPEFCNC.CBBBACEDFIK()))
			{
				lock (KCMNGOIOAKL)
				{
					EAKPNCJOOFA.Remove(handle);
				}
				return default;
			}
			return handle;
		}

		public bool MIJAEPLCLKG()
		{
			lock (KCMNGOIOAKL)
			{
				int num = EAKPNCJOOFA.Count;
				foreach (FBFDFHDMLMN item in EAKPNCJOOFA)
				{
					if (!item.AFFJPPPMDLD())
					{
						num--;
					}
				}
				if (num != EAKPNCJOOFA.Count)
				{
					PFKIEIMDCNC();
				}
				return num > 0;
			}
		}
	}

	private DCBHCPEOAFA HCLAEPNGGMM;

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

	protected virtual void BHIBONAEDFM(GameObject LLJMDMEOLKJ)
	{
	}

	public async Task<DCBHCPEOAFA.FBFDFHDMLMN> OLAIIDGLFLO(float KFOAFEBBGMM = 10f)
	{
		if (HCLAEPNGGMM == null)
		{
			HCLAEPNGGMM = new DCBHCPEOAFA(this);
		}
		return await HCLAEPNGGMM.HEICKODMEBK(KFOAFEBBGMM);
	}

	protected abstract void CPEILANIBLM(GameObject LLJMDMEOLKJ);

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
		GameObject gameObject = ((!JKCOFNDNCDI) ? DMAIBPDOCDD.IDGNLGOPFCO.HNGMIPAOACC(BEDLNMOFOIA, null, AJJCAOELKNP) : (await DMAIBPDOCDD.IDGNLGOPFCO.KJECGMJALAA(BEDLNMOFOIA, null, AJJCAOELKNP)));
		CEGLHPJPGDC = false;
		if (gameObject == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("load path:" + LJOKKHADJFE + " is NULL");
			return false;
		}
		ENIBDIEHGGO = gameObject;
		if (JAFJDFKPBJH)
		{
			BACGNJEFFDB(KOIOGLNOFPH: true);
			return false;
		}
		HKIAHPPIIPP = true;
		BHIBONAEDFM(ENIBDIEHGGO);
		FPNPPHIPMGF(JLKJNEGGAFK);
		CPEILANIBLM(ENIBDIEHGGO);
		return true;
	}

	protected abstract void MHEEICBDOEE();

	public virtual bool PCBBFPHFMNJ(bool HAMJCPFIONN)
	{
		return FPNPPHIPMGF(HAMJCPFIONN);
	}

	public virtual void BGEOHDGJPOC()
	{
		//IL_0007: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0009: Stack underflow*/ >= 5.3259653E-05f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void ILPMNIADPKN(Action<FPMAOCPFJND> LBMGENDDBAI)
	{
		AJJCAOELKNP = LBMGENDDBAI;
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

	public bool MPLBMOBPADA(out GameObject BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ = ENIBDIEHGGO;
		return HKIAHPPIIPP;
	}

	public Task<bool> CBBBACEDFIK()
	{
		return CBBBACEDFIK(BEDLNMOFOIA);
	}

	public bool MIJAEPLCLKG()
	{
		if (HCLAEPNGGMM == null)
		{
			return false;
		}
		return HCLAEPNGGMM.MIJAEPLCLKG();
	}

	public bool DDKIJEEJJIM()
	{
		if (null == ENIBDIEHGGO)
		{
			return false;
		}
		return ENIBDIEHGGO.activeInHierarchy;
	}

	protected virtual bool PMAACPLOILG()
	{
		if (string.IsNullOrEmpty(BEDLNMOFOIA))
		{
			NKPCJIMOOLG.HCACLDKOOCC("SceneViewHandler assetsPath is null");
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

	public void BACGNJEFFDB(bool KOIOGLNOFPH = false, bool OIJPMBJHPAO = false)
	{
		if (HKIAHPPIIPP && (!JAFJDFKPBJH || KOIOGLNOFPH))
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
			JAFJDFKPBJH = true;
			if ((bool)ENIBDIEHGGO)
			{
				DMAIBPDOCDD.IDGNLGOPFCO?.HDELDOOIKHG(ENIBDIEHGGO, BEDLNMOFOIA);
				ENIBDIEHGGO = null;
			}
		}
	}
}
