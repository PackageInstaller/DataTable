namespace Azur.Gameplay.WorldGraph;

public class SendEventComponentInitData : GraphOperateData
{
	public int rid;

	protected override void OnClear()
	{
		rid = 0;
	}

	public override EOperateType GetOperateType()
	{
		return EOperateType.GraphSendEvent;
	}
}
