using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class OHEOBOJNJFO : PBPLEOGBFDJ
{
	[CompilerGenerated]
	private void EIFFOMDLBMC(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		/*Error near IL_0014: Unknown opcode: 0x24*/;
	}

	public override bool IJMABHHNHPM()
	{
		if (HDLNLMONGNH().Count > 0)
		{
			return true;
		}
		if (INIFIHKKFPJ().Count > 0)
		{
			return true;
		}
		return false;
	}

	public override void HEDCNIKFCDC()
	{
		BFPICDDLBDA();
	}

	private List<uint> HDLNLMONGNH()
	{
		List<uint> list = new List<uint>();
		foreach (BADCBGPKNCM item in Singleton<MGPGAIFINMN>.Instance.GGNKEKKJFPH())
		{
			if (!item.CEBFNMDHFAA && item.PNPKGJGDIMB)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		return list;
	}

	private void BFPICDDLBDA()
	{
		List<uint> list = HDLNLMONGNH();
		if (list.Count > 0)
		{
			Singleton<MGPGAIFINMN>.Instance.KHDBCLJDKGA(list.ToArray(), (int FBALCCPOKGO) =>
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					NOCFIGCNKDG();
				})
				{
					AGNDHMKHCAB = true
				};
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			});
		}
		else
		{
			NOCFIGCNKDG();
		}
	}

	[CompilerGenerated]
	private void MIOMAGKJMPB()
	{
		NOCFIGCNKDG();
	}

	private void NOCFIGCNKDG()
	{
		List<uint> list = INIFIHKKFPJ();
		if (list.Count > 0)
		{
			Singleton<MGPGAIFINMN>.Instance.KAKCJILEFJA(list.ToArray(), (int FBALCCPOKGO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error near IL_0002: Not a type handle*/;
				}
				/*Error near IL_0014: Unknown opcode: 0x24*/;
			});
		}
		else
		{
			DNMJAGKFBKD();
		}
	}

	[CompilerGenerated]
	private void BNFABNPBOPG(int FBALCCPOKGO)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			NOCFIGCNKDG();
		})
		{
			AGNDHMKHCAB = true
		};
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private List<uint> INIFIHKKFPJ()
	{
		List<uint> list = new List<uint>();
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(8000u, 0L);
		List<CANGFAFCLFG> list2 = Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO();
		if (list2 == null)
		{
			return list;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			CANGFAFCLFG cANGFAFCLFG = list2.get_Item(i);
			if (num >= cANGFAFCLFG.DNKINNAGKKE && !Singleton<MGPGAIFINMN>.Instance.KFGPGBIBILG(cANGFAFCLFG.BJHIGAPDGBP))
			{
				list.Add(cANGFAFCLFG.BJHIGAPDGBP);
			}
		}
		return list;
	}

	public override void LKOLLIOIEBI()
	{
	}
}
