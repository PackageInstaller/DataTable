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
		private int _0024Nz;

		public List<int> GetCards = new List<int>();

		public List<int> PlayCards = new List<int>();

		[CompilerGenerated]
		private int _0024oz;

		public int Turn
		{
			[CompilerGenerated]
			get
			{
				return _0024Nz;
			}
			[CompilerGenerated]
			set
			{
				_0024Nz = value;
			}
		}

		public int RemainMana
		{
			[CompilerGenerated]
			get
			{
				return _0024oz;
			}
			[CompilerGenerated]
			set
			{
				_0024oz = value;
			}
		}
	}

	public List<SouShenCardRecord> m_playerCardRecords = new List<SouShenCardRecord>();

	public override int _0024CCd()
	{
		return 3;
	}

	public SouShenCardRecord _0024HEb(ControllerId _1)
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
