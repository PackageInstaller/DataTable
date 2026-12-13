using System;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public static class GameFunctionLockReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static GameFunctionLockReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("\r\n            ChZHYW1lRnVuY3Rpb25Mb2NrLnByb3RvEhtCbGFja0phY2suUHJvamVjdFUu\r\n            UHJvdG9jb2wibwobTG9ja2VkR2FtZUZ1bmN0aW9uVXBkYXRlTnRmElAKFUxv\r\n            Y2tlZEdhbWVGdWN0aW9uTGlzdBgBIAMoCzIxLkJsYWNrSmFjay5Qcm9qZWN0\r\n            VS5Qcm90b2NvbC5Qcm9Mb2NrZWRHYW1lRnVjdGlvbiJyChRQcm9Mb2NrZWRH\r\n            YW1lRnVjdGlvbhIUCgxHYW1lRnVuY3Rpb24YASABKAUSRAoJUGFyYW1MaXN0\r\n            GAIgAygLMjEuQmxhY2tKYWNrLlByb2plY3RVLlByb3RvY29sLlByb0xvY2tH\r\n            YW1lRnVuY1BhcmFtIi4KFFByb0xvY2tHYW1lRnVuY1BhcmFtEgoKAlAxGAEg\r\n            ASgFEgoKAlAyGAIgAygJYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(LockedGameFunctionUpdateNtf), LockedGameFunctionUpdateNtf.Parser, new string[1] { "LockedGameFuctionList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProLockedGameFuction), ProLockedGameFuction.Parser, new string[2] { "GameFunction", "ParamList" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(ProLockGameFuncParam), ProLockGameFuncParam.Parser, new string[2] { "P1", "P2" }, null, null, null)
		}));
	}
}
