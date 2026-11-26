using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Tools.ModelComponents;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Managers.WorldScene.Runtime;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Tools.Face;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using Lens.Render.Effect;
using Lens.RenderPipeline;
using Lens.RenderPipeline.GPUParticles;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Gameplay.World.MonoUpdateHostManager;

public class MonoUpdateHostManager : Singleton<MonoUpdateHostManager>
{
	public class ModMonoUpdateHost
	{
		public Action<float> updateActions;

		public int updateInterval;

		public int originInterval;

		public float lastUpdateTime;

		public Macro.EFramesOptType framesOptType;

		public string name;

		public string catrgory;

		public ModMonoUpdateHost(int interval, string name, string catrgory)
		{
			this.name = "ModMonoUpdateHost name - " + name;
			this.catrgory = "ModMonoUpdateHost catrgory - " + catrgory;
			originInterval = interval;
			updateInterval = GetUpdateInterval(interval);
		}

		public void ChangeUpdateInterval()
		{
			updateInterval = GetUpdateInterval(originInterval);
		}

		public void OnUpdate(float dt)
		{
			updateActions?.Invoke(dt);
		}

		public void OnDispose()
		{
			updateActions = null;
		}
	}

	private Dictionary<Type, ModMonoUpdateHost> m_MonoLateUpdateMap = new Dictionary<Type, ModMonoUpdateHost>();

	private Dictionary<Type, ModMonoUpdateHost> m_MonoLateUpdateEveryFrameMap = new Dictionary<Type, ModMonoUpdateHost>();

	private Dictionary<Type, Action<float>> _lateUpdateEveryFrameActions = new Dictionary<Type, Action<float>>();

	private bool _needRegiste;

	private readonly Dictionary<Type, int> _mLateUpdateDic = new Dictionary<Type, int>
	{
		{
			typeof(BiologyAvatar),
			1
		},
		{
			typeof(EffectControl),
			1
		},
		{
			typeof(FaceExpression),
			1
		},
		{
			typeof(KiboExpression),
			1
		},
		{
			typeof(DecalParticle),
			1
		},
		{
			typeof(LookAtController),
			1
		}
	};

	private readonly Dictionary<Type, string> _mMonoHostCategoryDic = new Dictionary<Type, string>
	{
		{
			typeof(FloatComponent),
			"3DUI"
		},
		{
			typeof(BuffComponent),
			"3DUI"
		},
		{
			typeof(BiologyAvatar),
			"3C"
		},
		{
			typeof(ComponentFlash),
			"3C"
		},
		{
			typeof(EffectControl),
			"3C"
		},
		{
			typeof(DefaultBoneControl),
			"3C"
		},
		{
			typeof(EffectFXPostProcessManagerPs),
			"3C"
		},
		{
			typeof(VisualizeDebugSystem),
			"Debug"
		},
		{
			typeof(HangVertexAnimationTag),
			"引擎"
		},
		{
			typeof(GPUParticles),
			"引擎"
		},
		{
			typeof(RenderElement),
			"引擎"
		},
		{
			typeof(SplineObjectsDrawer),
			"引擎"
		},
		{
			typeof(ParticleFadeController),
			"引擎"
		},
		{
			typeof(WeatherMotionElement),
			"引擎"
		},
		{
			typeof(CrystalMaterialHelper),
			"引擎"
		},
		{
			typeof(EffectLODTool),
			"引擎"
		},
		{
			typeof(RadialBlurCenter),
			"引擎"
		},
		{
			typeof(KiboExpression),
			"引擎"
		},
		{
			typeof(EffectWallScaleToMaterial),
			"引擎"
		},
		{
			typeof(RenderField),
			"引擎"
		},
		{
			typeof(PlantManager),
			"引擎"
		},
		{
			typeof(CustomLayerCloudHub),
			"引擎"
		},
		{
			typeof(WeatherGlobalElement),
			"引擎"
		},
		{
			typeof(LSortingOrderFromCanvas),
			"UI"
		},
		{
			typeof(LImageBreathMatSet),
			"UI"
		},
		{
			typeof(LSafeLayout),
			"UI"
		},
		{
			typeof(LAnimation),
			"UI"
		}
	};

	public override void Start()
	{
		base.Start();
		foreach (KeyValuePair<Type, int> item in _mLateUpdateDic)
		{
			ModMonoUpdateHost value = new ModMonoUpdateHost(item.Value, item.Key.Name, _mMonoHostCategoryDic.GetValueOrDefault(item.Key));
			if (item.Value > 0)
			{
				m_MonoLateUpdateMap.Add(item.Key, value);
			}
			else
			{
				m_MonoLateUpdateEveryFrameMap.TryAdd(item.Key, value);
			}
		}
	}

	public override void EnterGame()
	{
		base.EnterGame();
		if (!_needRegiste)
		{
			return;
		}
		_needRegiste = false;
		foreach (KeyValuePair<Type, int> item in _mLateUpdateDic)
		{
			ModMonoUpdateHost value = new ModMonoUpdateHost(item.Value, item.Key.Name, _mMonoHostCategoryDic.GetValueOrDefault(item.Key));
			if (item.Value > 0)
			{
				m_MonoLateUpdateMap.Add(item.Key, value);
			}
			else
			{
				m_MonoLateUpdateEveryFrameMap.TryAdd(item.Key, value);
			}
		}
	}

	public override void Update()
	{
		if (Macro.HEAD_MONO_OPT)
		{
			base.Update();
		}
	}

	public override void LateUpdate()
	{
		if (!Macro.HEAD_MONO_OPT)
		{
			return;
		}
		base.LateUpdate();
		foreach (ModMonoUpdateHost value in m_MonoLateUpdateMap.Values)
		{
			using (new ProfilerScopeName(value.catrgory))
			{
				if (Time.frameCount % value.updateInterval == 0)
				{
					float dt = Time.realtimeSinceStartup - value.lastUpdateTime;
					value.lastUpdateTime = Time.realtimeSinceStartup;
					value.OnUpdate(dt);
				}
			}
		}
	}

	public void LateUpdateEveryFrame()
	{
		if (!Macro.HEAD_MONO_OPT)
		{
			return;
		}
		foreach (ModMonoUpdateHost value in m_MonoLateUpdateEveryFrameMap.Values)
		{
			using (new ProfilerScopeName(value.catrgory))
			{
				float deltaTime = Time.deltaTime;
				value.lastUpdateTime = Time.realtimeSinceStartup;
				value.OnUpdate(deltaTime);
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		_needRegiste = false;
		foreach (ModMonoUpdateHost value in m_MonoLateUpdateMap.Values)
		{
			value.OnDispose();
		}
		m_MonoLateUpdateMap.Clear();
		foreach (ModMonoUpdateHost value2 in m_MonoLateUpdateEveryFrameMap.Values)
		{
			value2.OnDispose();
		}
		m_MonoLateUpdateEveryFrameMap.Clear();
		_lateUpdateEveryFrameActions.Clear();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		_needRegiste = true;
		foreach (ModMonoUpdateHost value in m_MonoLateUpdateMap.Values)
		{
			value.OnDispose();
		}
		m_MonoLateUpdateMap.Clear();
		foreach (ModMonoUpdateHost value2 in m_MonoLateUpdateEveryFrameMap.Values)
		{
			value2.OnDispose();
		}
		m_MonoLateUpdateEveryFrameMap.Clear();
		_lateUpdateEveryFrameActions.Clear();
	}

	public void RegisterMonoLateUpdate<TComp>(Action<float> update) where TComp : MonoBehaviour
	{
		if (m_MonoLateUpdateMap.TryGetValue(typeof(TComp), out var value))
		{
			ModMonoUpdateHost modMonoUpdateHost = value;
			modMonoUpdateHost.updateActions = (Action<float>)System.Delegate.Combine(modMonoUpdateHost.updateActions, update);
		}
	}

	public void DeregisterMonoLateUpdate<TComp>(Action<float> update) where TComp : MonoBehaviour
	{
		if (m_MonoLateUpdateMap.TryGetValue(typeof(TComp), out var value))
		{
			ModMonoUpdateHost modMonoUpdateHost = value;
			modMonoUpdateHost.updateActions = (Action<float>)System.Delegate.Remove(modMonoUpdateHost.updateActions, update);
		}
	}

	public void RegisterMonoLateUpdateEveryFrame<TComp>(Action<float> update) where TComp : MonoBehaviour
	{
		Type typeFromHandle = typeof(TComp);
		if (!m_MonoLateUpdateEveryFrameMap.TryGetValue(typeFromHandle, out var value))
		{
			value = new ModMonoUpdateHost(0, typeFromHandle.Name, _mMonoHostCategoryDic.GetValueOrDefault(typeFromHandle));
			m_MonoLateUpdateEveryFrameMap.TryAdd(typeFromHandle, value);
		}
		ModMonoUpdateHost modMonoUpdateHost = value;
		modMonoUpdateHost.updateActions = (Action<float>)System.Delegate.Combine(modMonoUpdateHost.updateActions, update);
	}

	public void DeregisterMonoLateUpdateEveryFrame<TComp>(Action<float> update) where TComp : MonoBehaviour
	{
		Type typeFromHandle = typeof(TComp);
		if (m_MonoLateUpdateEveryFrameMap.TryGetValue(typeFromHandle, out var value))
		{
			ModMonoUpdateHost modMonoUpdateHost = value;
			modMonoUpdateHost.updateActions = (Action<float>)System.Delegate.Remove(modMonoUpdateHost.updateActions, update);
		}
	}

	private static int GetUpdateInterval(int interval)
	{
		return 1;
	}
}
