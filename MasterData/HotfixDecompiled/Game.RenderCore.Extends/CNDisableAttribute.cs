[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class CNDisableAttribute : PropertyAttribute
{
	public GUIContent cn_name;

	public bool disable;

	public CNDisableAttribute(string cn_name, bool disable, string tooltip = "")
	{
		this.cn_name = new GUIContent(cn_name, tooltip);
		this.disable = disable;
	}
}
