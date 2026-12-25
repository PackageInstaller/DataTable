namespace behaviac;

public class CMemberProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(Agent p1, T p2);

	public delegate T GetFunctionPointer(Agent p1);

	private SetFunctionPointer _0024Lb;

	private GetFunctionPointer _0024mb;

	public CMemberProperty(string p1, SetFunctionPointer p2, GetFunctionPointer p3)
		: base(p1)
	{
		_0024Lb = p2;
		_0024mb = p3;
	}

	public override T _0024Pzc(Agent p1)
	{
		return _0024mb(p1);
	}

	public override void _0024Lzc(Agent p1, T p2)
	{
		_0024Lb(p1, p2);
	}
}
