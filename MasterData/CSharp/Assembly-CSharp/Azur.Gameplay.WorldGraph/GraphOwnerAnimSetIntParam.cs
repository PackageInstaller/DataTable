namespace Azur.Gameplay.WorldGraph;

public class GraphOwnerAnimSetIntParam : GraphOwnerAnimSetParamBase
{
	public int animKey;

	public int animInt;

	public override EGraphAnimOperateType GraphAnimOperateType()
	{
		return EGraphAnimOperateType.SetIntParam;
	}

	protected override void OnClear()
	{
		base.OnClear();
		animKey = 0;
		animInt = 0;
	}
}
