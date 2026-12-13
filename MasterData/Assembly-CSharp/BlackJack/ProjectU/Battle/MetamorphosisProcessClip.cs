using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class MetamorphosisProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		base.OnStartClip();
		ActionProcessMetamorphosis actionProcessMetamorphosis = m_actionProcess as ActionProcessMetamorphosis;
		BattleSceneActorMultiForm battleSceneActorMultiForm = BattleSceneActorManager.Instance.GetSceneActor(m_actionProcess.m_owner._0024EbC()) as BattleSceneActorMultiForm;
		if (battleSceneActorMultiForm != null)
		{
			battleSceneActorMultiForm.ChangeForm(actionProcessMetamorphosis.Morph);
		}
		End();
	}
}
