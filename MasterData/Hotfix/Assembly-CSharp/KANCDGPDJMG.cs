using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public abstract class KANCDGPDJMG
{
	private static readonly int JNAKJGPPEMJ = Animator.StringToHash("Occupy");

	private static readonly int NPEBCGMOLHB = Animator.StringToHash("Support");

	public NJJIFINPNME HPJOBPOEPMB;

	private Action<KANCDGPDJMG> DIKAJLMNINI;

	private bool JALMPGGPHBL;

	private bool JGOFOKFGDKI;

	protected POCDCOEICMC CKPOPOIIEDM;

	protected POCDCOEICMC HHMNIMGPLBO;

	[CompilerGenerated]
	private FNMJHICJPND JLPNGEPNDHN__BackingField;

	public uint MAPBNAFHLBB => HPJOBPOEPMB.OMLLHNECHED;

	public uint MDBGKGEPCJF => HPJOBPOEPMB.IHAAMANEKNM;

	public FNMJHICJPND DCAKPEBFNCN
	{
		[CompilerGenerated]
		get
		{
			return JLPNGEPNDHN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JLPNGEPNDHN__BackingField = value;
		}
	}

	public void GIINELPOPIP(bool BFKCHKNMDLJ)
	{
		JALMPGGPHBL = BFKCHKNMDLJ;
		BJNGAECLHGD();
	}

	public void PNBKBKFMIFC(GFButton BHMBNPHKLKN)
	{
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject BPHHALPPCME) =>
		{
			DIKAJLMNINI?.Invoke(this);
		};
	}

	public abstract Vector3 PAIHHHELGBN();

	public unsafe virtual void OPNOACNKPJL(Action NBMEINEPCOJ)
	{
		//IL_0006: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0005: Stack underflow*/ = /*Error near IL_0005: Stack underflow*/;
		if ((int)/*Error near IL_0008: Stack underflow*/ <= (int)checked((short)/*Error near IL_0006: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Read out of bounds.*/;
	}

	public void PKBKGFGNFBL(NJJIFINPNME HPJOBPOEPMB)
	{
		this.HPJOBPOEPMB = HPJOBPOEPMB;
		IDPFIANKMHE();
		HLAGFBCMFPI()?.Rebind();
		LFKEJNDEGJI();
		BFGDLCJNHGK();
	}

	protected KANCDGPDJMG()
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

	public abstract Transform IGPGPFPFPKL();

	public void BFGDLCJNHGK()
	{
		if (HPJOBPOEPMB.HONJDIBGDND)
		{
			JNGBDPHLNGL(HPJOBPOEPMB.LCCDCPHHLHO);
		}
		else
		{
			JNGBDPHLNGL(0u);
		}
		CEONCCKIOJI(HPJOBPOEPMB.JCMDCMCCMAA);
		OENMAPJKBGI(HPJOBPOEPMB.HJKDIBKNOJJ());
		CBDPFJIMDKH();
	}

	private void BJNGAECLHGD()
	{
		ACKIPDKCAHD().KJKHOEOBEPE(!JGOFOKFGDKI && JALMPGGPHBL);
	}

	private void CEONCCKIOJI(POCDCOEICMC KEMOACLHFLA)
	{
		HHMNIMGPLBO = KEMOACLHFLA;
		Animator animator = HLAGFBCMFPI();
		if (animator != null && animator.GetInteger(JNAKJGPPEMJ) != (int)KEMOACLHFLA)
		{
			animator.SetInteger(JNAKJGPPEMJ, (int)KEMOACLHFLA);
		}
		GBCCJCKIGJA();
	}

	public abstract Transform ACKIPDKCAHD();

	public void ODEIELAJFBJ()
	{
		Animator animator = HLAGFBCMFPI();
		if (animator != null)
		{
			animator.SetTrigger(NPEBCGMOLHB);
		}
	}

	public abstract Animator HLAGFBCMFPI();

	protected abstract void JNGBDPHLNGL(uint OCNKHHCDION);

	public abstract Transform BPKCEIPEFNJ();

	private void OENMAPJKBGI(POCDCOEICMC BCGFOLGKPMA)
	{
		if (CKPOPOIIEDM != BCGFOLGKPMA)
		{
			CKPOPOIIEDM = BCGFOLGKPMA;
			GBCCJCKIGJA();
		}
	}

	public Vector3 LNCCMOBJHJA()
	{
		return IGPGPFPFPKL().localPosition;
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	public abstract Vector3 PGCGKKDPFNN();

	public void IDPFIANKMHE()
	{
		ACKIPDKCAHD().KJKHOEOBEPE(JLDANEKNAAH: false);
		BPKCEIPEFNJ().KJKHOEOBEPE(JLDANEKNAAH: false);
		HEEBHBNODEO().KJKHOEOBEPE(JLDANEKNAAH: false);
		EPEOHBJJJNA().KJKHOEOBEPE(JLDANEKNAAH: false);
		JALMPGGPHBL = false;
		JGOFOKFGDKI = false;
	}

	public void LPGHBBNLIFA(RectTransform PNDPKNIFCJM, ODOGLAAOEFG GGNHPHKCHKM)
	{
		Transform transform = IGPGPFPFPKL();
		if (transform != null)
		{
			transform.gameObject.name = $"Point_{GGNHPHKCHKM.NDOJOCLFNJM}";
			if (GGNHPHKCHKM.MGIPHCKGNJM.Count >= 2)
			{
				Rect rect = PNDPKNIFCJM.rect;
				float width = rect.width;
				float height = rect.height;
				float num = (0f - width) / 2f;
				float num2 = height / 2f;
				float num3 = GGNHPHKCHKM.MGIPHCKGNJM[0] * LKPKEOCIFAI.KBFJJEPNPOD.OOLODIOKKKN;
				float num4 = GGNHPHKCHKM.MGIPHCKGNJM[1] * LKPKEOCIFAI.KBFJJEPNPOD.OOLODIOKKKN;
				float x = num + num3;
				float y = num2 - num4;
				IGPGPFPFPKL().transform.localPosition = new Vector3(x, y, 0f);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
	}

	protected virtual void CBDPFJIMDKH()
	{
	}

	protected abstract void GBCCJCKIGJA();

	public bool LPIDGEOEOGD()
	{
		return JALMPGGPHBL;
	}

	public void HBJDEBALEBP(Action<KANCDGPDJMG> DALNIJFAHFB)
	{
		DIKAJLMNINI = DALNIJFAHFB;
	}

	public unsafe virtual void PJMADMIJDJL(Action NBMEINEPCOJ)
	{
		//IL_0006: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0005: Stack underflow*/ = /*Error near IL_0005: Stack underflow*/;
		if ((int)/*Error near IL_0008: Stack underflow*/ <= (int)checked((short)/*Error near IL_0006: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Read out of bounds.*/;
	}

	protected virtual void LFKEJNDEGJI()
	{
	}

	public abstract Transform EPEOHBJJJNA();

	public void OCJHPGDFPFE(bool BBIDFCCAKMM)
	{
		JGOFOKFGDKI = BBIDFCCAKMM;
		BJNGAECLHGD();
	}

	[CompilerGenerated]
	private void HLIDBFIOBMF(GameObject BPHHALPPCME)
	{
		DIKAJLMNINI?.Invoke(this);
	}

	public abstract Transform HEEBHBNODEO();

	public void GGCNOLNBBEE(FNMJHICJPND EONODGEBCKA)
	{
		DCAKPEBFNCN = EONODGEBCKA;
	}

	public abstract Vector3 EEKCMCJPGJK();

	public abstract void GIMDGOFHIDO(Action NBMEINEPCOJ = null);
}
