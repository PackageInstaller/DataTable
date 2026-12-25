using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackInstructionReqNetTask : NetWorkTaskBase
{
	private int m_instruction;

	public ulong GuildId { get; private set; }

	public GuildBattleAttackInstructionReqNetTask(ulong p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		GuildId = p1;
		m_instruction = p2;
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

	private void OnGuildBattleSetAttackInstructionAck(int p1, ulong p2)
	{
		if (p2 == GuildId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
