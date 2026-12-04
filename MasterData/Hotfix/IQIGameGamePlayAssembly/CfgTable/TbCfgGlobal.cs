using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGlobal
{
	private readonly Dictionary<int, CfgGlobal> _dataMap;

	private readonly List<CfgGlobal> _dataList;

	public int Level_ElevatorDuration { get; private set; }

	public int Level_RotRestoreDelay { get; private set; }

	public int RoleSoulId { get; private set; }

	public int FormMaxCount { get; private set; }

	public int FormRegularHeroCount { get; private set; }

	public int FormBenchHeroCount { get; private set; }

	public int FormBenchHeroStartPos { get; private set; }

	public int FormNameMaxLen { get; private set; }

	public IReadOnlyList<int> HeroUpLvCostItems { get; private set; }

	public IReadOnlyList<int> HeroUpLvCostMoney { get; private set; }

	public int MaxHeroAwakenLv { get; private set; }

	public int CollectItemQuest { get; private set; }

	public IReadOnlyList<int> EquipUpLvCostItems { get; private set; }

	public IReadOnlyList<int> EquipUpLvCostMoney { get; private set; }

	public int MaxHeroEquipColumn { get; private set; }

	public IReadOnlyList<int> LimitLvUnlockHeroEquipColumns { get; private set; }

	public int LimitLvUnlockHeroPetColumn { get; private set; }

	public int PetExpItemCid { get; private set; }

	public IReadOnlyList<int> PetUnlockAttributeSlotCost { get; private set; }

	public int PetNameMaxLen { get; private set; }

	public IReadOnlyList<int> MainCityRegions { get; private set; }

	public IReadOnlyList<float> MainCityCameraDefaultParam { get; private set; }

	public int MaxQuestTrackCount { get; private set; }

	public int MaxComboRange { get; private set; }

	public IReadOnlyList<int> DayHourRange { get; private set; }

	public IReadOnlyList<int> FriendParam { get; private set; }

	public IReadOnlyList<int> ChatParam { get; private set; }

	public int CollectionItemQuest { get; private set; }

	public int DailyGiveGiftMaxCount { get; private set; }

	public int DefaultMainCityRegionId { get; private set; }

	public IReadOnlyList<int> RetroactivelySignInCostItems { get; private set; }

	public int ContinuousSignInQuest { get; private set; }

	public int PetPopItemCid { get; private set; }

	public int PetRefineItemCid { get; private set; }

	public int PetEggChallengeCD { get; private set; }

	public int PetIncubateMaxCount { get; private set; }

	public IReadOnlyList<int> PetAttrPool1 { get; private set; }

	public IReadOnlyList<int> PetAttrPool2 { get; private set; }

	public IReadOnlyList<int> PetAttrPool3 { get; private set; }

	public int DailyDatingMaxCount { get; private set; }

	public IReadOnlyList<int> ChangeNameConsumption { get; private set; }

	public int ChangeNameCD { get; private set; }

	public int MailNumLimit { get; private set; }

	public IReadOnlyDictionary<int, CfgGlobal> DataMap => _dataMap;

	public IReadOnlyList<CfgGlobal> DataList => _dataList;

	public static string TableFileName { get; } = "global";

	public TbCfgGlobal(ByteBuf _buf)
	{
		_TbCommonGlobal commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGlobal(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGlobal>(num * 3 / 2);
		_dataList = new List<CfgGlobal>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGlobal cfgGlobal = CfgGlobal.DeserializeCfgGlobal(_buf, commonData);
			_dataList.Add(cfgGlobal);
			_dataMap.Add(cfgGlobal.Id, cfgGlobal);
		}
		Level_ElevatorDuration = _buf.ReadInt();
		Level_RotRestoreDelay = _buf.ReadInt();
		RoleSoulId = _buf.ReadInt();
		FormMaxCount = _buf.ReadInt();
		FormRegularHeroCount = _buf.ReadInt();
		FormBenchHeroCount = _buf.ReadInt();
		FormBenchHeroStartPos = _buf.ReadInt();
		FormNameMaxLen = _buf.ReadInt();
		int num2 = _buf.ReadSize();
		int[] array = (int[])(HeroUpLvCostItems = new int[num2]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadInt();
			array[j] = num3;
		}
		int num4 = _buf.ReadSize();
		int[] array2 = (int[])(HeroUpLvCostMoney = new int[num4]);
		for (int k = 0; k < num4; k++)
		{
			int num5 = _buf.ReadInt();
			array2[k] = num5;
		}
		MaxHeroAwakenLv = _buf.ReadInt();
		CollectItemQuest = _buf.ReadInt();
		int num6 = _buf.ReadSize();
		int[] array3 = (int[])(EquipUpLvCostItems = new int[num6]);
		for (int l = 0; l < num6; l++)
		{
			int num7 = _buf.ReadInt();
			array3[l] = num7;
		}
		int num8 = _buf.ReadSize();
		int[] array4 = (int[])(EquipUpLvCostMoney = new int[num8]);
		for (int m = 0; m < num8; m++)
		{
			int num9 = _buf.ReadInt();
			array4[m] = num9;
		}
		MaxHeroEquipColumn = _buf.ReadInt();
		int num10 = _buf.ReadSize();
		int[] array5 = (int[])(LimitLvUnlockHeroEquipColumns = new int[num10]);
		for (int n = 0; n < num10; n++)
		{
			int num11 = _buf.ReadInt();
			array5[n] = num11;
		}
		LimitLvUnlockHeroPetColumn = _buf.ReadInt();
		PetExpItemCid = _buf.ReadInt();
		int num12 = _buf.ReadSize();
		int[] array6 = (int[])(PetUnlockAttributeSlotCost = new int[num12]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadInt();
			array6[num13] = num14;
		}
		PetNameMaxLen = _buf.ReadInt();
		int num15 = _buf.ReadSize();
		int[] array7 = (int[])(MainCityRegions = new int[num15]);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int num17 = _buf.ReadInt();
			array7[num16] = num17;
		}
		int num18 = _buf.ReadSize();
		float[] array8 = (float[])(MainCityCameraDefaultParam = new float[num18]);
		for (int num19 = 0; num19 < num18; num19++)
		{
			float num20 = _buf.ReadFloat();
			array8[num19] = num20;
		}
		MaxQuestTrackCount = _buf.ReadInt();
		MaxComboRange = _buf.ReadInt();
		int num21 = _buf.ReadSize();
		int[] array9 = (int[])(DayHourRange = new int[num21]);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int num23 = _buf.ReadInt();
			array9[num22] = num23;
		}
		int num24 = _buf.ReadSize();
		int[] array10 = (int[])(FriendParam = new int[num24]);
		for (int num25 = 0; num25 < num24; num25++)
		{
			int num26 = _buf.ReadInt();
			array10[num25] = num26;
		}
		int num27 = _buf.ReadSize();
		int[] array11 = (int[])(ChatParam = new int[num27]);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int num29 = _buf.ReadInt();
			array11[num28] = num29;
		}
		CollectionItemQuest = _buf.ReadInt();
		DailyGiveGiftMaxCount = _buf.ReadInt();
		DefaultMainCityRegionId = _buf.ReadInt();
		int num30 = _buf.ReadSize();
		int[] array12 = (int[])(RetroactivelySignInCostItems = new int[num30]);
		for (int num31 = 0; num31 < num30; num31++)
		{
			int num32 = _buf.ReadInt();
			array12[num31] = num32;
		}
		ContinuousSignInQuest = _buf.ReadInt();
		PetPopItemCid = _buf.ReadInt();
		PetRefineItemCid = _buf.ReadInt();
		PetEggChallengeCD = _buf.ReadInt();
		PetIncubateMaxCount = _buf.ReadInt();
		int num33 = _buf.ReadSize();
		int[] array13 = (int[])(PetAttrPool1 = new int[num33]);
		for (int num34 = 0; num34 < num33; num34++)
		{
			int num35 = _buf.ReadInt();
			array13[num34] = num35;
		}
		int num36 = _buf.ReadSize();
		int[] array14 = (int[])(PetAttrPool2 = new int[num36]);
		for (int num37 = 0; num37 < num36; num37++)
		{
			int num38 = _buf.ReadInt();
			array14[num37] = num38;
		}
		int num39 = _buf.ReadSize();
		int[] array15 = (int[])(PetAttrPool3 = new int[num39]);
		for (int num40 = 0; num40 < num39; num40++)
		{
			int num41 = _buf.ReadInt();
			array15[num40] = num41;
		}
		DailyDatingMaxCount = _buf.ReadInt();
		int num42 = _buf.ReadSize();
		int[] array16 = (int[])(ChangeNameConsumption = new int[num42]);
		for (int num43 = 0; num43 < num42; num43++)
		{
			int num44 = _buf.ReadInt();
			array16[num43] = num44;
		}
		ChangeNameCD = _buf.ReadInt();
		MailNumLimit = _buf.ReadInt();
	}

	public CfgGlobal Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGlobal] config not found,id:" + key);
		return null;
	}

	public CfgGlobal GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGlobal LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGlobal(loadFunc(TableFileName));
	}
}
