using System.Runtime.CompilerServices;
using UnityEngine;

namespace Live2D.Cubism.Core;

public sealed class CubismMoc : ScriptableObject
{
	[SerializeField]
	private byte[] _bytes;

	[CompilerGenerated]
	private MENGKDOKEJB NGCBGLGIPMK__BackingField;

	[CompilerGenerated]
	private int IBPGGEDCNIM__BackingField;

	private byte[] Bytes
	{
		get
		{
			return _bytes;
		}
		set
		{
			_bytes = value;
		}
	}

	private MENGKDOKEJB UnmanagedMoc
	{
		[CompilerGenerated]
		get
		{
			return NGCBGLGIPMK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NGCBGLGIPMK__BackingField = value;
		}
	}

	private int ReferenceCount
	{
		[CompilerGenerated]
		get
		{
			return IBPGGEDCNIM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IBPGGEDCNIM__BackingField = value;
		}
	}

	public bool IsRevived => UnmanagedMoc != null;

	public void KGLHCGKGICD()
	{
		int referenceCount = ReferenceCount - 1;
		ReferenceCount = referenceCount;
		if (ReferenceCount == 0)
		{
			UnmanagedMoc.GCOIBHGFMOC();
			UnmanagedMoc = null;
		}
		else if (ReferenceCount < 0)
		{
			ReferenceCount = 0;
		}
	}

	public CubismMoc()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static CubismMoc PPBPJMIOEBD(byte[] DBPHBNBGGMJ)
	{
		CubismMoc cubismMoc = ScriptableObject.CreateInstance<CubismMoc>();
		cubismMoc.Bytes = DBPHBNBGGMJ;
		return cubismMoc;
	}

	public static void OGFHAALCABI(CubismMoc CGLGEMCCIJM)
	{
		CGLGEMCCIJM.UnmanagedMoc = null;
		CGLGEMCCIJM.CFJCDKOALEN();
	}

	public MENGKDOKEJB LPHNFPNPDBC()
	{
		int referenceCount = ReferenceCount + 1;
		ReferenceCount = referenceCount;
		CFJCDKOALEN();
		return UnmanagedMoc;
	}

	private void CFJCDKOALEN()
	{
		if (!IsRevived && Bytes != null)
		{
			UnmanagedMoc = MENGKDOKEJB.KAPFJBPFPBM(Bytes);
		}
	}
}
