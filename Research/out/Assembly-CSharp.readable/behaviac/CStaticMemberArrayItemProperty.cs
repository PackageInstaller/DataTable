namespace behaviac;

public class CStaticMemberArrayItemProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(T p1, int p2);

	public delegate T GetFunctionPointer(int p1);

	private SetFunctionPointer _0024Kb;

	private GetFunctionPointer _0024lb;

	public CStaticMemberArrayItemProperty(string p1, SetFunctionPointer p2, GetFunctionPointer p3)
		: base(p1)
	{
		_0024Kb = p2;
		_0024lb = p3;
	}

	public override T _0024qzc(Agent p1, int p2)
	{
		return _0024lb(p2);
	}

	public override void _0024pzc(Agent p1, T p2, int p3)
	{
		_0024Kb(p2, p3);
	}
}
