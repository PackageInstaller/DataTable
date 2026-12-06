using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PNKPLPEDDHN
{
	private DMJJNHANAJA LCFOKDFLPPJ;

	private global::CBJBMMNFNCJ<CHEMBPCPAPP> IAMBODDPIHP;

	private List<CHEMBPCPAPP> DHCBIFBGPBH;

	private float DOGDIMIBCAN;

	private bool KDLCIHJGKKG;

	[CompilerGenerated]
	private BDMBBEEBBJP GCIBALJECAF__BackingField;

	[CompilerGenerated]
	private uint ALONHOCBHJL__BackingField;

	[CompilerGenerated]
	private PHDNNGDEGFF FLOJHMKJDCO__BackingField;

	[CompilerGenerated]
	private bool GMNAFNHJCIF__BackingField;

	[CompilerGenerated]
	private bool MHCGLNIGOIP__BackingField = true;

	[CompilerGenerated]
	private float GHKBFLAEOMG__BackingField;

	[CompilerGenerated]
	private int PMIMAMJBJHP__BackingField;

	[CompilerGenerated]
	private NFNLKFKGPAG JMJCHHGLGCC__BackingField;

	private float DOGFBHNIHIB = -1f;

	private KBEGFBLBAHC JCMLPLNCMPF;

	public BDMBBEEBBJP GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCIBALJECAF__BackingField = value;
		}
	}

	public int GMMDDKGEFAI => OGENFHJNFEK.GMMDDKGEFAI;

	public uint FHENHPPGEGA => GIHKAGKCKEL.EJNJEKKMDMC;

	public uint JEGDCFPBLEN
	{
		[CompilerGenerated]
		get
		{
			return ALONHOCBHJL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ALONHOCBHJL__BackingField = value;
		}
	}

	public GKDPHOGMCGO JMPIFFCAGBG => OGENFHJNFEK.JMPIFFCAGBG;

	public bool IFLDBOGBBOH => DOGDIMIBCAN <= 0f;

	public PHDNNGDEGFF OGENFHJNFEK
	{
		[CompilerGenerated]
		get
		{
			return FLOJHMKJDCO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLOJHMKJDCO__BackingField = value;
		}
	}

	public bool HLHEJJMEMPO
	{
		[CompilerGenerated]
		get
		{
			return GMNAFNHJCIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GMNAFNHJCIF__BackingField = value;
		}
	}

	public bool JMPMDLNJKKJ
	{
		[CompilerGenerated]
		get
		{
			return MHCGLNIGOIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHCGLNIGOIP__BackingField = value;
		}
	}

	public float JDIDCDPIAAG
	{
		[CompilerGenerated]
		get
		{
			return GHKBFLAEOMG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHKBFLAEOMG__BackingField = value;
		}
	}

	public string MNJECBBGKCI => OGENFHJNFEK.MNJECBBGKCI;

	public int LNFNEMEPAHK
	{
		[CompilerGenerated]
		get
		{
			return PMIMAMJBJHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PMIMAMJBJHP__BackingField = value;
		}
	}

	public float NAEJIDJEDKH
	{
		get
		{
			if (!(DOGDIMIBCAN > 0f))
			{
				return 0f;
			}
			return Mathf.Clamp01(JDIDCDPIAAG / DOGDIMIBCAN);
		}
	}

	public NFNLKFKGPAG IFNOJDHHMIP
	{
		[CompilerGenerated]
		get
		{
			return JMJCHHGLGCC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMJCHHGLGCC__BackingField = value;
		}
	}

	public float FMNDKJEPGGL
	{
		get
		{
			if (!(DOGFBHNIHIB < 0f))
			{
				return DOGFBHNIHIB;
			}
			ABIBPCLHLLM dataById = LKPKEOCIFAI.AHHJAHDDANO.GetDataById(JEGDCFPBLEN);
			DOGFBHNIHIB = ((dataById != null) ? GIHKAGKCKEL.MFIOGNJJLCB.JOKJKBCBJAG((int)dataById.ODALEGCFPDI) : 0);
			return DOGFBHNIHIB;
		}
	}

	public KBEGFBLBAHC GPNCHCADPPE
	{
		get
		{
			if (JCMLPLNCMPF != null)
			{
				return JCMLPLNCMPF;
			}
			ABIBPCLHLLM dataById = LKPKEOCIFAI.AHHJAHDDANO.GetDataById(JEGDCFPBLEN);
			string[] array = dataById.OANBEKAMNNA.Split(':');
			string[] array2 = dataById.NNEOJICAHPH.Split(':');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result) && result == GIHKAGKCKEL.MFIOGNJJLCB.JOKJKBCBJAG((int)dataById.ODALEGCFPDI) && array2.Length > i && int.TryParse(array2[i], out var result2) && result2 > 0)
				{
					JCMLPLNCMPF = LKPKEOCIFAI.HFDDKFKDAHA.GetDataById(result2);
					break;
				}
			}
			return JCMLPLNCMPF;
		}
	}

	public bool AEGLHKANJBO => IFNOJDHHMIP != NFNLKFKGPAG.Not;

	private static PHDNNGDEGFF LJGFPPFKMPJ(uint NAMCNIHPEPF)
	{
		PMADMDIHMJJ dataById = LKPKEOCIFAI.KHHBKEPPANG.GetDataById(NAMCNIHPEPF);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("找不到elementId:{0}", NAMCNIHPEPF);
			return default;
		}
		return new PHDNNGDEGFF
		{
			MNJECBBGKCI = dataById.AJKMGHMPGPO,
			GMMDDKGEFAI = 0,
			JMPIFFCAGBG = (GKDPHOGMCGO)dataById.PAPIKINCJKG,
			ADLLHCENKHM = 0f,
			FLIDBOPDCLF = new List<uint> { NAMCNIHPEPF }
		};
	}

	public void IEMOLADFINB()
	{
		if (HLHEJJMEMPO)
		{
			LNFNEMEPAHK++;
		}
	}

	private void JKDMHEOFPBP(uint JJDBINEHHEK)
	{
		ABIBPCLHLLM dataById = LKPKEOCIFAI.AHHJAHDDANO.GetDataById(JEGDCFPBLEN);
		if (dataById != null)
		{
			string[] mAKPDELHELO = dataById.OANBEKAMNNA.Split(':');
			int iMBDBDFDNLH = LEFMANEBOIB(mAKPDELHELO, JJDBINEHHEK);
			GIHKAGKCKEL.MFIOGNJJLCB.HPBNKJPDKIC((int)dataById.ODALEGCFPDI, iMBDBDFDNLH);
		}
	}

	private int LEFMANEBOIB(string[] MAKPDELHELO, uint JFDBEBMJNEE)
	{
		int num = 0;
		int result = 0;
		foreach (string s in MAKPDELHELO)
		{
			if (num == JFDBEBMJNEE)
			{
				int.TryParse(s, out var result2);
				return result2;
			}
			num++;
		}
		return result;
	}

	public bool LPGHBBNLIFA(BDMBBEEBBJP AGFOOEIJDHF, uint NAMCNIHPEPF, uint JJDBINEHHEK, int AAOJNPAPANM, DMJJNHANAJA JJKNCOLEFOO, bool CAAENMBPHJH = false)
	{
		OGENFHJNFEK = LJGFPPFKMPJ(NAMCNIHPEPF);
		GIHKAGKCKEL = AGFOOEIJDHF;
		JEGDCFPBLEN = NAMCNIHPEPF;
		DOGDIMIBCAN = ((AAOJNPAPANM > 0) ? ((float)AAOJNPAPANM) : OGENFHJNFEK.ADLLHCENKHM);
		LCFOKDFLPPJ = JJKNCOLEFOO;
		LNFNEMEPAHK = 1;
		JDIDCDPIAAG = 0f;
		HLHEJJMEMPO = CAAENMBPHJH;
		KDLCIHJGKKG = false;
		IFNOJDHHMIP = NFNLKFKGPAG.Not;
		DHCBIFBGPBH = new List<CHEMBPCPAPP>();
		IAMBODDPIHP = new global::CBJBMMNFNCJ<CHEMBPCPAPP>(8);
		CCPAMKJOKAE();
		JKDMHEOFPBP(JJDBINEHHEK);
		DOGFBHNIHIB = -1f;
		JCMLPLNCMPF = null;
		return true;
	}

	public void DHANMJGGAFN()
	{
		CIHOBLAFLGL(NFNLKFKGPAG.Abort);
		DHCBIFBGPBH?.ForEach((CHEMBPCPAPP effect) =>
		{
			effect.DHANMJGGAFN();
		});
		DHCBIFBGPBH?.Clear();
	}

	public bool Start()
	{
		if (DHCBIFBGPBH == null)
		{
			return true;
		}
		foreach (CHEMBPCPAPP item in DHCBIFBGPBH)
		{
			if (!item.Start())
			{
				return false;
			}
			if (AEGLHKANJBO)
			{
				break;
			}
		}
		LCFOKDFLPPJ?.FIKHIMJAMAC(this);
		return true;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (!KDLCIHJGKKG && !IFLDBOGBBOH)
		{
			JDIDCDPIAAG += PHLIBECGKMO;
			if (DOGDIMIBCAN > 0f && JDIDCDPIAAG >= DOGDIMIBCAN)
			{
				CIHOBLAFLGL(NFNLKFKGPAG.Finish);
				return;
			}
		}
		DHCBIFBGPBH.POGMEHPDBOA((CHEMBPCPAPP element, bool isEnd, float inputDeltaTime) =>
		{
			element.Update(inputDeltaTime);
		}, AEGLHKANJBO, PHLIBECGKMO);
	}

	public bool CIHOBLAFLGL(NFNLKFKGPAG LFNLGJMPDLO)
	{
		if (AEGLHKANJBO)
		{
			return false;
		}
		if (LFNLGJMPDLO == NFNLKFKGPAG.Not)
		{
			ICGIBJMKKJL.HCACLDKOOCC("element{0} end type is error", JEGDCFPBLEN);
			return false;
		}
		IFNOJDHHMIP = LFNLGJMPDLO;
		DHCBIFBGPBH?.ForEach((CHEMBPCPAPP effect) =>
		{
			effect.CIHOBLAFLGL();
		});
		LCFOKDFLPPJ?.FKNNJPFLBPG(this);
		return true;
	}

	public void LCGFLJKKCCM(bool NMBFAHLNFFF)
	{
		KDLCIHJGKKG = NMBFAHLNFFF;
	}

	private void CCPAMKJOKAE()
	{
		if (OGENFHJNFEK.FLIDBOPDCLF == null)
		{
			return;
		}
		foreach (uint item in OGENFHJNFEK.FLIDBOPDCLF)
		{
			CHEMBPCPAPP cHEMBPCPAPP = IAMBODDPIHP.KIOMHMGBHLJ();
			if (!cHEMBPCPAPP.LPGHBBNLIFA(item, this))
			{
				cHEMBPCPAPP.DHANMJGGAFN();
				IAMBODDPIHP.GCOIBHGFMOC(cHEMBPCPAPP);
				ICGIBJMKKJL.HCACLDKOOCC("element {0} 的 effect {1} 初始化失败", JEGDCFPBLEN, item);
				break;
			}
			DHCBIFBGPBH.Add(cHEMBPCPAPP);
		}
	}
}
