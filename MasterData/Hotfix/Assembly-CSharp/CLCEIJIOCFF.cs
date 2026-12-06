using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public sealed class CLCEIJIOCFF : AKKFPAFPIJA
{
	[CompilerGenerated]
	private ScrollListChild LAHACOPINKM__BackingField;

	public ScrollListChild MCJPFDOOONA
	{
		[CompilerGenerated]
		get
		{
			return LAHACOPINKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAHACOPINKM__BackingField = value;
		}
	}

	public unsafe CLCEIJIOCFF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		ScrollListChild[] componentsInChildren = JFECKPKINIC.GetComponentsInChildren<ScrollListChild>(includeInactive: true);
		foreach (ScrollListChild scrollListChild in componentsInChildren)
		{
			if (scrollListChild != null && scrollListChild.name == "NpcTalking")
			{
				MCJPFDOOONA = scrollListChild;
				return;
			}
		}
		Debug.LogError("[DarKovAVG] 主界面缺少 NpcTalking/ScrollListChild");
	}
}
