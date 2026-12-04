#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponFireLogicData
{
	public FireMode m_FireMode { get; private set; }

	public EWeaponFireLogicType m_FireType { get; private set; }

	public BaseFireLogicConfigData FireLogicData { get; private set; }

	public List<float2> ShotPunchAngleList { get; private set; }

	public List<List<float2>> OffsetAngleList { get; private set; }

	public List<float> OffsetAngleRandomDeltaList { get; private set; }

	public float OutCircleRadius { get; private set; }

	public float InnerCircleRadius { get; private set; }

	public float OutCircleRandomRotate { get; private set; }

	public float InnerCircleRandomRotate { get; private set; }

	public int OutCircleShotCount { get; private set; }

	public int InnerCircleShotCount { get; private set; }

	public int CenterCircleShotCount { get; private set; }

	public float InnerCircleRange { get; private set; }

	public float OutCircleRange { get; private set; }

	public List<float> CrosshairMoveByPunchAngleList { get; private set; }

	public List<DamageDistanceDecay> DamageDistanceDecayList { get; private set; }

	public void SetFireLogicData(BaseFireLogicConfigData data, FireMode mode, string configFileName)
	{
		FireLogicData = data;
		m_FireMode = mode;
		if (data is WeaponFireLogicInstantConfigData)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = data as WeaponFireLogicInstantConfigData;
			ShotPunchAngleList = GetFloat2List(weaponFireLogicInstantConfigData.PunchAngle, needCenter: false);
			if (weaponFireLogicInstantConfigData.OneShotBulletCount.Count == 0)
			{
				Log.Error("[WeaponConfigManager] OneShotBulletCount.Count == 0");
			}
			OffsetAngleList = GetOffsetList_V2(weaponFireLogicInstantConfigData.OneShotBulletCount, weaponFireLogicInstantConfigData.OffSetAngle);
			OffsetAngleRandomDeltaList = weaponFireLogicInstantConfigData.OffSetAngleRandomDelta;
			OutCircleRadius = weaponFireLogicInstantConfigData.OutCircleRadius;
			InnerCircleRadius = weaponFireLogicInstantConfigData.InnerCircleRadius;
			InnerCircleShotCount = weaponFireLogicInstantConfigData.InnerCircleShotCount;
			InnerCircleRandomRotate = weaponFireLogicInstantConfigData.InnerCircleRandomRotate;
			OutCircleRandomRotate = weaponFireLogicInstantConfigData.OutCircleRandomRotate;
			OutCircleShotCount = weaponFireLogicInstantConfigData.OutCircleShotCount;
			CenterCircleShotCount = weaponFireLogicInstantConfigData.CenterCircleShotCount;
			InnerCircleRange = weaponFireLogicInstantConfigData.InnerCircleRange;
			OutCircleRange = weaponFireLogicInstantConfigData.OutCircleRange;
			CrosshairMoveByPunchAngleList = weaponFireLogicInstantConfigData.CrosshairMoveByPunchAngle;
			GetDamageDistanceDecayData(weaponFireLogicInstantConfigData);
		}
	}

	private List<float2> GetFloat2List(IList<float> punchList, bool needCenter = true)
	{
		int count = punchList.Count;
		List<float2> list = new List<float2>(16);
		if (needCenter)
		{
			list.Add(new float2(0f, 0f));
		}
		float2 item = new float2(0f, 0f);
		for (int i = 0; i < count; i++)
		{
			if (i % 2 == 0)
			{
				item.y = punchList[i];
			}
			else if (i % 2 == 1)
			{
				item.x = punchList[i];
				if (item.x < 0f)
				{
					Log.Warning($"[Weapon Config] punchAngle{i}.x < 0: {item.x}");
				}
				list.Add(item);
			}
		}
		return list;
	}

	public List<List<float2>> GetOffsetList_V1(int count, List<float> list)
	{
		List<List<float2>> list2 = new List<List<float2>>();
		int count2 = list.Count;
		List<float2> list3 = new List<float2>();
		float2 item = new float2(0f, 0f);
		for (int i = 0; i < count2; i++)
		{
			if (i % 2 == 0)
			{
				item.y = list[i];
			}
			else if (i % 2 == 1)
			{
				item.x = list[i];
				if (item.x < 0f)
				{
					Log.Warning($"[Weapon Config] offsetAngle{i}.x < 0: {item.x}");
				}
				list3.Add(item);
				if (list3.Count == count)
				{
					list2.Add(new List<float2>(list3));
					list3.Clear();
				}
			}
		}
		return list2;
	}

	public List<List<float2>> GetOffsetList_V2(List<int> oneShotBulletCount, List<float> originList)
	{
		List<List<float2>> list = new List<List<float2>>();
		int count = originList.Count;
		if (count == 0)
		{
			return null;
		}
		List<float2> list2 = new List<float2>();
		float2 item = new float2(0f, 0f);
		int num = 0;
		for (int i = 0; i < oneShotBulletCount.Count; i++)
		{
			int num2 = oneShotBulletCount[i];
			for (int j = 0; j < num2; j++)
			{
				if (num > count - 1)
				{
					Log.Error($"[GetOffsetList_V2] 请策划检查配置 index={num} originListCount={count}");
					return null;
				}
				if (num % 2 == 0)
				{
					item.y = originList[num];
				}
				else if (num % 2 == 1)
				{
					item.x = originList[num];
				}
				list2.Add(item);
				if (list2.Count == num2)
				{
					list.Add(new List<float2>(list2));
					list2.Clear();
				}
				num++;
			}
		}
		return list;
	}

	private void GetDamageDistanceDecayData(WeaponFireLogicInstantConfigData data)
	{
		List<float> list = null;
		List<float> list2 = null;
		list = data.AttenuationDistances;
		list2 = data.AttenuationPercents;
		if (list == null || list2 == null)
		{
			Log.Error("[WeaponConfigManager] attenuationDistances == null || attenuationPercents == null");
			return;
		}
		if (list.Count != list2.Count || list2.Count == 0)
		{
			Log.Error("[WeaponConfigManager] AttenuationDistances.Count != AttenuationPercents.Count || AttenuationPercents.Count == 0");
			return;
		}
		List<float> list3 = CollectionPool<List<float>, float>.Get();
		List<float> list4 = CollectionPool<List<float>, float>.Get();
		list3.Clear();
		list4.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			list3.Add(list[i]);
			list4.Add(list2[i]);
		}
		DamageDistanceDecayList = new List<DamageDistanceDecay>();
		for (int j = 0; j < list2.Count; j++)
		{
			DamageDistanceDecay damageDistanceDecay = new DamageDistanceDecay();
			damageDistanceDecay.DistanceLimit = list3[j];
			damageDistanceDecay.DecayPercent = list4[j];
			DamageDistanceDecayList.Add(damageDistanceDecay);
		}
		list3.Clear();
		list4.Clear();
		CollectionPool<List<float>, float>.Release(list3);
		CollectionPool<List<float>, float>.Release(list4);
	}
}
