using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

[DefaultMember("Item")]
public class MPAAPNCJNKE : PFBMJGNNMAN
{
	private Dictionary<HCALNIFMNNG, LBEPNCHGNNL> JGAIJEIFEPJ = new Dictionary<HCALNIFMNNG, LBEPNCHGNNL>();

	private Dictionary<HCALNIFMNNG, EJPKLONJLPF> GDFPBCAIHJM = new Dictionary<HCALNIFMNNG, EJPKLONJLPF>();

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public EJPKLONJLPF JOKJKBCBJAG(HCALNIFMNNG JJHIEGJDPCP)
	{
		if (GDFPBCAIHJM.ContainsKey(JJHIEGJDPCP))
		{
			return GDFPBCAIHJM.get_Item(JJHIEGJDPCP);
		}
		return null;
	}

	private string PPCPOENPGLL(HCALNIFMNNG KAPLIPDOCOC)
	{
		return "";
	}

	public override void GHPCAEGMIMN()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000008u, CNDEPJIDGGM);
	}

	private void CNDEPJIDGGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<HCALNIFMNNG, EJPKLONJLPF> item in GDFPBCAIHJM)
		{
			(item.Value as EIKDJNAMNMH)?.ABDJHMBFMBN(NMBFAHLNFFF: true);
		}
	}

	public T HMLIFCOFDKK<T>(HCALNIFMNNG JJHIEGJDPCP) where T : EJPKLONJLPF
	{
		if (GDFPBCAIHJM.ContainsKey(JJHIEGJDPCP))
		{
			return (T)GDFPBCAIHJM.get_Item(JJHIEGJDPCP);
		}
		return null;
	}

	private void OFDGGHGPIGD()
	{
		JGAIJEIFEPJ = new Dictionary<HCALNIFMNNG, LBEPNCHGNNL>();
		foreach (HCALNIFMNNG value2 in Enum.GetValues(typeof(HCALNIFMNNG)))
		{
			LBEPNCHGNNL value = new LBEPNCHGNNL(value2 == HCALNIFMNNG.BannerPopTip || value2 == HCALNIFMNNG.DzMainTips);
			JGAIJEIFEPJ.Add(value2, value);
		}
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		base.ECEHICEBJCD(ref BLBAOLKJKLI);
		foreach (KeyValuePair<HCALNIFMNNG, EJPKLONJLPF> item in GDFPBCAIHJM)
		{
			item.Value.CPMEGFGMGON();
			(item.Value as EIKDJNAMNMH)?.ABDJHMBFMBN(NMBFAHLNFFF: false);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		foreach (KeyValuePair<HCALNIFMNNG, EJPKLONJLPF> item in GDFPBCAIHJM)
		{
			item.Value.LKOLLIOIEBI(PHLIBECGKMO);
		}
	}

	private unsafe object APCJKEDPNPP(byte[] OCHPJOOGPJG)
	{
		//Discarded unreachable code: IL_0007, IL_0018
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int try0000_dispatch = -1;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0000_dispatch)
				{
				case 24:
					/*Error: Could not find block for branch target IL_0018*/;
				default:
					if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
					if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_000f: Stack underflow*// /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0019: Stack underflow*/ >= 5)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/* /*Error near IL_001a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_001e: Unknown opcode: 0xEE*/;
				}
			}
			catch (Exception ex)
			{
				if (Unsafe.As<Exception, UIntPtr>(ref ex) < Unsafe.As<@null, UIntPtr>(ref null))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0029: Stack underflow*/ == /*Error near IL_0029: Stack underflow*/)
				{
					if (/*Error near IL_002b: Stack underflow*/ >= /*Error near IL_002b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}
				try0000_dispatch = 24;
			}
		}
	}

	private void HIFIJNBEHKH()
	{
		foreach (HCALNIFMNNG value4 in Enum.GetValues(typeof(HCALNIFMNNG)))
		{
			if (JGAIJEIFEPJ.TryGetValue(value4, out var value))
			{
				if (value.FAPHGIIBNNJ)
				{
					EIKDJNAMNMH value2 = new EIKDJNAMNMH(value4);
					GDFPBCAIHJM.Add(value4, value2);
				}
				else
				{
					GKJBDGPMIMF value3 = new GKJBDGPMIMF(value4);
					GDFPBCAIHJM.Add(value4, value3);
				}
			}
		}
	}

	public EJPKLONJLPF DOPDOHCMHBM(HCALNIFMNNG KAPLIPDOCOC)
	{
		if (GDFPBCAIHJM.TryGetValue(KAPLIPDOCOC, out var value))
		{
			return value;
		}
		return null;
	}

	public LBEPNCHGNNL MIAMJGGBMJP(HCALNIFMNNG KAPLIPDOCOC)
	{
		if (JGAIJEIFEPJ.TryGetValue(KAPLIPDOCOC, out var value))
		{
			return value;
		}
		return null;
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000008u, CNDEPJIDGGM);
	}

	public override void FLEEKHBILKG()
	{
		OFDGGHGPIGD();
		HIFIJNBEHKH();
	}
}
