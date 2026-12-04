using System;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public static class MissionReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static MissionReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChVtZXNzYWdlL21pc3Npb24ucHJvdG8SC3Byb3RvX2NzbXNnGhRvYmplY3Qv" + "bWlzc2lvbi5wcm90byJEChNTQ19Ob3RpZnlBbGxNaXNzaW9uEi0KCG1pc3Np" + "b25zGAEgAygLMhsucHJvdG9fb2JqZWN0Lk1pc3Npb25DbGllbnQiQgoRU0Nf" + "Tm90aWZ5TWlzc2lvbnMSLQoIbWlzc2lvbnMYASADKAsyGy5wcm90b19vYmpl" + "Y3QuTWlzc2lvbkNsaWVudEIWWhRweC9wcm90by9wcm90b19jc21zZ2IGcHJv" + "dG8z"), new FileDescriptor[1] { ProtoObject.MissionReflection.Descriptor }, new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[2]
		{
			new GeneratedClrTypeInfo(typeof(SC_NotifyAllMission), SC_NotifyAllMission.Parser, new string[1] { "Missions" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_NotifyMissions), SC_NotifyMissions.Parser, new string[1] { "Missions" }, null, null, null)
		}));
	}
}
