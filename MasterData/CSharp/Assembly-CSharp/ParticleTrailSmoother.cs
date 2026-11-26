using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
public class ParticleTrailSmoother : SubEffectBase
{
	[Header("通用设置")]
	[Range(1f, 3f)]
	public int iterations = 2;

	public bool fixedTimeStep;

	[Header("Editor预览")]
	[Tooltip("⚠\ufe0f 开启后在编辑器非运行状态下也会执行拖尾预览\n使用完毕后请务必关闭，避免性能消耗和数据污染")]
	public bool enableExecuteAlwaysPreview;

	[Min(0.001f)]
	public float editorPreviewDeltaTime = 1f / 60f;

	[Tooltip("LineRenderer模板，用于LineRenderer拖尾渲染")]
	public LineRenderer templateLineRenderer;

	public float minVertexDistance = 0.05f;

	public float trailLifetime = 1f;

	[Header("移动检测")]
	[Tooltip("移动参考节点：仅当该节点位移时才生成新拖尾点，用于忽略动画自旋（如rot被k帧旋转）。为空则保持原行为（始终生成）")]
	public Transform movementReference;

	[Tooltip("判定为移动的最小速度（米/秒），参考节点低于该速度视为静止，不再生成新拖尾点")]
	public float movementSpeedThreshold = 0.01f;

	private Vector3 _lastRefPos;

	private bool _hasLastRefPos;

	private ParticleSystemRenderer psRenderer;

	private bool useTransformMode;

	private ParticleSystem ps;

	private readonly List<Vector3> trailPoints = new List<Vector3>();

	private readonly List<float> trailTimes = new List<float>();

	private int rawParticleCount;

	private ParticleSystem.Particle[] rawParticles;

	private List<Vector3> _smoothBufA = new List<Vector3>(256);

	private List<Vector3> _smoothBufB = new List<Vector3>(256);

	private Vector3[] _linePosBuf = new Vector3[256];

	private List<ParticleSystem.Particle> _ribbonBufA = new List<ParticleSystem.Particle>(256);

	private List<ParticleSystem.Particle> _ribbonBufB = new List<ParticleSystem.Particle>(256);

	private ParticleSystem.Particle[] _ribbonArrayBuf = new ParticleSystem.Particle[256];

	private const int RibbonAllocatedArraySize = 100;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			CleanupEditorState();
			if (enableExecuteAlwaysPreview)
			{
				enableExecuteAlwaysPreview = false;
			}
		}
		RefreshModeState();
	}

	private void CleanupEditorState()
	{
		trailPoints?.Clear();
		trailTimes?.Clear();
		_hasLastRefPos = false;
		_smoothBufA?.Clear();
		_smoothBufB?.Clear();
		_ribbonBufA?.Clear();
		_ribbonBufB?.Clear();
		rawParticleCount = 0;
		rawParticles = null;
	}

	private void RefreshModeState()
	{
		ps = GetComponent<ParticleSystem>();
		psRenderer = GetComponent<ParticleSystemRenderer>();
		useTransformMode = false;
		if (ps == null && templateLineRenderer != null)
		{
			useTransformMode = true;
			templateLineRenderer.positionCount = 0;
			templateLineRenderer.gameObject.SetActive(value: true);
			enabled = true;
			return;
		}
		if (ps == null)
		{
			enabled = false;
			return;
		}
		if (ps.trails.enabled && ps.trails.mode == ParticleSystemTrailMode.Ribbon)
		{
			enabled = true;
			return;
		}
		enabled = false;
		if (templateLineRenderer != null)
		{
			templateLineRenderer.positionCount = 0;
			templateLineRenderer.gameObject.SetActive(value: false);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		RefreshModeState();
		if (useTransformMode)
		{
			trailPoints?.Clear();
			trailTimes?.Clear();
			_hasLastRefPos = false;
		}
	}

	private void LateUpdate()
	{
		ProcessTrails(Time.deltaTime);
	}

	public void ProcessTrails(float deltaTime)
	{
		if (useTransformMode)
		{
			UpdateTransformTrail(deltaTime);
		}
		else if (!(ps == null) && ps.trails.enabled && ps.trails.mode == ParticleSystemTrailMode.Ribbon)
		{
			SimulateRibbon(deltaTime);
		}
	}

	private void UpdateTransformTrail(float deltaTime)
	{
		if (templateLineRenderer == null)
		{
			return;
		}
		Vector3 position = transform.position;
		bool flag = true;
		if (movementReference != null)
		{
			Vector3 position2 = movementReference.position;
			if (_hasLastRefPos && deltaTime > 0f)
			{
				flag = (position2 - _lastRefPos).sqrMagnitude / (deltaTime * deltaTime) > movementSpeedThreshold * movementSpeedThreshold;
			}
			_lastRefPos = position2;
			_hasLastRefPos = true;
		}
		if (flag)
		{
			if (trailPoints.Count == 0 || (trailPoints.get_Item(0) - position).sqrMagnitude > minVertexDistance * minVertexDistance)
			{
				trailPoints.Insert(0, position);
				trailTimes.Insert(0, 0f);
			}
			if (trailPoints.Count > 0)
			{
				trailPoints.set_Item(0, position);
				trailTimes.set_Item(0, 0f);
			}
		}
		int num = (flag ? 1 : 0);
		for (int num2 = trailPoints.Count - 1; num2 >= num; num2--)
		{
			trailTimes.get_Item(num2) += deltaTime;
			if (trailTimes.get_Item(num2) > trailLifetime)
			{
				trailPoints.RemoveAt(num2);
				trailTimes.RemoveAt(num2);
			}
		}
		if (trailPoints.Count < 2)
		{
			templateLineRenderer.positionCount = 0;
			return;
		}
		int count;
		if (trailPoints.Count > 2 && iterations > 0)
		{
			count = ChaikinSmoothNoAlloc(trailPoints);
		}
		else
		{
			_smoothBufA.Clear();
			for (int i = 0; i < trailPoints.Count; i++)
			{
				_smoothBufA.Add(trailPoints.get_Item(i));
			}
			count = trailPoints.Count;
		}
		SetLineRendererFromBuffer(templateLineRenderer, _smoothBufA, count);
	}

	private int ChaikinSmoothNoAlloc(List<Vector3> points)
	{
		_smoothBufA.Clear();
		for (int i = 0; i < points.Count; i++)
		{
			_smoothBufA.Add(points.get_Item(i));
		}
		for (int j = 0; j < iterations; j++)
		{
			_smoothBufB.Clear();
			int count = _smoothBufA.Count;
			_smoothBufB.Add(_smoothBufA.get_Item(0));
			for (int k = 0; k < count - 1; k++)
			{
				Vector3 a = _smoothBufA.get_Item(k);
				Vector3 b = _smoothBufA.get_Item(k + 1);
				_smoothBufB.Add(Vector3.Lerp(a, b, 0.25f));
				_smoothBufB.Add(Vector3.Lerp(a, b, 0.75f));
			}
			_smoothBufB.Add(_smoothBufA.get_Item(count - 1));
			List<Vector3> smoothBufA = _smoothBufA;
			_smoothBufA = _smoothBufB;
			_smoothBufB = smoothBufA;
		}
		return _smoothBufA.Count;
	}

	private void SetLineRendererFromBuffer(LineRenderer lr, List<Vector3> buffer, int count)
	{
		if (_linePosBuf.Length < count)
		{
			_linePosBuf = new Vector3[count * 2];
		}
		buffer.CopyTo(0, _linePosBuf, 0, count);
		lr.positionCount = count;
		lr.SetPositions(_linePosBuf);
	}

	private void SimulateRibbon(float deltaTime)
	{
		if (rawParticles != null)
		{
			ps.SetParticles(rawParticles, rawParticleCount);
		}
		ps.Simulate(deltaTime, withChildren: true, restart: false, fixedTimeStep);
		if (rawParticles == null)
		{
			rawParticles = new ParticleSystem.Particle[100];
		}
		int particleCount = ps.particleCount;
		int i;
		for (i = rawParticles.Length; i < particleCount; i += 100)
		{
		}
		if (i > rawParticles.Length)
		{
			Array.Resize(ref rawParticles, i);
		}
		rawParticleCount = ps.GetParticles(rawParticles);
		if (rawParticleCount >= 3)
		{
			ApplyRibbonSmoothing();
		}
	}

	private void ApplyRibbonSmoothing()
	{
		_ribbonBufA.Clear();
		for (int i = 0; i < rawParticleCount; i++)
		{
			_ribbonBufA.Add(rawParticles[i]);
		}
		InsertionSortByLifetime(_ribbonBufA);
		for (int j = 0; j < iterations; j++)
		{
			_ribbonBufB.Clear();
			int count = _ribbonBufA.Count;
			_ribbonBufB.Add(_ribbonBufA.get_Item(0));
			for (int k = 0; k < count - 1; k++)
			{
				ParticleSystem.Particle particle = _ribbonBufA.get_Item(k);
				ParticleSystem.Particle particle2 = _ribbonBufA.get_Item(k + 1);
				ParticleSystem.Particle item = new ParticleSystem.Particle
				{
					position = Vector3.Lerp(particle.position, particle2.position, 0.25f),
					startLifetime = Mathf.Lerp(particle.startLifetime, particle2.startLifetime, 0.25f),
					remainingLifetime = Mathf.Lerp(particle.remainingLifetime, particle2.remainingLifetime, 0.25f),
					startSize = Mathf.Lerp(particle.startSize, particle2.startSize, 0.25f),
					startColor = Color.Lerp(particle.startColor, particle2.startColor, 0.25f)
				};
				ParticleSystem.Particle item2 = new ParticleSystem.Particle
				{
					position = Vector3.Lerp(particle.position, particle2.position, 0.75f),
					startLifetime = Mathf.Lerp(particle.startLifetime, particle2.startLifetime, 0.75f),
					remainingLifetime = Mathf.Lerp(particle.remainingLifetime, particle2.remainingLifetime, 0.75f),
					startSize = Mathf.Lerp(particle.startSize, particle2.startSize, 0.75f),
					startColor = Color.Lerp(particle.startColor, particle2.startColor, 0.75f)
				};
				_ribbonBufB.Add(item);
				_ribbonBufB.Add(item2);
			}
			_ribbonBufB.Add(_ribbonBufA.get_Item(count - 1));
			List<ParticleSystem.Particle> ribbonBufA = _ribbonBufA;
			_ribbonBufA = _ribbonBufB;
			_ribbonBufB = ribbonBufA;
		}
		int count2 = _ribbonBufA.Count;
		if (_ribbonArrayBuf.Length < count2)
		{
			_ribbonArrayBuf = new ParticleSystem.Particle[count2 * 2];
		}
		_ribbonBufA.CopyTo(0, _ribbonArrayBuf, 0, count2);
		ps.SetParticles(_ribbonArrayBuf, count2);
	}

	private void InsertionSortByLifetime(List<ParticleSystem.Particle> list)
	{
		int count = list.Count;
		for (int i = 1; i < count; i++)
		{
			ParticleSystem.Particle value = list.get_Item(i);
			float num = value.startLifetime - value.remainingLifetime;
			int num2 = i - 1;
			while (num2 >= 0 && !(list.get_Item(num2).startLifetime - list.get_Item(num2).remainingLifetime <= num))
			{
				list.set_Item(num2 + 1, list.get_Item(num2));
				num2--;
			}
			list.set_Item(num2 + 1, value);
		}
	}

	private void OnDestroy()
	{
		trailPoints.Clear();
		trailTimes.Clear();
		rawParticles = null;
	}
}
