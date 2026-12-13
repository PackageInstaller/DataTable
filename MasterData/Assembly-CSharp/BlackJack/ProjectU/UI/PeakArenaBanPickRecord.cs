using System;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBanPickRecord
{
	[Serializable]
	public class PlayerInfo
	{
		public PeakArenaPlayerType playerType;

		public string playerId;

		public int heroCount;

		public PeakArenaHeroData[] allHeros;

		public long[] presentHeros;
	}

	[Serializable]
	public class RoundInfo
	{
		public int round;

		public int blueWinNum;

		public int redWinNum;

		public Instruction[] instructions;
	}

	[Serializable]
	public struct Instruction
	{
		public long timestamp;

		public string opcode;

		public long[] operands;

		public int GetOperandInt(int _1, int _1 = 0)
		{
			if (operands != null && _1 >= 0 && _1 < operands.Length)
			{
				return (int)operands[_1];
			}
			return _1;
		}

		public long GetOperandLong(int _1, long _1 = 0L)
		{
			if (operands != null && _1 >= 0 && _1 < operands.Length)
			{
				return operands[_1];
			}
			return _1;
		}
	}

	public float time_DecideFirstHand;

	public float time_AdjustHero;

	public float time_BanHero;

	public float time_PickHero;

	public float time_BattleReady;

	public int mapID;

	public PeakArenaWinRule winRule;

	public PeakArenaPlayerType firstHandPlayer;

	public PeakArenaPlayerType whoDecideFirstHand;

	public PlayerInfo bluePlayer;

	public PlayerInfo redPlayer;

	public RoundInfo[] rounds;

	public void Save()
	{
		time_DecideFirstHand = 2f;
		time_AdjustHero = 2f;
		time_BanHero = 2f;
		time_PickHero = 2f;
		time_BattleReady = 2f;
		mapID = 1;
		winRule = PeakArenaWinRule.ThreeRound;
		firstHandPlayer = PeakArenaPlayerType.Blue;
		whoDecideFirstHand = PeakArenaPlayerType.Blue;
		if (bluePlayer == null)
		{
			bluePlayer = new PlayerInfo();
		}
		bluePlayer.playerType = PeakArenaPlayerType.Blue;
		bluePlayer.playerId = "blue";
		bluePlayer.heroCount = 20;
		if (redPlayer == null)
		{
			redPlayer = new PlayerInfo();
		}
		redPlayer.playerType = PeakArenaPlayerType.Red;
		redPlayer.playerId = "red";
		redPlayer.heroCount = 17;
		rounds = new RoundInfo[3];
		PopulateRound(1);
	}

	private void PopulateRound(int _1)
	{
		if (rounds != null && rounds.Length > _1)
		{
			if (rounds[_1] == null)
			{
				rounds[_1] = new RoundInfo();
			}
			RoundInfo roundInfo = rounds[_1];
			int num = 0;
			roundInfo.round = _1;
			roundInfo.instructions = new Instruction[14];
			roundInfo.instructions[num].opcode = "DF";
			roundInfo.instructions[num++].operands = new long[1];
			roundInfo.instructions[num].opcode = "BA";
			roundInfo.instructions[num++].operands = new long[15]
			{
				1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L, 9L, 10L,
				11L, 12L, 16L, 17L, 18L
			};
			roundInfo.instructions[num].opcode = "RA";
			roundInfo.instructions[num++].operands = new long[0];
			roundInfo.instructions[num].opcode = "BB";
			roundInfo.instructions[num++].operands = new long[1] { 1L };
			roundInfo.instructions[num].opcode = "BP";
			roundInfo.instructions[num++].operands = new long[1] { 3L };
			roundInfo.instructions[num].opcode = "RB";
			roundInfo.instructions[num++].operands = new long[2] { 2L, 4L };
			roundInfo.instructions[num].opcode = "RP";
			roundInfo.instructions[num++].operands = new long[2] { 3L, 4L };
			roundInfo.instructions[num].opcode = "BB";
			roundInfo.instructions[num++].operands = new long[2] { 2L, 5L };
			roundInfo.instructions[num].opcode = "BP";
			roundInfo.instructions[num++].operands = new long[2] { 5L, 6L };
			roundInfo.instructions[num].opcode = "RB";
			roundInfo.instructions[num++].operands = new long[2] { 7L, 8L };
			roundInfo.instructions[num].opcode = "RP";
			roundInfo.instructions[num++].operands = new long[2] { 6L, 7L };
			roundInfo.instructions[num].opcode = "BB";
			roundInfo.instructions[num++].operands = new long[2] { 8L, 9L };
			roundInfo.instructions[num].opcode = "BP";
			roundInfo.instructions[num++].operands = new long[2] { 9L, 10L };
			roundInfo.instructions[num].opcode = "RP";
			roundInfo.instructions[num++].operands = new long[1] { 10L };
			switch (_1)
			{
			case 0:
				roundInfo.blueWinNum = 0;
				roundInfo.redWinNum = 0;
				break;
			case 1:
				roundInfo.blueWinNum = 1;
				roundInfo.redWinNum = 0;
				break;
			case 2:
				roundInfo.blueWinNum = 1;
				roundInfo.redWinNum = 1;
				break;
			}
		}
	}
}
