namespace BlackJack.BJFramework.Runtime;

public class StateMachine
{
	public int State { get; protected set; }

	public virtual int SetStateCheck(int _1, int _1 = -1, bool _1 = false)
	{
		State = _1;
		return State;
	}

	public virtual void SetStateWithoutCheck(int _1)
	{
		State = _1;
	}

	public virtual bool EventCheck(int _1)
	{
		return SetStateCheck(_1, -1, _1: true) != -1;
	}
}
