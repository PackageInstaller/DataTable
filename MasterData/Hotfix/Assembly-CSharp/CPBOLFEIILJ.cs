using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CPBOLFEIILJ : GGJMIFKPGLE
{
	public unsafe CPBOLFEIILJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/);
		/*Error near IL_0003: Read out of bounds.*/;
	}

	protected override void EFILILOMKPN()
	{
		base.EFILILOMKPN();
		string text = FFHMEDHDOCG.DDEILPGDLMM().TrimEnd('/');
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		LANGJOPLPPE = Path.Combine(text, PEGBGEHNMEM);
		if (File.Exists(LANGJOPLPPE))
		{
			File.Delete(LANGJOPLPPE);
		}
	}

	protected override void HOPGDLMIIJH()
	{
		base.HOPGDLMIIJH();
		PEGBGEHNMEM = "bk_stc_pb.zip";
		BJIDFOCNEHH = FFHMEDHDOCG.OGBCKEJADFL() + "/" + FFHMEDHDOCG.BFDNFOCGAEL(PEGBGEHNMEM);
		Debug.Log("staticTable url: " + BJIDFOCNEHH);
	}
}
