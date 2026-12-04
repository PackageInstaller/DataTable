namespace IQIGame.Onigao.Game;

public interface ICFSMBlackboard
{
	BaseCFSMState CreateState(string fsmName, string name);

	BaseConditionFunc CreateConditionFunc(string fsmName, string name);

	BaseConditionFunc CreateCommonConditionFunc(string name);
}
