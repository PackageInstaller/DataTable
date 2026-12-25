using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FunctionLockType
{
	[OriginalName("FunctionLockType_None")]
	FunctionLockType_None,
	[OriginalName("FunctionLockType_UIStateLock")]
	FunctionLockType_UIStateLock,
	[OriginalName("FunctionLockType_Hide")]
	FunctionLockType_Hide
}
