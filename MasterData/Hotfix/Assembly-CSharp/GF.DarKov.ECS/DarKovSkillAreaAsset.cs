using System.ComponentModel;
using UnityEngine;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-创建地格区域")]
public class DarKovSkillAreaAsset : DarKovPlayableAssetBase<DarKovSkillAreaTask>
{
	public uint LifeTime;

	public uint AreaId;

	public DPKLNJOEOHC ChooseType;

	public uint BornPointId;

	public Vector3 Offset;

	public override string ClipName => "创建地格区域";

	public override string NDOOMPLEEBK()
	{
		return $"{AreaId},{LifeTime},{(int)ChooseType},{BornPointId},{(int)(Offset.x * 100f)},{(int)(Offset.y * 100f)},{(int)(Offset.z * 100f)}";
	}
}
