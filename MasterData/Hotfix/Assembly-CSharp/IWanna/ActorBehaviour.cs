using UnityEngine;

namespace IWanna;

public abstract class ActorBehaviour : MonoBehaviour
{
	private Actor EEEDHAJELCN;

	private ActorBlackboard HENKCCCIONL;

	protected DEOIBHBBLMJ GONFFBPLNAK => HENKCCCIONL.GONFFBPLNAK;

	protected DEOIBHBBLMJ EMLIFKNOFMP => AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ.StageDB;

	public virtual void HDNOFAGNPLN()
	{
	}

	public virtual void NPDMGKJOMDO()
	{
		if (EEEDHAJELCN == null)
		{
			PJOPLFMLOPC<Actor>();
		}
		if (HENKCCCIONL == null)
		{
			LIDAOPJEMCN<ActorBlackboard>();
		}
		HENKCCCIONL.HKCHMLJEDBH(HBLIGMPPIDN);
	}

	public virtual void FCMGFOMDCKJ()
	{
	}

	public Actor PJOPLFMLOPC()
	{
		if (EEEDHAJELCN == null)
		{
			EEEDHAJELCN = GetComponent<Actor>();
		}
		return EEEDHAJELCN;
	}

	public T PJOPLFMLOPC<T>() where T : Actor
	{
		if (EEEDHAJELCN == null)
		{
			EEEDHAJELCN = GetComponent<Actor>();
		}
		return EEEDHAJELCN as T;
	}

	public T LIDAOPJEMCN<T>() where T : ActorBlackboard
	{
		if (HENKCCCIONL == null)
		{
			HENKCCCIONL = GetComponent<ActorBlackboard>();
		}
		return HENKCCCIONL as T;
	}

	public virtual void DHOKOFBGMEO()
	{
	}

	public virtual void OJNLJMOFNAK()
	{
	}

	public ActorBlackboard LIDAOPJEMCN()
	{
		if (HENKCCCIONL == null)
		{
			HENKCCCIONL = GetComponent<ActorBlackboard>();
		}
		return HENKCCCIONL;
	}

	protected ActorBehaviour()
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

	public virtual void BAIGHMCKJAF()
	{
	}

	public virtual void PGONHEDEIGL()
	{
	}

	public virtual void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
	}
}
