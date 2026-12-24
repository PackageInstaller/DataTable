namespace GameDevWare.Dynamic.Expressions
{
	[Flags]
	public enum TypeDiscoveryOptions
	{
		Default = 0,
		Interfaces = 2,
		GenericArguments = 4,
		KnownTypes = 8,
		DeclaringTypes = 0x10,
		All = Interfaces | GenericArguments | KnownTypes | DeclaringTypes
	}
}
