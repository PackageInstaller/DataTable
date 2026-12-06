using System.ComponentModel;
using System.Globalization;
using UnityEngine;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-创建元素地格")]
public class DarKovSkillGridAsset : DarKovPlayableAssetBase<DarKovSkillGridTask>
{
	public enum IBCOELICJPH
	{
		Cube = 0,
		Cylinder = 2,
		Sector = 4
	}

	public uint CellId;

	public uint Lifetime;

	public IBCOELICJPH Shape;

	public Vector3 Size;

	public DPKLNJOEOHC ChooseType;

	public Vector3 Offset;

	public override string ClipName => "创建元素地格";

	public override string NDOOMPLEEBK()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", CellId, Lifetime, (int)Shape, (int)(Size.x * 100f), (int)(Size.y * 100f), (int)(Size.z * 100f), (int)ChooseType, (int)(Offset.x * 100f), (int)(Offset.y * 100f), (int)(Offset.z * 100f));
	}
}
