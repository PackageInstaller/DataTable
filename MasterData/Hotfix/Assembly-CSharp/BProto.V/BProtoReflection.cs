using System;
using Google.Protobuf.Reflection;

namespace BProto.V;

public static class BProtoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static BProtoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("Chdwcm90by9iYXNlL0JQcm90by5wcm90bxIFbXNnX3YiKgoHVmVjdG9yMxIJ" + "CgF4GAEgASgCEgkKAXkYAiABKAISCQoBehgDIAEoAiJwCghDU19MT0dJThIO" + "CgZ1c2VySWQYASABKAUSDgoGbGluZU5vGAIgASgFEhEKCXNlc3Npb25JZBgD" + "IAEoCRINCgV0b2tlbhgEIAEoCRIQCghhbnRpQWRkaRgFIAEoBRIQCghkZXZp" + "Y2VJRBgNIAEoCSJvCghTQ19MT0dJThILCgNyZXQYASABKAUSCwoDbXNnGAIg" + "ASgJEhAKCHZlcnNpb25zGAMgAygJEhYKDmJ1bmRsZVZlcnNpb25zGAQgASgJ" + "Eg8KB3Nlc3Npb24YBSABKAkSDgoGdXNlcklkGAYgASgFIhYKB1NDX0tJQ0sS" + "CwoDbXNnGAEgASgJIjIKD1NDX05vdGlmaWNhdGlvbhIMCgRUeXBlGAEgASgF" + "EhEKCVRpbWVzdGFtcBgCIAEoAyIyCg9SZWxpbmtQbGF5ZXJSZXESDgoGdXNl" + "cklkGAEgASgFEg8KB3Nlc3Npb24YAiABKAkiQgoPUmVsaW5rUGxheWVyUmVw" + "Eg4KBnJlc3VsdBgBIAEoBRIOCgZ1c2VySWQYAiABKAUSDwoHc2Vzc2lvbhgD" + "IAEoCSqGAwoDQ21kEhEKDUdBVEVfQ1NfTE9HSU4QABIRCg1HQVRFX1NDX0xP" + "R0lOEAESEAoMR0FURV9TQ19LSUNLEAISGQoVR0FURV9DU19SRUxJTktfUExB" + "WUVSEAQSGQoVR0FURV9TQ19SRUxJTktfUExBWUVSEAUSHAoYR0FURV9TQ19U" + "QVNLX0NPTkRfVVBEQVRFEAoSGAoUR0FURV9TQ19OT1RJRklDQVRJT04QFhIb" + "ChdHQVRFX0NTX01PRElGWV9BTlRJQURESRBVEhsKF0dBVEVfU0NfTk9USUZZ" + "X0FOVElBRERJEFYSFAoPQkFUVExFX0NTX0xPR0lOENwBEhQKD0JBVFRMRV9T" + "Q19MT0dJThDdARIbChZCQVRUTEVfQ1NfUkVBRFlUT1NUQVJUEN8BEhgKE0JB" + "VFRMRV9TQ19TWU5DU1RBUlQQ4AESFgoRQkFUVExFX0NTX0FDVElPTlMQ4QES" + "GgoVQkFUVExFX1NDX1BBQ0tFREZSQU1FEOIBEggKA01BWBDoByo9Cg1BTlRJ" + "QURESV9UWVBFEggKBE5PTkUQABIJCgVHVUVTVBABEgwKCFRFRU5BR0VSEAIS" + "CQoFQURVTFQQAyrEAQoJRVJST1JDT0RFEgkKBUJFR0lOEAASCwoHU1VDQ0VT" + "UxABEhcKEkxPR0lOX1JFVFVSTl9USVRMRRD7AxIYChNHQVRFX0xJTkVfUkVE" + "SVJFRUNUEPAHEhMKDkdBVEVfTElORV9GVUxMEPEHEhwKF0dBVEVfTElORV9G" + "T1JCSURfQ0hBTkdFEPIHEhkKFEdBVEVfTElORV9OT05FX0xJTkVTEPMHEh4K" + "GVNDRU5FX1JFUVVFU1RfTE9HSU5fRVJST1IQsQlCKFobZ2FtZV9zZXJ2ZXIv" + "cGtnL3Byb3RvL21zZ192qgIIQlByb3RvLlZiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[3]
		{
			typeof(Cmd),
			typeof(ANTIADDI_TYPE),
			typeof(ERRORCODE)
		}, new GeneratedClrTypeInfo[7]
		{
			new GeneratedClrTypeInfo(typeof(Vector3), Vector3.Parser, new string[3] { "X", "Y", "Z" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CS_LOGIN), CS_LOGIN.Parser, new string[6] { "UserId", "LineNo", "SessionId", "Token", "AntiAddi", "DeviceID" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_LOGIN), SC_LOGIN.Parser, new string[6] { "Ret", "Msg", "Versions", "BundleVersions", "Session", "UserId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_KICK), SC_KICK.Parser, new string[1] { "Msg" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SC_Notification), SC_Notification.Parser, new string[2] { "Type", "Timestamp" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RelinkPlayerReq), RelinkPlayerReq.Parser, new string[2] { "UserId", "Session" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(RelinkPlayerRep), RelinkPlayerRep.Parser, new string[3] { "Result", "UserId", "Session" }, null, null, null)
		}));
	}
}
