using CommonFrameWork;
using UnityEngine;

namespace Hocold;

[RequireComponent(typeof(Collider2D))]
public abstract class HocoldSceneObjBase : MonoBehaviour
{
	protected Collider2D DFAOAJLMDIH;

	protected virtual void MHOBNMPGEOE()
	{
	}

	protected virtual void LKOLLIOIEBI()
	{
	}

	public virtual void HCMCIOCOFJI()
	{
	}

	protected virtual void MOGPIFJAKJG()
	{
	}

	private void Update()
	{
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isPause)
		{
			LKOLLIOIEBI();
		}
	}

	private void Start()
	{
		MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.GGAGBIPKDPB(this);
		HEDCNIKFCDC();
	}

	private void OnTriggerEnter2D(Collider2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.tag == "Player")
		{
			MOGPIFJAKJG();
		}
	}

	private void OnTriggerExit2D(Collider2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.tag == "Player")
		{
			MHOBNMPGEOE();
		}
	}

	protected HocoldSceneObjBase()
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

	protected virtual void HEDCNIKFCDC()
	{
	}

	protected virtual void PPDFDNHBAIB()
	{
	}

	private void OnDestroy()
	{
		PPDFDNHBAIB();
	}

	private void Awake()
	{
		DFAOAJLMDIH = GetComponent<Collider2D>();
		LPGHBBNLIFA();
	}

	protected virtual void LPGHBBNLIFA()
	{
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
}
