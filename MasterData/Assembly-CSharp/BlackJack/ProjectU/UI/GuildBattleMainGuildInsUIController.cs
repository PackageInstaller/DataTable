using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainGuildInsUIController : MonoBehaviour
{
	public CommonUIStateController m_instructionCtrl;

	public ulong guildId
	{
		get
		{
			ulong num = 0uL;
			if (isMy)
			{
				return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024HSd()._0024IXc().GuildId;
			}
			return GuildBattleMainUIUtil.GetOtherGuildSummaryByIdx(otherGuildIdx)?.GuildInfo.GuildId ?? 0;
		}
	}

	public int otherGuildIdx => transform.GetSiblingIndex() - 1;

	public bool isMy => transform.GetSiblingIndex() == 0;

	private void Awake()
	{
		Transform transform = base.transform.Find("InstructionGroup");
		if (null != transform)
		{
			m_instructionCtrl = transform.GetComponent<CommonUIStateController>();
		}
		transform.SetActiveSafely(_1: false);
	}

	public void UpdateInstruction()
	{
		int guildAttackInstruction = GuildBattleMainUIUtil.GetGuildAttackInstruction(guildId);
		bool flag = !isMy && guildAttackInstruction > 0;
		m_instructionCtrl.SetActiveSafely(flag);
		if (flag)
		{
			m_instructionCtrl.SetToUIStateExtra(GuildBattleMainUIUtil.GetGuildAttackInstructionStateName(guildAttackInstruction));
		}
	}
}
