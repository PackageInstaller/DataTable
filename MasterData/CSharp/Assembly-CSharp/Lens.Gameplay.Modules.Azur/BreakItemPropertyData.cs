using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class BreakItemPropertyData
{
	private List<int> m_allWeaponDamage;

	private List<int> m_allBloodList;

	private List<int> m_disWeapon;

	private List<int> m_advWeapon;

	private List<int> m_disElemental;

	private List<int> m_advElemental;

	private Dictionary<int, string> m_elementMedia = new Dictionary<int, string>(2);

	public float gravity = -10f;

	public float shrink = 0.5f;

	public float yForceSpeed = 1.5f;

	public float messChaos;

	public float forceMin = 1f;

	public float forceMax = 1.5f;

	public float attackForceScale;

	public float attackYDelta;

	public string mediaPack_Attack = "pre_world_active_break_guanmu";

	public List<string> mediaPack = new List<string> { "pre_world_active_break_guanmu" };

	public float mediaPack_offset;

	public float mediaPack_scale;

	public float rForceMin = 0.9f;

	public float rForceMax = 1.2f;

	public int nowLastDamage;

	public int nowWeaponType;

	public int nowElementalType;

	public WorldConst.BreakItemType breakableType;

	public float canAttackCD;

	public bool isAttacked;

	public string effectLoopName = "";

	public string effectHitName = "";

	public float speed = 50f;

	public float amount = 0.15f;

	public float duration = 0.2f;

	public bool useBlink = true;

	public Color32 blinkColor = Color.white;

	public float blinkRange = 0.3f;

	public int rightSkillId;

	public int wrongSkillId;

	public bool isDestroyInstant;

	public int eatHpCost;

	public ulong enemyBossUUid;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Vector3 attackPoint { get; set; }

	public IReadOnlyList<int> allBloodList => m_allBloodList;

	public IReadOnlyList<int> allWeaponDamage => m_allWeaponDamage;

	public IReadOnlyList<int> disWeapon => m_disWeapon;

	public IReadOnlyList<int> advWeapon => m_advWeapon;

	public IReadOnlyList<int> disElemental => m_disElemental;

	public IReadOnlyList<int> advElemental => m_advElemental;

	public int allStep
	{
		get
		{
			if (allBloodList == null)
			{
				return 1;
			}
			return allBloodList.Count;
		}
	}

	public int nowStep { get; set; }

	public int nowBlood { get; set; }

	public int fullBlood => allBloodList.SafeGetData(0, 0);

	public int maxBlood
	{
		get
		{
			int num = allBloodList.get_Item(0);
			for (int i = 1; i < allBloodList.Count; i++)
			{
				if (allBloodList.get_Item(i) > num)
				{
					num = allBloodList.get_Item(i);
				}
			}
			return num;
		}
	}

	public bool TryGetElementMedia(int elementalRewardType, out string media)
	{
		return m_elementMedia.TryGetValue(elementalRewardType, out media);
	}

	public int GetDamage(DamageRecord origin)
	{
		int num = GetSpecialDamageCount();
		if (origin != null)
		{
			num = (int)((float)num * (float)origin.BreakItemDmgRate / 10000f);
		}
		return num;
	}

	public void InsetTemplate(int templateId, int overwriteId)
	{
		TDWorldBreakableTemplate data = TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(templateId);
		TDWorldBreakableOverwrite data2 = TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetData(overwriteId);
		if (data == null || data2 == null)
		{
			MJLog.LogError("[可破坏物] 可破坏物配置错误, 模板数据或覆盖数据为空 模板ID:{0} 覆盖ID:{1}", templateId, overwriteId);
			return;
		}
		gravity = GetSingleData(data.gravity, gravity, data2.gravity);
		shrink = GetSingleData(data.shrink, shrink, data2.shrink);
		yForceSpeed = GetSingleData(data.yForceSpeed, yForceSpeed, data2.yForceSpeed);
		messChaos = GetSingleData(data.messChaos, messChaos, data2.messChaos);
		forceMin = GetSingleData(data.forceMin, forceMin, data2.forceMin);
		forceMax = GetSingleData(data.forceMax, forceMax, data2.forceMax);
		attackForceScale = GetSingleData(data.attackForceScale, attackForceScale, data2.attackForceScale);
		attackYDelta = GetSingleData(data.attackYDelta, attackYDelta, data2.attackYDelta);
		mediaPack_Attack = GetStringData(data.mediaPackAttack, mediaPack_Attack, data2.mediaPackAttack);
		mediaPack_offset = GetSingleData(data.mediaPackOffset, mediaPack_offset, data2.mediaPackOffset);
		mediaPack_scale = GetSingleData(data.attackForceScale, mediaPack_scale, data2.mediaPackScale);
		string empty = string.Empty;
		empty = GetStringData(data.mediaPack, empty);
		mediaPack.Clear();
		if (data2.mediaPack.Count > 0)
		{
			mediaPack.AddRange(data2.mediaPack);
		}
		else
		{
			mediaPack.AddRange(empty.Split('|'));
		}
		rForceMin = GetSingleData(data.rForceMin, rForceMin, data2.rForceMin);
		rForceMax = GetSingleData(data.rForceMax, rForceMax, data2.rForceMax);
		m_allBloodList = ((m_allBloodList == null) ? new List<int>() : m_allBloodList);
		m_allWeaponDamage = ((m_allWeaponDamage == null) ? new List<int>() : m_allWeaponDamage);
		m_disWeapon = ((m_disWeapon == null) ? new List<int>() : m_disWeapon);
		m_advWeapon = ((m_advWeapon == null) ? new List<int>() : m_advWeapon);
		m_disElemental = ((m_disElemental == null) ? new List<int>() : m_disElemental);
		m_advElemental = ((m_advElemental == null) ? new List<int>() : m_advElemental);
		GetStringDataList(m_allBloodList, data.allBloodList, data2.allBloodList);
		GetStringDataList(m_allWeaponDamage, data.allWeaponDamage, data2.allWeaponDamage);
		GetStringDataList(m_disWeapon, data.disWeapon, data2.disWeapon);
		GetStringDataList(m_advWeapon, data.advWeapon, data2.advWeapon);
		GetStringDataList(m_disElemental, data.disElemental, data2.disElemental);
		GetStringDataList(m_advElemental, data.advElemental, data2.advElemental);
		SetElementMedia(data2.elementMedia);
		breakableType = (WorldConst.BreakItemType)((data2.breakableType != 0) ? data2.breakableType : data.breakableType);
		canAttackCD = 0f;
		isAttacked = false;
		isDestroyInstant = false;
		enemyBossUUid = 0uL;
		effectLoopName = GetStringData(data.effectLoopName, effectLoopName, data2.effectLoopName);
		effectHitName = GetStringData(data.effectHitName, effectHitName, data2.effectHitName);
		speed = GetSingleData(data.speed, speed, data2.speed);
		amount = GetSingleData(data.amount, amount, data2.amount);
		duration = GetSingleData(data.duration, duration, data2.duration);
		useBlink = data.useBlink == 1;
		string arg = (string.IsNullOrEmpty(data2.blinkColor) ? data.blinkColor : data2.blinkColor);
		ColorUtility.TryParseHtmlString(StringTool.Format("#{0}", arg), out var color);
		blinkColor = color;
		blinkRange = GetSingleData(data.blinkRange, blinkRange, data2.blinkRange);
		rightSkillId = ((data2.rightSkillId != 0) ? data2.rightSkillId : data.rightSkillId);
		wrongSkillId = ((data2.wrongSkillId != 0) ? data2.wrongSkillId : data.wrongSkillId);
		eatHpCost = ((data2.eatHp != 0) ? data2.eatHp : data.eatHp);
	}

	public void InsetOverwrite(int overwriteId)
	{
		TDWorldBreakableOverwrite data = TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetData(overwriteId);
		if (data == null)
		{
			MJLog.LogError("[可破坏物] 可破坏物配置错误, 模板数据或覆盖数据为空 模板ID为空:{0} ", overwriteId);
			return;
		}
		gravity = GetSingleData(data.gravity, gravity);
		shrink = GetSingleData(data.shrink, shrink);
		yForceSpeed = GetSingleData(data.yForceSpeed, yForceSpeed);
		messChaos = GetSingleData(data.messChaos, messChaos);
		forceMin = GetSingleData(data.forceMin, forceMin);
		forceMax = GetSingleData(data.forceMax, forceMax);
		mediaPack_Attack = GetStringData(data.mediaPackAttack, mediaPack_Attack, string.Empty);
		mediaPack_offset = GetSingleData(data.mediaPackOffset, mediaPack_offset);
		mediaPack_scale = GetSingleData(data.mediaPackScale, mediaPack_scale);
		mediaPack.Clear();
		if (data.mediaPack.Count > 0)
		{
			mediaPack.AddRange(data.mediaPack);
		}
		rForceMin = GetSingleData(data.rForceMin, rForceMin);
		rForceMax = GetSingleData(data.rForceMax, rForceMax);
		m_allBloodList = ((m_allBloodList == null) ? new List<int>() : m_allBloodList);
		m_allWeaponDamage = ((m_allWeaponDamage == null) ? new List<int>() : m_allWeaponDamage);
		m_disWeapon = ((m_disWeapon == null) ? new List<int>() : m_disWeapon);
		m_advWeapon = ((m_advWeapon == null) ? new List<int>() : m_advWeapon);
		m_disElemental = ((m_disElemental == null) ? new List<int>() : m_disElemental);
		m_advElemental = ((m_advElemental == null) ? new List<int>() : m_advElemental);
		GetStringDataList(m_allBloodList, data.allBloodList);
		GetStringDataList(m_allWeaponDamage, data.allWeaponDamage);
		GetStringDataList(m_disWeapon, data.disWeapon);
		GetStringDataList(m_advWeapon, data.advWeapon);
		GetStringDataList(m_disElemental, data.disElemental);
		GetStringDataList(m_advElemental, data.advElemental);
		SetElementMedia(data.elementMedia);
		breakableType = ((data.breakableType != 0) ? ((WorldConst.BreakItemType)data.breakableType) : breakableType);
		canAttackCD = 0f;
		isAttacked = false;
		isDestroyInstant = false;
		enemyBossUUid = 0uL;
		effectLoopName = GetStringData(data.effectLoopName, effectLoopName);
		effectHitName = GetStringData(data.effectHitName, effectHitName);
		speed = GetSingleData(data.speed, speed);
		amount = GetSingleData(data.amount, amount);
		duration = GetSingleData(data.duration, duration);
		useBlink = data.useBlink == 1;
		if (data.blinkColor != null)
		{
			ColorUtility.TryParseHtmlString(StringTool.Format("#{0}", data.blinkColor), out var color);
			blinkColor = color;
		}
		blinkRange = GetSingleData(data.blinkRange, blinkRange);
		rightSkillId = ((data.rightSkillId != 0) ? data.rightSkillId : rightSkillId);
		wrongSkillId = ((data.wrongSkillId != 0) ? data.wrongSkillId : wrongSkillId);
	}

	public void InsetTemplate(int template)
	{
		TDWorldBreakableTemplate data = TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(template);
		if (!(data == null))
		{
			gravity = GetSingleData(data.gravity, gravity);
			shrink = GetSingleData(data.shrink, shrink);
			yForceSpeed = GetSingleData(data.yForceSpeed, yForceSpeed);
			messChaos = GetSingleData(data.messChaos, messChaos);
			forceMin = GetSingleData(data.forceMin, forceMin);
			forceMax = GetSingleData(data.forceMax, forceMax);
			mediaPack_Attack = GetStringData(data.mediaPackAttack, mediaPack_Attack);
			mediaPack_offset = GetSingleData(data.mediaPackOffset, mediaPack_offset);
			mediaPack_scale = GetSingleData(data.mediaPackScale, mediaPack_scale);
			string empty = string.Empty;
			empty = GetStringData(data.mediaPack, empty);
			mediaPack.Clear();
			mediaPack.AddRange(empty.Split('|'));
			rForceMin = GetSingleData(data.rForceMin, rForceMin);
			rForceMax = GetSingleData(data.rForceMax, rForceMax);
			m_allBloodList = ((m_allBloodList == null) ? new List<int>() : m_allBloodList);
			m_allWeaponDamage = ((m_allWeaponDamage == null) ? new List<int>() : m_allWeaponDamage);
			m_disWeapon = ((m_disWeapon == null) ? new List<int>() : m_disWeapon);
			m_advWeapon = ((m_advWeapon == null) ? new List<int>() : m_advWeapon);
			m_disElemental = ((m_disElemental == null) ? new List<int>() : m_disElemental);
			m_advElemental = ((m_advElemental == null) ? new List<int>() : m_advElemental);
			GetStringDataList(m_allBloodList, data.allBloodList);
			GetStringDataList(m_allWeaponDamage, data.allWeaponDamage);
			GetStringDataList(m_disWeapon, data.disWeapon);
			GetStringDataList(m_advWeapon, data.advWeapon);
			GetStringDataList(m_disElemental, data.disElemental);
			GetStringDataList(m_advElemental, data.advElemental);
			SetElementMedia(null);
			breakableType = ((data.breakableType != 0) ? ((WorldConst.BreakItemType)data.breakableType) : breakableType);
			canAttackCD = 0f;
			isAttacked = false;
			isDestroyInstant = false;
			enemyBossUUid = 0uL;
			effectLoopName = GetStringData(data.effectLoopName, effectLoopName);
			effectHitName = GetStringData(data.effectHitName, effectHitName);
			speed = GetSingleData(data.speed, speed);
			amount = GetSingleData(data.amount, amount);
			duration = GetSingleData(data.duration, duration);
			useBlink = data.useBlink == 1;
			if (data.blinkColor != null)
			{
				ColorUtility.TryParseHtmlString(StringTool.Format("#{0}", data.blinkColor), out var color);
				blinkColor = color;
			}
			blinkRange = GetSingleData(data.blinkRange, blinkRange);
			rightSkillId = ((data.rightSkillId != 0) ? data.rightSkillId : rightSkillId);
			wrongSkillId = ((data.wrongSkillId != 0) ? data.wrongSkillId : wrongSkillId);
		}
	}

	private int GetDefaultDamageCount()
	{
		if (allWeaponDamage.Count <= 2)
		{
			return allWeaponDamage.SafeGetData(0, 0);
		}
		if (advWeapon.Contains(nowWeaponType))
		{
			return allWeaponDamage.SafeGetData(0, 0);
		}
		if (disWeapon.Contains(nowWeaponType))
		{
			return allWeaponDamage.SafeGetData(2, 0);
		}
		if (TDGameTable.QueryInt(ConstType.BREAKABLE_DEFAULT_WEAPON, 400) == nowWeaponType)
		{
			return allWeaponDamage.SafeGetData(2, 0);
		}
		return allWeaponDamage.SafeGetData(1, 0);
	}

	private int GetSpecialDamageCount()
	{
		if (breakableType == WorldConst.BreakItemType.ElementRelated)
		{
			if (advElemental.Contains(nowElementalType))
			{
				return allWeaponDamage.SafeGetData(0, 0);
			}
			if (disElemental.Contains(nowElementalType))
			{
				return allWeaponDamage.SafeGetData(2, 0);
			}
			return allWeaponDamage.SafeGetData(1, 0);
		}
		return GetDefaultDamageCount();
	}

	private float GetSingleData(float newData, float oriData, float overwriteData = 0f)
	{
		if (!WorldHelper.SingleEquals(overwriteData, 0f))
		{
			return overwriteData;
		}
		if (WorldHelper.SingleEquals(newData, 0f))
		{
			return oriData;
		}
		return newData;
	}

	private string GetStringData(string newData, string oriData, string overwriteData = null)
	{
		_ = string.Empty;
		if (!string.IsNullOrEmpty(overwriteData))
		{
			return overwriteData;
		}
		if (string.IsNullOrEmpty(newData))
		{
			return oriData;
		}
		return newData;
	}

	public void GetStringDataList(List<int> result, string dataList, string overdata = null)
	{
		if (result == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(overdata))
		{
			TDWorldBreakableTemplateTable.GetStringDataList(overdata, result);
			if (result.Count > 0)
			{
				return;
			}
		}
		if (!string.IsNullOrEmpty(dataList))
		{
			TDWorldBreakableTemplateTable.GetStringDataList(dataList, result);
		}
	}

	private void SetElementMedia(string data)
	{
		m_elementMedia.Clear();
		if (!string.IsNullOrEmpty(data))
		{
			data.ToDict(ref m_elementMedia);
		}
	}

	public void OnReset()
	{
		m_elementMedia.Clear();
	}
}
