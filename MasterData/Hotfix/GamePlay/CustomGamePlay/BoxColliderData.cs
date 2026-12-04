namespace CustomGamePlay;

public class BoxColliderData
{
	public bool IsTrigger;

	public Seliz_float3 Center;

	public Seliz_float3 Size;

	public BoxColliderData()
	{
	}

	public BoxColliderData(bool bIsTrigger, Seliz_float3 center, Seliz_float3 size)
	{
		IsTrigger = bIsTrigger;
		Center = center;
		Size = size;
	}
}
