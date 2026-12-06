using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FJNJCMMJDMB
{
	private Text CCLNEGHMPOF;

	private Text COODDKIEOPL;

	private Image PELDEDIPLNI;

	private IBNMKMMAJFP.MMCLHPNCOOG CLOEEMKPGFH;

	[CompilerGenerated]
	private long BLEGLECINDM__BackingField;

	private GameObject EANLGNOHIBE;

	public long IEBJBCIMBDM
	{
		[CompilerGenerated]
		get
		{
			return BLEGLECINDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLEGLECINDM__BackingField = value;
		}
	}

	public FJNJCMMJDMB(Transform KMJIHGABOMM, IBNMKMMAJFP.MMCLHPNCOOG FHMAHPLLGCK)
	{
		EANLGNOHIBE = KMJIHGABOMM.gameObject;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		CCLNEGHMPOF = component.GMBACJEEACH<Text>("mText_Name");
		COODDKIEOPL = component.GMBACJEEACH<Text>("mText_Score");
		PELDEDIPLNI = component.GMBACJEEACH<Image>("mIcon");
		CLOEEMKPGFH = FHMAHPLLGCK;
		PELDEDIPLNI.sprite = APCFNMEIDEM.OMEKCANJAPG(CLOEEMKPGFH.GPCAEFFCAME);
	}

	public void MHEEICBDOEE()
	{
		if (EANLGNOHIBE != null)
		{
			Object.Destroy(EANLGNOHIBE);
		}
	}

	public void OOBMAFNFHCM()
	{
		if (CLOEEMKPGFH != null)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GLFBKBMLNJM(CLOEEMKPGFH.JMMBCAFFMFE);
			if (gEDOJPFMCMG == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"找不到 enemydata {CLOEEMKPGFH.JMMBCAFFMFE}");
				return;
			}
			IEBJBCIMBDM = gEDOJPFMCMG.GPNEDNDNELJ;
			CCLNEGHMPOF.text = gEDOJPFMCMG.BOJNNPENBGF.HEAKDELLBPK;
			int num = gEDOJPFMCMG.JMJGDAGECHD((DevelopProperty)CLOEEMKPGFH.PBFGECDLNAH);
			int num2 = gEDOJPFMCMG.JMJGDAGECHD((DevelopProperty)CLOEEMKPGFH.DGDEOGCLBBF);
			COODDKIEOPL.text = $"{num}/{num2}";
		}
	}
}
