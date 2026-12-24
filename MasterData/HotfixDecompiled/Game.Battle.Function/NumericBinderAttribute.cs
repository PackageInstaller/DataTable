[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class NumericBinderAttribute : BaseAttribute
{
	public ENumericId Id;

	public NumericBinderAttribute(ENumericId id)
	{
		Id = id;
	}
}
