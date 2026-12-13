using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleRecordBanPickExtraInfo : BattleRecordPVPGradeExtraInfo
{
	public Dictionary<ControllerId, List<BanPickSimpleCharInfo>> m_playerCharInfos = new Dictionary<ControllerId, List<BanPickSimpleCharInfo>>();

	public List<BanPickCmd> m_banPickCmdList = new List<BanPickCmd>();

	public override int _0024CCd()
	{
		return 1;
	}
}
