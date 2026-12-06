using UnityEngine;

namespace IWanna;

[DisallowMultipleComponent]
public abstract class Actor : MonoBehaviour
{
	private ulong HAFBHPDPIPK;

	protected int IMMJDDPMPDO = -1;

	private object GADOOBILDBI;

	private bool PKMOINEKCNC;

	private ActorBehaviour[] LAHCGEBFMHC;

	private ActorBlackboard HENKCCCIONL;

	protected object CEGOMBCLFEM => GADOOBILDBI;

	public unsafe int EEIHHPDOLBF
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.StageDB;

	public virtual void EFILJIGOAIJ()
	{
		if (!LBEEPJJMOLP() && LAHCGEBFMHC != null)
		{
			ActorBehaviour[] lAHCGEBFMHC = LAHCGEBFMHC;
			for (int i = 0; i < lAHCGEBFMHC.Length; i++)
			{
				lAHCGEBFMHC[i].PGONHEDEIGL();
			}
		}
	}

	public virtual bool AFGJDJJPBKG()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void COMNJODKHHH()
	{
	}

	public unsafe virtual int FIPMGJMEIAC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void JONHPMCDECM()
	{
		if (LAHCGEBFMHC != null)
		{
			ActorBehaviour[] lAHCGEBFMHC = LAHCGEBFMHC;
			for (int i = 0; i < lAHCGEBFMHC.Length; i++)
			{
				lAHCGEBFMHC[i].BAIGHMCKJAF();
			}
		}
	}

	public virtual void BBNDBIJFBEP()
	{
		if (!LBEEPJJMOLP() && LAHCGEBFMHC != null)
		{
			ActorBehaviour[] lAHCGEBFMHC = LAHCGEBFMHC;
			for (int i = 0; i < lAHCGEBFMHC.Length; i++)
			{
				lAHCGEBFMHC[i].HDNOFAGNPLN();
			}
		}
	}

	public ActorBlackboard LIDAOPJEMCN()
	{
		if (HENKCCCIONL == null)
		{
			HENKCCCIONL = GetComponent<ActorBlackboard>();
		}
		return HENKCCCIONL;
	}

	protected void HPPKLLBMNAK()
	{
		GADOOBILDBI = null;
	}

	public virtual void NPDMGKJOMDO(ulong HAFBHPDPIPK, int IMMJDDPMPDO, object LCHDHKPOFMB = null)
	{
		if (PKMOINEKCNC)
		{
			return;
		}
		this.HAFBHPDPIPK = HAFBHPDPIPK;
		this.IMMJDDPMPDO = IMMJDDPMPDO;
		GADOOBILDBI = LCHDHKPOFMB;
		if (HENKCCCIONL == null)
		{
			LIDAOPJEMCN<ActorBlackboard>().NLMNLBHEANJ();
		}
		if (LAHCGEBFMHC == null)
		{
			LAHCGEBFMHC = GetComponents<ActorBehaviour>();
		}
		if (LAHCGEBFMHC != null)
		{
			for (int i = 0; i < LAHCGEBFMHC.Length; i++)
			{
				LAHCGEBFMHC[i].NPDMGKJOMDO();
			}
		}
		PKMOINEKCNC = true;
		COMNJODKHHH();
	}

	public virtual void EFNHGIIINCJ()
	{
		if (!LBEEPJJMOLP() && LAHCGEBFMHC != null)
		{
			ActorBehaviour[] lAHCGEBFMHC = LAHCGEBFMHC;
			for (int i = 0; i < lAHCGEBFMHC.Length; i++)
			{
				lAHCGEBFMHC[i].DHOKOFBGMEO();
			}
		}
	}

	public virtual void BMGOEFGHKCE()
	{
		if (LAHCGEBFMHC != null)
		{
			ActorBehaviour[] lAHCGEBFMHC = LAHCGEBFMHC;
			for (int i = 0; i < lAHCGEBFMHC.Length; i++)
			{
				lAHCGEBFMHC[i].OJNLJMOFNAK();
			}
		}
	}

	public void MLPLHOKHBLE(MENFPKLIBDM EKKHGACDHMG)
	{
		LIDAOPJEMCN<ActorBlackboard>().MLPLHOKHBLE(EKKHGACDHMG);
	}

	public ulong AMOIHKOCEAL()
	{
		return HAFBHPDPIPK;
	}

	public virtual T LIDAOPJEMCN<T>() where T : ActorBlackboard
	{
		if (HENKCCCIONL == null)
		{
			HENKCCCIONL = GetComponent<ActorBlackboard>();
		}
		return HENKCCCIONL as T;
	}

	public virtual JCBJLMJPPFG DNHJLDIDFHK()
	{
		return JCBJLMJPPFG.Default;
	}

	public virtual bool LBEEPJJMOLP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
