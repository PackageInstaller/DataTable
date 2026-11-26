using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDUnit
{
	private Dictionary<int, (int, int, float)> m_FondleAnimDistanceCache;

	public int rowOffset;

	public int id => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] model => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] animatorConfig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 2));

	public string animatorTimelinePreload => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString animatorTimelinePreloadVStr => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 3);

	public string[] characterControl => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] animBakeConfig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] avatarTexture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] fsmconfig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 7));

	public float moveSpeedAcceleration => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 8);

	public int rotationAngularVelocity => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 9);

	public int moveDirAngularVelocity => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 10);

	public float modelSpeed => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 11);

	public float speedRunSpeed => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 12);

	public float walkSpeed => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 13);

	public int spStopStartFrame => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 14);

	public int effectScale => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 15);

	public int starlinkEffectScale => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 16);

	public int worldEffectScale => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 17);

	public float floatingTextRange => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 18);

	public int colliderId => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 19);

	public List<float> kibocollider => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 20));

	public float colliderParm => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 21);

	public int yLock => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 22);

	public float fallowCamShift => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 23);

	public float swimmingFollowCamShift => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 24);

	public float focusCamShift => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 25);

	public float focusMountCamShift => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 26);

	public float catchfollowCamShift => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 27);

	public List<int> photoPose => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 28));

	public List<int> photoExpr => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 29));

	public List<float> modelScale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 30));

	public List<float> homePetModelScale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 31));

	public List<float> petModelScale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 32));

	public List<float> kiboduelPetModelScale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 33));

	public int skillBodyTag => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 34);

	public string bloodBarNode => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 35).value;

	public VString bloodBarNodeVStr => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 35);

	public List<float> bloodBarPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 36));

	public int bloodBarType => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 37);

	public float resonanceRotate => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 38);

	public string[] petIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 39));

	public List<string> looaAtCamera => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 40));

	public string[] unlockBossCamera => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 41));

	public int unlockBossCameraPriority => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 42);

	public int looaAtTime => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 43);

	public float lookAtIkDistance => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 44);

	public List<float> lookAtIkAngle => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 45));

	public string lookAtIkPoint => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 46).value;

	public VString lookAtIkPointVStr => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 46);

	public List<string> beHitPoint => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 47));

	public List<string> deadEffect => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 48));

	public float corpseTime => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 49);

	public int animId => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 50);

	public List<string> swimEffect => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 51));

	public int intowaterBubbleEffectTime => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 52);

	public int intowaterEffectTime => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 53);

	public float intowaterEffectSpeed => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 54);

	public string personalEffect => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 55).value;

	public VString personalEffectVStr => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 55);

	public List<string> specialParm => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 56));

	public int knockDataIndex => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 57);

	public float beHitSpace => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 58);

	public float damageEffectZOffect => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetFloat(rowOffset, 59);

	public string fondleAniParam => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 60).value;

	public VString fondleAniParamVStr => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 60);

	public string[] monsterCamera => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 61));

	public List<float> monsterCameraDistance => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetVString(rowOffset, 62));

	public int disableMove => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 63);

	public int kiboArenaBodyType => TDBaseTable<TDUnitTable, TDUnit, int>.GetInstance().GetInt(rowOffset, 64);

	public List<int> GetBaseAttribute()
	{
		return photoPose;
	}

	public List<int> GetPhotoExpr()
	{
		return photoExpr;
	}

	public List<float> GetModelScale()
	{
		return modelScale;
	}

	public List<float> GetHomePetModelScale()
	{
		return homePetModelScale;
	}

	public List<float> GetPetModelScale()
	{
		return petModelScale;
	}

	public List<float> GetLookAtIkAngle()
	{
		return lookAtIkAngle;
	}

	public List<float> GetBloodBarPos()
	{
		return bloodBarPos;
	}

	public List<string> GetSwimEffect()
	{
		return swimEffect;
	}

	public List<List<string>> GetPersonalEffect()
	{
		return Singleton<TableMgr>.Instance.GetListListStr(personalEffectVStr);
	}

	public Dictionary<int, (int, int, float)> GetFondleAnimDistance()
	{
		if (m_FondleAnimDistanceCache == null)
		{
			m_FondleAnimDistanceCache = new Dictionary<int, (int, int, float)>();
			List<List<float>> listListFloat = Singleton<TableMgr>.Instance.GetListListFloat(fondleAniParamVStr);
			for (int i = 0; i < listListFloat.Count; i++)
			{
				List<float> list = listListFloat.get_Item(i);
				m_FondleAnimDistanceCache.Add((int)list.get_Item(1), ((int)list.get_Item(0), (int)list.get_Item(1), list.get_Item(2)));
			}
		}
		return m_FondleAnimDistanceCache;
	}

	public Dictionary<int, (int, int, float)> GetFondleAnimParamAnimKey()
	{
		if (m_FondleAnimDistanceCache == null)
		{
			m_FondleAnimDistanceCache = new Dictionary<int, (int, int, float)>();
			List<List<float>> listListFloat = Singleton<TableMgr>.Instance.GetListListFloat(fondleAniParamVStr);
			for (int i = 0; i < listListFloat.Count; i++)
			{
				List<float> list = listListFloat.get_Item(i);
				m_FondleAnimDistanceCache.Add((int)list.get_Item(1), ((int)list.get_Item(0), (int)list.get_Item(1), list.get_Item(2)));
			}
		}
		return m_FondleAnimDistanceCache;
	}

	public Dictionary<int, (int, int, float)> GetFondleAnimParamSkinKey()
	{
		if (m_FondleAnimDistanceCache == null)
		{
			m_FondleAnimDistanceCache = new Dictionary<int, (int, int, float)>();
			List<List<float>> listListFloat = Singleton<TableMgr>.Instance.GetListListFloat(fondleAniParamVStr);
			for (int i = 0; i < listListFloat.Count; i++)
			{
				List<float> list = listListFloat.get_Item(i);
				m_FondleAnimDistanceCache.Add((int)list.get_Item(0), ((int)list.get_Item(0), (int)list.get_Item(1), list.get_Item(2)));
			}
		}
		return m_FondleAnimDistanceCache;
	}

	public List<string> GetDeadEffect()
	{
		return deadEffect;
	}

	public List<string> GetBeHitPoint()
	{
		return beHitPoint;
	}

	public List<string> GetSpecialParm()
	{
		return specialParm;
	}

	public string GetUnlockBossCameraPath(int specialParamIndex = 0)
	{
		if (unlockBossCamera == null || specialParamIndex >= unlockBossCamera.Length)
		{
			return null;
		}
		return unlockBossCamera[specialParamIndex];
	}

	public string GetPetTransformCameraPath(int specialParamIndex = 0)
	{
		if (monsterCamera == null || specialParamIndex >= monsterCamera.Length)
		{
			return null;
		}
		return monsterCamera[specialParamIndex];
	}

	public List<float> GetMonsterCameraDistance()
	{
		return monsterCameraDistance;
	}

	public string getModel(int index, int isSpecial = 0)
	{
		if (model == null)
		{
			return null;
		}
		if (index >= model.Length)
		{
			return null;
		}
		return model[index];
	}

	public string GetModelPath(int color = 0, int skinId = 0)
	{
		TDPetSkin tDPetSkin = ((skinId > 0) ? TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(skinId) : default(TDPetSkin));
		TDUnit tDUnit = ResolvePetSkinUnit(tDPetSkin);
		string[] array = tDUnit.model;
		if (array == null || array.Length == 0)
		{
			return null;
		}
		string text = array[0];
		List<string> list = tDUnit.specialParm;
		if (color > 0 && list != null && color <= list.Count)
		{
			string text2 = list.get_Item(color - 1);
			text = text.Replace(".prefab", "_" + text2 + ".prefab");
		}
		if (tDPetSkin != null && !string.IsNullOrEmpty(tDPetSkin.unitSuffix))
		{
			string newValue = $"_{tDPetSkin.unitSuffix}.prefab";
			text = text.Replace(".prefab", newValue);
		}
		return text;
	}

	public string GetControllerPath(int animatorControllerTypeId, int skinId = 0)
	{
		TDPetSkin tDPetSkin = ((skinId > 0) ? TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(skinId) : default(TDPetSkin));
		string[] array = ResolvePetSkinUnit(tDPetSkin).animatorConfig;
		if (array == null || array.Length <= animatorControllerTypeId)
		{
			return null;
		}
		string text = array[animatorControllerTypeId];
		if (tDPetSkin != null && !string.IsNullOrEmpty(tDPetSkin.animatorSuffix))
		{
			text = text.Replace(".asset", "_" + tDPetSkin.animatorSuffix + ".asset");
		}
		return text;
	}

	private TDUnit ResolvePetSkinUnit(TDPetSkin skinConfig)
	{
		if (skinConfig == null || skinConfig.isNormal)
		{
			return this;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(skinConfig.kiboId);
		if (data == null)
		{
			return this;
		}
		TDPet value = ((data.petskin > 0) ? TDBaseTable<TDPetTable, TDPet, int>.GetData(data.petskin) : data);
		if (value == null)
		{
			return this;
		}
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(value.unitId);
		if (!(data2 != null))
		{
			return this;
		}
		return data2;
	}

	public static bool operator ==(TDUnit left, TDUnit right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUnit left, TDUnit right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUnit? left, TDUnit? right)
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

	public static bool operator !=(TDUnit? left, TDUnit? right)
	{
		return !(left == right);
	}
}
