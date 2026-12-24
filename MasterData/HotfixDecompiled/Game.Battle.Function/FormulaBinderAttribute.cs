[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class FormulaBinderAttribute : BaseAttribute
{
	public EExpression Id;

	public FormulaBinderAttribute(EExpression id)
	{
		Id = id;
	}
}
