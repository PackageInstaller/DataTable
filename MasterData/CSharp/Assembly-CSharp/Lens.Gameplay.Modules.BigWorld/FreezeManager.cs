using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Core.MMap;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class FreezeManager : Singleton<FreezeManager>
{
	private struct SkillControl
	{
		public int skillId;

		public ulong version;
	}

	public struct FreezeData
	{
		public int frame;

		public bool stopEffect;

		public bool stopHitEffect;

		public int iFrame;

		public MyCurve curve;

		public bool ignoreGlobalTimeScale;
	}

	public struct FreezeControlData
	{
		public float time;

		public ConfigMyCurve curve;

		public Action callback;

		public int elementId;

		public bool enableHit;

		public bool enableShake;

		public bool disableFrozenShader;

		public bool enableFade;

		public int cd;

		public bool ignoreEffect;
	}

	public class FreezeObject : IClass
	{
		private Dictionary<int, FreezeControlData> m_freezeControlData = new Dictionary<int, FreezeControlData>();

		private List<int> m_lastTimeKey = new List<int>();

		private List<int> m_cdTimeKey = new List<int>();

		private Dictionary<int, float> m_lastTime = new Dictionary<int, float>();

		private Dictionary<int, float> m_cdTime = new Dictionary<int, float>();

		private List<int> m_deleteList = new List<int>();

		private double m_remainder;

		private bool m_isFreezeFrame;

		private bool m_lastStopEffect;

		private bool m_lastStopHitEffect;

		private float m_lastEffectTimeScale = 1f;

		public int entityId { get; private set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public BaseData data { get; private set; }

		public MyCurve timescaleCurve { get; private set; }

		public bool stopHitEffect { get; private set; }

		public bool stopEffect { get; private set; }

		public int iFrame { get; private set; }

		public int frameCount { get; private set; }

		public int currentFreezeFrameCount { get; private set; }

		public bool ignoreGlobalTimeScale { get; private set; }

		public float flashTimeScale { get; private set; }

		public bool freezingHit { get; private set; }

		public bool freezingShake { get; private set; }

		public bool disableFreezingShaderEffect { get; private set; }

		public void Init(int _entityId)
		{
			entityId = _entityId;
			flashTimeScale = -1f;
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity.IsValid())
			{
				data = entity.entity.data;
			}
		}

		public void Start(FreezeData freezeData)
		{
			if (freezeData.frame >= currentFreezeFrameCount)
			{
				if (IsFinished())
				{
					m_remainder = 0.0;
				}
				iFrame = freezeData.iFrame;
				stopEffect = freezeData.stopEffect;
				stopHitEffect = freezeData.stopHitEffect;
				timescaleCurve = freezeData.curve;
				frameCount = freezeData.frame;
				currentFreezeFrameCount = frameCount;
				ignoreGlobalTimeScale = freezeData.ignoreGlobalTimeScale;
				m_isFreezeFrame = true;
				data.SetFreezeFrame(freeze: true, stopEffect, stopHitEffect);
				if (!Macro.OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION && !stopHitEffect)
				{
					SetFreezeEffectByScale(1f, 1f);
				}
				UpdateFreezeFrame();
			}
		}

		public int Start(FreezeControlData freezeControlData)
		{
			int freezeControlUid = GetFreezeControlUid(freezeControlData);
			if (m_cdTime.ContainsKey(freezeControlUid) || m_lastTime.ContainsKey(freezeControlUid))
			{
				return 0;
			}
			if (IsFinished())
			{
				m_remainder = 0.0;
			}
			m_freezeControlData.Add(freezeControlUid, freezeControlData);
			m_lastTime.Add(freezeControlUid, 0f);
			m_lastTimeKey.Add(freezeControlUid);
			UpdateFreezeControlState();
			return freezeControlUid;
		}

		private int GetFreezeControlUid(FreezeControlData freezeControlData)
		{
			return freezeControlData.elementId;
		}

		public void Update()
		{
			WorldElapseManager worldElapseMgr = AzurWorld.WorldElapseMgr;
			if (worldElapseMgr == null || worldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
			{
				return;
			}
			float val = ((TimeScaleManager.IsEntityIgnoreGlobalTimeScale(entityId) || ignoreGlobalTimeScale) ? TimeManager.globalDeltaTime : TimeManager.localDeltaTime);
			m_remainder += Math.Max(0f, val);
			if (GetControllingSkillId(entityId) != -1 && data.active && !data.isPaused)
			{
				return;
			}
			CheckFreezeFrameEnd();
			float fixedDeltaTime = TimeManager.fixedDeltaTime;
			int num = (int)Math.Floor((m_remainder + 1E-09) / (double)fixedDeltaTime);
			if (num > TimeManager.maxFixedUpdateFrame)
			{
				num--;
			}
			for (int i = 0; i < num; i++)
			{
				if (IsFinished())
				{
					break;
				}
				m_remainder = Math.Max(0.0, m_remainder - (double)fixedDeltaTime);
				OnUpdate();
				CheckFreezeFrameEnd();
			}
			if (IsFinished())
			{
				Complete();
			}
		}

		internal void UpdateSkillFrame(ulong controlVersion)
		{
			if (IsFinished() || !HasSkillControl(entityId, controlVersion) || !data.active || data.isPaused)
			{
				return;
			}
			WorldElapseManager worldElapseMgr = AzurWorld.WorldElapseMgr;
			if (worldElapseMgr != null && worldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
			{
				return;
			}
			float fixedDeltaTime = TimeManager.fixedDeltaTime;
			if (!(m_remainder + 1E-09 < (double)fixedDeltaTime))
			{
				m_remainder = Math.Max(0.0, m_remainder - (double)fixedDeltaTime);
				CheckFreezeFrameEnd();
				if (!IsFinished())
				{
					OnUpdate();
				}
				CheckFreezeFrameEnd();
				if (IsFinished())
				{
					Complete();
				}
			}
		}

		private void CheckFreezeFrameEnd()
		{
			if (currentFreezeFrameCount <= 0 && m_isFreezeFrame)
			{
				iFrame = 0;
				timescaleCurve = null;
				ignoreGlobalTimeScale = false;
				m_isFreezeFrame = false;
				data.SetFreezeFrame(freeze: false, _freezeWithStopEffect: false, _freezeWithStopHitEffect: false);
			}
		}

		private void OnUpdate()
		{
			currentFreezeFrameCount--;
			foreach (int item in m_lastTimeKey)
			{
				m_lastTime.get_Item(item) += TimeManager.fixedDeltaTime;
			}
			m_deleteList.Clear();
			foreach (int item2 in m_cdTimeKey)
			{
				m_cdTime.get_Item(item2) -= TimeManager.fixedDeltaTime;
				if (m_cdTime.get_Item(item2) < 0f)
				{
					m_deleteList.Add(item2);
				}
			}
			foreach (int delete in m_deleteList)
			{
				m_cdTime.Remove(delete);
				m_cdTimeKey.Remove(delete);
			}
			UpdateFreezeFrame();
		}

		private void Complete()
		{
			data.SetFreezeFrame(freeze: false, _freezeWithStopEffect: false, _freezeWithStopHitEffect: false);
			data.SetSelfTimeScale(1f);
			UpdateFreezeFrameByScale(1f);
			stopEffect = false;
			stopHitEffect = false;
			if (iFrame > 0)
			{
				StrippedManager.AddInterpolateFrameEntity(entityId, iFrame);
			}
		}

		public void Stop()
		{
			foreach (int item in m_freezeControlData.Keys.ToList())
			{
				StopFreezeControl(item);
			}
			ClearFreezeFrame();
			Complete();
		}

		public void StopFreezeControl(int uid)
		{
			if (m_freezeControlData.TryGetValue(uid, out var value))
			{
				m_freezeControlData.Remove(uid);
				m_lastTime.Remove(uid);
				m_lastTimeKey.Remove(uid);
				if (value.cd > 0)
				{
					m_cdTime.set_Item(uid, (float)value.cd / 1000f);
					m_cdTimeKey.Add(uid);
				}
				UpdateFreezeControlState();
				UpdateFreezeFrame();
				if (value.enableFade)
				{
					SendRefreshFrozenFade(1f);
				}
				value.callback?.Invoke();
			}
		}

		public void OnReset()
		{
			m_remainder = 0.0;
			data = null;
			timescaleCurve = null;
			stopEffect = false;
			stopHitEffect = false;
			iFrame = 0;
			frameCount = 0;
			currentFreezeFrameCount = 0;
			ignoreGlobalTimeScale = false;
			flashTimeScale = 0f;
			freezingHit = false;
			freezingShake = false;
			disableFreezingShaderEffect = false;
			m_isFreezeFrame = false;
			m_lastStopEffect = false;
			m_lastStopHitEffect = false;
			m_lastEffectTimeScale = 1f;
			m_freezeControlData.Clear();
			m_lastTime.Clear();
			m_lastTimeKey.Clear();
			m_cdTime.Clear();
			m_cdTimeKey.Clear();
			m_deleteList.Clear();
		}

		public void UpdateFreezeFrame()
		{
			float num = 1f;
			if (currentFreezeFrameCount > 0)
			{
				if (timescaleCurve != null)
				{
					MyFloat time = (1f - (float)currentFreezeFrameCount * 1f / (float)frameCount) * timescaleCurve.Length;
					num *= timescaleCurve.Evaluate(time);
				}
				else
				{
					num *= 0.01f;
				}
			}
			flashTimeScale = num;
			float num2 = 1f;
			bool flag = false;
			foreach (KeyValuePair<int, float> item in m_lastTime)
			{
				FreezeControlData freezeControlData = m_freezeControlData.get_Item(item.Key);
				if (freezeControlData.enableFade)
				{
					flag = true;
				}
				MyFloat time2 = ((item.Value >= freezeControlData.time) ? 1f : (item.Value / freezeControlData.time)) * freezeControlData.curve.Length;
				MyFloat myFloat = freezeControlData.curve.Evaluate(time2);
				if (myFloat < num2)
				{
					num2 = myFloat;
				}
			}
			num *= num2;
			UpdateFreezeFrameByScale(num);
			if (flag)
			{
				SendRefreshFrozenFade(1f - num);
			}
		}

		public bool IsFinished()
		{
			if (!m_isFreezeFrame && m_freezeControlData.Count == 0)
			{
				return m_cdTime.Count == 0;
			}
			return false;
		}

		public void ClearFreezeFrame()
		{
			currentFreezeFrameCount = 0;
			m_isFreezeFrame = false;
			data.SetFreezeFrame(freeze: false, _freezeWithStopEffect: false, _freezeWithStopHitEffect: false);
			UpdateFreezeFrame();
		}

		private void UpdateFreezeFrameByScale(float scale)
		{
			data.SetSelfTimeScale(scale);
			if (!Macro.OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION && stopEffect)
			{
				SetFreezeEffectByScale(scale, flashTimeScale);
			}
		}

		private void SetFreezeEffectByScale(float scale, float frameScale)
		{
			EntityHandle entity = EntityManager.GetEntity(data.entityId);
			if (entity != null && entity.IsValid())
			{
				FreezeFrameTransmitArgs freezeFrameTransmitArgs = ClassManager.Get<FreezeFrameTransmitArgs>();
				freezeFrameTransmitArgs.speed = frameScale;
				entity.entity.Transmit(ETransmitType.FreezeFrame, freezeFrameTransmitArgs);
				freezeFrameTransmitArgs.Free();
			}
		}

		public void FlushEffectTimeScale()
		{
			if (!Macro.OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION)
			{
				return;
			}
			bool flag = m_isFreezeFrame && stopEffect;
			if (flag != m_lastStopEffect || (flag && (stopHitEffect != m_lastStopHitEffect || flashTimeScale != m_lastEffectTimeScale)))
			{
				EntityHandle entity = EntityManager.GetEntity(data.entityId);
				if (entity != null && entity.IsValid())
				{
					FreezeFrameTransmitArgs freezeFrameTransmitArgs = ClassManager.Get<FreezeFrameTransmitArgs>();
					freezeFrameTransmitArgs.speed = flashTimeScale;
					entity.entity.Transmit(ETransmitType.FreezeFrame, freezeFrameTransmitArgs);
					freezeFrameTransmitArgs.Free();
				}
				m_lastStopEffect = flag;
				m_lastStopHitEffect = stopHitEffect;
				m_lastEffectTimeScale = flashTimeScale;
			}
		}

		private void SendRefreshFrozenFade(float fade)
		{
			EntityHandle entity = EntityManager.GetEntity(data.entityId);
			if (entity != null && entity.IsValid())
			{
				GenericFloatTransmitArgs genericFloatTransmitArgs = ClassManager.Get<GenericFloatTransmitArgs>();
				genericFloatTransmitArgs.value = fade;
				entity.entity.Transmit(ETransmitType.RefreshFrozenFade, genericFloatTransmitArgs);
				genericFloatTransmitArgs.Free();
			}
		}

		public void UpdateFreezeControlState()
		{
			bool flag = false;
			freezingHit = false;
			freezingShake = false;
			disableFreezingShaderEffect = false;
			foreach (KeyValuePair<int, FreezeControlData> freezeControlDatum in m_freezeControlData)
			{
				freezingHit = freezingHit || freezeControlDatum.Value.enableHit;
				freezingShake = freezingShake || freezeControlDatum.Value.enableShake;
				disableFreezingShaderEffect = disableFreezingShaderEffect || freezeControlDatum.Value.disableFrozenShader;
				flag = flag || freezeControlDatum.Value.ignoreEffect;
			}
			AliveEntity entity = EntityManager.GetEntity(data.entityId).GetEntity<AliveEntity>();
			if (entity == null || !entity.IsValid())
			{
				return;
			}
			bool flag2 = m_freezeControlData.Count > 0;
			if (flag2 == entity.data.controlProperty.underFrozen)
			{
				return;
			}
			entity.data.controlProperty.underFrozen = m_freezeControlData.Count > 0;
			if (flag2)
			{
				if (!disableFreezingShaderEffect)
				{
					CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
					commonValueTransmitArgs.SetBool(flag);
					entity.Transmit(ETransmitType.EnterFrozen, commonValueTransmitArgs);
					commonValueTransmitArgs.Free();
				}
				if (!flag)
				{
					EffectChangeActiveArgs effectChangeActiveArgs = ClassManager.Get<EffectChangeActiveArgs>().Init(hide: true, EEffectHiddenType.SkillHidden);
					entity.Transmit(ETransmitType.EffectChangeActive, effectChangeActiveArgs);
					effectChangeActiveArgs.Free();
				}
			}
			else
			{
				if (!disableFreezingShaderEffect)
				{
					CommonValueTransmitArgs commonValueTransmitArgs2 = ClassManager.Get<CommonValueTransmitArgs>();
					commonValueTransmitArgs2.SetBool(flag);
					entity.Transmit(ETransmitType.ExitFrozen, commonValueTransmitArgs2);
					commonValueTransmitArgs2.Free();
				}
				if (!flag)
				{
					EffectChangeActiveArgs effectChangeActiveArgs2 = ClassManager.Get<EffectChangeActiveArgs>().Init(hide: false, EEffectHiddenType.SkillHidden);
					entity.Transmit(ETransmitType.EffectChangeActive, effectChangeActiveArgs2);
					effectChangeActiveArgs2.Free();
				}
			}
		}
	}

	private Dictionary<int, FreezeObject> m_usingList = new Dictionary<int, FreezeObject>(64);

	private List<int> m_freeList = new List<int>();

	private readonly Dictionary<int, SkillControl> m_skillControls = new Dictionary<int, SkillControl>();

	private ulong m_skillControlVersion;

	internal static ulong InjectSkillControl(int skillId, int entityId)
	{
		ulong num = ++Singleton<FreezeManager>.p_instance.m_skillControlVersion;
		Singleton<FreezeManager>.p_instance.m_skillControls.set_Item(entityId, new SkillControl
		{
			skillId = skillId,
			version = num
		});
		return num;
	}

	internal static void RemoveSkillControl(int entityId, ulong version)
	{
		if (Singleton<FreezeManager>.p_instance.m_skillControls.TryGetValue(entityId, out var value) && value.version == version)
		{
			Singleton<FreezeManager>.p_instance.m_skillControls.Remove(entityId);
		}
	}

	public static int GetControllingSkillId(int entityId)
	{
		if (!Macro.NEW_SKILL_UPDATE || !Singleton<FreezeManager>.p_instance.m_skillControls.TryGetValue(entityId, out var value))
		{
			return -1;
		}
		return value.skillId;
	}

	private static bool HasSkillControl(int entityId, ulong version)
	{
		if (Macro.NEW_SKILL_UPDATE && Singleton<FreezeManager>.p_instance.m_skillControls.TryGetValue(entityId, out var value))
		{
			return value.version == version;
		}
		return false;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		EntityManager.entityDyingHandler.Add(OnEntityDyingHandler);
	}

	public override void Reset()
	{
		base.Reset();
		ClearFreezeObject();
		m_skillControls.Clear();
		EntityManager.entityDyingHandler.Remove(OnEntityDyingHandler);
	}

	public static void OnSwitchPlayer()
	{
		new List<int>();
		foreach (KeyValuePair<int, FreezeObject> @using in Singleton<FreezeManager>.p_instance.m_usingList)
		{
			@using.Value.ClearFreezeFrame();
		}
	}

	public static void ClearFreezeObject()
	{
		foreach (KeyValuePair<int, FreezeObject> @using in Singleton<FreezeManager>.p_instance.m_usingList)
		{
			@using.Value.Stop();
			@using.Value.FlushEffectTimeScale();
			ClassManager.Free(@using.Value);
		}
		Singleton<FreezeManager>.p_instance.m_usingList.Clear();
	}

	private void OnEntityDyingHandler(EntityHandle handle)
	{
		m_skillControls.Remove(handle.entity.data.entityId);
		if (m_usingList.ContainsKey(handle.entity.data.entityId))
		{
			Stop(handle.entity.data.entityId);
		}
	}

	public override void Update()
	{
		base.Update();
		foreach (KeyValuePair<int, FreezeObject> @using in m_usingList)
		{
			if (!@using.Value.IsFinished())
			{
				@using.Value.Update();
			}
			else
			{
				m_freeList.Add(@using.Key);
			}
		}
		if (m_freeList.Count > 0)
		{
			foreach (int free in m_freeList)
			{
				m_usingList.Remove(free, out var value);
				value.FlushEffectTimeScale();
				ClassManager.Free(value);
			}
		}
		if (m_freeList.Count > 0)
		{
			m_freeList.Clear();
		}
	}

	public void FlushEffectTimeScale()
	{
		foreach (KeyValuePair<int, FreezeObject> @using in m_usingList)
		{
			@using.Value.FlushEffectTimeScale();
		}
	}

	public static void Start(int entityId, FreezeData freezeData)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			value.Start(freezeData);
			return;
		}
		value = ClassManager.Get<FreezeObject>();
		value.Init(entityId);
		value.Start(freezeData);
		Singleton<FreezeManager>.p_instance.m_usingList.Add(entityId, value);
	}

	public static int Start(int entityId, FreezeControlData freezeControlData)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			return value.Start(freezeControlData);
		}
		value = ClassManager.Get<FreezeObject>();
		value.Init(entityId);
		Singleton<FreezeManager>.p_instance.m_usingList.Add(entityId, value);
		return value.Start(freezeControlData);
	}

	public static void Stop(int entityId)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			value.Stop();
			value.UpdateFreezeControlState();
			value.FlushEffectTimeScale();
			Singleton<FreezeManager>.p_instance.m_usingList.Remove(entityId);
			ClassManager.Free(value);
		}
	}

	public static FreezeObject GetFreezeObject(int entityId)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			return value;
		}
		return null;
	}

	public static void StopFreezeControl(int entityId, int uid)
	{
		if (uid > 0 && Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			value.StopFreezeControl(uid);
		}
	}

	public static float GetFlashTimeScale(int entityId)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			return value.flashTimeScale;
		}
		return -1f;
	}

	public static bool IsFreezing(int entityId)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			return !value.IsFinished();
		}
		return false;
	}

	public static bool IsFreezingHit(int entityId)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			return value.freezingHit;
		}
		return false;
	}

	public static bool IsFreezingShake(int entityId)
	{
		if (Singleton<FreezeManager>.p_instance.m_usingList.TryGetValue(entityId, out var value))
		{
			return value.freezingShake;
		}
		return false;
	}
}
