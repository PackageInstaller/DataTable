using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class HCBMBJIFBFN
{
	private sealed class EENPLBNCOKC
	{
		public PJAOEEIIFAL KNENHEMPCIB;

		public BHGOCOHMJGN GNDBEICPFGI;

		public IFIOBOEODDF JMNPCDMKOOI;

		public CNFMHEPKFEG BFNMHCFDELN;

		public bool FNGKJEKGCIO;

		public EENPLBNCOKC()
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
	private sealed class CANIHJHEFDP
	{
		public EENPLBNCOKC item;

		public CANIHJHEFDP()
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
	private sealed class INHELAPDIHC
	{
		public Action oldCallback;

		public CANIHJHEFDP CS_0024_003C_003E8__locals1;

		public INHELAPDIHC()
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

		internal void OJGODGEEKAA()
		{
			oldCallback?.Invoke();
			CS_0024_003C_003E8__locals1.item.FNGKJEKGCIO = true;
		}
	}

	private readonly CHIGEONHIOF ODFHKLIDAPE;

	private readonly List<EENPLBNCOKC> NKEGHGCDDLM = new List<EENPLBNCOKC>();

	private readonly HashSet<string> BCLKJIIAFDM = new HashSet<string>();

	private EENPLBNCOKC IAOGLLPHLGP;

	private void ABPPLEMGJPJ(CNFMHEPKFEG DCNCKLOKFJM)
	{
		if (IAOGLLPHLGP != null)
		{
			IAOGLLPHLGP.BFNMHCFDELN = DCNCKLOKFJM;
			CAPDOOHLJBP(IAOGLLPHLGP.KNENHEMPCIB);
			IAOGLLPHLGP = null;
		}
	}

	private void APLHEAPLMIO(float PHLIBECGKMO)
	{
		IFIOBOEODDF jMNPCDMKOOI = IAOGLLPHLGP.JMNPCDMKOOI;
		jMNPCDMKOOI.EJINJNLEOFD.LKOLLIOIEBI(PHLIBECGKMO, jMNPCDMKOOI.GIHKAGKCKEL);
		if (jMNPCDMKOOI.EJINJNLEOFD.BFNMHCFDELN >= JOJHJILBGOG.End)
		{
			jMNPCDMKOOI.EJINJNLEOFD.KNGEEAGMJOE?.Invoke();
			ABPPLEMGJPJ((jMNPCDMKOOI.EJINJNLEOFD.BFNMHCFDELN == JOJHJILBGOG.Abort) ? CNFMHEPKFEG.Aborted : CNFMHEPKFEG.Completed);
		}
	}

	private void CAPDOOHLJBP(PJAOEEIIFAL FAMFIJKJMEL)
	{
		string text = DPDIODOCPDJ(FAMFIJKJMEL);
		if (text != null)
		{
			BCLKJIIAFDM.Remove(text);
		}
	}

	public bool KGCAKNEOCGF(PJAOEEIIFAL FAMFIJKJMEL, BHGOCOHMJGN MMPPIFAFIOM)
	{
		string text = DPDIODOCPDJ(FAMFIJKJMEL);
		if (text != null && !BCLKJIIAFDM.Add(text))
		{
			return false;
		}
		EENPLBNCOKC item = new EENPLBNCOKC
		{
			KNENHEMPCIB = FAMFIJKJMEL,
			GNDBEICPFGI = MMPPIFAFIOM,
			BFNMHCFDELN = CNFMHEPKFEG.Queued
		};
		int index = NKEGHGCDDLM.Count;
		for (int i = 0; i < NKEGHGCDDLM.Count; i++)
		{
			if (FAMFIJKJMEL.GMMDDKGEFAI > NKEGHGCDDLM.get_Item(i).KNENHEMPCIB.GMMDDKGEFAI)
			{
				index = i;
				break;
			}
		}
		NKEGHGCDDLM.Insert(index, item);
		return true;
	}

	public void Update(float PHLIBECGKMO)
	{
		if ((IAOGLLPHLGP != null || LLLGEPEJPEN()) && IAOGLLPHLGP != null)
		{
			if (ODFHKLIDAPE == CHIGEONHIOF.WorldEffect)
			{
				APLHEAPLMIO(PHLIBECGKMO);
			}
			else if (IAOGLLPHLGP.FNGKJEKGCIO || IAOGLLPHLGP.JMNPCDMKOOI.EJINJNLEOFD.BFNMHCFDELN >= JOJHJILBGOG.End)
			{
				ABPPLEMGJPJ((IAOGLLPHLGP.JMNPCDMKOOI.EJINJNLEOFD.BFNMHCFDELN == JOJHJILBGOG.Abort) ? CNFMHEPKFEG.Aborted : CNFMHEPKFEG.Completed);
			}
		}
	}

	private static string DPDIODOCPDJ(PJAOEEIIFAL FAMFIJKJMEL)
	{
		if (!string.IsNullOrEmpty(FAMFIJKJMEL.BANFDKDLOKC))
		{
			return $"{(int)FAMFIJKJMEL.NLCEOGLCJCH}:{FAMFIJKJMEL.BANFDKDLOKC}";
		}
		return null;
	}

	private static bool APKABFKNJIJ(PJAOEEIIFAL FAMFIJKJMEL, ALBKEPNGEFN CBFDFEGPHDG)
	{
		if (FAMFIJKJMEL.JHOFKPPGHHH == CBFDFEGPHDG.JHOFKPPGHHH)
		{
			return FAMFIJKJMEL.NLCEOGLCJCH == CBFDFEGPHDG.NLCEOGLCJCH;
		}
		return false;
	}

	public bool IFJABGMAMOB(PKCCHEMPLAH PAPJDGEPNMB)
	{
		if (IAOGLLPHLGP != null && IAOGLLPHLGP.KNENHEMPCIB.NLCEOGLCJCH == PAPJDGEPNMB)
		{
			return true;
		}
		for (int i = 0; i < NKEGHGCDDLM.Count; i++)
		{
			if (NKEGHGCDDLM.get_Item(i).KNENHEMPCIB.NLCEOGLCJCH == PAPJDGEPNMB)
			{
				return true;
			}
		}
		return false;
	}

	public HCBMBJIFBFN(CHIGEONHIOF AOOKDDNLFPK)
	{
		ODFHKLIDAPE = AOOKDDNLFPK;
	}

	public bool FLKHFKCODLD(ALBKEPNGEFN CBFDFEGPHDG)
	{
		if (IAOGLLPHLGP != null && APKABFKNJIJ(IAOGLLPHLGP.KNENHEMPCIB, CBFDFEGPHDG))
		{
			OANMDIACKFJ();
			return true;
		}
		for (int i = 0; i < NKEGHGCDDLM.Count; i++)
		{
			EENPLBNCOKC eENPLBNCOKC = NKEGHGCDDLM.get_Item(i);
			if (APKABFKNJIJ(eENPLBNCOKC.KNENHEMPCIB, CBFDFEGPHDG))
			{
				NKEGHGCDDLM.RemoveAt(i);
				CAPDOOHLJBP(eENPLBNCOKC.KNENHEMPCIB);
				eENPLBNCOKC.BFNMHCFDELN = CNFMHEPKFEG.Aborted;
				return true;
			}
		}
		return false;
	}

	private void OANMDIACKFJ()
	{
		if (IAOGLLPHLGP != null)
		{
			IFIOBOEODDF jMNPCDMKOOI = IAOGLLPHLGP.JMNPCDMKOOI;
			if (ODFHKLIDAPE == CHIGEONHIOF.CharacterAction)
			{
				jMNPCDMKOOI.GIHKAGKCKEL?.FEFHBDAHJNK?.OFCHJEBIIKP();
			}
			else
			{
				jMNPCDMKOOI.EJINJNLEOFD?.CMDIPCEEPHO();
			}
			ABPPLEMGJPJ(CNFMHEPKFEG.Aborted);
		}
	}

	public void NIJCKENBIHJ()
	{
		OANMDIACKFJ();
		NKEGHGCDDLM.Clear();
		BCLKJIIAFDM.Clear();
	}

	private bool LLLGEPEJPEN()
	{
		while (NKEGHGCDDLM.Count > 0)
		{
			CANIHJHEFDP cANIHJHEFDP = new CANIHJHEFDP();
			cANIHJHEFDP.item = NKEGHGCDDLM.get_Item(0);
			NKEGHGCDDLM.RemoveAt(0);
			if (!cANIHJHEFDP.item.GNDBEICPFGI.PFMOKNBCNKK(cANIHJHEFDP.item.KNENHEMPCIB, out var DGGEGKHBNIL) || DGGEGKHBNIL.EJINJNLEOFD == null || DGGEGKHBNIL.GIHKAGKCKEL == null || DGGEGKHBNIL.MEEDAPJEEJI != ODFHKLIDAPE)
			{
				cANIHJHEFDP.item.BFNMHCFDELN = CNFMHEPKFEG.Failed;
				CAPDOOHLJBP(cANIHJHEFDP.item.KNENHEMPCIB);
				continue;
			}
			cANIHJHEFDP.item.JMNPCDMKOOI = DGGEGKHBNIL;
			cANIHJHEFDP.item.BFNMHCFDELN = CNFMHEPKFEG.Running;
			IAOGLLPHLGP = cANIHJHEFDP.item;
			if (ODFHKLIDAPE == CHIGEONHIOF.WorldEffect)
			{
				DGGEGKHBNIL.EJINJNLEOFD.Start();
			}
			else
			{
				INHELAPDIHC CS_0024_003C_003E8__locals4 = new INHELAPDIHC();
				CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = cANIHJHEFDP;
				if (DGGEGKHBNIL.GIHKAGKCKEL.FEFHBDAHJNK == null)
				{
					ABPPLEMGJPJ(CNFMHEPKFEG.Failed);
					continue;
				}
				CS_0024_003C_003E8__locals4.oldCallback = DGGEGKHBNIL.EJINJNLEOFD.KNGEEAGMJOE;
				DGGEGKHBNIL.EJINJNLEOFD.KNGEEAGMJOE = () =>
				{
					CS_0024_003C_003E8__locals4.oldCallback?.Invoke();
					CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1.item.FNGKJEKGCIO = true;
				};
				DGGEGKHBNIL.GIHKAGKCKEL.FEFHBDAHJNK.PADJHECFOCO(DGGEGKHBNIL.EJINJNLEOFD);
			}
			return true;
		}
		return false;
	}
}
