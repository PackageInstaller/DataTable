using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackInstructionReqNetTask : NetWorkTaskBase
{
	private int m_instruction;

	public ulong GuildId { get; private set; }

	public GuildBattleAttackInstructionReqNetTask(ulong _1, int _1)
		: base(10f, true, false)
	{
		GuildId = _1;
		m_instruction = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleSetAttackInstructionReq(GuildId, m_instruction);
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSetAttackInstructionAck += OnGuildBattleSetAttackInstructionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSetAttackInstructionAck -= OnGuildBattleSetAttackInstructionAck;
		}
	}

	private void OnGuildBattleSetAttackInstructionAck(int _1, ulong _1)
	{
		if (_1 == GuildId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
