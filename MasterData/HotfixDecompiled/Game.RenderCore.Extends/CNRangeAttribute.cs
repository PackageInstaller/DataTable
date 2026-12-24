[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class CNRangeAttribute : PropertyAttribute
{
	public GUIContent cn_name;

	public float min;

	public float max;

	public CNRangeAttribute(string cn_name, float min, float max, string tooltip = "")
	{
		this.cn_name = new GUIContent(cn_name, tooltip);
		this.min = min;
		this.max = max;
	}
}
