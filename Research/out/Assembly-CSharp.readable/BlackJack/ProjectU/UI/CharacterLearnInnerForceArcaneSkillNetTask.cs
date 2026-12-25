using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterLearnInnerForceArcaneSkillNetTask : NetWorkTaskBase
{
	public int CharId { get; private set; }

	public int SkillId { get; private set; }

	public CharacterLearnInnerForceArcaneSkillNetTask(int p1, int p2)
	{
		CharId = p1;
		SkillId = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLearnInnerForceArcaneSkillAck += OnLearnInnerForceArcaneSkill;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLearnInnerForceArcaneSkillAck -= OnLearnInnerForceArcaneSkill;
		}
	}

	private void OnLearnInnerForceArcaneSkill(int p1, int p2, int p3)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendLearnInnerForceArcaneSkillReq(CharId, SkillId);
	}
}
