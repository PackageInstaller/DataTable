using System.Runtime.CompilerServices;
using UnityEngine;

public class HKGFIKHPODN : JAELBEEIKCK
{
	[CompilerGenerated]
	private uint BAMKJDLCHGG__BackingField;

	private GameObject MDDBJFCKMHA;

	public override int OBELIANFOBH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override uint HPABHDCNFIK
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

	public HKGFIKHPODN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC4*/;
	}

	public void MMEIPDNHDAF(Vector3 BNBCMADCNKI)
	{
		if (!(MDDBJFCKMHA == null))
		{
			MMEIPDNHDAF(BNBCMADCNKI, MDDBJFCKMHA.transform.position);
		}
	}

	public override void NPKGGGHLCMF(GameObject GPMKCBPOMFJ, bool NMBFAHLNFFF, object BLBAOLKJKLI = null)
	{
		if (BLBAOLKJKLI != null)
		{
			uint num = BLBAOLKJKLI.OEBLPCEKBCC(0u);
			if (num != 0)
			{
				HPABHDCNFIK = num;
			}
			else
			{
				HPABHDCNFIK = 9008u;
			}
		}
		else
		{
			HPABHDCNFIK = 9008u;
		}
		base.NPKGGGHLCMF(GPMKCBPOMFJ, NMBFAHLNFFF, BLBAOLKJKLI);
		MDDBJFCKMHA = GPMKCBPOMFJ;
		EOIOJENFEPA();
	}

	private void EOIOJENFEPA()
	{
		GameObject gameObject = OBKFIFDAHNF.EOKHAKCMEHF();
		if (!(null == gameObject))
		{
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.rotation = Quaternion.Euler(0f, JAELBEEIKCK.BMLEOCBOKEO, 0f);
		}
	}
}
