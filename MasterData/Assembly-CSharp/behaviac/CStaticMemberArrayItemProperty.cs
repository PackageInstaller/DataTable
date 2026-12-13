namespace behaviac;

public class CStaticMemberArrayItemProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(T _1, int _1);

	public delegate T GetFunctionPointer(int _1);

	private SetFunctionPointer _0024Kb;

	private GetFunctionPointer _0024lb;

	public CStaticMemberArrayItemProperty(string _1, SetFunctionPointer _1, GetFunctionPointer _1)
		: base(_1)
	{
		_0024Kb = _1;
		_0024lb = _1;
	}

	public override T _0024zTc(Agent _1, int _1)
	{
		return _0024lb(_1);
	}

	public override void _0024yTc(Agent _1, T _1, int _1)
	{
		_0024Kb(_1, _1);
	}
}
