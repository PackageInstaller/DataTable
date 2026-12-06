using UnityEngine;

public class AniStateInfoMgr : MonoBehaviour
{
	private Animator MAMBHNAGHMB;

	private AnimatorStateInfo KDNDHJKNEIM;

	private string BJJOMCGHLOM;

	public float aniStateSpeed;

	private int MOOIAKONNFG;

	private float IMOFJJJPCMG;

	private bool LKDOPCMKDKB;

	private void OnDestroy()
	{
		MAMBHNAGHMB.speed = IMOFJJJPCMG;
	}

	public AniStateInfoMgr()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		if (LKDOPCMKDKB)
		{
			if (KDNDHJKNEIM.IsName(BJJOMCGHLOM))
			{
				MAMBHNAGHMB.speed = aniStateSpeed;
			}
			else
			{
				MAMBHNAGHMB.speed = IMOFJJJPCMG;
			}
		}
	}

	private void Start()
	{
		KDNDHJKNEIM = MAMBHNAGHMB.GetCurrentAnimatorStateInfo(MOOIAKONNFG);
	}

	public void NFICDAKDNBO(Animator MAMBHNAGHMB, string BJJOMCGHLOM, int MOOIAKONNFG, float GBOFNFHGCJJ)
	{
		this.MAMBHNAGHMB = MAMBHNAGHMB;
		KDNDHJKNEIM = MAMBHNAGHMB.GetCurrentAnimatorStateInfo(MOOIAKONNFG);
		this.BJJOMCGHLOM = BJJOMCGHLOM;
		this.MOOIAKONNFG = MOOIAKONNFG;
		aniStateSpeed = GBOFNFHGCJJ;
		IMOFJJJPCMG = MAMBHNAGHMB.speed;
		LKDOPCMKDKB = true;
	}
}
