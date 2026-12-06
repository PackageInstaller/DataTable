using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public abstract class JAELBEEIKCK : PEMCNICCLIB, JDLFPCJFJHK
{
	[CompilerGenerated]
	private uint BAMKJDLCHGG__BackingField;

	protected FDAPNGJEHHM OBKFIFDAHNF;

	[CompilerGenerated]
	private bool PFGJFAMGNLL__BackingField;

	private Tween FJICICOKNOB;

	private float GIELOIHJKDA;

	private List<Renderer> CPHBMDJAOKG;

	private static int DNNLCHEACDB = Shader.PropertyToID("_MainColor");

	private bool CAABOMHJPIP;

	protected static float BMLEOCBOKEO = 60f;

	protected static int[] JCAJECOFOGL = new int[6] { 0, 60, 120, 180, 240, 300 };

	public virtual int OBELIANFOBH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected virtual uint HPABHDCNFIK
	{
		[CompilerGenerated]
		get
		{
			return BAMKJDLCHGG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BAMKJDLCHGG__BackingField = value;
		}
	}

	public virtual bool JHPBPHNNDNB
	{
		[CompilerGenerated]
		get
		{
			return PFGJFAMGNLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFGJFAMGNLL__BackingField = value;
		}
	}

	public virtual void NALMLFBHNBK()
	{
		IKOCJELAKBJ(BPMOBJDJGOM: false);
		Singleton<LBGHPDPDKBJ>.Instance.NALMLFBHNBK(OBKFIFDAHNF);
		OBKFIFDAHNF = null;
		CAABOMHJPIP = false;
	}

	public void MMEIPDNHDAF(Vector3 BNBCMADCNKI, Vector3 AFEANGCIHIP)
	{
		GameObject gameObject = OBKFIFDAHNF.EOKHAKCMEHF();
		if (!(null == gameObject))
		{
			Vector3 vector = AFEANGCIHIP - BNBCMADCNKI;
			float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			gameObject.transform.rotation = Quaternion.Euler(0f, BMLEOCBOKEO + num, 0f);
		}
	}

	public virtual void BGELNDOENPH(int CJNEODFGAGP)
	{
		OBKFIFDAHNF?.BGELNDOENPH(CJNEODFGAGP);
	}

	private void NPFGHIPIOCD()
	{
		BKPGDBNENCL();
		Singleton<LBGHPDPDKBJ>.Instance.NALMLFBHNBK(OBKFIFDAHNF);
		OBKFIFDAHNF = null;
		CPHBMDJAOKG = null;
		CAABOMHJPIP = false;
	}

	protected void IIFAILLHBLD(GameObject GPMKCBPOMFJ)
	{
		NPFGHIPIOCD();
		if (OBKFIFDAHNF == null)
		{
			OBKFIFDAHNF = Singleton<LBGHPDPDKBJ>.Instance.KIOMHMGBHLJ(HPABHDCNFIK);
		}
		OBKFIFDAHNF?.NPKGGGHLCMF(GPMKCBPOMFJ);
		IKOCJELAKBJ(CAABOMHJPIP, GJNONNLBMBE: true);
	}

	private void BKPGDBNENCL()
	{
		if (FJICICOKNOB != null)
		{
			FJICICOKNOB.Kill();
			FJICICOKNOB = null;
		}
		if (CPHBMDJAOKG == null)
		{
			return;
		}
		foreach (Renderer item in CPHBMDJAOKG)
		{
			if (item != null)
			{
				DGGKOILCEBJ(1f, item);
			}
		}
	}

	[CompilerGenerated]
	private void GLEJIBHOMAK(float IMBDBDFDNLH)
	{
		GIELOIHJKDA = IMBDBDFDNLH;
		foreach (Renderer item in CPHBMDJAOKG)
		{
			DGGKOILCEBJ(IMBDBDFDNLH, item);
		}
	}

	public virtual void HFOJEAFIHIG(Action MPKADOCJKHE = null)
	{
		OBKFIFDAHNF?.HFOJEAFIHIG(MPKADOCJKHE);
	}

	public virtual void NPKGGGHLCMF(GameObject GPMKCBPOMFJ, bool NMBFAHLNFFF, object BLBAOLKJKLI = null)
	{
		JHPBPHNNDNB = NMBFAHLNFFF;
		IIFAILLHBLD(GPMKCBPOMFJ);
	}

	public virtual void OJLOMBLMFDA(int CJNEODFGAGP)
	{
		OBKFIFDAHNF?.OJLOMBLMFDA(CJNEODFGAGP);
	}

	protected JAELBEEIKCK()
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

	public virtual void GCOIBHGFMOC()
	{
		NPFGHIPIOCD();
	}

	public void EDGGOOJDABA(uint MAFGBGEHLBJ)
	{
		GameObject gameObject = OBKFIFDAHNF.EOKHAKCMEHF();
		if (!(null == gameObject) && MAFGBGEHLBJ < JCAJECOFOGL.Length)
		{
			Quaternion localRotation = Quaternion.Euler(0f, (float)JCAJECOFOGL[MAFGBGEHLBJ] + BMLEOCBOKEO, 0f);
			gameObject.transform.localRotation = localRotation;
		}
	}

	private void DGGKOILCEBJ(float NCAKKBGLALN, Renderer PIKMELFJMGI)
	{
		if (!(PIKMELFJMGI == null) && !(PIKMELFJMGI.material == null) && PIKMELFJMGI.material.HasProperty(DNNLCHEACDB))
		{
			Color color = PIKMELFJMGI.material.GetColor(DNNLCHEACDB);
			color.a = Mathf.Clamp01(NCAKKBGLALN);
			PIKMELFJMGI.material.SetColor(DNNLCHEACDB, color);
		}
	}

	public void IKOCJELAKBJ(bool BPMOBJDJGOM, bool GJNONNLBMBE = false)
	{
		if (!GJNONNLBMBE && CAABOMHJPIP == BPMOBJDJGOM)
		{
			return;
		}
		CAABOMHJPIP = BPMOBJDJGOM;
		BKPGDBNENCL();
		if (OBKFIFDAHNF == null || OBKFIFDAHNF.DGLGJGNBKKD == null)
		{
			return;
		}
		if (CPHBMDJAOKG == null)
		{
			if (!BPMOBJDJGOM)
			{
				return;
			}
			CPHBMDJAOKG = new List<Renderer>(5);
			OBKFIFDAHNF.DGLGJGNBKKD.GetComponentsInChildren(includeInactive: true, CPHBMDJAOKG);
		}
		if (!BPMOBJDJGOM)
		{
			return;
		}
		GIELOIHJKDA = 1f;
		FJICICOKNOB = DOTween.To((float IMBDBDFDNLH) =>
		{
			GIELOIHJKDA = IMBDBDFDNLH;
			foreach (Renderer item in CPHBMDJAOKG)
			{
				DGGKOILCEBJ(IMBDBDFDNLH, item);
			}
		}, 1f, 0f, 2f).SetLoops(-1, LoopType.Yoyo);
	}

	public uint PJDHOFMHCJM()
	{
		return HPABHDCNFIK;
	}
}
