using CommonFrameWork;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

[RequireComponent(typeof(Collider2D))]
public abstract class LobbyPlatformJumpObjBase : MonoBehaviour
{
	protected float DDHHHGAFCJN = -5f;

	protected float PAJBDOAGNLG = 5f;

	protected float MEMAMOCDFMM;

	protected float GICHIAPJKOB;

	internal Vector3 OKHEJJMLHFA;

	protected Collider2D DFAOAJLMDIH;

	internal bool GJICDIIEFCL;

	[HideInInspector]
	public int typeid;

	[HideInInspector]
	public LobbyPlatformJumpObjBase objectValue;

	protected BoxCollider2D MOEMLEJGACD => DFAOAJLMDIH as BoxCollider2D;

	protected virtual void MOGPIFJAKJG()
	{
	}

	private void Awake()
	{
		DFAOAJLMDIH = GetComponent<Collider2D>();
		LPGHBBNLIFA();
	}

	protected virtual void MHOBNMPGEOE()
	{
	}

	protected virtual void EMBDMPLBLJF()
	{
	}

	protected virtual void HIGBEOPPPGH(Collider2D BMALJDGNHOM)
	{
	}

	private void OnTriggerEnter2D(Collider2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.tag == "Player")
		{
			MOGPIFJAKJG();
		}
		else if (BMALJDGNHOM.tag == "Physical")
		{
			HIGBEOPPPGH(BMALJDGNHOM);
		}
	}

	protected virtual void PPDFDNHBAIB()
	{
	}

	private void OnDestroy()
	{
		PPDFDNHBAIB();
	}

	protected virtual void LKOLLIOIEBI()
	{
	}

	protected virtual void LPGHBBNLIFA()
	{
		DDHHHGAFCJN = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.左侧边界;
		PAJBDOAGNLG = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.右侧边界;
	}

	protected virtual void FKBEHNIDJED()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void OnTriggerExit2D(Collider2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.tag == "Player")
		{
			MHOBNMPGEOE();
		}
		else if (BMALJDGNHOM.tag == "Physical")
		{
			EMBDMPLBLJF();
		}
	}

	private void Update()
	{
		if (!MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.GABIINNFGKN)
		{
			LKOLLIOIEBI();
		}
	}
}
