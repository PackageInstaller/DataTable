namespace IQIGame.Onigao.GamePlay;

public interface IBehaviourSubject
{
	IBehaviourAgent agent { get; set; }

	bool isBehavTreeActive { get; }
}
