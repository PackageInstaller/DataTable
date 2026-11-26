using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Table;

public struct TDWorldBreakableTemplate
{
	private BreakableProperty m_BreakProperty;

	public int rowOffset;

	public int id => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 0);

	public float speed => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 1);

	public float duration => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 2);

	public float amount => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 3);

	public int useBlink => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 4);

	public string blinkColor => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString blinkColorVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 5);

	public float blinkRange => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 6);

	public string mediaPack => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString mediaPackVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 7);

	public string mediaPackAttack => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString mediaPackAttackVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 8);

	public float mediaPackOffset => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 9);

	public float gravity => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 10);

	public float shrink => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 11);

	public float yForceSpeed => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 12);

	public float messChaos => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 13);

	public float forceMin => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 14);

	public float forceMax => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 15);

	public float rForceMin => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 16);

	public float rForceMax => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 17);

	public float allStep => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 18);

	public string allBloodList => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString allBloodListVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 19);

	public string allWeaponDamage => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString allWeaponDamageVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 20);

	public string disWeapon => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString disWeaponVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 21);

	public string advWeapon => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString advWeaponVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 22);

	public float canAttackCD => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 23);

	public string effectLoopName => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString effectLoopNameVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 24);

	public string effectHitName => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString effectHitNameVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 25);

	public int breakableType => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 26);

	public string disElemental => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString disElementalVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 27);

	public string advElemental => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString advElementalVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 28);

	public int rightSkillId => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 29);

	public int wrongSkillId => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 30);

	public Dictionary<string, float> param => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 31));

	public Dictionary<string, string> stringParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 32));

	public Dictionary<string, int> intParam => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 33));

	public string boolParam => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 34).value;

	public VString boolParamVStr => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetVString(rowOffset, 34);

	public int toolTypeID => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 35);

	public float itemDistance => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 36);

	public float attackForceScale => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 37);

	public float attackYDelta => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 38);

	public float mediaPackScale => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 39);

	public int eatHp => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetInt(rowOffset, 40);

	public float trackHud => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 41);

	public float aoiType => TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetInstance().GetFloat(rowOffset, 42);

	public int GetIntParamCount()
	{
		return intParam.Count;
	}

	public KeyValuePair<string, int> GetIntParamListData(int index)
	{
		if (intParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, int>.Enumerator enumerator = intParam.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetFloatParamCount()
	{
		return param.Count;
	}

	public KeyValuePair<string, float> GetFloatParamListData(int index)
	{
		if (intParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, float>.Enumerator enumerator = param.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetBoolParamCount()
	{
		return Singleton<TableMgr>.Instance.GetStrBoolDict(boolParamVStr).Count;
	}

	public KeyValuePair<string, bool> GetBoolParamListData(int index)
	{
		if (intParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, bool>.Enumerator enumerator = Singleton<TableMgr>.Instance.GetStrBoolDict(boolParamVStr).GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetStringParamCount()
	{
		return stringParam.Count;
	}

	public KeyValuePair<string, string> GetStringParamListData(int index)
	{
		if (intParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, string>.Enumerator enumerator = stringParam.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public KeyValuePair<string, string> FindStringParamListData(string name, ref bool isSuccess)
	{
		if (GetStringParamCount() <= 0)
		{
			isSuccess = false;
			return default;
		}
		foreach (KeyValuePair<string, string> item in stringParam)
		{
			if (item.Key.MEquals(name))
			{
				isSuccess = true;
				return item;
			}
		}
		isSuccess = false;
		return default;
	}

	public void InitPropertyBoard()
	{
		if (m_BreakProperty == null)
		{
			m_BreakProperty = new BreakableProperty();
		}
		if (m_BreakProperty.isEmpty)
		{
			m_BreakProperty.SetProperty("speed", speed);
			m_BreakProperty.SetProperty("duration", duration);
			m_BreakProperty.SetProperty("amount", amount);
			m_BreakProperty.SetProperty("useBlink", useBlink);
			m_BreakProperty.SetProperty("blinkColor", blinkColor);
			m_BreakProperty.SetProperty("blinkRange", blinkRange);
			m_BreakProperty.SetProperty("MediaPack", mediaPack);
			m_BreakProperty.SetProperty("MediaPack_Attack", mediaPackAttack);
			m_BreakProperty.SetProperty("MediaPack_offset", mediaPackOffset);
			m_BreakProperty.SetProperty("MediaPack_scale", mediaPackScale);
			m_BreakProperty.SetProperty("Gravity", gravity);
			m_BreakProperty.SetProperty("Shrink", shrink);
			m_BreakProperty.SetProperty("YForceSpeed", yForceSpeed);
			m_BreakProperty.SetProperty("MessChaos", messChaos);
			m_BreakProperty.SetProperty("ForceMin", forceMin);
			m_BreakProperty.SetProperty("ForceMax", forceMax);
			m_BreakProperty.SetProperty("RForceMin", rForceMin);
			m_BreakProperty.SetProperty("RForceMax", rForceMax);
			m_BreakProperty.SetProperty("allStep", allStep);
			m_BreakProperty.SetProperty("AllBloodList", allBloodList);
			m_BreakProperty.SetProperty("AllWeaponDamage", allWeaponDamage);
			m_BreakProperty.SetProperty("DisWeapon", disWeapon);
			m_BreakProperty.SetProperty("AdvWeapon", advWeapon);
			m_BreakProperty.SetProperty("canAttackCD", canAttackCD);
			m_BreakProperty.SetProperty("EffectLoopName", effectLoopName);
			m_BreakProperty.SetProperty("EffectHitName", effectHitName);
		}
	}

	public int GetPropertyDataCount()
	{
		return m_BreakProperty.GetPropertyDataCount();
	}

	public string GetPropertyDataName(int index)
	{
		return m_BreakProperty.GetPropertyDataName(index);
	}

	public BreakableProperty GetPropertyData()
	{
		return m_BreakProperty;
	}

	public static bool operator ==(TDWorldBreakableTemplate left, TDWorldBreakableTemplate right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBreakableTemplate left, TDWorldBreakableTemplate right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBreakableTemplate? left, TDWorldBreakableTemplate? right)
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

	public static bool operator !=(TDWorldBreakableTemplate? left, TDWorldBreakableTemplate? right)
	{
		return !(left == right);
	}
}
