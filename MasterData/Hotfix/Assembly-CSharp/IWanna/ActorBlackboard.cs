using System;
using UnityEngine;

namespace IWanna;

[DisallowMultipleComponent]
public class ActorBlackboard : MonoBehaviour
{
	public delegate void HKNHIPLDFBJ(MENFPKLIBDM ACCGGGPIHAM);

	private Actor EEEDHAJELCN;

	private DEOIBHBBLMJ FNAFFCKJOMC;

	public HKNHIPLDFBJ mCommandHandler;

	protected DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.StageDB;

	public DEOIBHBBLMJ GONFFBPLNAK => FNAFFCKJOMC;

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBB*/;
		}
		set
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBE*/;
		}
	}

	public Quaternion MBBACMGANGM
	{
		get
		{
			return transform.rotation;
		}
		set
		{
			transform.rotation = value;
		}
	}

	public Vector3 KEDKDBNFCJF
	{
		get
		{
			return MBBACMGANGM * Vector3.forward;
		}
		set
		{
			Quaternion quaternion = Quaternion.FromToRotation(KEDKDBNFCJF, value);
			MBBACMGANGM = quaternion * MBBACMGANGM;
		}
	}

	public virtual Vector3 LCHBPNMACIJ
	{
		get
		{
			return MBBACMGANGM * Vector3.up;
		}
		set
		{
			Quaternion quaternion = Quaternion.FromToRotation(LCHBPNMACIJ, value);
			MBBACMGANGM = quaternion * MBBACMGANGM;
		}
	}

	public Vector3 DOOABEABNIE => transform.right;

	public virtual void NLMNLBHEANJ()
	{
		FNAFFCKJOMC = BFBOFABHFJK.KIOMHMGBHLJ<DEOIBHBBLMJ>();
		CLDCGOOKHAA();
		NFEJHMJPEGH();
		DOOCCEOCFCO();
	}

	public virtual void AKFPCPCLCHE()
	{
	}

	public T PJOPLFMLOPC<T>() where T : Actor
	{
		Actor actor = PJOPLFMLOPC();
		if (actor != null)
		{
			return actor as T;
		}
		return null;
	}

	public ActorBlackboard()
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

	public virtual void OKDDMDOJMEO()
	{
	}

	public virtual void FKBEHNIDJED()
	{
	}

	protected virtual void CLDCGOOKHAA()
	{
	}

	public virtual bool ANJFLEAKJGD()
	{
		if (!GONFFBPLNAK.FECPDCGHPEG("ENUM_ACTORSTATUS"))
		{
			return false;
		}
		if (GONFFBPLNAK.PJJMNKGBKFB<HMGDKFBKKEK>("ENUM_ACTORSTATUS") == HMGDKFBKKEK.Wait_Dispose)
		{
			return true;
		}
		return false;
	}

	public void HKCHMLJEDBH(HKNHIPLDFBJ JJKNCOLEFOO)
	{
		mCommandHandler = (HKNHIPLDFBJ)Delegate.Combine(mCommandHandler, JJKNCOLEFOO);
	}

	protected virtual void DOOCCEOCFCO()
	{
	}

	public void MLPLHOKHBLE(MENFPKLIBDM EKKHGACDHMG)
	{
		mCommandHandler?.Invoke(EKKHGACDHMG);
		KPDPAEHDFBD.IMEHFOJFKKB.MGBABOEPEIH(EKKHGACDHMG);
	}

	public Actor PJOPLFMLOPC()
	{
		if (EEEDHAJELCN == null)
		{
			EEEDHAJELCN = GetComponent<Actor>();
		}
		return EEEDHAJELCN;
	}

	public static Vector3 FBAEBGJNMOO(Vector3 PNAPPADAJEN, float PNCCNNBDCBN)
	{
		PNAPPADAJEN.x *= PNCCNNBDCBN;
		PNAPPADAJEN.y *= PNCCNNBDCBN;
		PNAPPADAJEN.z *= PNCCNNBDCBN;
		return PNAPPADAJEN;
	}

	protected virtual void NFEJHMJPEGH()
	{
		GONFFBPLNAK.GADGCNEMIBJ("ENUM_ACTORSTATUS", HMGDKFBKKEK.Init);
	}

	public DEOIBHBBLMJ BDGPOBBPHJH()
	{
		return GONFFBPLNAK;
	}
}
