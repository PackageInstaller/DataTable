using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core.Unmanaged;

public sealed class MENGKDOKEJB
{
	[CompilerGenerated]
	private IntPtr MODAPNDFNGF__BackingField;

	public IntPtr OBNIGNBCFLG
	{
		[CompilerGenerated]
		get
		{
			return MODAPNDFNGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MODAPNDFNGF__BackingField = value;
		}
	}

	public void GCOIBHGFMOC()
	{
		if (!(OBNIGNBCFLG == IntPtr.Zero))
		{
			LDHJMENKEIO.NFAHFFNLBGI(OBNIGNBCFLG);
			OBNIGNBCFLG = IntPtr.Zero;
		}
	}

	private MENGKDOKEJB(byte[] CBGJPGEAHKH)
	{
		IntPtr intPtr = LDHJMENKEIO.OJKCKCMPBDL(CBGJPGEAHKH.Length, 64);
		if (!(intPtr == IntPtr.Zero))
		{
			LDHJMENKEIO.KKOFLOEDLCF(CBGJPGEAHKH, intPtr);
			OBNIGNBCFLG = CubismCoreDll.ReviveMocInPlace(intPtr, (uint)CBGJPGEAHKH.Length);
			if (OBNIGNBCFLG == IntPtr.Zero)
			{
				LDHJMENKEIO.NFAHFFNLBGI(intPtr);
			}
		}
	}

	public static MENGKDOKEJB KAPFJBPFPBM(byte[] CBGJPGEAHKH)
	{
		if (CBGJPGEAHKH == null)
		{
			return null;
		}
		MENGKDOKEJB mENGKDOKEJB = new MENGKDOKEJB(CBGJPGEAHKH);
		if (!(mENGKDOKEJB.OBNIGNBCFLG != IntPtr.Zero))
		{
			return null;
		}
		return mENGKDOKEJB;
	}
}
