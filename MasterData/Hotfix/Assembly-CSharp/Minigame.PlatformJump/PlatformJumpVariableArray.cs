using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Minigame.PlatformJump;

[Serializable]
public class PlatformJumpVariableArray
{
	[Serializable]
	public struct PlatformJumpVariable
	{
		[SerializeField]
		public PlatformJumpObjBase obj;

		[SerializeField]
		public Vector3 position;

		[SerializeField]
		public int id;

		[SerializeField]
		public int bindItemid;
	}

	[CompilerGenerated]
	private sealed class ELIADLHBBOP
	{
		public PlatformJumpObjBase obj;

		internal bool DODEJECOIFJ(PlatformJumpVariable t)
		{
			return t.obj == obj;
		}

		public ELIADLHBBOP()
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
	private sealed class GNNGBIINOEI
	{
		public PlatformJumpObjBase obj;

		public Vector3 pos;

		internal bool ENKCJCLCAHK(PlatformJumpVariable t)
		{
			if (t.obj == obj)
			{
				return t.position != pos;
			}
			return false;
		}

		public GNNGBIINOEI()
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

	public List<PlatformJumpVariable> listArray;

	public bool JDNMOFLPPKO(PlatformJumpObjBase BPNAMLNEDMJ, Vector3 HIBJHKBGELE)
	{
		GNNGBIINOEI CS_0024_003C_003E8__locals4 = new GNNGBIINOEI();
		CS_0024_003C_003E8__locals4.obj = BPNAMLNEDMJ;
		CS_0024_003C_003E8__locals4.pos = HIBJHKBGELE;
		if (listArray != null)
		{
			return listArray.Exists((PlatformJumpVariable t) => t.obj == CS_0024_003C_003E8__locals4.obj && t.position != CS_0024_003C_003E8__locals4.pos);
		}
		return false;
	}

	public PlatformJumpVariableArray()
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

	public bool IFJABGMAMOB(PlatformJumpObjBase BPNAMLNEDMJ)
	{
		ELIADLHBBOP CS_0024_003C_003E8__locals2 = new ELIADLHBBOP();
		CS_0024_003C_003E8__locals2.obj = BPNAMLNEDMJ;
		if (listArray != null)
		{
			return listArray.Exists((PlatformJumpVariable t) => t.obj == CS_0024_003C_003E8__locals2.obj);
		}
		return false;
	}
}
