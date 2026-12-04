using IQIGame.Onigao.GamePlay;
using behaviac;

public class BaseEntityAgent : Agent, IBehaviourAgent
{
	public IBehaviourSubject subject { get; private set; }

	public string btName { get; set; }

	public void SetSubject(IBehaviourSubject subject)
	{
		this.subject = subject;
	}
}
