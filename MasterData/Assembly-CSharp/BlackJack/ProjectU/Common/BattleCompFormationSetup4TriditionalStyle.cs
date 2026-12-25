using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4TriditionalStyle : BattleCompFormationSetup4SinglePlayer
{
	private readonly int _0024fs;

	protected IBattleCompSelectBuf m_compSelectBuf;

	private IBattleCompAssist _0024Fs;

	public BattleCompFormationSetup4TriditionalStyle(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3, int p4)
		: base(p1, p2, p3)
	{
		_0024fs = p4;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_compSelectBuf = m_owner._0024Hed();
		_0024Fs = m_owner._0024ced();
		return true;
	}

	protected override void _0024RyC()
	{
		_0024NMA();
		base._0024RyC();
	}

	protected void _0024NMA()
	{
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(_0024fs);
		if (configDataCTriditionalStyleEntryExtInfo == null)
		{
			return;
		}
		int charGroupId = configDataCTriditionalStyleEntryExtInfo.CharGroupId;
		int charBufGroupLimit = configDataCTriditionalStyleEntryExtInfo.CharBufGroupLimit;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (int item in _0024tyC(ControllerId.ControllerId_AttackPlayer0))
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
			m_compSelectBuf._0024sHd(list, charBufGroupLimit);
		}
		if (list2.Count > 0)
		{
			_0024Fs._0024vdd(BattleCamp.Attack, list2, p3: false);
		}
		if (list3.Count > 0)
		{
			_0024Fs._0024vdd(BattleCamp.Defend, list3, p3: false);
		}
	}
}
