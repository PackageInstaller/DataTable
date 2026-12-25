namespace behaviac;

public class CMemberArrayItemProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(Agent p1, T p2, int p3);

	public delegate T GetFunctionPointer(Agent p1, int p2);

	private SetFunctionPointer _0024Mb;

	private GetFunctionPointer _0024nb;

	public CMemberArrayItemProperty(string p1, SetFunctionPointer p2, GetFunctionPointer p3)
		: base(p1)
	{
		_0024Mb = p2;
		_0024nb = p3;
	}

	public override T _0024qzc(Agent p1, int p2)
	{
		return _0024nb(p1, p2);
	}

	public override void _0024pzc(Agent p1, T p2, int p3)
	{
		_0024Mb(p1, p2, p3);
	}
}
