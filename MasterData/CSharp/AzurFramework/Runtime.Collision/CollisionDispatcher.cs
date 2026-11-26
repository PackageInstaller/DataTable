using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using System.Threading;
using Runtime.Extension;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Runtime.Tools;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Runtime.Collision;

public static class CollisionDispatcher
{
	public class CollisionFieldContainer
	{
		public List<ICollisionField> m_Fields { get; private set; } = new List<ICollisionField>();

		public ECollisionMask m_Mask { get; private set; }

		public CollisionFieldContainer(ECollisionMask _mask)
		{
			m_Mask = _mask;
		}
	}

	private interface IResettable
	{
		void Release();
	}

	private class CollisionSDFReference<T> : ISDF, ISDF<float3>, IHandles, IResettable where T : struct, ISDF, IHandles
	{
		public T m_Data;

		public float SDF(float3 _position)
		{
			return m_Data.SDF(_position);
		}

		public void Release()
		{
			ObjectPool<CollisionSDFReference<T>>.Recycle(this);
		}

		public void DrawHandles()
		{
			m_Data.DrawHandles();
		}
	}

	private static readonly int s_MainThreadId;

	private static readonly List<ICollisionField> s_Fields;

	private static readonly List<ICollisionProbe> s_Probes;

	private static readonly List<ICollisionTrigger> s_Triggers;

	private static readonly List<CollisionFieldContainer> s_Containers;

	private static uint s_Ticks;

	private static bool s_Ticking;

	private static uint s_PendingOperationExecuted;

	private static readonly Dictionary<ICollisionComponent, bool> s_PendingOperations;

	private static readonly List<ICollisionComponent> s_PendingUnregistersBuffer;

	private static readonly List<ICollisionComponent> s_PendingRegistersBuffer;

	private static readonly string kSampleTag;

	private static readonly string kConstructTag;

	private static readonly string kQueryTag;

	private static readonly string kDiffTag;

	private static NativeArray<FSphereData> s_FieldData;

	private static NativeArray<FSphereData> s_ProbeData;

	private static NativeArray<int2> s_ProbeQuery;

	private static NativeArray<int> s_HitCounts;

	private static NativeArray<int> s_HitIndices;

	public static GSphere GetMinimumVisibleSphere(this ICollisionProbe _probe)
	{
		float4 probe = _probe.GetProbe();
		return new GSphere(probe.xyz, math.max(0.05f, probe.w));
	}

	static CollisionDispatcher()
	{
		s_MainThreadId = Thread.CurrentThread.ManagedThreadId;
		s_Fields = new List<ICollisionField>();
		s_Probes = new List<ICollisionProbe>();
		s_Triggers = new List<ICollisionTrigger>();
		s_Containers = FormatContainers();
		s_Ticks = 0u;
		s_Ticking = false;
		s_PendingOperationExecuted = 0u;
		s_PendingOperations = new Dictionary<ICollisionComponent, bool>();
		s_PendingUnregistersBuffer = new List<ICollisionComponent>();
		s_PendingRegistersBuffer = new List<ICollisionComponent>();
		kSampleTag = "CollisionDispatcher.Tick";
		kConstructTag = "CollisionDispatcher.kConstructTag";
		kQueryTag = "CollisionDispatcher.kQueryTag";
		kDiffTag = "CollisionDispatcher.kDiffTag";
		UPlayerLoop.UnregisterTick(Tick);
		UPlayerLoop.RegisterTick(Tick);
	}

	private static List<CollisionFieldContainer> FormatContainers()
	{
		List<CollisionFieldContainer> list = new List<CollisionFieldContainer>();
		ECollisionMask[] enums = UEnum.GetEnums<ECollisionMask>();
		foreach (ECollisionMask eCollisionMask in enums)
		{
			if (eCollisionMask != ECollisionMask.All && eCollisionMask != ECollisionMask.None)
			{
				list.Add(new CollisionFieldContainer(eCollisionMask));
			}
		}
		return list;
	}

	public static void Clear()
	{
		foreach (ICollisionField s_Field in s_Fields)
		{
			s_Field.ReleaseShape();
			if (s_Field is ICollisionFieldTrigger { IsUnregistered: false } collisionFieldTrigger)
			{
				TSPoolHashset<ICollisionProbe>.Recycle(collisionFieldTrigger.m_TriggeredProbes);
				collisionFieldTrigger.m_TriggeredProbes = null;
			}
		}
		s_Fields.Clear();
		foreach (ICollisionProbe s_Probe in s_Probes)
		{
			if (s_Probe is ICollisionProbeTrigger { IsUnregistered: false } collisionProbeTrigger)
			{
				TSPoolHashset<ICollisionField>.Recycle(collisionProbeTrigger.m_TriggeredFields);
				collisionProbeTrigger.m_TriggeredFields = null;
			}
		}
		s_Probes.Clear();
		foreach (ICollisionTrigger s_Trigger in s_Triggers)
		{
			if (!s_Trigger.IsUnregistered)
			{
				TSPoolHashset<ICollisionComponent>.Recycle(s_Trigger.m_TriggerComparision);
				s_Trigger.m_TriggerComparision = null;
				s_Trigger.m_Triggered = false;
			}
		}
		s_Triggers.Clear();
		foreach (CollisionFieldContainer s_Container in s_Containers)
		{
			s_Container.m_Fields.Clear();
		}
		s_PendingOperations.Clear();
		s_PendingUnregistersBuffer.Clear();
		s_PendingRegistersBuffer.Clear();
		s_PendingOperationExecuted = 0u;
		s_Ticks = 0u;
		s_Ticking = false;
	}

	private static void Resize<T>(ref NativeArray<T> _array, int _newSize) where T : struct
	{
		_newSize = math.ceilpow2(_newSize);
		if (!_array.IsCreated || _array.Length < _newSize)
		{
			if (_array.IsCreated)
			{
				_array.Dispose();
			}
			_array = new NativeArray<T>(_newSize, Allocator.Persistent);
		}
	}

	private static ECollisionMask ValidateMask(ICollisionComponent _comp, ECollisionMask _srcMask, bool _enabled)
	{
		if (!_enabled)
		{
			return ECollisionMask.None;
		}
		if (_srcMask == ECollisionMask.None)
		{
			Debug.LogError(string.Format("[{0}]{1} has no collision mask set.", "CollisionDispatcher", _comp));
		}
		return _srcMask;
	}

	internal static void Tick(float _deltaTime)
	{
		s_Ticks++;
		s_Ticking = true;
		try
		{
			if (s_PendingOperations.Count > 0)
			{
				foreach (var (item, flag2) in s_PendingOperations)
				{
					if (!flag2)
					{
						s_PendingUnregistersBuffer.Add(item);
					}
					else
					{
						s_PendingRegistersBuffer.Add(item);
					}
				}
				s_PendingOperationExecuted += (uint)s_PendingOperations.Count;
				s_PendingOperations.Clear();
			}
			foreach (ICollisionComponent item2 in s_PendingUnregistersBuffer)
			{
				DoUnregister(item2);
			}
			s_PendingUnregistersBuffer.Clear();
			foreach (ICollisionComponent item3 in s_PendingRegistersBuffer)
			{
				item3.DoRegister();
			}
			s_PendingRegistersBuffer.Clear();
			foreach (ICollisionField s_Field in s_Fields)
			{
				if (!(s_Field is ICollisionTrigger { IsUnregistered: not false }) && s_Field.FieldEnabled)
				{
					s_Field.FieldTick(_deltaTime);
				}
			}
			int count = s_Triggers.Count;
			if (count == 0)
			{
				return;
			}
			for (int i = 0; i < count; i++)
			{
				ICollisionTrigger collisionTrigger2 = s_Triggers.get_Item(i);
				if (!collisionTrigger2.IsUnregistered)
				{
					collisionTrigger2.m_TriggerComparision.Clear();
				}
			}
			int count2 = s_Fields.Count;
			int count3 = s_Probes.Count;
			Resize(ref s_FieldData, count2);
			Resize(ref s_ProbeData, count3);
			Resize(ref s_HitCounts, count3);
			Resize(ref s_ProbeQuery, count3);
			for (int j = 0; j < s_Fields.Count; j++)
			{
				ICollisionField collisionField = s_Fields.get_Item(j);
				bool flag3 = collisionField is ICollisionTrigger collisionTrigger3 && collisionTrigger3.IsUnregistered;
				ECollisionMask layerMask = ((!flag3) ? ValidateMask(collisionField, collisionField.kMask, collisionField.IsFieldEnabled) : ECollisionMask.None);
				s_FieldData.set_Item(j, new FSphereData
				{
					sphere = (flag3 ? default(GSphere) : collisionField.m_SphereWS),
					layerMask = (int)layerMask
				});
			}
			int num = 0;
			for (int k = 0; k < s_Probes.Count; k++)
			{
				ICollisionProbe collisionProbe = s_Probes.get_Item(k);
				bool flag4 = collisionProbe is ICollisionTrigger collisionTrigger4 && collisionTrigger4.IsUnregistered;
				ECollisionMask eCollisionMask = ((!flag4) ? ValidateMask(collisionProbe, collisionProbe.kMask, collisionProbe.Enabled) : ECollisionMask.None);
				s_ProbeData.set_Item(k, new FSphereData
				{
					sphere = (flag4 ? default(float4) : collisionProbe.GetProbe()),
					layerMask = (int)eCollisionMask
				});
				int x = num;
				int num2 = 0;
				for (int l = 0; l < s_Containers.Count; l++)
				{
					CollisionFieldContainer collisionFieldContainer = s_Containers.get_Item(l);
					if ((collisionFieldContainer.m_Mask & eCollisionMask) != 0)
					{
						num2 += collisionFieldContainer.m_Fields.Count;
					}
				}
				num += num2;
				s_ProbeQuery.set_Item(k, new int2(x, num2));
			}
			Resize(ref s_HitIndices, num);
			new SphereQueryJob
			{
				fieldCount = count2,
				fields = s_FieldData,
				query = s_ProbeData,
				hitCounts = s_HitCounts,
				hitIndices = s_HitIndices,
				queryRange = s_ProbeQuery
			}.Schedule(s_Probes.Count, 4).Complete();
			for (int m = 0; m < s_Probes.Count; m++)
			{
				ICollisionProbe collisionProbe2 = s_Probes.get_Item(m);
				if (collisionProbe2 is ICollisionTrigger { IsUnregistered: not false })
				{
					continue;
				}
				int num3 = s_HitCounts.get_Item(m);
				int x2 = s_ProbeQuery.get_Item(m).x;
				float4 sphere = s_ProbeData.get_Item(m).sphere;
				HashSet<ICollisionComponent> hashSet = ((collisionProbe2 is ICollisionTrigger collisionTrigger6) ? collisionTrigger6.m_TriggerComparision : null);
				for (int n = 0; n < num3; n++)
				{
					int index = s_HitIndices.get_Item(x2 + n);
					ICollisionField collisionField2 = s_Fields.get_Item(index);
					if (!(collisionField2 is ICollisionTrigger { IsUnregistered: not false }) && collisionField2.m_ShapeWS != null && !(collisionField2.m_ShapeWS.SDF(sphere.xyz) > sphere.w))
					{
						hashSet?.Add(collisionField2);
						((collisionField2 is ICollisionTrigger collisionTrigger8) ? collisionTrigger8.m_TriggerComparision : null)?.Add(collisionProbe2);
					}
				}
			}
			for (int num4 = 0; num4 < count; num4++)
			{
				ICollisionTrigger collisionTrigger9 = s_Triggers.get_Item(num4);
				if (collisionTrigger9.IsUnregistered)
				{
					continue;
				}
				HashSet<ICollisionComponent> triggerComparision = collisionTrigger9.m_TriggerComparision;
				triggerComparision.RemoveWhere((ICollisionComponent comp) => comp is ICollisionTrigger collisionTrigger12 && collisionTrigger12.IsUnregistered);
				if (!collisionTrigger9.m_Triggered && triggerComparision.Count == 0 && !(collisionTrigger9 is ICollisionProbeTrigger { m_TriggeredFields: { Count: >0 } }) && !(collisionTrigger9 is ICollisionFieldTrigger { m_TriggeredProbes: { Count: >0 } }))
				{
					continue;
				}
				if (collisionTrigger9 is ICollisionProbeTrigger { m_TriggeredFields: var triggeredFields2 } collisionProbeTrigger2)
				{
					foreach (ICollisionField item4 in triggeredFields2)
					{
						if (!triggerComparision.Contains(item4))
						{
							collisionProbeTrigger2.OnCollisionFieldExit(item4);
							if (collisionTrigger9.IsUnregistered)
							{
								goto IL_0876;
							}
						}
					}
					HashSet<ICollisionField> hashSet2 = TSPoolHashset<ICollisionField>.Spawn();
					foreach (ICollisionComponent item5 in triggerComparision)
					{
						if (!(item5 is ICollisionField collisionField3) || (collisionField3 is ICollisionTrigger { IsUnregistered: not false } && !triggeredFields2.Contains(collisionField3)))
						{
							continue;
						}
						hashSet2.Add(collisionField3);
						if (!triggeredFields2.Contains(collisionField3))
						{
							collisionProbeTrigger2.OnCollisionFieldEnter(collisionField3);
							if (collisionTrigger9.IsUnregistered)
							{
								TSPoolHashset<ICollisionField>.Recycle(hashSet2);
								goto IL_0876;
							}
						}
					}
					TSPoolHashset<ICollisionField>.Recycle(triggeredFields2);
					collisionProbeTrigger2.m_TriggeredFields = hashSet2;
				}
				if (collisionTrigger9 is ICollisionFieldTrigger { m_TriggeredProbes: var triggeredProbes2 } collisionFieldTrigger2)
				{
					foreach (ICollisionProbe item6 in triggeredProbes2)
					{
						if (!triggerComparision.Contains(item6))
						{
							collisionFieldTrigger2.OnCollisionProbeExit(item6);
							if (collisionTrigger9.IsUnregistered)
							{
								goto IL_0876;
							}
						}
					}
					HashSet<ICollisionProbe> hashSet3 = TSPoolHashset<ICollisionProbe>.Spawn();
					foreach (ICollisionComponent item7 in triggerComparision)
					{
						if (!(item7 is ICollisionProbe collisionProbe3) || (collisionProbe3 is ICollisionTrigger { IsUnregistered: not false } && !triggeredProbes2.Contains(collisionProbe3)))
						{
							continue;
						}
						hashSet3.Add(collisionProbe3);
						if (!triggeredProbes2.Contains(collisionProbe3))
						{
							collisionFieldTrigger2.OnCollisionProbeEnter(collisionProbe3);
							if (collisionTrigger9.IsUnregistered)
							{
								TSPoolHashset<ICollisionProbe>.Recycle(hashSet3);
								goto IL_0876;
							}
						}
					}
					TSPoolHashset<ICollisionProbe>.Recycle(triggeredProbes2);
					collisionFieldTrigger2.m_TriggeredProbes = hashSet3;
				}
				triggerComparision.RemoveWhere((ICollisionComponent comp) => comp is ICollisionTrigger collisionTrigger12 && collisionTrigger12.IsUnregistered);
				bool flag5 = triggerComparision.Count > 0;
				if (flag5 != collisionTrigger9.m_Triggered)
				{
					collisionTrigger9.m_Triggered = flag5;
					if (flag5)
					{
						collisionTrigger9.OnCollisionEnter();
					}
					else
					{
						collisionTrigger9.OnCollisionExit();
					}
				}
				IL_0876:;
			}
		}
		finally
		{
			s_Ticking = false;
		}
	}

	public static string OutputDebugLog()
	{
		string text = $"<b>Fields:</b> {s_Fields.Count} <b>Probes:</b> {s_Probes.Count} <b>Triggers:</b> {s_Triggers.Count} \n <b>Tick:{s_Ticks}</b> <b>PendingOperations:{s_PendingOperationExecuted}</b>";
		PrintLog(text);
		return text;
	}

	private static void PrintLog(string _log)
	{
		if (CollisionDefine.s_ShowRegistryFailure)
		{
			Debug.LogError("[CollisionDispatcher] " + _log);
		}
	}

	private static bool SanityCheck(this ICollisionComponent _comp)
	{
		if (Thread.CurrentThread.ManagedThreadId != s_MainThreadId)
		{
			Debug.LogError(string.Format("[{0}] Register/UnRegister called from non-main thread.\nTarget: {1} \n ComponentType: {2}", "CollisionDispatcher", _comp, _comp?.GetType().FullName ?? "<null>"));
			return false;
		}
		return true;
	}

	public static void Register(this ICollisionComponent _comp)
	{
		if (_comp.SanityCheck())
		{
			if (s_Ticking)
			{
				s_PendingOperations.set_Item(_comp, true);
				return;
			}
			s_PendingOperations.Remove(_comp);
			_comp.DoRegister();
		}
	}

	private static void DoRegister(this ICollisionComponent _comp)
	{
		bool flag = _comp is ICollisionTrigger collisionTrigger && collisionTrigger.IsUnregistered;
		if (!(_comp is ICollisionField collisionField))
		{
			if (!(_comp is ICollisionProbe collisionProbe))
			{
				throw new ArgumentOutOfRangeException("_comp", _comp, null);
			}
			if (!s_Probes.TryAdd(collisionProbe) && !flag)
			{
				PrintLog($"{collisionProbe} already registered");
				return;
			}
		}
		else
		{
			if (!s_Fields.TryAdd(collisionField) && !flag)
			{
				PrintLog($"{collisionField} already registered");
				return;
			}
			foreach (CollisionFieldContainer s_Container in s_Containers)
			{
				if (flag)
				{
					s_Container.m_Fields.Remove(collisionField);
				}
				ECollisionMask mask = s_Container.m_Mask;
				if ((_comp.kMask & mask) != 0)
				{
					s_Container.m_Fields.Add(collisionField);
				}
			}
		}
		if (!(_comp is ICollisionTrigger collisionTrigger2))
		{
			return;
		}
		s_Triggers.TryAdd(collisionTrigger2);
		collisionTrigger2.m_Triggered = false;
		collisionTrigger2.m_TriggerComparision = TSPoolHashset<ICollisionComponent>.Spawn();
		if (!(collisionTrigger2 is ICollisionFieldTrigger collisionFieldTrigger))
		{
			if (collisionTrigger2 is ICollisionProbeTrigger collisionProbeTrigger)
			{
				collisionProbeTrigger.m_TriggeredFields = TSPoolHashset<ICollisionField>.Spawn();
			}
		}
		else
		{
			collisionFieldTrigger.m_TriggeredProbes = TSPoolHashset<ICollisionProbe>.Spawn();
		}
	}

	public static void UnRegister(this ICollisionComponent _comp)
	{
		if (_comp.SanityCheck())
		{
			if (s_Ticking)
			{
				ClearData(_comp);
				s_PendingOperations.set_Item(_comp, false);
			}
			else
			{
				DoUnregister(_comp);
			}
		}
	}

	private static void DoUnregister(ICollisionComponent _comp)
	{
		if (!(_comp is ICollisionField collisionField))
		{
			if (!(_comp is ICollisionProbe collisionProbe))
			{
				throw new ArgumentOutOfRangeException("_comp", _comp, null);
			}
			if (!s_Probes.Remove(collisionProbe))
			{
				PrintLog($"{collisionProbe} already unregistered");
				return;
			}
		}
		else
		{
			if (!s_Fields.Remove(collisionField))
			{
				PrintLog($"{collisionField} already unregistered");
				return;
			}
			foreach (CollisionFieldContainer s_Container in s_Containers)
			{
				ECollisionMask mask = s_Container.m_Mask;
				if ((_comp.kMask & mask) != 0)
				{
					s_Container.m_Fields.Remove(collisionField);
				}
			}
		}
		if (_comp is ICollisionTrigger item)
		{
			s_Triggers.Remove(item);
		}
		ClearData(_comp);
	}

	private static void ClearData(ICollisionComponent _comp)
	{
		if (_comp is ICollisionField field)
		{
			field.ReleaseShape();
		}
		if (!(_comp is ICollisionTrigger { IsUnregistered: false, m_TriggerComparision: var triggerComparision } collisionTrigger))
		{
			return;
		}
		collisionTrigger.m_TriggerComparision = null;
		if (collisionTrigger.m_Triggered)
		{
			collisionTrigger.m_Triggered = false;
			collisionTrigger.OnCollisionExit();
		}
		TSPoolHashset<ICollisionComponent>.Recycle(triggerComparision);
		if (!(collisionTrigger is ICollisionFieldTrigger collisionFieldTrigger))
		{
			if (!(collisionTrigger is ICollisionProbeTrigger collisionProbeTrigger))
			{
				return;
			}
			foreach (ICollisionField triggeredField in collisionProbeTrigger.m_TriggeredFields)
			{
				collisionProbeTrigger.OnCollisionFieldExit(triggeredField);
			}
			TSPoolHashset<ICollisionField>.Recycle(collisionProbeTrigger.m_TriggeredFields);
			collisionProbeTrigger.m_TriggeredFields = null;
			return;
		}
		foreach (ICollisionProbe triggeredProbe in collisionFieldTrigger.m_TriggeredProbes)
		{
			collisionFieldTrigger.OnCollisionProbeExit(triggeredProbe);
		}
		TSPoolHashset<ICollisionProbe>.Recycle(collisionFieldTrigger.m_TriggeredProbes);
		collisionFieldTrigger.m_TriggeredProbes = null;
	}

	public static void ReleaseShape(this ICollisionField _field)
	{
		if (_field.m_ShapeWS is IResettable resettable)
		{
			resettable.Release();
		}
		_field.m_ShapeWS = null;
	}

	public static void UpdateField(this ICollisionField _field, ISDF _sdfWS, GBox _boundingBoxWS)
	{
		_field.ReleaseShape();
		_field.m_ShapeWS = _sdfWS;
		_field.m_BoundsWS = _boundingBoxWS.GetBoundingBox();
		_field.m_SphereWS = _boundingBoxWS.GetBoundingSphere();
	}

	public static void UpdateField<T>(this ICollisionField _field, T _sdfWS) where T : struct, ISDF, IVolume, IHandles
	{
		_field.UpdateField(_sdfWS, _sdfWS.GetBoundingBox());
	}

	public static void UpdateField<T>(this ICollisionField _field, T _sdfWS, GBox _boundingWS) where T : struct, ISDF, IHandles
	{
		_field.ReleaseShape();
		CollisionSDFReference<T> collisionSDFReference = ObjectPool<CollisionSDFReference<T>>.Spawn();
		collisionSDFReference.m_Data = _sdfWS;
		_field.m_BoundsWS = _boundingWS;
		_field.m_SphereWS = _boundingWS.GetBoundingSphere();
		_field.m_ShapeWS = collisionSDFReference;
	}

	public static List<ICollisionProbe> QueryProbes(ECollisionMask _mask, Func<GSphere, bool> _contains, List<ICollisionProbe> _query)
	{
		_query.Clear();
		foreach (ICollisionProbe s_Probe in s_Probes)
		{
			if (!(s_Probe is ICollisionTrigger { IsUnregistered: not false }) && s_Probe.Enabled && (s_Probe.kMask & _mask) != 0 && _contains(s_Probe.GetProbe()))
			{
				_query.Add(s_Probe);
			}
		}
		return _query;
	}

	public static HashSet<ICollisionField> QueryFields(ECollisionMask _mask, float3 _position, HashSet<ICollisionField> _query)
	{
		return QueryFields(_mask, new GSphere(_position, 0f), _query);
	}

	public static HashSet<ICollisionField> QueryFields(ECollisionMask _mask, GSphere _probe, HashSet<ICollisionField> _query)
	{
		_query.Clear();
		foreach (CollisionFieldContainer s_Container in s_Containers)
		{
			ECollisionMask mask = s_Container.m_Mask;
			if ((_mask & mask) == 0)
			{
				continue;
			}
			List<ICollisionField> fields = s_Container.m_Fields;
			for (int i = 0; i < fields.Count; i++)
			{
				ICollisionField collisionField = fields.get_Item(i);
				if (!(collisionField is ICollisionTrigger { IsUnregistered: not false }) && collisionField.IsFieldEnabled && collisionField.m_BoundsWS.Intersect(_probe) && !(collisionField.m_ShapeWS.SDF(_probe.center) > _probe.radius))
				{
					_query.Add(collisionField);
				}
			}
		}
		return _query;
	}
}
