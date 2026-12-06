using System.ComponentModel;
using System.Globalization;
using UnityEngine;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-创建召唤物")]
public class DarKovSkillSummonAsset : DarKovPlayableAssetBase<DarKovSkillSummonTask>
{
	public uint SummonId;

	public uint BornPointId;

	public Vector3 Offset;

	public override string ClipName => "创建召唤物";

	public override string NDOOMPLEEBK()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4}", SummonId, BornPointId, (int)(Offset.x * 100f), (int)(Offset.y * 100f), (int)(Offset.z * 100f));
	}
}
