namespace Sirenix.OdinInspector
{
	[DontApplyToListElements]
	[Conditional("UNITY_EDITOR")]
	[AttributeUsage(AttributeTargets.All)]
	public class HideInInlineEditorsAttribute : Attribute
	{
	}
}
