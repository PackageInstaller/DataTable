namespace behaviac;

public interface IComputeValue
{
}
public interface IComputeValue<T> : IComputeValue
{
	T Add(T opr1, T opr2);

	T Sub(T opr1, T opr2);

	T Mul(T opr1, T opr2);

	T Div(T opr1, T opr2);
}
