namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(/*Could not decode attribute arguments.*/)]
internal sealed class DynamicallyAccessedMembersAttribute : Attribute
{
	public DynamicallyAccessedMemberTypes MemberTypes { get; }

	public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes)
	{
		MemberTypes = memberTypes;
	}
}
