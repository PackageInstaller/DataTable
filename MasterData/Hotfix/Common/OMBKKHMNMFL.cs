using System;
using System.Runtime.CompilerServices;

public class OMBKKHMNMFL
{
	public class NLLGPMMPKKH
	{
		[CompilerGenerated]
		private byte[] IGFACIHNPMN__BackingField;

		[CompilerGenerated]
		private bool GCHDGHNAOEF__BackingField;

		public byte[] MDOEPDEILIN
		{
			[CompilerGenerated]
			get
			{
				return IGFACIHNPMN__BackingField;
			}
			[CompilerGenerated]
			set
			{
				IGFACIHNPMN__BackingField = value;
			}
		}

		public bool HJFHNODJNAL
		{
			[CompilerGenerated]
			get
			{
				return GCHDGHNAOEF__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GCHDGHNAOEF__BackingField = value;
			}
		}

		public NLLGPMMPKKH()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	private readonly NLLGPMMPKKH[] OJKGNIHCJBM;

	private readonly object KCMNGOIOAKL = new object();

	private int AELLIJMEIAA = 512;

	public NLLGPMMPKKH OMNGILHGJBB(int KJFDKDBEAMG)
	{
		lock (KCMNGOIOAKL)
		{
			if (KJFDKDBEAMG > AELLIJMEIAA)
			{
				AELLIJMEIAA = KJFDKDBEAMG + 256;
			}
			NLLGPMMPKKH[] oJKGNIHCJBM = OJKGNIHCJBM;
			foreach (NLLGPMMPKKH nLLGPMMPKKH in oJKGNIHCJBM)
			{
				if (!nLLGPMMPKKH.HJFHNODJNAL && nLLGPMMPKKH.MDOEPDEILIN.Length >= KJFDKDBEAMG)
				{
					nLLGPMMPKKH.HJFHNODJNAL = true;
					return nLLGPMMPKKH;
				}
			}
			oJKGNIHCJBM = OJKGNIHCJBM;
			foreach (NLLGPMMPKKH nLLGPMMPKKH2 in oJKGNIHCJBM)
			{
				if (!nLLGPMMPKKH2.HJFHNODJNAL)
				{
					int num = Math.Max(KJFDKDBEAMG, AELLIJMEIAA);
					nLLGPMMPKKH2.MDOEPDEILIN = new byte[num];
					nLLGPMMPKKH2.HJFHNODJNAL = true;
					return nLLGPMMPKKH2;
				}
			}
			return new NLLGPMMPKKH
			{
				MDOEPDEILIN = new byte[Math.Max(KJFDKDBEAMG, AELLIJMEIAA)],
				HJFHNODJNAL = true
			};
		}
	}

	public OMBKKHMNMFL(int MLCMDLNCMBN = 4, int OMJIHLBDGNE = 256)
	{
		OJKGNIHCJBM = new NLLGPMMPKKH[MLCMDLNCMBN];
		for (int i = 0; i < MLCMDLNCMBN; i++)
		{
			OJKGNIHCJBM[i] = new NLLGPMMPKKH
			{
				MDOEPDEILIN = new byte[OMJIHLBDGNE]
			};
		}
		AELLIJMEIAA = OMJIHLBDGNE;
	}

	public void CPNFABMHKPK(NLLGPMMPKKH EJAPKFKLGAL)
	{
		lock (KCMNGOIOAKL)
		{
			EJAPKFKLGAL.HJFHNODJNAL = false;
		}
	}
}
