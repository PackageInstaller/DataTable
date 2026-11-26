using System;
using System.Globalization;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemAutoMoveBehaviour : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemAutoMoveConfig>
{
	private ulong m_WorldUnitId;

	private float m_MoveDuration;

	private float m_StayDuration;

	private float m_FullCycleDuration;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		m_WorldUnitId = dataAggregate.WorldUnitId;
		TryLoadExpandParams();
	}

	protected override void OnPlay(WorldItemAutoMoveConfig config)
	{
		Vector3 vector = ToLocal(config.moveRangeMin, config.isRelative);
		Vector3 vector2 = ToLocal(config.moveRangeMax, config.isRelative);
		Vector3 vector3 = ((!config.isOn) ? ToLocal(config.originPos, config.isRelative) : ClampVector3(ToLocal(config.originPos, config.isRelative), vector, vector2));
		if (!config.isOn)
		{
			transform.localPosition = vector3;
			m_IsPlaying = false;
			return;
		}
		m_MoveDuration = Mathf.Max(config.moveDuration, 0.001f);
		m_StayDuration = Mathf.Max(config.stayDuration, 0f);
		m_FullCycleDuration = 2f * m_MoveDuration + 2f * m_StayDuration;
		float value = InverseLerpVector3(vector, vector2, vector3);
		m_PassTime = Mathf.Clamp01(value) * m_MoveDuration;
		transform.localPosition = vector3;
		TryEnableEngineShadowForceUpdate();
	}

	protected override void OnTick(float deltaTime)
	{
		if (!TryGetPerform(m_CurrentPerformName, out var perform))
		{
			return;
		}
		if (!perform.isOn)
		{
			m_IsPlaying = false;
			return;
		}
		Vector3 a = ToLocal(perform.moveRangeMin, perform.isRelative);
		Vector3 vector = ToLocal(perform.moveRangeMax, perform.isRelative);
		m_PassTime += deltaTime;
		if (perform.isLoop)
		{
			float t = EvaluateCycleProgress(m_PassTime);
			transform.localPosition = Vector3.LerpUnclamped(a, vector, t);
			return;
		}
		float num = ((m_MoveDuration > 0f) ? (m_PassTime / m_MoveDuration) : 1f);
		if (num >= 1f)
		{
			transform.localPosition = vector;
			m_IsPlaying = false;
			TryDisableEngineShadowForceUpdate();
		}
		else
		{
			float t2 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(num));
			transform.localPosition = Vector3.LerpUnclamped(a, vector, t2);
		}
	}

	protected override void OnStop(string performName)
	{
		TryDisableEngineShadowForceUpdate();
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_PassTime = 0f;
		m_MoveDuration = 0f;
		m_StayDuration = 0f;
		m_FullCycleDuration = 0f;
		TryDisableEngineShadowForceUpdate();
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName))
		{
			m_IsPlaying = true;
		}
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (!TryGetPerform(performName, out var perform))
		{
			return;
		}
		m_CurrentPerformName = perform.performanceName;
		if (Mathf.Approximately(normalizedTime, 0f) || Mathf.Approximately(normalizedTime, 1f))
		{
			if (Mathf.Approximately(normalizedTime, 0f))
			{
				Vector3 min = ToLocal(perform.moveRangeMin, perform.isRelative);
				Vector3 max = ToLocal(perform.moveRangeMax, perform.isRelative);
				Vector3 localPosition = ClampVector3(ToLocal(perform.originPos, perform.isRelative), min, max);
				transform.localPosition = localPosition;
				m_PassTime = 0f;
				TryDisableEngineShadowForceUpdate();
			}
			else
			{
				m_PassTime = m_Duration;
				TryDisableEngineShadowForceUpdate();
			}
		}
	}

	private void TryLoadExpandParams()
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId);
		if (worldUnit == null)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < m_Performs.Count; i++)
		{
			WorldItemAutoMoveConfig worldItemAutoMoveConfig = m_Performs.get_Item(i);
			if (worldItemAutoMoveConfig != null)
			{
				TryOverrideBool(data, "isRelative", ref worldItemAutoMoveConfig.isRelative);
				TryOverrideFloat(data, "originX", ref worldItemAutoMoveConfig.originPos.x);
				TryOverrideFloat(data, "originY", ref worldItemAutoMoveConfig.originPos.y);
				TryOverrideFloat(data, "originZ", ref worldItemAutoMoveConfig.originPos.z);
				if (worldItemAutoMoveConfig.isOn)
				{
					TryOverrideFloat(data, "moveDuration", ref worldItemAutoMoveConfig.moveDuration);
					TryOverrideFloat(data, "stayDuration", ref worldItemAutoMoveConfig.stayDuration);
					TryOverrideBool(data, "isLoop", ref worldItemAutoMoveConfig.isLoop);
					TryOverrideFloat(data, "minX", ref worldItemAutoMoveConfig.moveRangeMin.x);
					TryOverrideFloat(data, "minY", ref worldItemAutoMoveConfig.moveRangeMin.y);
					TryOverrideFloat(data, "minZ", ref worldItemAutoMoveConfig.moveRangeMin.z);
					TryOverrideFloat(data, "maxX", ref worldItemAutoMoveConfig.moveRangeMax.x);
					TryOverrideFloat(data, "maxY", ref worldItemAutoMoveConfig.moveRangeMax.y);
					TryOverrideFloat(data, "maxZ", ref worldItemAutoMoveConfig.moveRangeMax.z);
				}
			}
		}
	}

	private static void TryOverrideFloat(TDWorldmap worldMapConfig, string key, ref float field)
	{
		string expandParam = worldMapConfig.GetExpandParam(key);
		if (!string.IsNullOrEmpty(expandParam) && TryParseFloat(expandParam, out var result))
		{
			field = result;
		}
	}

	private static void TryOverrideBool(TDWorldmap worldMapConfig, string key, ref bool field)
	{
		string expandParam = worldMapConfig.GetExpandParam(key);
		if (!string.IsNullOrEmpty(expandParam) && TryParseBool(expandParam, out var result))
		{
			field = result;
		}
	}

	private static bool TryParseFloat(string value, out float result)
	{
		return float.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result);
	}

	private static bool TryParseBool(string value, out bool result)
	{
		result = false;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		if (value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
			return true;
		}
		if (value == "0" || value.Equals("false", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
			return true;
		}
		return false;
	}

	private float EvaluateCycleProgress(float time)
	{
		if (m_FullCycleDuration <= 0f)
		{
			return 0f;
		}
		float num = time % m_FullCycleDuration;
		if (num < 0f)
		{
			num += m_FullCycleDuration;
		}
		if (num < m_MoveDuration)
		{
			return Mathf.SmoothStep(0f, 1f, num / m_MoveDuration);
		}
		num -= m_MoveDuration;
		if (num < m_StayDuration)
		{
			return 1f;
		}
		num -= m_StayDuration;
		if (num < m_MoveDuration)
		{
			return Mathf.SmoothStep(1f, 0f, num / m_MoveDuration);
		}
		return 0f;
	}

	private Vector3 ToLocal(Vector3 pos, bool isRelative)
	{
		if (isRelative)
		{
			return pos;
		}
		if (!(transform.parent != null))
		{
			return pos;
		}
		return transform.parent.InverseTransformPoint(pos);
	}

	private static float InverseLerpVector3(Vector3 a, Vector3 b, Vector3 value)
	{
		Vector3 rhs = b - a;
		float sqrMagnitude = rhs.sqrMagnitude;
		if (sqrMagnitude < 1E-07f)
		{
			return 0f;
		}
		return Vector3.Dot(value - a, rhs) / sqrMagnitude;
	}

	private static Vector3 ClampVector3(Vector3 value, Vector3 min, Vector3 max)
	{
		value.x = Mathf.Clamp(value.x, min.x, max.x);
		value.y = Mathf.Clamp(value.y, min.y, max.y);
		value.z = Mathf.Clamp(value.z, min.z, max.z);
		return value;
	}
}
