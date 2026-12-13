using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4TriditionalStyle : BattleCompFormationSetup4SinglePlayer
{
	private readonly int _0024vR;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private IBattleCompAssist _0024VR;

	public BattleCompFormationSetup4TriditionalStyle(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1, int _1)
		: base(_1, _1, _1)
	{
		_0024vR = _1;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_compSelectBuf = m_owner._0024Fdd();
		_0024VR = m_owner._0024add();
		return true;
	}

	protected override void _0024rxC()
	{
		_0024XmA();
		base._0024rxC();
	}

	protected void _0024XmA()
	{
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(_0024vR);
		if (configDataCTriditionalStyleEntryExtInfo == null)
		{
			return;
		}
		int charGroupId = configDataCTriditionalStyleEntryExtInfo.CharGroupId;
		int charBufGroupLimit = configDataCTriditionalStyleEntryExtInfo.CharBufGroupLimit;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (int item in _0024SxC(ControllerId.ControllerId_AttackPlayer0))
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
			m_compSelectBuf._0024qGd(list, charBufGroupLimit);
		}
		if (list2.Count > 0)
		{
			_0024VR._0024ucd(BattleCamp.Attack, list2, _1: false);
		}
		if (list3.Count > 0)
		{
			_0024VR._0024ucd(BattleCamp.Defend, list3, _1: false);
		}
	}
}
