using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class EEMAKNILKMD : EFIBDAMDOMA
{
	[CompilerGenerated]
	private sealed class MNELJLCFFAL
	{
		public Action callBack;

		public MNELJLCFFAL()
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

		internal void GJIAEJPJLBE()
		{
			callBack?.Invoke();
		}
	}

	private bool ODBLFCMLKNJ;

	[CompilerGenerated]
	private GameObject NONKAFAHALM__BackingField;

	private GameObject LMKCMMHGJKI
	{
		[CompilerGenerated]
		get
		{
			return NONKAFAHALM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NONKAFAHALM__BackingField = value;
		}
	}

	public override void OFIBOPNLAJI()
	{
		GKOLJHJMIJP();
		base.OFIBOPNLAJI();
	}

	private void JGPIHDGPKAB()
	{
		if (LMKCMMHGJKI != null)
		{
			if (ODBLFCMLKNJ)
			{
				UnityEngine.Object.Destroy(LMKCMMHGJKI);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LMKCMMHGJKI);
			}
			LMKCMMHGJKI = null;
		}
	}

	private void GKOLJHJMIJP()
	{
		if (LMKCMMHGJKI == null)
		{
			LMKCMMHGJKI = Singleton<JIHMNDGPNMF>.Instance.DEBLBKMAFNE(JKFOMDOOEEJ.OEGPPIBHOMI.BMLFBMPPLNF);
			ODBLFCMLKNJ = false;
			if (LMKCMMHGJKI == null)
			{
				Debug.LogError($"id = {JKFOMDOOEEJ.OEGPPIBHOMI.ONFNKGIOIAH}的家居的遮蔽物未找到，使用默认遮蔽物");
				LMKCMMHGJKI = new GameObject("NullCover");
				ODBLFCMLKNJ = true;
			}
			LMKCMMHGJKI.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
			LMKCMMHGJKI.SetActive(value: true);
		}
		else
		{
			LMKCMMHGJKI.SetActive(value: true);
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		JGPIHDGPKAB();
	}

	public override void LMLELCEIMCF(Action LBMGENDDBAI)
	{
		MNELJLCFFAL CS_0024_003C_003E8__locals3 = new MNELJLCFFAL();
		CS_0024_003C_003E8__locals3.callBack = LBMGENDDBAI;
		if (JKFOMDOOEEJ.GBNCDMBLKMC() == null || MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC()) == null)
		{
			CS_0024_003C_003E8__locals3.callBack?.Invoke();
			return;
		}
		MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC()).NFHMBEGNHLH();
		GKOLJHJMIJP();
		MKLADOJOHCP(LMKCMMHGJKI).CJPJABJNIAP(() =>
		{
			CS_0024_003C_003E8__locals3.callBack?.Invoke();
		});
	}

	public EEMAKNILKMD(KOALNCOOKKG ELMFNGIGAFA)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void JFPJEABMNDP()
	{
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
		if (DDFOJMHHHLA)
		{
			GKOLJHJMIJP();
		}
		else
		{
			JGPIHDGPKAB();
		}
	}

	public override void NFHMBEGNHLH()
	{
		if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(JKFOMDOOEEJ.OEGPPIBHOMI.HGDCIDANMCL))
		{
			JGPIHDGPKAB();
		}
		base.NFHMBEGNHLH();
	}
}
