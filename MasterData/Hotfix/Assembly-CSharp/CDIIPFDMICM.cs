using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CDIIPFDMICM : EFIBDAMDOMA
{
	[CompilerGenerated]
	private sealed class ECFPDINCCMG
	{
		public CDIIPFDMICM _003C_003E4__this;

		public Action callBack;

		public ECFPDINCCMG()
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
			_003C_003E4__this.LMKCMMHGJKI.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.JGPIHDGPKAB();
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

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		JGPIHDGPKAB();
	}

	public override void LMLELCEIMCF(Action LBMGENDDBAI)
	{
		ECFPDINCCMG CS_0024_003C_003E8__locals7 = new ECFPDINCCMG();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.callBack = LBMGENDDBAI;
		FurnitureEffectController furnitureEffectController = MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC());
		if (furnitureEffectController == null)
		{
			CS_0024_003C_003E8__locals7.callBack?.Invoke();
			return;
		}
		furnitureEffectController.NFHMBEGNHLH();
		if (MKLADOJOHCP(LMKCMMHGJKI) == null)
		{
			CS_0024_003C_003E8__locals7.callBack?.Invoke();
			return;
		}
		MKLADOJOHCP(LMKCMMHGJKI).FABCPIFDHNL(() =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.LMKCMMHGJKI.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals7._003C_003E4__this.JGPIHDGPKAB();
			CS_0024_003C_003E8__locals7.callBack?.Invoke();
		});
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

	public override void JFPJEABMNDP()
	{
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!DDFOJMHHHLA)
		{
			if (LMKCMMHGJKI == null)
			{
				LMKCMMHGJKI = Singleton<JIHMNDGPNMF>.Instance.COKDLKJIIIO(JKFOMDOOEEJ.OEGPPIBHOMI.FMPNOKPOCOI);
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
		else
		{
			JGPIHDGPKAB();
		}
	}

	public CDIIPFDMICM(KOALNCOOKKG ELMFNGIGAFA)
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
}
