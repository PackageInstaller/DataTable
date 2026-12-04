using System.Collections.Generic;

namespace CustomGamePlay;

public class Interact_NewConfig : InteractSpawnDataBase
{
	public int CheckBoxType;

	public Seliz_float3 Center;

	public float Radius;

	public Seliz_float3 Size;

	public bool IsDynamicNav;

	public bool IsDynamicInteract;

	public Seliz_float3 EffectScaleRatio = new Seliz_float3(1f, 1f, 1f);

	public int SubInstanceId;

	public int AutoAirBoxId = -1;

	public int TeamId = -1;

	public List<Seliz_float2> IrregularPoints;

	public Seliz_float3 TargetPosition;

	public Seliz_float3 TargetRotation;
}
