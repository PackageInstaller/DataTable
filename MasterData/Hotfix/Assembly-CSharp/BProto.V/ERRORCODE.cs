using Google.Protobuf.Reflection;

namespace BProto.V;

public enum ERRORCODE
{
	[OriginalName("BEGIN")]
	Begin = 0,
	[OriginalName("SUCCESS")]
	Success = 1,
	[OriginalName("LOGIN_RETURN_TITLE")]
	LoginReturnTitle = 507,
	[OriginalName("GATE_LINE_REDIREECT")]
	GateLineRedireect = 1008,
	[OriginalName("GATE_LINE_FULL")]
	GateLineFull = 1009,
	[OriginalName("GATE_LINE_FORBID_CHANGE")]
	GateLineForbidChange = 1010,
	[OriginalName("GATE_LINE_NONE_LINES")]
	GateLineNoneLines = 1011,
	[OriginalName("SCENE_REQUEST_LOGIN_ERROR")]
	SceneRequestLoginError = 1201
}
