using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

[Serializable]
public class LobbyPlatformJumpVariableArray
{
	[Serializable]
	public struct PlatformJumpVariable
	{
		[SerializeField]
		public LobbyPlatformJumpObjBase obj;

		[SerializeField]
		public Vector3 position;

		[SerializeField]
		public int id;

		[SerializeField]
		public int bindItemid;
	}

	[CompilerGenerated]
	private sealed class MFNAGDJFEGC
	{
		public LobbyPlatformJumpObjBase obj;

		public MFNAGDJFEGC()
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

		internal bool DODEJECOIFJ(PlatformJumpVariable t)
		{
			return t.obj == obj;
		}
	}

	[CompilerGenerated]
	private sealed class FLBEGJPFAAO
	{
		public LobbyPlatformJumpObjBase obj;

		public Vector3 pos;

		internal bool ENKCJCLCAHK(PlatformJumpVariable t)
		{
			if (t.obj == obj)
			{
				return t.position != pos;
			}
			return false;
		}

		public FLBEGJPFAAO()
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

	public bool JDNMOFLPPKO(LobbyPlatformJumpObjBase BPNAMLNEDMJ, Vector3 HIBJHKBGELE)
	{
		FLBEGJPFAAO CS_0024_003C_003E8__locals4 = new FLBEGJPFAAO();
		CS_0024_003C_003E8__locals4.obj = BPNAMLNEDMJ;
		CS_0024_003C_003E8__locals4.pos = HIBJHKBGELE;
		if (listArray != null)
		{
			return listArray.Exists((PlatformJumpVariable t) => t.obj == CS_0024_003C_003E8__locals4.obj && t.position != CS_0024_003C_003E8__locals4.pos);
		}
		return false;
	}

	public bool IFJABGMAMOB(LobbyPlatformJumpObjBase BPNAMLNEDMJ)
	{
		MFNAGDJFEGC CS_0024_003C_003E8__locals2 = new MFNAGDJFEGC();
		CS_0024_003C_003E8__locals2.obj = BPNAMLNEDMJ;
		if (listArray != null)
		{
			return listArray.Exists((PlatformJumpVariable t) => t.obj == CS_0024_003C_003E8__locals2.obj);
		}
		return false;
	}

	public LobbyPlatformJumpVariableArray()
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
