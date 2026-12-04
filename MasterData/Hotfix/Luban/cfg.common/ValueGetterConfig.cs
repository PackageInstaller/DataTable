using Luban.Serialization;

namespace cfg.common;

public sealed class ValueGetterConfig : BeanBase
{
	public readonly int Id;

	public readonly int ParamAIsProperty;

	public readonly int ParamA;

	public readonly int ParamBIsProperty;

	public readonly int ParamB;

	public readonly int ParamCIsProperty;

	public readonly int ParamC;

	public readonly int ParamDIsProperty;

	public readonly int ParamD;

	public const int __ID__ = -159060261;

	public ValueGetterConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ParamAIsProperty = _buf.ReadInt();
		ParamA = _buf.ReadInt();
		ParamBIsProperty = _buf.ReadInt();
		ParamB = _buf.ReadInt();
		ParamCIsProperty = _buf.ReadInt();
		ParamC = _buf.ReadInt();
		ParamDIsProperty = _buf.ReadInt();
		ParamD = _buf.ReadInt();
	}

	public static ValueGetterConfig DeserializeValueGetterConfig(ByteBuf _buf)
	{
		return new ValueGetterConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -159060261;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",paramAIsProperty:" + ParamAIsProperty + ",paramA:" + ParamA + ",ParamBIsProperty:" + ParamBIsProperty + ",paramB:" + ParamB + ",ParamCIsProperty:" + ParamCIsProperty + ",ParamC:" + ParamC + ",ParamDIsProperty:" + ParamDIsProperty + ",ParamD:" + ParamD + ",}";
	}
}
