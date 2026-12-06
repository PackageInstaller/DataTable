using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class CommonEffect : MonoBehaviour
{
	public static readonly int NUMBER_EFFECT_ASSET_LOAD_PER_FRAME = 3;

	public static int NowFrameEffectAssetLoadedCounter = 0;

	[HideInInspector]
	public float lifeTime;

	[HideInInspector]
	public bool useExpandLifeTime;

	[HideInInspector]
	public AssetPath effectAsset;

	[HideInInspector]
	public AssetPath enableEffect;

	[HideInInspector]
	public AssetPath disableEffect;

	[HideInInspector]
	public bool disableMainCamera;

	[HideInInspector]
	public Vector3 offset;

	[HideInInspector]
	public Vector3 rotation;

	[HideInInspector]
	public float delayInScene;

	[HideInInspector]
	public bool rotByCharacter = true;

	[HideInInspector]
	public bool closeSceneLightWhilePlaying;

	[HideInInspector]
	public bool useDelay;

	[HideInInspector]
	public float delayForArt;

	[HideInInspector]
	public bool useShake;

	[HideInInspector]
	public float shakeSustain;

	[HideInInspector]
	public int shakePriority;

	[HideInInspector]
	public AnimationCurve shakeX;

	[HideInInspector]
	public AnimationCurve shakeY;

	[HideInInspector]
	public AnimationCurve shakeZ;

	[HideInInspector]
	public bool useBlur;

	[HideInInspector]
	public bool blurCenterOnPlayer;

	[HideInInspector]
	public int blurPriority;

	[HideInInspector]
	public AnimationCurve blurCurve;

	[HideInInspector]
	public bool useVignette;

	[HideInInspector]
	public bool ignorCombatTimeScale;

	[HideInInspector]
	public bool fixTimeScale;

	[HideInInspector]
	public Vector3 particalLoopParam;

	[HideInInspector]
	public AnimationCurve vignetteCurve;

	[HideInInspector]
	public bool useLaser;

	[HideInInspector]
	public Vector2 laserTiles = new Vector2(1f, 1f);

	[HideInInspector]
	public Shader laserShader;

	[HideInInspector]
	public Texture laserTex;

	[HideInInspector]
	public AnimationCurve laserFrameCurve;

	[HideInInspector]
	public AnimationCurve laserAlphaCurve;

	[HideInInspector]
	public float laserWidth = 1f;

	[HideInInspector]
	public Vector2 laserSpeed;

	[HideInInspector]
	public bool useAudio;

	[HideInInspector]
	public float delayForAudio;

	[HideInInspector]
	public bool audioCheckVisible;

	[HideInInspector]
	public bool audioLifeDependent = true;

	[HideInInspector]
	public bool useInternalAudio;

	[HideInInspector]
	public AssetPath audioSoundEffect;

	[HideInInspector]
	public AudioMgr.Channel audioChannel;

	[HideInInspector]
	public bool audioLoop;

	[HideInInspector]
	public float audioVolume = 1f;

	[HideInInspector]
	public bool tickByCombater;

	private EffectAsset _effectAsset;

	private bool _tryLoadEffectAsset;

	private bool _isSupporter;

	private GraphicProfile.CommonLevel _effectLevel;

	public float DelayFadeTime;

	public Transform[] DelayFadeNode;

	private bool _fadeShowAll = true;

	private float _particleTimeAccum;

	private float _timeLeft;

	private float _delayTime = -1f;

	private float _delayInSceneTime;

	private Transform _cachedBody;

	private List<EffectSegment> _segments = new List<EffectSegment>();

	private bool _alreadyCallEnable;

	public static Action<bool, UnityEngine.Object> MainCameraToggleHandler;

	public string Alias = string.Empty;

	public int LayerBeforeAliasShow;

	private List<Light> _disabledSceneLight = new List<Light>();

	private Transform[] _arrNodeNeedChangelayer;

	protected SkillPath _skillPath;

	public bool IsSupporter => _isSupporter;

	public bool DelayFadeTimeNotOver
	{
		get
		{
			if (DelayFadeTime > 0f)
			{
				return TimeLeft + DelayFadeTime > 0f;
			}
			return false;
		}
	}

	public float ParticleTimeAccum => _particleTimeAccum;

	public float TimeLeft => _timeLeft;

	public float DelayTime => _delayTime;

	public Vector3 FollowPosOffset { get; set; } = Vector3.zero;

	public Transform Body => _cachedBody ?? (_cachedBody = transform);

	public bool SubEffect { get; set; }

	public int Layer { get; set; }

	public string Path { get; set; }

	public bool CanRecycle { get; set; }

	public bool Initialized { get; set; }

	public bool ManualUpdate { get; set; }

	public bool Recycled { get; set; }

	public Transform this[string bindPoint] => Misc.GetChildRecursively(_cachedBody, bindPoint);

	public Transform[] ArrNodeNeedChangelayer
	{
		get
		{
			if (_arrNodeNeedChangelayer == null)
			{
				_arrNodeNeedChangelayer = GetComponentsInChildren<Transform>(includeInactive: true);
			}
			return _arrNodeNeedChangelayer;
		}
	}

	public void ResetTimeLeft()
	{
		_timeLeft = lifeTime;
		_particleTimeAccum = 0f;
		if (DelayFadeTime > 0f)
		{
			SetFadeNode(in_showAll: true);
		}
	}

	public void SetTimeLeft(float time)
	{
		if (time > 0f)
		{
			_timeLeft = time;
		}
	}

	public void AddTimeLeft(float time)
	{
		_timeLeft += time;
	}

	public void Create(bool in_isSupporter, GraphicProfile.CommonLevel in_effectLevel)
	{
		_isSupporter = in_isSupporter;
		_effectLevel = in_effectLevel;
		if (_effectAsset != null)
		{
			_effectAsset.Create(_isSupporter, _effectLevel);
		}
		if (disableMainCamera)
		{
			if (MonoSingleton<WorldSceneMgr>.Valid())
			{
				MonoSingleton<WorldSceneMgr>.Get().SetMainCameraEnable(in_enable: false);
			}
			if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
			{
				MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().BtPause(in_pause: true);
			}
			MonoSingleton<EffectMgr>.Get().BtPause = true;
			Singleton<DCombatEffectManager>.Get().ClearBlurEffect();
			Camera componentInChildren = GetComponentInChildren<Camera>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.SetRenderFeatureActive("ROAfterRenderingOpaquesBoundary", active: false);
			}
			MaterialValueKeyword.NoFresnel = true;
		}
		Singleton<SignalManager>.Get().Find<Signal_EffectCreate>()?.Invoke(this);
	}

	public void Destroy()
	{
		if (disableMainCamera)
		{
			if (MonoSingleton<WorldSceneMgr>.Valid())
			{
				MonoSingleton<WorldSceneMgr>.Get().SetMainCameraEnable(in_enable: true);
			}
			Singleton<SignalManager>.Get().Find<Signal_EffectDisableMainCameraOver>()?.Invoke();
			if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
			{
				MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().BtPause(in_pause: false);
			}
			MonoSingleton<EffectMgr>.Get().BtPause = false;
			Camera componentInChildren = GetComponentInChildren<Camera>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.SetRenderFeatureActive("ROAfterRenderingOpaquesBoundary", active: true);
			}
			MaterialValueKeyword.NoFresnel = false;
		}
		Singleton<SignalManager>.Get().Find<Signal_EffectDestroyOnTimeEnd>()?.Invoke(this);
	}

	public virtual void Tick(float deltaTime)
	{
		if (NeedLoadEffectAsset() && NowFrameEffectAssetLoadedCounter++ < NUMBER_EFFECT_ASSET_LOAD_PER_FRAME)
		{
			LoadEffectAsset();
		}
		if (!gameObject.activeSelf)
		{
			_delayTime -= deltaTime;
			if (_delayTime <= 0f)
			{
				gameObject.SetActive(value: true);
				_delayTime = -1f;
			}
		}
		if (_delayInSceneTime > 0f)
		{
			_delayInSceneTime -= deltaTime;
			if (_delayInSceneTime <= 0f)
			{
				MonoSingleton<EffectMgr>.Get().MakeInScene(this);
			}
		}
		if (gameObject.activeSelf)
		{
			_timeLeft -= deltaTime;
			if (_effectAsset != null)
			{
				_particleTimeAccum += deltaTime;
				_effectAsset.Tick(deltaTime, this);
			}
			for (int i = 0; i < _segments.Count; i++)
			{
				_segments.get_Item(i).Tick(deltaTime);
			}
			if (_skillPath != null)
			{
				_skillPath.Tick(deltaTime);
			}
		}
	}

	public virtual void Init()
	{
		if (_effectAsset == null)
		{
			_effectAsset = GetComponent<EffectAsset>();
			if (_effectAsset != null)
			{
				_tryLoadEffectAsset = true;
				_effectAsset.InitComponent();
			}
		}
		if (_skillPath == null)
		{
			_skillPath = GetComponentInChildren<SkillPath>(includeInactive: true);
		}
		if (_timeLeft < 0f)
		{
			_timeLeft = float.PositiveInfinity;
		}
		if (useDelay)
		{
			_delayTime = delayForArt;
			gameObject.SetActive(value: false);
		}
		_delayInSceneTime = delayInScene;
		if (useShake)
		{
			EffectShake effectShake = gameObject.GetComponent<EffectShake>();
			if (effectShake == null)
			{
				effectShake = gameObject.AddComponent<EffectShake>();
				_segments.Add(effectShake);
			}
			effectShake.Init(this);
		}
		if (useBlur)
		{
			EffectBlur effectBlur = gameObject.GetComponent<EffectBlur>();
			if (effectBlur == null)
			{
				effectBlur = gameObject.AddComponent<EffectBlur>();
				_segments.Add(effectBlur);
			}
			effectBlur.Init(this);
		}
		if (useVignette)
		{
			EffectVignette effectVignette = gameObject.GetComponent<EffectVignette>();
			if (effectVignette == null)
			{
				effectVignette = gameObject.AddComponent<EffectVignette>();
				_segments.Add(effectVignette);
			}
			effectVignette.Init(this);
		}
		if (useLaser)
		{
			EffectLaser effectLaser = gameObject.GetComponent<EffectLaser>();
			if (effectLaser == null)
			{
				effectLaser = gameObject.AddComponent<EffectLaser>();
				_segments.Add(effectLaser);
			}
			effectLaser.Init(this);
		}
		if (useAudio)
		{
			EffectSound effectSound = gameObject.GetComponent<EffectSound>();
			if (effectSound == null)
			{
				effectSound = gameObject.AddComponent<EffectSound>();
				_segments.Add(effectSound);
			}
			effectSound.Init(this);
		}
		Initialized = true;
		if (!useDelay && !_alreadyCallEnable)
		{
			_alreadyCallEnable = true;
			Singleton<SignalManager>.Get().Find<Signal_EffectEnable>()?.Invoke(this);
		}
		FollowPosOffset = Vector3.zero;
	}

	public void SetAsBulletCarrier()
	{
		if (_skillPath == null)
		{
			_skillPath = GetComponentInChildren<SkillPath>(includeInactive: true);
		}
		if (_skillPath != null)
		{
			_skillPath.SetAsBulletCarrier();
		}
	}

	public void Term()
	{
		Term(in_timeEnd: false);
	}

	public virtual void Term(bool in_timeEnd)
	{
		if (this != null)
		{
			CommonEffect[] componentsInChildren = GetComponentsInChildren<CommonEffect>();
			foreach (CommonEffect commonEffect in componentsInChildren)
			{
				if (commonEffect != null && commonEffect.Initialized && commonEffect.SubEffect && commonEffect.DelayFadeTimeNotOver)
				{
					MonoSingleton<EffectMgr>.Get().MakeInScene(commonEffect);
					commonEffect.SetFadeNode(in_showAll: false);
				}
			}
		}
		else
		{
			Debug.LogError("try term destroyed effect !");
		}
		_timeLeft = 0f;
		_particleTimeAccum = 0f;
		ManualUpdate = false;
		_alreadyCallEnable = false;
	}

	private void Start()
	{
		if (Initialized)
		{
			return;
		}
		_timeLeft = lifeTime;
		_particleTimeAccum = 0f;
		Create(in_isSupporter: false, GraphicProfile.CommonLevel.High);
		if (_effectAsset == null)
		{
			_effectAsset = GetComponent<EffectAsset>();
			if (_effectAsset != null)
			{
				_tryLoadEffectAsset = true;
				_effectAsset.Create(_isSupporter, _effectLevel);
			}
		}
	}

	private void OnEnable()
	{
		if (Initialized && !_alreadyCallEnable)
		{
			_alreadyCallEnable = true;
			Singleton<SignalManager>.Get().Find<Signal_EffectEnable>()?.Invoke(this);
		}
		if (!closeSceneLightWhilePlaying)
		{
			return;
		}
		_disabledSceneLight.Clear();
		if (!MonoSingleton<WorldSceneMgr>.Valid() || MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveLight == null)
		{
			return;
		}
		Light[] currentWorldActiveLight = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldActiveLight;
		for (int i = 0; i < currentWorldActiveLight.Length; i++)
		{
			if (GLMisc.GetActive(currentWorldActiveLight[i].gameObject))
			{
				_disabledSceneLight.Add(currentWorldActiveLight[i]);
				GLMisc.SetActive(currentWorldActiveLight[i].gameObject, in_enable: false);
			}
		}
	}

	private void OnDisable()
	{
		if (Initialized)
		{
			Singleton<SignalManager>.Get().Find<Signal_EffectDisable>()?.Invoke(this);
		}
		if (!closeSceneLightWhilePlaying)
		{
			return;
		}
		for (int i = 0; i < _disabledSceneLight.Count; i++)
		{
			if (_disabledSceneLight.get_Item(i) != null)
			{
				GLMisc.SetActive(_disabledSceneLight.get_Item(i).gameObject, in_enable: true);
			}
		}
		_disabledSceneLight.Clear();
	}

	private void OnDestroy()
	{
		Destroy();
	}

	public bool NeedLoadEffectAsset()
	{
		if (!_tryLoadEffectAsset && effectAsset != null && !string.IsNullOrEmpty(effectAsset.Path) && _effectAsset == null)
		{
			return true;
		}
		return false;
	}

	public void LoadEffectAsset()
	{
		_tryLoadEffectAsset = true;
		if (!(_effectAsset == null) || !MonoSingleton<EffectMgr>.Valid())
		{
			return;
		}
		GameObject gameObject = MonoSingleton<EffectMgr>.Get().FindAndCacheEffectAsset(effectAsset.Path);
		if (!(gameObject != null))
		{
			return;
		}
		_effectAsset = UnityEngine.Object.Instantiate(gameObject, transform).GetComponent<EffectAsset>();
		if (_effectAsset != null)
		{
			_effectAsset.transform.localPosition = Vector3.zero;
			_effectAsset.transform.localRotation = Quaternion.identity;
			_arrNodeNeedChangelayer = GetComponentsInChildren<Transform>(includeInactive: true);
			if (_effectAsset.gameObject.layer != base.gameObject.layer)
			{
				Misc.SetLayer(ArrNodeNeedChangelayer, base.gameObject.layer);
			}
			_effectAsset.Create(_isSupporter, _effectLevel);
		}
	}

	public void SetFadeNode(bool in_showAll)
	{
		if (_fadeShowAll == in_showAll)
		{
			return;
		}
		_fadeShowAll = in_showAll;
		if (!(DelayFadeTime > 0f))
		{
			return;
		}
		Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (DelayFadeNode == null || !DelayFadeNode.ArrayContains(componentsInChildren[i]))
			{
				int num = (in_showAll ? Layer : 31);
				if (componentsInChildren[i].gameObject.layer != num)
				{
					componentsInChildren[i].gameObject.layer = num;
				}
			}
		}
	}
}
