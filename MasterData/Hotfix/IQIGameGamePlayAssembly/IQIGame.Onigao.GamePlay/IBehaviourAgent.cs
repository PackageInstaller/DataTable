namespace IQIGame.Onigao.GamePlay;

public interface IBehaviourAgent
{
	IBehaviourSubject subject { get; }

	string btName { get; set; }

	void SetSubject(IBehaviourSubject subject);
}
