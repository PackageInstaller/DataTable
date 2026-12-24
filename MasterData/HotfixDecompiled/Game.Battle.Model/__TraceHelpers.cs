internal static class __TraceHelpers
{
	public static FP W_FP(FP v, int site)
	{
		long num = ExprUtility.Multiply((-959351227), (0L)) ^ v._serializedValue;
		v._serializedValue += TraceRt.WL((num), (site)) - num;
		return v;
	}

	public static TSVector W_TSVector(TSVector v, int site)
	{
		long num = ExprUtility.Multiply((-959351227), (0L)) ^ v.x._serializedValue ^ v.y._serializedValue ^ v.z._serializedValue;
		v.x._serializedValue += ExprUtility.Subtract((TraceRt.WL((num), (site))), (num));
		return v;
	}

	public static TSQuaternion W_TSQuaternion(TSQuaternion v, int site)
	{
		long num = ExprUtility.Multiply((-959351227), (0L)) ^ v.x._serializedValue ^ v.y._serializedValue ^ v.z._serializedValue ^ v.w._serializedValue;
		v.x._serializedValue += ExprUtility.Subtract((TraceRt.WL((num), (site))), (num));
		return v;
	}
}
