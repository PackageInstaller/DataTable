using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class JOKKDMPEIPJ : EFIBDAMDOMA
{
	[CompilerGenerated]
	private sealed class KLNCJEHJFHJ
	{
		public JOKKDMPEIPJ _003C_003E4__this;

		public Action callBack;

		internal void GJIAEJPJLBE()
		{
			_003C_003E4__this.AKKGFKNNLDF();
			callBack?.Invoke();
		}

		public KLNCJEHJFHJ()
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

	[CompilerGenerated]
	private GameObject FHJMOOHKHNA__BackingField;

	private bool JNLJODMJKAN;

	private bool JMGCBCOJHDL;

	public GameObject CAMOIICIFDP
	{
		[CompilerGenerated]
		get
		{
			return FHJMOOHKHNA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FHJMOOHKHNA__BackingField = value;
		}
	}

	public JOKKDMPEIPJ(KOALNCOOKKG ELMFNGIGAFA)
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

	public override void MHEEICBDOEE()
	{
		if (CAMOIICIFDP != null)
		{
			if (JNLJODMJKAN)
			{
				UnityEngine.Object.Destroy(CAMOIICIFDP);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CAMOIICIFDP);
			}
			CAMOIICIFDP = null;
		}
	}

	private void AKKGFKNNLDF()
	{
		if (CAMOIICIFDP == null)
		{
			if (!JKFOMDOOEEJ.EHBHHAJMBNL)
			{
				CAMOIICIFDP = new GameObject("NullLockObj");
				JNLJODMJKAN = true;
			}
			else
			{
				string lLKBANHJNDK = JKFOMDOOEEJ.OEGPPIBHOMI.KBBFODEPNLK;
				if (Singleton<JIHMNDGPNMF>.Instance.EDNBIPHLBFA(lLKBANHJNDK, JNFINIOCLBP: true))
				{
					if (JMGCBCOJHDL)
					{
						return;
					}
					JMGCBCOJHDL = true;
					Singleton<JIHMNDGPNMF>.Instance.KDAFEIGIOKJ(lLKBANHJNDK, JNFINIOCLBP: true, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
					{
						JMGCBCOJHDL = false;
						if (JKFOMDOOEEJ.GBNCDMBLKMC() == null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
						}
						else if (CAMOIICIFDP != null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
						}
						else
						{
							CAMOIICIFDP = BPHHALPPCME as GameObject;
							JNLJODMJKAN = false;
							if (CAMOIICIFDP == null)
							{
								JNLJODMJKAN = true;
								CAMOIICIFDP = new GameObject("NullLockObj");
							}
							CAMOIICIFDP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
							CAMOIICIFDP.SetActive(value: true);
						}
					});
				}
				else
				{
					CAMOIICIFDP = new GameObject("NullLockObj");
					JNLJODMJKAN = true;
					CAMOIICIFDP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
				}
			}
		}
		if (CAMOIICIFDP != null)
		{
			CAMOIICIFDP.SetActive(value: true);
		}
	}

	public override void OFIBOPNLAJI()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[CompilerGenerated]
	private void NCHMIFIFGCL(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		JMGCBCOJHDL = false;
		if (JKFOMDOOEEJ.GBNCDMBLKMC() == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			return;
		}
		if (CAMOIICIFDP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			return;
		}
		CAMOIICIFDP = BPHHALPPCME as GameObject;
		JNLJODMJKAN = false;
		if (CAMOIICIFDP == null)
		{
			JNLJODMJKAN = true;
			CAMOIICIFDP = new GameObject("NullLockObj");
		}
		CAMOIICIFDP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
		CAMOIICIFDP.SetActive(value: true);
	}

	public override void JFPJEABMNDP()
	{
		if (!DDFOJMHHHLA)
		{
			JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
		AKKGFKNNLDF();
	}

	public override void LMLELCEIMCF(Action LBMGENDDBAI)
	{
		KLNCJEHJFHJ CS_0024_003C_003E8__locals5 = new KLNCJEHJFHJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callBack = LBMGENDDBAI;
		FurnitureEffectController furnitureEffectController = MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC());
		if (furnitureEffectController == null)
		{
			CS_0024_003C_003E8__locals5.callBack?.Invoke();
			return;
		}
		furnitureEffectController.NFHMBEGNHLH();
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
		furnitureEffectController.CJPJABJNIAP(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.AKKGFKNNLDF();
			CS_0024_003C_003E8__locals5.callBack?.Invoke();
		});
	}

	public override void NFHMBEGNHLH()
	{
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid branch target*/;
	}
}
