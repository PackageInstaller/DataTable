using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class CIMFEGCMEIB : KODADNOCELN
{
	[CompilerGenerated]
	private sealed class POHOPELFAEE
	{
		public uint interType;

		public POHOPELFAEE()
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

		internal void INKLAJFOOJN()
		{
			IOKLAPKIICI.PJGMCHGLMAD(LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(interType));
		}
	}

	[CompilerGenerated]
	private void IPDDJMFEJMG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		RepeatedField<uint> repeatedField = BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE);
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (KODADNOCELN.DDJOICBAOMO(repeatedField[i]))
			{
				list.Add(repeatedField[i]);
			}
		}
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		List<JJMMCMGCCEC> list2 = new List<JJMMCMGCCEC>();
		for (int j = 0; j < list.Count; j++)
		{
			POHOPELFAEE CS_0024_003C_003E8__locals5 = new POHOPELFAEE();
			CS_0024_003C_003E8__locals5.interType = list.get_Item(j);
			if (CS_0024_003C_003E8__locals5.interType == 911)
			{
				list2.Add(new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, CS_0024_003C_003E8__locals5.interType));
			}
			else
			{
				list2.Add(new JJMMCMGCCEC(this, () =>
				{
					IOKLAPKIICI.PJGMCHGLMAD(LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(CS_0024_003C_003E8__locals5.interType));
				}, CS_0024_003C_003E8__locals5.interType));
			}
		}
		return list2;
	}

	public CIMFEGCMEIB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
