namespace Azur.Gameplay.WorldGraph;

public class GraphOwnerAnimSetBoolParam : GraphOwnerAnimSetParamBase
{
	public int animKey;

	public bool animBool;

	public override EGraphAnimOperateType GraphAnimOperateType()
	{
		return EGraphAnimOperateType.SetBoolParam;
	}

	protected override void OnClear()
	{
		base.OnClear();
		animKey = 0;
		animBool = false;
	}
}
