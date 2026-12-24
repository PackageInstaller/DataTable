[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class CNNameAttribute : PropertyAttribute
{
	public GUIContent cn_name;

	public CNNameAttribute(string cn_name, string tooltip = "")
	{
		this.cn_name = new GUIContent(cn_name, tooltip);
	}
}
