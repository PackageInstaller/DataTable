using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal class OIICDMLNADP
{
	private class LKCHJPPAKMO
	{
		public ACBGLJFICDH IPGDKGJKDNO;

		public float AIJFCOCOIDE;

		public LKCHJPPAKMO(ACBGLJFICDH IPGDKGJKDNO, float AIJFCOCOIDE)
		{
			this.IPGDKGJKDNO = IPGDKGJKDNO;
			this.AIJFCOCOIDE = AIJFCOCOIDE;
		}
	}

	[CompilerGenerated]
	private sealed class BLEMGOONCDK
	{
		public float sum;

		public BLEMGOONCDK()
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

		internal void DJJDLBOIGNC(LKCHJPPAKMO item)
		{
			sum += item.AIJFCOCOIDE;
		}
	}

	[CompilerGenerated]
	private string JHHEMJFIEMP__BackingField;

	[CompilerGenerated]
	private PIMHHLPOMLJ IPBCDEJHAFH__BackingField;

	private Stack<PIMHHLPOMLJ> KAKKOAGNGPK = new Stack<PIMHHLPOMLJ>();

	private List<LKCHJPPAKMO> EKFEBCPHPBD = new List<LKCHJPPAKMO>();

	internal string MJLOJFKOEED
	{
		[CompilerGenerated]
		get
		{
			return JHHEMJFIEMP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHHEMJFIEMP__BackingField = value;
		}
	}

	internal PIMHHLPOMLJ KCOPAIOAEKE
	{
		[CompilerGenerated]
		get
		{
			return IPBCDEJHAFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IPBCDEJHAFH__BackingField = value;
		}
	}

	internal Stack<PIMHHLPOMLJ> PIDMJNOFNPE => KAKKOAGNGPK;

	internal bool FMOMKOFFIJG
	{
		get
		{
			if (string.IsNullOrEmpty(MJLOJFKOEED))
			{
				return KCOPAIOAEKE != null;
			}
			return true;
		}
	}

	internal void OAJEJHKOKOE(string KOOIMILBHOL)
	{
		MJLOJFKOEED = KOOIMILBHOL;
	}

	internal void FLJLIHBHOKD(string NKBLLIDEIHL, PIMHHLPOMLJ HABKPEAMONA)
	{
		MJLOJFKOEED = NKBLLIDEIHL;
		KAKKOAGNGPK.Push(HABKPEAMONA);
	}

	internal ACBGLJFICDH PEACMOGDBIA()
	{
		BLEMGOONCDK CS_0024_003C_003E8__locals4 = new BLEMGOONCDK();
		CS_0024_003C_003E8__locals4.sum = 0f;
		EKFEBCPHPBD.ForEach((LKCHJPPAKMO item) =>
		{
			CS_0024_003C_003E8__locals4.sum += item.AIJFCOCOIDE;
		});
		if (CS_0024_003C_003E8__locals4.sum <= 0f)
		{
			return null;
		}
		float num = Random.Range(0f, CS_0024_003C_003E8__locals4.sum);
		foreach (LKCHJPPAKMO item in EKFEBCPHPBD)
		{
			num -= item.AIJFCOCOIDE;
			if (num <= 0f)
			{
				return item.IPGDKGJKDNO;
			}
		}
		return null;
	}

	internal void LKOGPLIGCOC()
	{
		if (KAKKOAGNGPK.Count > 0)
		{
			KCOPAIOAEKE = KAKKOAGNGPK.Pop();
		}
		else
		{
			Debug.LogErrorFormat("Failed to terminate the subroutine.Please call the subroutine with 'JumpSubRoutine'.");
		}
	}

	internal void NIJCKENBIHJ()
	{
		IACOCDIDOEE();
		KAKKOAGNGPK.Clear();
	}

	internal void BONEMODLPCN(ACBGLJFICDH IPGDKGJKDNO, float AIJFCOCOIDE)
	{
		EKFEBCPHPBD.Add(new LKCHJPPAKMO(IPGDKGJKDNO, AIJFCOCOIDE));
	}

	internal void IACOCDIDOEE()
	{
		MJLOJFKOEED = "";
		KCOPAIOAEKE = null;
		EKFEBCPHPBD.Clear();
	}
}
