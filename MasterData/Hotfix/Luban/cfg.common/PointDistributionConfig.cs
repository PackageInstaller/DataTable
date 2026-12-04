using Luban.Serialization;

namespace cfg.common;

public sealed class PointDistributionConfig : BeanBase
{
	public readonly int Id;

	public readonly int CenterType;

	public readonly Vec3 CenterParam;

	public readonly int TimeOffsetParam;

	public readonly int Coordinates;

	public readonly Vec3 CenterOffset;

	public readonly int GenerationNum;

	public readonly int DistributionType;

	public readonly int ParamA;

	public readonly int ParamB;

	public readonly int ParamC;

	public readonly int ParamD;

	public readonly int RuleType;

	public readonly int RuleParamA;

	public readonly int RuleParamB;

	public readonly int SortType;

	public readonly int SortParamA;

	public readonly int SortParamB;

	public const int __ID__ = -451021453;

	public PointDistributionConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		CenterType = _buf.ReadInt();
		CenterParam = Vec3.DeserializeVec3(_buf);
		TimeOffsetParam = _buf.ReadInt();
		Coordinates = _buf.ReadInt();
		CenterOffset = Vec3.DeserializeVec3(_buf);
		GenerationNum = _buf.ReadInt();
		DistributionType = _buf.ReadInt();
		ParamA = _buf.ReadInt();
		ParamB = _buf.ReadInt();
		ParamC = _buf.ReadInt();
		ParamD = _buf.ReadInt();
		RuleType = _buf.ReadInt();
		RuleParamA = _buf.ReadInt();
		RuleParamB = _buf.ReadInt();
		SortType = _buf.ReadInt();
		SortParamA = _buf.ReadInt();
		SortParamB = _buf.ReadInt();
	}

	public static PointDistributionConfig DeserializePointDistributionConfig(ByteBuf _buf)
	{
		return new PointDistributionConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -451021453;
	}

	public void ResolveRef(Tables tables)
	{
		CenterParam?.ResolveRef(tables);
		CenterOffset?.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",centerType:" + CenterType + ",centerParam:" + CenterParam?.ToString() + ",timeOffsetParam:" + TimeOffsetParam + ",coordinates:" + Coordinates + ",centerOffset:" + CenterOffset?.ToString() + ",generationNum:" + GenerationNum + ",distributionType:" + DistributionType + ",paramA:" + ParamA + ",paramB:" + ParamB + ",paramC:" + ParamC + ",paramD:" + ParamD + ",ruleType:" + RuleType + ",ruleParamA:" + RuleParamA + ",ruleParamB:" + RuleParamB + ",sortType:" + SortType + ",sortParamA:" + SortParamA + ",sortParamB:" + SortParamB + ",}";
	}
}
