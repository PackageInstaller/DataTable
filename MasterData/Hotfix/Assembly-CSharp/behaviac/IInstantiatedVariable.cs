namespace behaviac;

public interface IInstantiatedVariable
{
	string Name { get; }

	object GetValueObject(Agent self);

	object GetValueObject(Agent self, int index);

	void SetValueFromString(Agent self, string valueStr);

	void SetValue(Agent self, object value);

	void SetValue(Agent self, object value, int index);

	void Log(Agent self);

	IInstantiatedVariable clone();

	void CopyTo(Agent pAgent);

	void Save(ISerializableNode node);
}
