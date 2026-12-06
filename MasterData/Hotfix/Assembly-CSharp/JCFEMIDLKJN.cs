using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using UnityEngine;
using UnityEngine.Rendering;

public class JCFEMIDLKJN : NNMDFGDHBIO
{
	public class BKBFBIEILPL
	{
		public int DECAHODEMEC;

		public Transform EEICGDNBCHC;

		public Transform[] GCAEEHFOMKO;

		public GameObject JEDJHAIAHAK;

		public Vector3 BMPKMJAHGJB;

		public Quaternion MBBACMGANGM;

		public GBKHGKCNLLH.ICBOBKCDFBF[] HCGOICAFHMJ;

		public BKBFBIEILPL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public class FOMMCDEKMCC : GBKHGKCNLLH.MOPJFGBPHHK, EIMLDMBKGLN
	{
		private const string DOENADAGKKO = "[掩体]";

		[CompilerGenerated]
		private readonly int KFKEFDHDNNB__BackingField;

		[CompilerGenerated]
		private readonly NOIBENINIII JHOJJMHEFCC__BackingField;

		[CompilerGenerated]
		private readonly GameObject IFKMHBAHMEO__BackingField;

		[CompilerGenerated]
		private Vector3 EKEELAFAIHB__BackingField;

		[CompilerGenerated]
		private readonly Quaternion NHEFINONNJB__BackingField;

		public GBKHGKCNLLH.DDMOFGMNPKJ JPNOMAPBOBH;

		public GBKHGKCNLLH.DDMOFGMNPKJ OJLKKBEPKPJ;

		private ScreenSpaceOutline KFPKCBNKECP;

		private bool DDNGGLBPDNF;

		private bool GOGGAOCLONK;

		public int DECAHODEMEC
		{
			[CompilerGenerated]
			get
			{
				return KFKEFDHDNNB__BackingField;
			}
		}

		public NOIBENINIII EGPOKHLBGIN
		{
			[CompilerGenerated]
			get
			{
				return JHOJJMHEFCC__BackingField;
			}
		}

		public GameObject AHOEIBOOING
		{
			[CompilerGenerated]
			get
			{
				return IFKMHBAHMEO__BackingField;
			}
		}

		public Vector3 BMPKMJAHGJB
		{
			[CompilerGenerated]
			get
			{
				return EKEELAFAIHB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EKEELAFAIHB__BackingField = value;
			}
		}

		public Quaternion MBBACMGANGM
		{
			[CompilerGenerated]
			get
			{
				return NHEFINONNJB__BackingField;
			}
		}

		public void LPGHBBNLIFA()
		{
			GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (gBKHGKCNLLH != null)
			{
				if (JPNOMAPBOBH != null && JPNOMAPBOBH.BJHIGAPDGBP == 0)
				{
					gBKHGKCNLLH.HAPGGBKAPNI(JPNOMAPBOBH);
				}
				if (OJLKKBEPKPJ != null && OJLKKBEPKPJ.BJHIGAPDGBP == 0)
				{
					gBKHGKCNLLH.HAPGGBKAPNI(OJLKKBEPKPJ);
				}
			}
		}

		private string NLKIOHIFFPP()
		{
			if (!(AHOEIBOOING == null))
			{
				return AHOEIBOOING.name;
			}
			return "null";
		}

		private void AOLFHEBNBDB()
		{
			if (!(KFPKCBNKECP == null))
			{
				KFPKCBNKECP.enabled = DDNGGLBPDNF && !GOGGAOCLONK;
			}
		}

		public void GPIJEPMACPH()
		{
			GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (gBKHGKCNLLH == null)
			{
				return;
			}
			if (JPNOMAPBOBH != null)
			{
				if (JPNOMAPBOBH.BJHIGAPDGBP == 0)
				{
					gBKHGKCNLLH.HAPGGBKAPNI(JPNOMAPBOBH);
				}
				gBKHGKCNLLH.CHEOANDAGAM(JPNOMAPBOBH.BJHIGAPDGBP, JPNOMAPBOBH.MPGDGALNHOB);
			}
			if (OJLKKBEPKPJ != null)
			{
				if (OJLKKBEPKPJ.BJHIGAPDGBP == 0)
				{
					gBKHGKCNLLH.HAPGGBKAPNI(OJLKKBEPKPJ);
				}
				gBKHGKCNLLH.CHEOANDAGAM(OJLKKBEPKPJ.BJHIGAPDGBP, OJLKKBEPKPJ.MPGDGALNHOB);
			}
		}

		private void JPOAEHJPBCA(GBKHGKCNLLH.DKKMBKINGGB DHCKIBLEHKN)
		{
			if (DHCKIBLEHKN.KKGEHCPMFDC.EGPOKHLBGIN.BINOPALHLCI)
			{
				DDNGGLBPDNF = true;
				if (KFPKCBNKECP == null)
				{
					Debug.LogError(string.Format("{0}[OUTLINER_ENTER_FAILED] RenderObject:{1}, InstanceId:{2}", "[掩体]", NLKIOHIFFPP(), DECAHODEMEC));
				}
				else
				{
					AOLFHEBNBDB();
				}
			}
		}

		public void MCJFBHKNOJH(GameObject JAKJNFBFJOL)
		{
			if (!(KFPKCBNKECP != null) && !(JAKJNFBFJOL == null))
			{
				KFPKCBNKECP = JAKJNFBFJOL.GetComponent<ScreenSpaceOutline>() ?? JAKJNFBFJOL.AddComponent<ScreenSpaceOutline>();
				KPBFIFELPBI();
				KFPKCBNKECP.enabled = false;
				KFPKCBNKECP.SetTargetRoot(JAKJNFBFJOL.transform, updateChildren: true);
			}
		}

		public void EPLNDLFIDIK(bool KGLHBNLBMMA)
		{
			GOGGAOCLONK = !KGLHBNLBMMA;
			AOLFHEBNBDB();
		}

		public void GCOIBHGFMOC()
		{
			if (KFPKCBNKECP != null)
			{
				Object.Destroy(KFPKCBNKECP);
				KFPKCBNKECP = null;
			}
			GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (gBKHGKCNLLH != null)
			{
				if (JPNOMAPBOBH != null && JPNOMAPBOBH.BJHIGAPDGBP != 0)
				{
					gBKHGKCNLLH.FIBAAEDGHFC(JPNOMAPBOBH.BJHIGAPDGBP);
				}
				if (OJLKKBEPKPJ != null && OJLKKBEPKPJ.BJHIGAPDGBP != 0)
				{
					gBKHGKCNLLH.FIBAAEDGHFC(OJLKKBEPKPJ.BJHIGAPDGBP);
				}
			}
		}

		private void MPADMFKDABA(GBKHGKCNLLH.ICBOBKCDFBF[] DDGNCBMIIAI)
		{
			GBKHGKCNLLH.ICBOBKCDFBF[] array = new GBKHGKCNLLH.ICBOBKCDFBF[DDGNCBMIIAI.Length];
			GBKHGKCNLLH.ICBOBKCDFBF[] array2 = new GBKHGKCNLLH.ICBOBKCDFBF[DDGNCBMIIAI.Length];
			GBKHGKCNLLH.ICBOBKCDFBF[] array3 = new GBKHGKCNLLH.ICBOBKCDFBF[DDGNCBMIIAI.Length];
			for (int i = 0; i < DDGNCBMIIAI.Length; i++)
			{
				array[i] = new GBKHGKCNLLH.ICBOBKCDFBF();
				array2[i] = new GBKHGKCNLLH.ICBOBKCDFBF();
				array3[i] = new GBKHGKCNLLH.ICBOBKCDFBF();
				array2[i].CANAJMOAMLK(DDGNCBMIIAI[i]);
				array[i].CANAJMOAMLK(DDGNCBMIIAI[i]);
				array[i].OCIPEFDNGOB += Vector3.up * CHKIOPDCFEC;
				array[i].LLNFIDOBHCG += Vector3.up * CHKIOPDCFEC * 0.5f;
				array3[i].CANAJMOAMLK(DDGNCBMIIAI[i]);
				if (array3[i].NLCEOGLCJCH == JJHIGFGHGMP.Cube)
				{
					array3[i].OCIPEFDNGOB += new Vector3(1f, 0f, 1f) * CLKLNPDMBKO * 2f;
				}
				else
				{
					array3[i].OCIPEFDNGOB += Vector3.right * CLKLNPDMBKO;
				}
			}
			JPNOMAPBOBH = new GBKHGKCNLLH.DDMOFGMNPKJ
			{
				HCGOICAFHMJ = array,
				GGAKFDJLJMH = array2,
				MPGDGALNHOB = 3u,
				GIHKAGKCKEL = this,
				BMPKMJAHGJB = BMPKMJAHGJB,
				MBBACMGANGM = MBBACMGANGM,
				AJDDJIHICGJ = true,
				IILIILDOLFG = true,
				KEKGDAEMPKO = IAJKGPBALMF.Static
			};
			OJLKKBEPKPJ = new GBKHGKCNLLH.DDMOFGMNPKJ
			{
				HCGOICAFHMJ = array3,
				MPGDGALNHOB = 9u,
				HNMCDKGMOMG = true,
				GIHKAGKCKEL = this,
				BMPKMJAHGJB = BMPKMJAHGJB,
				MBBACMGANGM = MBBACMGANGM,
				AJDDJIHICGJ = true,
				IILIILDOLFG = true,
				CCCHFBOLFLI = JPOAEHJPBCA,
				JCOAMDGMPGJ = KIIANNACCIH
			};
		}

		public void JNJMJPNEOGK()
		{
			GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (gBKHGKCNLLH != null)
			{
				if (JPNOMAPBOBH != null && JPNOMAPBOBH.BJHIGAPDGBP != 0)
				{
					gBKHGKCNLLH.GGNIPKNAHKJ(JPNOMAPBOBH.BJHIGAPDGBP, JPNOMAPBOBH.MPGDGALNHOB);
				}
				if (OJLKKBEPKPJ != null && OJLKKBEPKPJ.BJHIGAPDGBP != 0)
				{
					gBKHGKCNLLH.GGNIPKNAHKJ(OJLKKBEPKPJ.BJHIGAPDGBP, OJLKKBEPKPJ.MPGDGALNHOB);
				}
			}
		}

		private void HHJGMCIBOAL()
		{
			if (!(AHOEIBOOING == null))
			{
				KFPKCBNKECP = AHOEIBOOING.GetComponent<ScreenSpaceOutline>();
				if (KFPKCBNKECP == null)
				{
					KFPKCBNKECP = AHOEIBOOING.AddComponent<ScreenSpaceOutline>();
				}
				KPBFIFELPBI();
				KFPKCBNKECP.enabled = false;
				KFPKCBNKECP.SetTargetRoot(AHOEIBOOING.transform, updateChildren: true);
			}
		}

		public FOMMCDEKMCC(BKBFBIEILPL FGKOBABLIJG)
		{
			KFKEFDHDNNB__BackingField = FGKOBABLIJG.DECAHODEMEC;
			BMPKMJAHGJB = FGKOBABLIJG.BMPKMJAHGJB;
			NHEFINONNJB__BackingField = FGKOBABLIJG.MBBACMGANGM;
			IFKMHBAHMEO__BackingField = FGKOBABLIJG.JEDJHAIAHAK;
			HHJGMCIBOAL();
			MPADMFKDABA(FGKOBABLIJG.HCGOICAFHMJ);
		}

		private void KIIANNACCIH(GBKHGKCNLLH.DKKMBKINGGB DHCKIBLEHKN)
		{
			if (DHCKIBLEHKN.KKGEHCPMFDC.EGPOKHLBGIN.BINOPALHLCI)
			{
				DDNGGLBPDNF = false;
				if (KFPKCBNKECP == null)
				{
					Debug.LogError(string.Format("{0}[OUTLINER_LEAVE_FAILED] RenderObject:{1}, InstanceId:{2}", "[掩体]", NLKIOHIFFPP(), DECAHODEMEC));
				}
				else
				{
					KFPKCBNKECP.enabled = false;
				}
			}
		}

		public void GGMBBFPLMHH()
		{
		}

		public FOMMCDEKMCC(KCLHADMPOBH FGKOBABLIJG)
		{
			KFKEFDHDNNB__BackingField = FGKOBABLIJG.DECAHODEMEC;
			JHOJJMHEFCC__BackingField = FGKOBABLIJG.EGPOKHLBGIN;
			BMPKMJAHGJB = FGKOBABLIJG.BMPKMJAHGJB;
			NHEFINONNJB__BackingField = FGKOBABLIJG.MBBACMGANGM;
			IFKMHBAHMEO__BackingField = FGKOBABLIJG.EGPOKHLBGIN?.DIMLPEDMIBI?.PECNJHLPLBO;
			HHJGMCIBOAL();
			MPADMFKDABA(FGKOBABLIJG.HCGOICAFHMJ);
		}

		private void KPBFIFELPBI()
		{
			if (!(KFPKCBNKECP == null))
			{
				KFPKCBNKECP.effect = ScreenSpaceOutline.Effect.Outline;
				KFPKCBNKECP.outlineColor = new Color(0.49f, 0.49f, 0.49f, 1f);
				KFPKCBNKECP.outlineWidth = 1.15f;
				KFPKCBNKECP.breathing = false;
				KFPKCBNKECP.breathingFrequency = 0.9f;
				KFPKCBNKECP.breathingMin = 0f;
				KFPKCBNKECP.stencilCompare = CompareFunction.Greater;
				KFPKCBNKECP.stencilRef = 150;
			}
		}
	}

	public static float CLKLNPDMBKO = 1f;

	public static float CHKIOPDCFEC = 1f;

	private Dictionary<int, FOMMCDEKMCC> ILJHMNJJKDK = new Dictionary<int, FOMMCDEKMCC>();

	private bool GOGGAOCLONK;

	public void FEPBIDHHCLA(KCLHADMPOBH FGKOBABLIJG)
	{
		if (!ILJHMNJJKDK.TryGetValue(FGKOBABLIJG.DECAHODEMEC, out var value))
		{
			value = new FOMMCDEKMCC(FGKOBABLIJG);
			value.LPGHBBNLIFA();
			value.GPIJEPMACPH();
			value.EPLNDLFIDIK(!GOGGAOCLONK);
			ILJHMNJJKDK.Add(value.DECAHODEMEC, value);
		}
	}

	public void IJMMNGMILEP(BKBFBIEILPL FGKOBABLIJG)
	{
		if (ILJHMNJJKDK.TryGetValue(FGKOBABLIJG.DECAHODEMEC, out var value))
		{
			value.JNJMJPNEOGK();
			value.GCOIBHGFMOC();
			ILJHMNJJKDK.Remove(FGKOBABLIJG.DECAHODEMEC);
		}
	}

	public void FEPBIDHHCLA(BKBFBIEILPL FGKOBABLIJG)
	{
		if (!ILJHMNJJKDK.TryGetValue(FGKOBABLIJG.DECAHODEMEC, out var value))
		{
			value = new FOMMCDEKMCC(FGKOBABLIJG);
			value.LPGHBBNLIFA();
			value.GPIJEPMACPH();
			value.EPLNDLFIDIK(!GOGGAOCLONK);
			ILJHMNJJKDK.Add(value.DECAHODEMEC, value);
		}
	}

	public void IJMMNGMILEP(KCLHADMPOBH FGKOBABLIJG)
	{
		if (ILJHMNJJKDK.TryGetValue(FGKOBABLIJG.DECAHODEMEC, out var value))
		{
			value.JNJMJPNEOGK();
			value.GCOIBHGFMOC();
			ILJHMNJJKDK.Remove(FGKOBABLIJG.DECAHODEMEC);
		}
	}

	public override void BIAFEHHDHEF()
	{
		GOGGAOCLONK = false;
		CHKIOPDCFEC = (float)LKPKEOCIFAI.PBKDJDIEMAG.MMCNIHGDDMD / 100f;
		CLKLNPDMBKO = (float)LKPKEOCIFAI.PBKDJDIEMAG.FNPPGKCDOAK / 100f;
	}

	public override void DMACILDKJIL()
	{
		DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.ES_Cover);
		DarKovSceneStaticCover[] array = Object.FindObjectsOfType<DarKovSceneStaticCover>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].FLFDFOCADNB();
		}
	}

	public void IDAOPPGNODN(bool DCKCNIDNCDF)
	{
		GOGGAOCLONK = !DCKCNIDNCDF;
		foreach (FOMMCDEKMCC value in ILJHMNJJKDK.Values)
		{
			value.EPLNDLFIDIK(DCKCNIDNCDF);
		}
	}

	public void OFGDGKFNAHG(BKBFBIEILPL FGKOBABLIJG)
	{
		if (ILJHMNJJKDK.TryGetValue(FGKOBABLIJG.DECAHODEMEC, out var value))
		{
			value.MCJFBHKNOJH(FGKOBABLIJG.JEDJHAIAHAK);
		}
	}

	public override void HFDIIEGCJFF()
	{
	}
}
