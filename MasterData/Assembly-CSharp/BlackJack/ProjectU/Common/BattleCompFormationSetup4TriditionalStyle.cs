using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4TriditionalStyle : BattleCompFormationSetup4SinglePlayer
{
	private readonly int _0024rR;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private IBattleCompAssist _0024RR;

	public BattleCompFormationSetup4TriditionalStyle(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1, int _1)
		: base(_1, _1, _1)
	{
		_0024rR = _1;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_compSelectBuf = m_owner._0024DYC();
		_0024RR = m_owner._0024yyC();
		return true;
	}

	protected override void _0024OSC()
	{
		_0024tmA();
		base._0024OSC();
	}

	protected void _0024tmA()
	{
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(_0024rR);
		if (configDataCTriditionalStyleEntryExtInfo == null)
		{
			return;
		}
		int charGroupId = configDataCTriditionalStyleEntryExtInfo.CharGroupId;
		int charBufGroupLimit = configDataCTriditionalStyleEntryExtInfo.CharBufGroupLimit;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (int item in _0024qSC(ControllerId.ControllerId_AttackPlayer0))
		{
			int relationalBasicCharacterId = CharacterHelper.GetRelationalBasicCharacterId(item);
			ConfigDataCTriditionalStyleExtCharsInfo cTriditionalStyleExtCharsInfoByGroupAndChar = ConfigDataLoader.Instance.GetCTriditionalStyleExtCharsInfoByGroupAndChar(charGroupId, relationalBasicCharacterId);
			if (cTriditionalStyleExtCharsInfoByGroupAndChar == null)
			{
				continue;
			}
			list.AddRange(cTriditionalStyleExtCharsInfoByGroupAndChar.CharBufGroupList);
			foreach (BattleAssistTargetInfo charAssist in cTriditionalStyleExtCharsInfoByGroupAndChar.CharAssistList)
			{
				if (charAssist.TargetType == 1)
				{
					list2.Add(charAssist.BattleAssistId);
				}
				else if (charAssist.TargetType == 2)
				{
					list3.Add(charAssist.BattleAssistId);
				}
				else if (charAssist.TargetType == 3)
				{
					list2.Add(charAssist.BattleAssistId);
					list3.Add(charAssist.BattleAssistId);
				}
			}
		}
		if (list.Count > 0)
		{
			m_compSelectBuf._0024ocd(list, charBufGroupLimit);
		}
		if (list2.Count > 0)
		{
			_0024RR._0024sXC(BattleCamp.Attack, list2, _1: false);
		}
		if (list3.Count > 0)
		{
			_0024RR._0024sXC(BattleCamp.Defend, list3, _1: false);
		}
	}
}
