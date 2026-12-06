namespace behaviac;

public interface IMethod : IInstanceMember
{
	IMethod Clone();

	void Load(string instance, string[] paramStrs);

	IValue GetIValue(Agent self);

	IValue GetIValue(Agent self, IInstanceMember firstParam);

	void SetTaskParams(Agent self, BehaviorTreeTask treeTask);
}
