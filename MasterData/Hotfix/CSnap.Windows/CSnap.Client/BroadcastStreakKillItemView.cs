namespace CSnap.Client;

public class BroadcastStreakKillItemView : BroadcastTipItemView
{
	public override void OnEnter(ModeBroadcastPanelController.TraceData traceData)
	{
		switch (traceData.tipsConfigId)
		{
		case 600:
			if (anim != null)
			{
				anim.Play("Ani_KillFeedBack_Nml_1");
			}
			break;
		case 601:
			if (anim != null)
			{
				anim.Play("Ani_KillFeedBack_Nml_2");
			}
			break;
		case 602:
			if (anim != null)
			{
				anim.Play("Ani_KillFeedBack_Nml_3");
			}
			break;
		case 603:
			if (anim != null)
			{
				anim.Play("Ani_KillFeedBack_Nml_4");
			}
			break;
		case 604:
			if (anim != null)
			{
				anim.Play("Ani_KillFeedBack_Nml_5");
			}
			break;
		}
	}
}
