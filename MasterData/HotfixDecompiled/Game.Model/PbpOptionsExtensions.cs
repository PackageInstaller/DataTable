public static class PbpOptionsExtensions
{
	public static readonly RepeatedExtension<Google.Protobuf.Reflection.FileOptions, string> PbpInclude = new RepeatedExtension<Google.Protobuf.Reflection.FileOptions, string>(51234, FieldCodec.ForString(((uint)(409874))));

	public static readonly RepeatedExtension<Google.Protobuf.Reflection.FileOptions, string> PbpCustomCode = new RepeatedExtension<Google.Protobuf.Reflection.FileOptions, string>(51235, FieldCodec.ForString(((uint)409882)));

	public static readonly Extension<MessageOptions, bool> PbpCreate = new Extension<MessageOptions, bool>(51236, FieldCodec.ForBool(((uint)(409888)), (((byte)(0))) != 0));

	public static readonly Extension<MessageOptions, bool> PbpEmbeddedMeta = new Extension<MessageOptions, bool>(ExprUtility.Multiply((1990510607), (-921872245)), FieldCodec.ForBool(((uint)(409896)), (((byte)(0))) != 0));

	public static readonly Extension<MessageOptions, bool> PbpPublicMember = new Extension<MessageOptions, bool>(ExprUtility.Add((510439385), (-510388147)), FieldCodec.ForBool(((uint)ExprUtility.Add((-1054659469), (1055069373))), (((byte)(0))) != 0));

	public static readonly Extension<MessageOptions, bool> PbpSkipMagic = new Extension<MessageOptions, bool>(51239, FieldCodec.ForBool(((uint)409912), (((byte)(0))) != 0));

	public static readonly Extension<FieldOptions, string> PbpLen = new Extension<FieldOptions, string>(ExprUtility.Multiply((1990510607), (-921872245)), FieldCodec.ForString(((uint)ExprUtility.Xor((1316034685), (1316444503))), (string)("")));

	public static readonly Extension<FieldOptions, string> PbpNum = new Extension<FieldOptions, string>(51238, FieldCodec.ForString(((uint)409906), (string)("")));

	public static readonly Extension<FieldOptions, bool> PbpFix = new Extension<FieldOptions, bool>(51239, FieldCodec.ForBool(((uint)409912), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
}
