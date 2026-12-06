using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using UnityEngine;

public class PGJJCEPFMEL : ACLOOMKNCEL
{
	public class GANAONELBLF
	{
		public const float APHNENGEIFE = 0.5f;

		[CompilerGenerated]
		private MeshRenderer BPEOCMNBNLI__BackingField;

		[CompilerGenerated]
		private Material NHJIDBAKHCP__BackingField;

		[CompilerGenerated]
		private float AFLKGPCMMBH__BackingField;

		[CompilerGenerated]
		private float EIEALFIDKCB__BackingField;

		[CompilerGenerated]
		private Color IODJNMKGHKB__BackingField;

		[CompilerGenerated]
		private Color INJBDBMAELA__BackingField;

		[CompilerGenerated]
		private bool PMAEFILHKLP__BackingField;

		public MeshRenderer AOLFOMDJIEE
		{
			[CompilerGenerated]
			get
			{
				return BPEOCMNBNLI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BPEOCMNBNLI__BackingField = value;
			}
		}

		public Material HNMIKMDGPEA
		{
			[CompilerGenerated]
			get
			{
				return NHJIDBAKHCP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NHJIDBAKHCP__BackingField = value;
			}
		}

		public float FHGFCABIMMN
		{
			[CompilerGenerated]
			get
			{
				return AFLKGPCMMBH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AFLKGPCMMBH__BackingField = value;
			}
		}

		public float IEFDKAJHLFM
		{
			[CompilerGenerated]
			get
			{
				return EIEALFIDKCB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				EIEALFIDKCB__BackingField = value;
			}
		}

		public Color KNGCAJFPJPF
		{
			[CompilerGenerated]
			get
			{
				return IODJNMKGHKB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IODJNMKGHKB__BackingField = value;
			}
		}

		public Color BGCFCNHJDMA
		{
			[CompilerGenerated]
			get
			{
				return INJBDBMAELA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				INJBDBMAELA__BackingField = value;
			}
		}

		public bool MCINLBAAFFE
		{
			[CompilerGenerated]
			get
			{
				return PMAEFILHKLP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PMAEFILHKLP__BackingField = value;
			}
		}

		public void LGIJBHEKJGH()
		{
			if (MCINLBAAFFE)
			{
				IEFDKAJHLFM += Time.deltaTime;
				float t = Mathf.Clamp01(IEFDKAJHLFM / FHGFCABIMMN);
				HNMIKMDGPEA.SetColor("_MainColor", Color.Lerp(KNGCAJFPJPF, BGCFCNHJDMA, t));
				if (IEFDKAJHLFM >= FHGFCABIMMN)
				{
					MCINLBAAFFE = false;
				}
			}
		}

		public void GKCKDHCEMFI(Color OCCJMNNAOPJ, Color OHGGIJIIBCK)
		{
			if (MCINLBAAFFE)
			{
				KNGCAJFPJPF = HNMIKMDGPEA.color;
			}
			else
			{
				KNGCAJFPJPF = OCCJMNNAOPJ;
			}
			BGCFCNHJDMA = OHGGIJIIBCK;
			IEFDKAJHLFM = 0f;
			MCINLBAAFFE = true;
			HNMIKMDGPEA.color = OCCJMNNAOPJ;
		}

		public GANAONELBLF()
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

		public void LPGHBBNLIFA(MeshRenderer PIKMELFJMGI)
		{
			AOLFOMDJIEE = PIKMELFJMGI;
			HNMIKMDGPEA = AOLFOMDJIEE.material;
			FHGFCABIMMN = 0.5f;
			MCINLBAAFFE = false;
		}
	}

	[CompilerGenerated]
	private sealed class CAFBDHABMEK
	{
		public PGJJCEPFMEL _003C_003E4__this;

		public Action<uint> onRecycleCallback;

		public CAFBDHABMEK()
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

		internal void MPKBLKIAFDD(object _)
		{
			PDCFIGGCOMI.IMEHFOJFKKB.CAIICJCDAAB(_003C_003E4__this.ENIBDIEHGGO);
			onRecycleCallback?.Invoke(_003C_003E4__this.LDOEBMPJPHG.GPNEDNDNELJ);
		}
	}

	private const string LDKJLJIAPLD = "Assets/ArtsResource/Scene/InteractItem/InteractiveRTQuad.prefab";

	private NCNLJOAEJGK LDOEBMPJPHG;

	private GANAONELBLF IOHMDMBOPBK;

	private AJKNCHEJGEA DEPDHNIBCJB;

	protected override void MHEEICBDOEE()
	{
		DEPDHNIBCJB?.OFCHJEBIIKP();
		DEPDHNIBCJB = null;
	}

	private void ADGMCBGJEJC(GameObject PJIBLJBPEAO)
	{
		MeshRenderer component = PJIBLJBPEAO.GetComponent<MeshRenderer>();
		if (component != null)
		{
			component.material = new Material(component.sharedMaterial);
			component.material.name = "(Clone)GrassSwayMaterial";
			IOHMDMBOPBK.LPGHBBNLIFA(component);
		}
	}

	public void FPNOCLBEIFP(Action<uint> PBDCBFBPCBK)
	{
		CAFBDHABMEK CS_0024_003C_003E8__locals5 = new CAFBDHABMEK();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onRecycleCallback = PBDCBFBPCBK;
		if (IOHMDMBOPBK != null)
		{
			IOHMDMBOPBK.GKCKDHCEMFI(Color.white, Color.black);
			DEPDHNIBCJB?.OFCHJEBIIKP();
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object _) =>
			{
				PDCFIGGCOMI.IMEHFOJFKKB.CAIICJCDAAB(CS_0024_003C_003E8__locals5._003C_003E4__this.ENIBDIEHGGO);
				CS_0024_003C_003E8__locals5.onRecycleCallback?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this.LDOEBMPJPHG.GPNEDNDNELJ);
			});
		}
	}

	public void Update()
	{
		IOHMDMBOPBK?.LGIJBHEKJGH();
	}

	public void MJBJPMMHCOB(NCNLJOAEJGK AHPBDLGGLLM)
	{
		LDOEBMPJPHG = AHPBDLGGLLM;
	}

	public void LPGHBBNLIFA()
	{
		GameObject gameObject = ENIBDIEHGGO;
		gameObject.transform.SetParent(DarkGameRoot.Ins.EffectRoot.transform);
		gameObject.transform.position = LDOEBMPJPHG.DNDDFBCEICN;
		PDCFIGGCOMI.IMEHFOJFKKB.HOBMJCCKICP(gameObject);
		IOHMDMBOPBK.GKCKDHCEMFI(Color.black, Color.white);
	}

	protected override void CPEILANIBLM(GameObject PJIBLJBPEAO)
	{
		ADGMCBGJEJC(PJIBLJBPEAO);
		LPGHBBNLIFA();
	}

	public PGJJCEPFMEL()
	{
		BEDLNMOFOIA = "Assets/ArtsResource/Scene/InteractItem/InteractiveRTQuad.prefab";
		IOHMDMBOPBK = new GANAONELBLF();
	}
}
