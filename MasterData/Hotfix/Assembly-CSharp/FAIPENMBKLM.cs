using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using UnityEngine;

public class FAIPENMBKLM
{
	public class NCGCNHIMNOA
	{
		public GameObject LCMEBCKIGLP;

		public string KEPFOCNKMLC = "";

		public uint GLMHFKJLMDP;

		public string OBPFFNOFNIO = "";

		public bool ABIFNFEAIOP;

		public float ENIGBEEAPEK;

		public Vector3 ABBKJDBCNFK = new Vector3(0f, 0f, 0f);

		public NCGCNHIMNOA(GameObject LCMEBCKIGLP, string KEPFOCNKMLC, uint GLMHFKJLMDP, string OBPFFNOFNIO, bool ABIFNFEAIOP, float ENIGBEEAPEK, Vector3 ABBKJDBCNFK)
		{
			this.LCMEBCKIGLP = LCMEBCKIGLP;
			this.KEPFOCNKMLC = KEPFOCNKMLC;
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			this.OBPFFNOFNIO = OBPFFNOFNIO;
			this.ABIFNFEAIOP = ABIFNFEAIOP;
			this.ENIGBEEAPEK = ENIGBEEAPEK;
			this.ABBKJDBCNFK = ABBKJDBCNFK;
		}
	}

	[CompilerGenerated]
	private sealed class DIOHBEKBABM
	{
		public FAIPENMBKLM _003C_003E4__this;

		public NCGCNHIMNOA param;

		internal void LJPHLEKIJEB(object o)
		{
			_003C_003E4__this.EJJOCGNCHLM(param.GLMHFKJLMDP);
			_003C_003E4__this.DLLJKLEGBPH(param.GLMHFKJLMDP);
		}

		public DIOHBEKBABM()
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

	private AVG3DEngine KABEFJGNOMD;

	private Dictionary<uint, GameObject> ACKLOKBAEHE = new Dictionary<uint, GameObject>();

	private Dictionary<uint, AJKNCHEJGEA> DJHMHLGEOJE = new Dictionary<uint, AJKNCHEJGEA>();

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	internal void NIJCKENBIHJ()
	{
		foreach (GameObject value in ACKLOKBAEHE.Values)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value);
		}
		foreach (AJKNCHEJGEA value2 in DJHMHLGEOJE.Values)
		{
			value2.OFCHJEBIIKP();
		}
		ACKLOKBAEHE.Clear();
		DJHMHLGEOJE.Clear();
	}

	private void EJJOCGNCHLM(uint GLMHFKJLMDP)
	{
		if (ACKLOKBAEHE.ContainsKey(GLMHFKJLMDP) && ACKLOKBAEHE.get_Item(GLMHFKJLMDP) != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ACKLOKBAEHE.get_Item(GLMHFKJLMDP));
			ACKLOKBAEHE.Remove(GLMHFKJLMDP);
		}
	}

	public void DJGDOMNGJAH(NCGCNHIMNOA BLBAOLKJKLI)
	{
		DIOHBEKBABM CS_0024_003C_003E8__locals16 = new DIOHBEKBABM();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.param = BLBAOLKJKLI;
		GameObject value = ONKGIFBGIGG.DLMNIFLOHFI(CS_0024_003C_003E8__locals16.param.LCMEBCKIGLP, CS_0024_003C_003E8__locals16.param.OBPFFNOFNIO, CS_0024_003C_003E8__locals16.param.ABBKJDBCNFK);
		EJJOCGNCHLM(CS_0024_003C_003E8__locals16.param.GLMHFKJLMDP);
		DLLJKLEGBPH(CS_0024_003C_003E8__locals16.param.GLMHFKJLMDP);
		ACKLOKBAEHE.set_Item(CS_0024_003C_003E8__locals16.param.GLMHFKJLMDP, value);
		if (CS_0024_003C_003E8__locals16.param.ABIFNFEAIOP && CS_0024_003C_003E8__locals16.param.ENIGBEEAPEK != 0f)
		{
			AJKNCHEJGEA value2 = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CS_0024_003C_003E8__locals16.param.ENIGBEEAPEK, (object o) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.EJJOCGNCHLM(CS_0024_003C_003E8__locals16.param.GLMHFKJLMDP);
				CS_0024_003C_003E8__locals16._003C_003E4__this.DLLJKLEGBPH(CS_0024_003C_003E8__locals16.param.GLMHFKJLMDP);
			});
			DJHMHLGEOJE.set_Item(CS_0024_003C_003E8__locals16.param.GLMHFKJLMDP, value2);
		}
	}

	public FAIPENMBKLM(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}

	private void DLLJKLEGBPH(uint GLMHFKJLMDP)
	{
		if (DJHMHLGEOJE.ContainsKey(GLMHFKJLMDP) && DJHMHLGEOJE.get_Item(GLMHFKJLMDP) != null)
		{
			DJHMHLGEOJE.get_Item(GLMHFKJLMDP).OFCHJEBIIKP();
			DJHMHLGEOJE.Remove(GLMHFKJLMDP);
		}
	}
}
