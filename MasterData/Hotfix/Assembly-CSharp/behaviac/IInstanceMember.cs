namespace behaviac;

public interface IInstanceMember
{
	int GetCount(Agent self);

	void SetValue(Agent self, IInstanceMember right, int index);

	object GetValueObject(Agent self);

	void SetValue(Agent self, object value);

	void SetValue(Agent self, IInstanceMember right);

	void SetValueAs(Agent self, IInstanceMember right);

	bool Compare(Agent self, IInstanceMember right, EOperatorType comparisonType);

	void Compute(Agent self, IInstanceMember right1, IInstanceMember right2, EOperatorType computeType);

	void Run(Agent self);
}
