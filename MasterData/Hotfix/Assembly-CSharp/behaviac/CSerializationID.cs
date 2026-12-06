using System.Runtime.InteropServices;

namespace behaviac;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct CSerializationID
{
	public CSerializationID(string id)
	{
	}
}
