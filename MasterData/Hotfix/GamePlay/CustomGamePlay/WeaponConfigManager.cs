#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;
using cfg.GamePlay;
using cfg.XGameplay;

namespace CustomGamePlay;

public class WeaponConfigManager
{
	private static WeaponConfigManager _weaponConfigManager = new WeaponConfigManager();

	private Dictionary<uint, WeaponConfigAndFireLogicData> _weaponConfigAndFireLogicDataDic;

	public static WeaponConfigManager Manager => _weaponConfigManager;

	private WeaponConfigManager()
	{
		if (_weaponConfigAndFireLogicDataDic == null)
		{
			_weaponConfigAndFireLogicDataDic = new Dictionary<uint, WeaponConfigAndFireLogicData>();
		}
	}

	internal WeaponConfigAndFireLogicData InitWeaponConfigData(World world, uint weaponId)
	{
		if (_weaponConfigAndFireLogicDataDic.TryGetValue(weaponId, out WeaponConfigAndFireLogicData value))
		{
			return value;
		}
		value = new WeaponConfigAndFireLogicData();
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		WeaponDataConfig weaponDataConfig = service.GetTables().TbWeaponDataConfig.Get((int)weaponId);
		if (weaponDataConfig == null)
		{
			Log.Error("[WeaponConfigManager] FindWeaponPersistenceConfig failed, weapon id = {0}", weaponId);
			return null;
		}
		string weaponConfigName = weaponDataConfig.WeaponConfigName;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigComponentData = null;
		if (weaponConfigName.StartsWith("WeaponPersistenceConfigInstantSniper"))
		{
			weaponPersistenceConfigComponentData = service.GetTables().TbWeaponPersistenceConfigInstantSniperData.Get((int)weaponId);
		}
		else if (weaponConfigName.StartsWith("WeaponPersistenceConfigInstant"))
		{
			weaponPersistenceConfigComponentData = service.GetTables().TbWeaponPersistenceConfigInstantData.Get((int)weaponId);
		}
		else
		{
			Log.Error("[WeaponConfigManger] weaponConfigName=" + weaponConfigName + "不存在, 请策划检查WeaponDataConfig表");
			weaponPersistenceConfigComponentData = service.GetTables().TbWeaponPersistenceConfigInstantData.Get((int)weaponId);
		}
		value.SetweaponConfigData(weaponPersistenceConfigComponentData);
		if (!string.IsNullOrEmpty(weaponPersistenceConfigComponentData.FireLogicClassConfigFileName))
		{
			WeaponFireLogicInstantConfigData data = service.GetTables().TbWeaponFireLogicInstantConfigData.Get(weaponPersistenceConfigComponentData.FireLogicClassConfigFileName);
			value.SetFireLogicData(data, FireMode.First, weaponPersistenceConfigComponentData.FireLogicClassConfigFileName);
		}
		if (!string.IsNullOrEmpty(weaponPersistenceConfigComponentData.SecondaryFireLogicConfigFileName))
		{
			WeaponFireLogicInstantConfigData data2 = service.GetTables().TbWeaponFireLogicInstantConfigData.Get(weaponPersistenceConfigComponentData.SecondaryFireLogicConfigFileName);
			value.SetFireLogicData(data2, FireMode.Second, weaponPersistenceConfigComponentData.SecondaryFireLogicConfigFileName);
		}
		if (!string.IsNullOrEmpty(weaponPersistenceConfigComponentData.DecalAndHitConfigFileName))
		{
			WeaponDecalAndHitData weaponDecalAndHitData = service.GetTables().TBWeaponDecalAndHitData.Get(weaponPersistenceConfigComponentData.DecalAndHitConfigFileName);
			if (weaponDecalAndHitData == null)
			{
				Log.Error("Cannot read " + weaponPersistenceConfigComponentData.DecalAndHitConfigFileName + " WeaponDecalAndHitData");
				return null;
			}
			value.SetWeaponDecalAndHitData(weaponDecalAndHitData);
		}
		string text = weaponPersistenceConfigComponentData.SecondaryDecalAndHitConfigFileName;
		if (string.IsNullOrEmpty(text))
		{
			text = weaponPersistenceConfigComponentData.DecalAndHitConfigFileName;
		}
		if (!string.IsNullOrEmpty(text))
		{
			WeaponDecalAndHitData weaponDecalAndHitData2 = service.GetTables().TBWeaponDecalAndHitData.Get(text);
			if (weaponDecalAndHitData2 == null)
			{
				Log.Error("Cannot read " + text + " SecondWeaponDecalAndHitData");
				return null;
			}
			value.SetSecondWeaponDecalAndHitData(weaponDecalAndHitData2);
		}
		_weaponConfigAndFireLogicDataDic.Add(weaponId, value);
		return value;
	}

	public WeaponAdditionOverheatConfigData GetAdditionOverheatConfigData(World world, uint weaponId, FireMode mode)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, mode);
		if (weaponFireLogicValue == null)
		{
			return null;
		}
		int additionOverheatConfigID = weaponFireLogicValue.AdditionOverheatConfigID;
		if (additionOverheatConfigID == 0)
		{
			return null;
		}
		return GetAdditionOverheatConfigData(world, additionOverheatConfigID);
	}

	public WeaponAdditionEnergyBuffConfigData GetAdditionEnergyBuffConfigData(World world, uint weaponId, FireMode mode)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, mode);
		if (weaponFireLogicValue == null)
		{
			return null;
		}
		int additionEnergyBuffConfigID = weaponFireLogicValue.AdditionEnergyBuffConfigID;
		return GetAdditionEnergyBuffConfigData(world, additionEnergyBuffConfigID);
	}

	public WeaponAdditionSpinUpConfigData GetAdditionSpinUpConfigData(World world, uint weaponId, FireMode mode)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, mode);
		if (weaponFireLogicValue == null)
		{
			return null;
		}
		int additionSpinUpConfigID = weaponFireLogicValue.AdditionSpinUpConfigID;
		return GetAdditionSpinUpConfigData(world, additionSpinUpConfigID);
	}

	public WeaponAdditionShootSpecialBulletConfigData GetAdditionShootSpecialBulletConfigData(World world, uint weaponId, FireMode mode)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, mode);
		if (weaponFireLogicValue == null)
		{
			return null;
		}
		int additionShootSpecialBulletConfigID = weaponFireLogicValue.AdditionShootSpecialBulletConfigID;
		return GetAdditionShootSpecialBulletConfigData(world, additionShootSpecialBulletConfigID);
	}

	public WeaponAdditionShootSpecialBulletConfigData GetAdditionShootSpecialBulletConfigData(World world, int configId)
	{
		WeaponAdditionShootSpecialBulletConfigData weaponAdditionShootSpecialBulletConfigData = null;
		if (weaponAdditionShootSpecialBulletConfigData == null)
		{
			weaponAdditionShootSpecialBulletConfigData = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponAdditionShootSpecialBulletConfigData.Get(configId);
			if (weaponAdditionShootSpecialBulletConfigData == null)
			{
				Log.Error($"Cannot read {configId} WeaponAdditionShootSpecialBulletConfigData");
			}
		}
		return weaponAdditionShootSpecialBulletConfigData;
	}

	private WeaponAdditionOverheatConfigData GetAdditionOverheatConfigData(World world, int configId)
	{
		WeaponAdditionOverheatConfigData weaponAdditionOverheatConfigData = null;
		if (weaponAdditionOverheatConfigData == null)
		{
			weaponAdditionOverheatConfigData = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponAdditionOverheatConfigData.Get(configId);
			if (weaponAdditionOverheatConfigData == null)
			{
				Log.Error($"Cannot read {configId} WeaponAdditionOverheatConfigData");
			}
		}
		return weaponAdditionOverheatConfigData;
	}

	private WeaponAdditionSpinUpConfigData GetAdditionSpinUpConfigData(World world, int configId)
	{
		WeaponAdditionSpinUpConfigData weaponAdditionSpinUpConfigData = null;
		if (weaponAdditionSpinUpConfigData == null)
		{
			weaponAdditionSpinUpConfigData = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponAdditionSpinUpConfigData.Get(configId);
			if (weaponAdditionSpinUpConfigData == null)
			{
				Log.Error($"Cannot read {configId} WeaponAdditionSpinUpConfigData");
			}
		}
		return weaponAdditionSpinUpConfigData;
	}

	private WeaponAdditionEnergyBuffConfigData GetAdditionEnergyBuffConfigData(World world, int configId)
	{
		WeaponAdditionEnergyBuffConfigData weaponAdditionEnergyBuffConfigData = null;
		if (weaponAdditionEnergyBuffConfigData == null)
		{
			weaponAdditionEnergyBuffConfigData = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbWeaponAdditionEnergyBuffConfigData.Get(configId);
			if (weaponAdditionEnergyBuffConfigData == null)
			{
				Log.Error($"Cannot read {configId} WeaponAdditionEnergyBuffConfigData");
			}
		}
		return weaponAdditionEnergyBuffConfigData;
	}

	public WeaponFireLogicData GetWeaponFireLogicData(World world, uint weaponId, FireMode mode)
	{
		WeaponFireLogicData fireLogicDataByIdAndMode = GetFireLogicDataByIdAndMode(world, weaponId, mode);
		if (fireLogicDataByIdAndMode != null)
		{
			return fireLogicDataByIdAndMode;
		}
		return null;
	}

	public BaseFireLogicConfigData GetWeaponFireLogicValue(World world, uint weaponId, FireMode mode)
	{
		return GetFireLogicDataByIdAndMode(world, weaponId, mode)?.FireLogicData;
	}

	public BaseFireLogicConfigData GetWeaponFireLogicValue(World world, Entity weaponEntity, FireMode fireMode)
	{
		WeaponTagComponent component = weaponEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return null;
		}
		return GetWeaponFireLogicValue(world, component.WeaponId, fireMode);
	}

	public T GetWeaponFireLogicValue<T>(World world, Entity wpEntity, FireMode mode) where T : BaseFireLogicConfigData
	{
		WeaponTagComponent component = wpEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return null;
		}
		uint weaponId = component.WeaponId;
		WeaponFireLogicData fireLogicDataByIdAndMode = GetFireLogicDataByIdAndMode(world, weaponId, mode);
		if (fireLogicDataByIdAndMode != null)
		{
			return fireLogicDataByIdAndMode.FireLogicData as T;
		}
		return null;
	}

	public T GetWeaponFireLogicValue<T>(World world, uint weaponId, FireMode mode) where T : BaseFireLogicConfigData
	{
		WeaponFireLogicData fireLogicDataByIdAndMode = GetFireLogicDataByIdAndMode(world, weaponId, mode);
		if (fireLogicDataByIdAndMode != null)
		{
			return fireLogicDataByIdAndMode.FireLogicData as T;
		}
		return null;
	}

	private WeaponFireLogicData GetFireLogicDataByIdAndMode(World world, uint weaponId, FireMode fireMode)
	{
		if (!_weaponConfigAndFireLogicDataDic.TryGetValue(weaponId, out WeaponConfigAndFireLogicData value))
		{
			InitWeaponConfigData(world, weaponId);
		}
		else
		{
			value = _weaponConfigAndFireLogicDataDic[weaponId];
		}
		return value.GetWeaponLogicDataByMode(fireMode);
	}

	public WeaponPersistenceConfigComponentData GetWeaponPersistenceConfigData(World world, uint weaponId)
	{
		if (!_weaponConfigAndFireLogicDataDic.TryGetValue(weaponId, out WeaponConfigAndFireLogicData value))
		{
			WeaponConfigAndFireLogicData weaponConfigAndFireLogicData = InitWeaponConfigData(world, weaponId);
			if (weaponConfigAndFireLogicData == null)
			{
				Log.Error($"[WeaponConfigManager] weaponId = {weaponId} configAndFireLogicData == null");
				return null;
			}
			return weaponConfigAndFireLogicData.persistenceConfigData;
		}
		return value.persistenceConfigData;
	}

	public T GetWeaponPersistenceConfigData<T>(World world, uint weaponId) where T : WeaponPersistenceConfigComponentData
	{
		return GetWeaponPersistenceConfigData(world, weaponId) as T;
	}

	public WeaponPersistenceConfigComponentData GetWeaponPersistenceConfigData(World world, Entity wpEntity)
	{
		if (wpEntity == null)
		{
			return null;
		}
		if (wpEntity.GetComponent<WeaponTagComponent, Game>() == null)
		{
			return null;
		}
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		return GetWeaponPersistenceConfigData(world, weaponId);
	}

	public T GetWeaponPersistenceConfigData<T>(World world, Entity wpEntity) where T : WeaponPersistenceConfigComponentData
	{
		return GetWeaponPersistenceConfigData(world, wpEntity) as T;
	}

	public List<float2> GetShotPunchAngleList(World world, uint weaponId, FireMode mode)
	{
		return GetWeaponFireLogicData(world, weaponId, mode).ShotPunchAngleList;
	}

	public WeaponDecalAndHitData FindWeaponDecalAndHitConfig(World world, string configFileName, uint weaponId, LRWeaponType lrWeaponType)
	{
		if (!_weaponConfigAndFireLogicDataDic.ContainsKey(weaponId))
		{
			InitWeaponConfigData(world, weaponId);
		}
		if (_weaponConfigAndFireLogicDataDic.TryGetValue(weaponId, out WeaponConfigAndFireLogicData value))
		{
			if (lrWeaponType == LRWeaponType.LeftWeapon)
			{
				return value.weaponSecondDecalAndHitData;
			}
			return value.weaponDecalAndHitData;
		}
		return null;
	}

	public List<float2> GetWeaponOffsetAngleListData(World world, uint weaponId, FireMode mode, int indexFrom1)
	{
		List<List<float2>> offsetAngleList = GetWeaponFireLogicData(world, weaponId, mode).OffsetAngleList;
		if (offsetAngleList == null || offsetAngleList.Count == 0)
		{
			return null;
		}
		int count = offsetAngleList.Count;
		int num = indexFrom1 - 1;
		if (num < 0)
		{
			Log.Error("[WeaponConfigManager] offsetAngle indexFrom1 < 1");
			return null;
		}
		if (num >= count)
		{
			num %= count;
		}
		return offsetAngleList[num];
	}

	public void GetWeaponShotGunOffsetAnglePoints(World world, uint weaponId, FireMode mode, int maxCount, ref List<float2> points)
	{
		if (points == null)
		{
			return;
		}
		WeaponFireLogicData weaponFireLogicData = GetWeaponFireLogicData(world, weaponId, mode);
		if (weaponFireLogicData != null)
		{
			float innerCircleRadius = weaponFireLogicData.InnerCircleRadius;
			float outCircleRadius = weaponFireLogicData.OutCircleRadius;
			int innerCircleShotCount = weaponFireLogicData.InnerCircleShotCount;
			int centerCircleShotCount = weaponFireLogicData.CenterCircleShotCount;
			float innerCircleRange = weaponFireLogicData.InnerCircleRange;
			float outCircleRange = weaponFireLogicData.OutCircleRange;
			for (int i = 0; i < centerCircleShotCount; i++)
			{
				points.Add(float2.zero);
			}
			float randomOffsetAngle = UnityEngine.Random.value * weaponFireLogicData.InnerCircleRandomRotate;
			float randomOffsetAngle2 = UnityEngine.Random.value * weaponFireLogicData.OutCircleRandomRotate;
			GeneratePoints(innerCircleRadius - innerCircleRange, innerCircleRadius + innerCircleRange, innerCircleShotCount, ref points, randomOffsetAngle);
			GeneratePoints(outCircleRadius - outCircleRange, outCircleRadius + outCircleRange, maxCount - points.Count, ref points, randomOffsetAngle2);
		}
	}

	private void GeneratePoints(float a, float b, int x, ref List<float2> points, float randomOffsetAngle)
	{
		float num = MathF.PI * 2f / (float)x;
		a = math.max(a, 0f);
		b = math.max(b, 0f);
		for (int i = 0; i < x; i++)
		{
			float x2 = (float)i * num + randomOffsetAngle;
			float num2 = b + UnityEngine.Random.value * (a - b);
			float x3 = num2 * MathF.Cos(x2);
			float y = num2 * MathF.Sin(x2);
			points.Add(new float2(x3, y));
		}
	}

	public float GetWeaponOffsetAngleRandomDelta(World world, uint weaponId, FireMode mode, int indexFrom1)
	{
		List<float> offsetAngleRandomDeltaList = GetWeaponFireLogicData(world, weaponId, mode).OffsetAngleRandomDeltaList;
		if (offsetAngleRandomDeltaList == null || offsetAngleRandomDeltaList.Count == 0)
		{
			return 0f;
		}
		int count = offsetAngleRandomDeltaList.Count;
		int num = indexFrom1 - 1;
		if (num < 0)
		{
			Log.Error("[WeaponConfigManager] offsetAngleRandomDelta indexFrom1 < 1");
			return 0f;
		}
		if (num >= count)
		{
			num %= count;
		}
		return offsetAngleRandomDeltaList[num];
	}

	public List<float> GetWeaponCrosshairScaleList(World world, uint weaponId, FireMode mode)
	{
		return GetWeaponFireLogicData(world, weaponId, mode).CrosshairMoveByPunchAngleList;
	}
}
