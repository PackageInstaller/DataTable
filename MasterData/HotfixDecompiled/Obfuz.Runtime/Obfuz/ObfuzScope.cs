namespace Obfuz
{
	[Flags]
	public enum ObfuzScope
	{
		None = 0,
		TypeName = 1,
		Field = 2,
		MethodName = 4,
		MethodParameter = 8,
		MethodBody = 0x10,
		Method = MethodName | MethodParameter | MethodBody,
		PropertyName = 0x20,
		PropertyGetterSetterName = 0x40,
		Property = PropertyName | PropertyGetterSetterName,
		EventName = 0x100,
		EventAddRemoveFireName = 0x200,
		Event = PropertyGetterSetterName | EventName,
		Module = 0x1000,
		All = Method | Property | TypeName | Field | EventName
	}
}
