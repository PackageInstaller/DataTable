namespace behaviac;

public interface IProperty
{
	string Name { get; }

	void SetValue(Agent self, IInstanceMember right);

	void SetValueFromString(Agent self, string valueStr);

	object GetValueObject(Agent self);

	object GetValueObject(Agent self, int index);

	IInstanceMember CreateInstance(string instance, IInstanceMember indexMember);

	IValue CreateIValue();
}
