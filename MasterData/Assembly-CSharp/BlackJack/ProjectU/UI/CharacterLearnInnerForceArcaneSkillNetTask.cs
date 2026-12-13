using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterLearnInnerForceArcaneSkillNetTask : NetWorkTaskBase
{
	public int CharId { get; private set; }

	public int SkillId { get; private set; }

	public CharacterLearnInnerForceArcaneSkillNetTask(int _1, int _1)
	{
		CharId = _1;
		SkillId = _1;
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

	private void OnLearnInnerForceArcaneSkill(int _1, int _1, int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendLearnInnerForceArcaneSkillReq(CharId, SkillId);
	}
}
