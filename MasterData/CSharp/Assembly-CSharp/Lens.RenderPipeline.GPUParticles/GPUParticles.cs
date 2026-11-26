using System;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.SceneManagement;

namespace Lens.RenderPipeline.GPUParticles;

[ExecuteInEditMode]
public class GPUParticles : ParticlesRender
{
	[SerializeField]
	[HideInInspector]
	public Profile profile;

	[Header("Trans")]
	public SimulationSpace simulationSpace;

	[Header("Setting")]
	public Vector3 areaSize = Vector3.one;

	[Min(0f)]
	public int randomSeed;

	[Range(0f, 10f)]
	public float scale = 1f;

	[Space(4f)]
	[Range(0f, 50000f)]
	public int count = 1;

	[SerializeField]
	[Disable]
	public int renderCount;

	[Header("Time")]
	[Range(0f, 1f)]
	public float animTime;

	[Header("Performence")]
	[Space(4f)]
	public bool useCulling;

	public Vector3 cullingSize = Vector3.one;

	[Space(4f)]
	public bool disCut;

	[SerializeField]
	[Disable]
	public float screenSize;

	[Header("Debug")]
	[Disable]
	public Vector3 wind;

	[SerializeField]
	public bool drawPoints;

	[NonSerialized]
	[Space(8f)]
	[Disable]
	public Material mat;

	[NonSerialized]
	public ComputeBuffer buffer;

	[NonSerialized]
	public ComputeBuffer ltimebuffer;

	private bool culled;

	private int _PosBuffer { get; } = Shader.PropertyToID("_PosBuffer");

	private int _LifetimeBuffer { get; } = Shader.PropertyToID("_LifetimeBuffer");

	private int g_WindDirection { get; } = Shader.PropertyToID("g_WindDirection");

	private int _Scale { get; } = Shader.PropertyToID("_Scale");

	private int _AreaSize { get; } = Shader.PropertyToID("_AreaSize");

	private int _CurInstanceIndex { get; } = Shader.PropertyToID("_CurInstanceIndex");

	private int _WindDir { get; } = Shader.PropertyToID("_WindDir");

	private int g_Wind { get; } = Shader.PropertyToID("g_Wind");

	private int _TransformPos { get; } = Shader.PropertyToID("_TransformPos");

	private int _SimlutionSpace { get; } = Shader.PropertyToID("_SimlutionSpace");

	public override string ClassName => "GPUParticles";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => true;

	[ContextMenu("Auto Binding")]
	private void InitAsset()
	{
		if (!(profile == null))
		{
			profile.Init();
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		SceneManager.sceneLoaded += OnloadScene;
	}

	private void OnloadScene(Scene arg0, LoadSceneMode arg1)
	{
		if (buffer != null)
		{
			buffer.Release();
			buffer = null;
		}
		if (ltimebuffer != null)
		{
			ltimebuffer.Release();
			ltimebuffer = null;
		}
	}

	public override void OnRelease()
	{
		SceneManager.sceneLoaded -= OnloadScene;
		if (buffer != null)
		{
			buffer.Release();
			buffer = null;
		}
		if (ltimebuffer != null)
		{
			ltimebuffer.Release();
			ltimebuffer = null;
		}
		if (mat != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(mat);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(mat);
			}
		}
	}

	protected override void OnEnable()
	{
		EnsureNativeFallbackDriver();
		RegisterToEveryFrameHost();
	}

	protected override void OnDisable()
	{
		UnregisterFromEveryFrameHost();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<GPUParticles, GPUParticlesFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if ((Application.isPlaying && Macro._OPEN_MANUALUPDATE) || !gameObject.scene.IsValid() || profile == null || profile.setting == null || count <= 0)
		{
			return;
		}
		using (new WeatherProfilerScope("GPU Particles"))
		{
			UpdateCulling();
			if (!culled)
			{
				UpdateProperty();
				UpdateBuffer();
				Vector3 center = GetCenter();
				Bounds bound = new Bounds(center, areaSize);
				float num = Mathf.Clamp01(screenSize);
				renderCount = Mathf.CeilToInt(num * (float)count);
				Draw(profile.mesh, mat, bound, renderCount);
			}
		}
	}

	private void OnUpdate(float dt)
	{
		if (!Macro._OPEN_MANUALUPDATE || !gameObject.scene.IsValid() || profile == null || profile.setting == null || count <= 0)
		{
			return;
		}
		using (new WeatherProfilerScope("GPU Particles"))
		{
			UpdateCulling();
			if (!culled)
			{
				UpdateProperty();
				UpdateBuffer();
				Vector3 center = GetCenter();
				Bounds bound = new Bounds(center, areaSize);
				float num = Mathf.Clamp01(screenSize);
				renderCount = Mathf.CeilToInt(num * (float)count);
				Draw(profile.mesh, mat, bound, renderCount);
			}
		}
	}

	public override void ManualUpdate()
	{
		OnUpdate(Time.deltaTime);
	}

	protected override bool CheckDirty()
	{
		if (gameObject.scene.IsValid() && profile != null && profile.setting != null)
		{
			return count > 0;
		}
		return false;
	}

	private Vector3 GetCenter()
	{
		SimulationSpace simulationSpace = this.simulationSpace;
		return simulationSpace switch
		{
			SimulationSpace.Local => transform.position, 
			SimulationSpace.World => Vector3.zero, 
			SimulationSpace.Repeat => transform.position, 
		};
	}

	private void UpdateCulling()
	{
		Bounds bounds = new Bounds(transform.position, areaSize + cullingSize);
		if (useCulling)
		{
			culled = CheckCulling(bounds);
		}
		else
		{
			culled = false;
		}
		if (disCut)
		{
			screenSize = WorldToScreenSize(bounds);
			screenSize = Mathf.Sqrt(screenSize);
			if (culled)
			{
				screenSize = 0f;
				renderCount = 0;
			}
		}
		else
		{
			screenSize = 1f;
		}
	}

	private void UpdateBuffer()
	{
		while (true)
		{
			if (buffer == null || ltimebuffer == null)
			{
				UnityEngine.Random.InitState(randomSeed);
				Vector4[] array = new Vector4[count];
				float[] array2 = new float[count];
				Bounds bound = new Bounds(Vector3.zero, areaSize);
				for (int i = 0; i < count; i++)
				{
					array[i] = profile.setting.GetPos(bound);
					array2[i] = profile.setting.GetLifetime();
				}
				buffer = new ComputeBuffer(array.Length, 16);
				GC.SuppressFinalize(buffer);
				buffer.SetData(array);
				mat.SetBuffer(_PosBuffer, buffer);
				ltimebuffer = new ComputeBuffer(array2.Length, 4);
				GC.SuppressFinalize(ltimebuffer);
				ltimebuffer.SetData(array2);
				mat.SetBuffer(_LifetimeBuffer, ltimebuffer);
			}
			if (buffer.count != count || ltimebuffer.count != count)
			{
				buffer.Release();
				buffer = null;
				ltimebuffer.Release();
				ltimebuffer = null;
				continue;
			}
			break;
		}
	}

	private void UpdateProperty()
	{
		if (mat == null)
		{
			mat = new Material(profile.shader);
		}
		if (profile.shader != mat.shader)
		{
			mat.shader = profile.shader;
		}
		Vector4 globalVector = Shader.GetGlobalVector(g_WindDirection);
		Vector2.Dot(new Vector2(globalVector.x, globalVector.z), Vector2.right);
		float y = Shader.GetGlobalVector(g_Wind).y;
		wind = globalVector * y;
		mat.SetBuffer(_PosBuffer, buffer);
		mat.SetBuffer(_LifetimeBuffer, ltimebuffer);
		mat.SetFloat(_Scale, scale);
		mat.SetVector(_AreaSize, areaSize);
		mat.SetFloat(_CurInstanceIndex, renderCount);
		mat.SetVector(_WindDir, new Vector4(wind.x, wind.y, wind.z, globalVector.w));
		mat.SetInt(_SimlutionSpace, (int)simulationSpace);
		mat.SetVector(_TransformPos, transform.position);
		profile.setting.UpdateProperty(mat);
		profile.setting.UpdateTimeProperty(mat, animTime);
	}

	public void UpdateAnimTime(float value)
	{
		animTime = value;
	}
}
