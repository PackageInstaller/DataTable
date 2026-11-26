using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetCatchitem
{
	public int rowOffset;

	public int type => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetInt(rowOffset, 0);

	public int rarityOrder => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetInt(rowOffset, 1);

	public bool isFixed => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetBool(rowOffset, 2);

	public int fixedValue => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetInt(rowOffset, 3);

	public int catchModulus => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetInt(rowOffset, 4);

	public int highvalue => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] cardBgImg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 6));

	public int starColorProb => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetInt(rowOffset, 7);

	public Dictionary<int, int> starColorParam => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 8));

	public Dictionary<int, int> colorParam => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 9));

	public List<int> normalStartNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> eliteStartNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> bossStartNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> normalUpRate => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> eliteUpRate => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 14));

	public List<int> bossUpRate => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> normalGuaranteeNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 16));

	public List<int> eliteGuaranteeNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 17));

	public List<int> bossGuaranteeNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 18));

	public string catchCardEffectMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString catchCardEffectMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 19);

	public string catchBulletEffectMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString catchBulletEffectMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 20);

	public string catchBulletEffectAudioPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString catchBulletEffectAudioPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 21);

	public string catchBulletHitEffectMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString catchBulletHitEffectMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 22);

	public string catchBulletHitEffectAudioPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString catchBulletHitEffectAudioPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 23);

	public string catchBulletEffectBackMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString catchBulletEffectBackMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 24);

	public string catchStarlinkCatchMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString catchStarlinkCatchMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 25);

	public string catchStarlinkBurstMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 26).value;

	public VString catchStarlinkBurstMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 26);

	public string catchStarlinkWaitingMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString catchStarlinkWaitingMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 27);

	public string catchStarlinkVictoryMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString catchStarlinkVictoryMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 28);

	public string catchStarlinkDefeatMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 29).value;

	public VString catchStarlinkDefeatMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 29);

	public string catchStarlinkVictoryFadeMediaPackName => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 30).value;

	public VString catchStarlinkVictoryFadeMediaPackNameVStr => TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetInstance().GetVString(rowOffset, 30);

	public static bool operator ==(TDPetCatchitem left, TDPetCatchitem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetCatchitem left, TDPetCatchitem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetCatchitem? left, TDPetCatchitem? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDPetCatchitem? left, TDPetCatchitem? right)
	{
		return !(left == right);
	}
}
