using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CDBCOHAPHGN : EFIBDAMDOMA
{
	[CompilerGenerated]
	private sealed class IBJOOMNPPFO
	{
		public CDBCOHAPHGN _003C_003E4__this;

		public Action callBack;

		internal void GJIAEJPJLBE()
		{
			_003C_003E4__this.CNDNDOCJHLM();
			_003C_003E4__this.AKKGFKNNLDF();
			callBack?.Invoke();
		}

		public IBJOOMNPPFO()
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
	private GameObject JOIPIGOIAGB__BackingField;

	private bool ODBNBNJCPKF;

	private bool JMGCBCOJHDL;

	[CompilerGenerated]
	private GameObject FHJMOOHKHNA__BackingField;

	private bool JNLJODMJKAN;

	private bool KONHLPKHNNP;

	public GameObject NOKCDDLBHOP
	{
		[CompilerGenerated]
		get
		{
			return JOIPIGOIAGB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOIPIGOIAGB__BackingField = value;
		}
	}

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

	public override void JFPJEABMNDP()
	{
		JKFOMDOOEEJ.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!DDFOJMHHHLA)
		{
			if (NOKCDDLBHOP == null)
			{
				string lLKBANHJNDK = JKFOMDOOEEJ.OEGPPIBHOMI.KBBFODEPNLK;
				if (Singleton<JIHMNDGPNMF>.Instance.EDNBIPHLBFA(lLKBANHJNDK, JNFINIOCLBP: false))
				{
					if (JMGCBCOJHDL)
					{
						return;
					}
					JMGCBCOJHDL = true;
					Singleton<JIHMNDGPNMF>.Instance.KDAFEIGIOKJ(lLKBANHJNDK, JNFINIOCLBP: false, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
					{
						JMGCBCOJHDL = false;
						if (JKFOMDOOEEJ.GBNCDMBLKMC() == null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
						}
						else if (NOKCDDLBHOP != null)
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
						}
						else
						{
							NOKCDDLBHOP = BPHHALPPCME as GameObject;
							ODBNBNJCPKF = false;
							if (NOKCDDLBHOP == null)
							{
								ODBNBNJCPKF = true;
								NOKCDDLBHOP = new GameObject("NullLockObj");
							}
							NOKCDDLBHOP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
							NOKCDDLBHOP.SetActive(value: true);
						}
					});
				}
				else
				{
					NOKCDDLBHOP = new GameObject("NullLockObj");
					ODBNBNJCPKF = true;
					NOKCDDLBHOP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
				}
			}
			if (NOKCDDLBHOP != null)
			{
				NOKCDDLBHOP.SetActive(value: true);
			}
			if (!(CAMOIICIFDP == null))
			{
				if (ODBNBNJCPKF)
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
		else
		{
			AKKGFKNNLDF();
			CNDNDOCJHLM();
		}
	}

	public CDBCOHAPHGN(KOALNCOOKKG ELMFNGIGAFA)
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

	[CompilerGenerated]
	private void KMFDDPFDKDG(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		KONHLPKHNNP = false;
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
			CAMOIICIFDP = new GameObject("NullLockObj");
			JNLJODMJKAN = true;
		}
		CAMOIICIFDP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
		CAMOIICIFDP.SetActive(value: true);
	}

	public override void LMLELCEIMCF(Action LBMGENDDBAI)
	{
		IBJOOMNPPFO CS_0024_003C_003E8__locals6 = new IBJOOMNPPFO();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callBack = LBMGENDDBAI;
		NOKCDDLBHOP.KJKHOEOBEPE(JLDANEKNAAH: false);
		FurnitureEffectController furnitureEffectController = MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC());
		if (furnitureEffectController == null)
		{
			CS_0024_003C_003E8__locals6.callBack?.Invoke();
			return;
		}
		furnitureEffectController.NFHMBEGNHLH();
		furnitureEffectController.OPFJHEEBKNN(() =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.CNDNDOCJHLM();
			CS_0024_003C_003E8__locals6._003C_003E4__this.AKKGFKNNLDF();
			CS_0024_003C_003E8__locals6.callBack?.Invoke();
		});
	}

	private void AKKGFKNNLDF()
	{
		if (JKFOMDOOEEJ.OEGPPIBHOMI == null)
		{
			return;
		}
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
					if (KONHLPKHNNP)
					{
						return;
					}
					KONHLPKHNNP = true;
					Singleton<JIHMNDGPNMF>.Instance.KDAFEIGIOKJ(lLKBANHJNDK, JNFINIOCLBP: true, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
					{
						KONHLPKHNNP = false;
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
								CAMOIICIFDP = new GameObject("NullLockObj");
								JNLJODMJKAN = true;
							}
							CAMOIICIFDP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
							CAMOIICIFDP.SetActive(value: true);
						}
					});
				}
				else if (JKFOMDOOEEJ.GBNCDMBLKMC() != null)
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

	private void CNDNDOCJHLM()
	{
		if (!(NOKCDDLBHOP == null))
		{
			if (ODBNBNJCPKF)
			{
				UnityEngine.Object.Destroy(NOKCDDLBHOP);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NOKCDDLBHOP);
			}
			NOKCDDLBHOP = null;
		}
	}

	[CompilerGenerated]
	private void FMMFLNAHPMH(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		JMGCBCOJHDL = false;
		if (JKFOMDOOEEJ.GBNCDMBLKMC() == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			return;
		}
		if (NOKCDDLBHOP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BPHHALPPCME as GameObject);
			return;
		}
		NOKCDDLBHOP = BPHHALPPCME as GameObject;
		ODBNBNJCPKF = false;
		if (NOKCDDLBHOP == null)
		{
			ODBNBNJCPKF = true;
			NOKCDDLBHOP = new GameObject("NullLockObj");
		}
		NOKCDDLBHOP.transform.SetParent(JKFOMDOOEEJ.GBNCDMBLKMC().transform, worldPositionStays: false);
		NOKCDDLBHOP.SetActive(value: true);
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
		CNDNDOCJHLM();
	}
}
