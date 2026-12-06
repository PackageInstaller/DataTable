namespace behaviac;

public class CInstanceConst<T> : CInstanceMember<T>
{
	protected T _value;

	public CInstanceConst(string typeName, string valueStr)
	{
		_value = (T)AgentMeta.ParseTypeValue(typeName, valueStr);
	}

	public override T GetValue(Agent self)
	{
		return _value;
	}

	public override void SetValue(Agent self, T value)
	{
		_value = value;
	}
}
