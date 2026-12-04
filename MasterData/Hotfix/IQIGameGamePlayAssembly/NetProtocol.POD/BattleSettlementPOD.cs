using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class BattleSettlementPOD : IPOD
{
	public static readonly Func<BattleSettlementPOD> FACTORY = () => new BattleSettlementPOD();

	public static Func<BattleSettlementPOD> DynamicFactory = FACTORY;

	public BattleType battleType;

	public BattleResultType resultType;

	public BattleStatisticsPOD statisticsPOD;

	public bool playerWin;

	private List<ItemShowPOD> m_awards;

	public BattleTestSettlementPOD testSettlementPOD;

	public BattleLevelSettlementPOD levelSettlementPOD;

	public BattleMainCitySettlementPOD mainCitySettlementPOD;

	public BattleChallengeSettlementPOD challengeSettlementPOD;

	public BattleTowerSettlementPOD BattleTowerSettlementPOD;

	public BattlePetEggChallengeSettlementPOD battlePetEggChallengeSettlementPOD;

	public BattleWorldBossSettlementPOD battleWorldBossSettlementPOD;

	public List<ItemShowPOD> awards
	{
		get
		{
			if (m_awards == null)
			{
				m_awards = new List<ItemShowPOD>();
			}
			return m_awards;
		}
		private set
		{
			m_awards = value;
		}
	}

	public List<ItemShowPOD> unsafe_awards
	{
		get
		{
			return m_awards;
		}
		set
		{
			m_awards = value;
		}
	}

	public BattleSettlementPOD()
	{
	}

	public BattleSettlementPOD(BattleType battleType, BattleResultType resultType, BattleStatisticsPOD statisticsPOD, bool playerWin, List<ItemShowPOD> awards, BattleTestSettlementPOD testSettlementPOD, BattleLevelSettlementPOD levelSettlementPOD, BattleMainCitySettlementPOD mainCitySettlementPOD, BattleChallengeSettlementPOD challengeSettlementPOD, BattleTowerSettlementPOD BattleTowerSettlementPOD, BattlePetEggChallengeSettlementPOD battlePetEggChallengeSettlementPOD, BattleWorldBossSettlementPOD battleWorldBossSettlementPOD)
	{
		this.battleType = battleType;
		this.resultType = resultType;
		this.statisticsPOD = statisticsPOD;
		this.playerWin = playerWin;
		m_awards = awards;
		this.testSettlementPOD = testSettlementPOD;
		this.levelSettlementPOD = levelSettlementPOD;
		this.mainCitySettlementPOD = mainCitySettlementPOD;
		this.challengeSettlementPOD = challengeSettlementPOD;
		this.BattleTowerSettlementPOD = BattleTowerSettlementPOD;
		this.battlePetEggChallengeSettlementPOD = battlePetEggChallengeSettlementPOD;
		this.battleWorldBossSettlementPOD = battleWorldBossSettlementPOD;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_byte((sbyte)battleType);
		_out.Write_byte((sbyte)resultType);
		_out.Write_pod(statisticsPOD);
		_out.Write_boolean(playerWin);
		_out.Write_list_pod(m_awards);
		_out.Write_pod(testSettlementPOD);
		_out.Write_pod(levelSettlementPOD);
		_out.Write_pod(mainCitySettlementPOD);
		_out.Write_pod(challengeSettlementPOD);
		_out.Write_pod(BattleTowerSettlementPOD);
		_out.Write_pod(battlePetEggChallengeSettlementPOD);
		_out.Write_pod(battleWorldBossSettlementPOD);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		battleType = (BattleType)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		resultType = (BattleResultType)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		statisticsPOD = _in.Read_pod(BattleStatisticsPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		playerWin = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_awards = _in.Read_list_pod(ItemShowPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		testSettlementPOD = _in.Read_pod(BattleTestSettlementPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		levelSettlementPOD = _in.Read_pod(BattleLevelSettlementPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		mainCitySettlementPOD = _in.Read_pod(BattleMainCitySettlementPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		challengeSettlementPOD = _in.Read_pod(BattleChallengeSettlementPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		BattleTowerSettlementPOD = _in.Read_pod(BattleTowerSettlementPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			battlePetEggChallengeSettlementPOD = _in.Read_pod(BattlePetEggChallengeSettlementPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				battleWorldBossSettlementPOD = _in.Read_pod(BattleWorldBossSettlementPOD.DynamicFactory);
			}
		}
	}

	public BattleSettlementPOD Clone()
	{
		BattleSettlementPOD battleSettlementPOD = DynamicFactory();
		battleSettlementPOD.battleType = battleType;
		battleSettlementPOD.resultType = resultType;
		if (statisticsPOD != null)
		{
			battleSettlementPOD.statisticsPOD = statisticsPOD.Clone();
		}
		battleSettlementPOD.playerWin = playerWin;
		if (m_awards != null)
		{
			battleSettlementPOD.m_awards = m_awards.ConvertAll((ItemShowPOD o) => o?.Clone());
		}
		if (testSettlementPOD != null)
		{
			battleSettlementPOD.testSettlementPOD = testSettlementPOD.Clone();
		}
		if (levelSettlementPOD != null)
		{
			battleSettlementPOD.levelSettlementPOD = levelSettlementPOD.Clone();
		}
		if (mainCitySettlementPOD != null)
		{
			battleSettlementPOD.mainCitySettlementPOD = mainCitySettlementPOD.Clone();
		}
		if (challengeSettlementPOD != null)
		{
			battleSettlementPOD.challengeSettlementPOD = challengeSettlementPOD.Clone();
		}
		if (BattleTowerSettlementPOD != null)
		{
			battleSettlementPOD.BattleTowerSettlementPOD = BattleTowerSettlementPOD.Clone();
		}
		if (battlePetEggChallengeSettlementPOD != null)
		{
			battleSettlementPOD.battlePetEggChallengeSettlementPOD = battlePetEggChallengeSettlementPOD.Clone();
		}
		if (battleWorldBossSettlementPOD != null)
		{
			battleSettlementPOD.battleWorldBossSettlementPOD = battleWorldBossSettlementPOD.Clone();
		}
		return battleSettlementPOD;
	}

	public void Clear()
	{
		battleType = BattleType.Fake;
		resultType = BattleResultType.Success;
		statisticsPOD = null;
		playerWin = false;
		m_awards = null;
		testSettlementPOD = null;
		levelSettlementPOD = null;
		mainCitySettlementPOD = null;
		challengeSettlementPOD = null;
		BattleTowerSettlementPOD = null;
		battlePetEggChallengeSettlementPOD = null;
		battleWorldBossSettlementPOD = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleSettlementPOD [");
		stringBuilder.Append("battleType=");
		stringBuilder.Append(battleType);
		stringBuilder.Append(", resultType=");
		stringBuilder.Append(resultType);
		stringBuilder.Append(", statisticsPOD=");
		stringBuilder.Append(statisticsPOD);
		stringBuilder.Append(", playerWin=");
		stringBuilder.Append(playerWin);
		stringBuilder.Append(", awards=");
		stringBuilder.Append(ListExtensions.ToString(m_awards));
		stringBuilder.Append(", testSettlementPOD=");
		stringBuilder.Append(testSettlementPOD);
		stringBuilder.Append(", levelSettlementPOD=");
		stringBuilder.Append(levelSettlementPOD);
		stringBuilder.Append(", mainCitySettlementPOD=");
		stringBuilder.Append(mainCitySettlementPOD);
		stringBuilder.Append(", challengeSettlementPOD=");
		stringBuilder.Append(challengeSettlementPOD);
		stringBuilder.Append(", BattleTowerSettlementPOD=");
		stringBuilder.Append(BattleTowerSettlementPOD);
		stringBuilder.Append(", battlePetEggChallengeSettlementPOD=");
		stringBuilder.Append(battlePetEggChallengeSettlementPOD);
		stringBuilder.Append(", battleWorldBossSettlementPOD=");
		stringBuilder.Append(battleWorldBossSettlementPOD);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
