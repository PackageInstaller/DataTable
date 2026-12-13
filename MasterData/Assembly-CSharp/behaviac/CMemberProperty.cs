namespace behaviac;

public class CMemberProperty<T> : CProperty<T>
{
	public delegate void SetFunctionPointer(Agent _1, T _1);

	public delegate T GetFunctionPointer(Agent _1);

	private SetFunctionPointer _0024Lb;

	private GetFunctionPointer _0024mb;

	public CMemberProperty(string _1, SetFunctionPointer _1, GetFunctionPointer _1)
		: base(_1)
	{
		_0024Lb = _1;
		_0024mb = _1;
	}

	public override T _0024Uyc(Agent _1)
	{
		return _0024mb(_1);
	}

	public override void _0024Qyc(Agent _1, T _1)
	{
		_0024Lb(_1, _1);
	}
}
