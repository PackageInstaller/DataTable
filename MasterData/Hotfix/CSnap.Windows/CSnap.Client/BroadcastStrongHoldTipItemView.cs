namespace CSnap.Client;

public class BroadcastStrongHoldTipItemView : BroadcastTipItemView
{
	public UITextMeshPro txtDifficult;

	public override void OnEnter(ModeBroadcastPanelController.TraceData traceData)
	{
		base.OnEnter(traceData);
		if (traceData != null && traceData.tbTipConfig != null && txtDifficult != null)
		{
			switch (traceData.iParam1)
			{
			case 1:
				txtDifficult.SetText(110029uL);
				break;
			case 2:
				txtDifficult.SetText(110030uL);
				break;
			case 3:
				txtDifficult.SetText(110031uL);
				break;
			default:
				txtDifficult.SetText("");
				break;
			}
		}
	}
}
