using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleRecordSouShenCardExtraInfo : BattleRecordExtraInfo
{
	public class SouShenCardRecord
	{
		public ControllerId ControllerId;

		public List<int> ExchangeCardList = new List<int>();

		public List<int> InitHandCardList = new List<int>();

		public List<int> AfterExchangeHandCardList = new List<int>();

		public List<SouShenCardTurnRecord> EachTurnCardRecordList = new List<SouShenCardTurnRecord>();
	}

	public class SouShenCardTurnRecord
	{
		[CompilerGenerated]
		private int _0024Qz;

		public List<int> GetCards = new List<int>();

		public List<int> PlayCards = new List<int>();

		[CompilerGenerated]
		private int _0024rz;

		public int Turn
		{
			[CompilerGenerated]
			get
			{
				return _0024Qz;
			}
			[CompilerGenerated]
			set
			{
				_0024Qz = value;
			}
		}

		public int RemainMana
		{
			[CompilerGenerated]
			get
			{
				return _0024rz;
			}
			[CompilerGenerated]
			set
			{
				_0024rz = value;
			}
		}
	}

	public List<SouShenCardRecord> m_playerCardRecords = new List<SouShenCardRecord>();

	public override int _0024Ehd()
	{
		return 3;
	}

	public SouShenCardRecord _0024jEb(ControllerId _1)
	{
		foreach (SouShenCardRecord playerCardRecord in m_playerCardRecords)
		{
			if (playerCardRecord != null && playerCardRecord.ControllerId == _1)
			{
				return playerCardRecord;
			}
		}
		return null;
	}
}
