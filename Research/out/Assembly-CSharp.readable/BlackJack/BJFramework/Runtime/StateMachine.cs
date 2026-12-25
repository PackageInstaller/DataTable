namespace BlackJack.BJFramework.Runtime;

public class StateMachine
{
	public int State { get; protected set; }

	public virtual int SetStateCheck(int p1, int p2 = -1, bool p3 = false)
	{
		State = p2;
		return State;
	}

	public virtual void SetStateWithoutCheck(int p1)
	{
		State = p1;
	}

	public virtual bool EventCheck(int p1)
	{
		return SetStateCheck(p1, -1, p3: true) != -1;
	}
}
