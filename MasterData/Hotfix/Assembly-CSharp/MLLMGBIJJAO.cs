using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class MLLMGBIJJAO : EFIBDAMDOMA
{
	[CompilerGenerated]
	private sealed class ONANOBBAHEL
	{
		public MLLMGBIJJAO _003C_003E4__this;

		public Action callBack;

		internal void GJIAEJPJLBE()
		{
			_003C_003E4__this.LMKCMMHGJKI.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.JGPIHDGPKAB();
			callBack?.Invoke();
		}

		public ONANOBBAHEL()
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

	private bool ODBLFCMLKNJ;

	[CompilerGenerated]
	private GameObject NONKAFAHALM__BackingField;

	private bool HNICIJAHJFG;

	[CompilerGenerated]
	private GameObject IGJBMKOFPPM__BackingField;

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

	private GameObject DDBFPJHKPDH
	{
		[CompilerGenerated]
		get
		{
			return IGJBMKOFPPM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IGJBMKOFPPM__BackingField = value;
		}
	}

	public override void DJKFBOHJDBP(GameObject BPNAMLNEDMJ)
	{
		DDBFPJHKPDH = BPNAMLNEDMJ;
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

	private void HELJPEICCAI()
	{
		if (DDBFPJHKPDH != null)
		{
			if (HNICIJAHJFG)
			{
				UnityEngine.Object.Destroy(DDBFPJHKPDH);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DDBFPJHKPDH);
			}
			DDBFPJHKPDH = null;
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
			HELJPEICCAI();
			return;
		}
		if (DDBFPJHKPDH == null)
		{
			DDBFPJHKPDH = Singleton<JIHMNDGPNMF>.Instance.DEBLBKMAFNE(JKFOMDOOEEJ.OEGPPIBHOMI.BMLFBMPPLNF);
			HNICIJAHJFG = false;
			if (DDBFPJHKPDH == null)
			{
				Debug.LogError($"id = {JKFOMDOOEEJ.OEGPPIBHOMI.ONFNKGIOIAH}的家居的遮蔽物未找到，使用默认遮蔽物");
				DDBFPJHKPDH = new GameObject("NullActivatedCover");
				HNICIJAHJFG = true;
			}
			DDBFPJHKPDH.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
			DDBFPJHKPDH.SetActive(value: true);
		}
		else
		{
			DDBFPJHKPDH.SetActive(value: true);
		}
		JGPIHDGPKAB();
	}

	public override GameObject EPDPNMADJHD()
	{
		return DDBFPJHKPDH;
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		JGPIHDGPKAB();
		HELJPEICCAI();
	}

	public MLLMGBIJJAO(KOALNCOOKKG ELMFNGIGAFA)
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

	public override void LMLELCEIMCF(Action LBMGENDDBAI)
	{
		ONANOBBAHEL CS_0024_003C_003E8__locals7 = new ONANOBBAHEL();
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
}
