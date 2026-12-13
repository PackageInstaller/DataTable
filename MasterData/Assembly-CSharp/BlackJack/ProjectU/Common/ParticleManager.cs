using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class ParticleManager : Singleton<ParticleManager>
{
	public Transform _0024yob(EfxOptions _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1.EfxId);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.ActorId);
		if (sceneActor != null && configDataCharacterEffectInfo != null)
		{
			CharacterBoneBinder boneBinder = sceneActor.BoneBinder;
			if (boneBinder == null)
			{
				return null;
			}
			Transform transform = boneBinder._0024Jub(configDataCharacterEffectInfo.CharacterSocketType);
			if (transform == null)
			{
				Debug.LogErrorFormat("[ParticleManager] attachObj == null actorName = {0}, efxId = {1}", sceneActor.BattleActorInfo.Name, _1.EfxId);
				return null;
			}
			int characterId = sceneActor.CharacterId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			Vector3 vector = Vector3.one;
			if (configDataCharacterEffectInfo.IsBScale)
			{
				vector = new Vector3(configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale);
			}
			_1.EfxPath = configDataCharacterEffectInfo.ResPath;
			string text = _0024FOb(_1);
			GameObject gameObject = _0024fOb(text) as GameObject;
			if (gameObject == null)
			{
				Debug.LogErrorFormat("[ParticleManager] particlePrefab == null actorName = {0}, efxId = {1}", sceneActor.BattleActorInfo.Name, _1.EfxId);
				return null;
			}
			Transform transform2 = _0024aOb(gameObject.transform, configDataCharacterEffectInfo, transform, _1.Offset, vector, _1.AutoRelease);
			if (transform2 != null && _1.AddActorContainer)
			{
				ParticleActor component = transform2.GetComponent<ParticleActor>();
				if (component != null)
				{
					sceneActor.AddSocketParticle(configDataCharacterEffectInfo.CharacterSocketType, transform2);
					component._0024uob(sceneActor);
				}
			}
			return transform2;
		}
		if (sceneActor == null)
		{
			Debug.LogError($"[ParticleManager] pActor == null ActorId：{_1.ActorId}");
		}
		if (configDataCharacterEffectInfo == null)
		{
			Debug.LogError($"[ParticleManager] efxInfo == null EfxId：{_1.EfxId} ");
		}
		return null;
	}

	public Transform _0024Yob(EfxOptions _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1.ActorId);
		if (sceneActor != null)
		{
			CharacterBoneBinder boneBinder = sceneActor.BoneBinder;
			if (boneBinder == null)
			{
				return null;
			}
			Transform transform = null;
			transform = ((_1.SocketType != CharacterSocketType.CharacterSocketType_HudRoot) ? boneBinder._0024Jub(_1.SocketType) : sceneActor.HudRoot);
			string text = _0024FOb(_1);
			if (transform == null)
			{
				Debug.LogErrorFormat("[ParticleManager] attachObj == null actorName = {0}, efxPath = {1}", sceneActor.BattleActorInfo.Name, text);
				return null;
			}
			int characterId = sceneActor.CharacterId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			Vector3 vector = Vector3.one;
			if (_1.IsBScale)
			{
				vector = new Vector3(configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale);
			}
			GameObject gameObject = _0024fOb(text) as GameObject;
			if (gameObject == null)
			{
				Debug.LogErrorFormat("[ParticleManager] particlePrefab == null actorName = {0}, efxPath = {1}", sceneActor.BattleActorInfo.Name, text);
				return null;
			}
			Transform transform2 = _0024AOb(gameObject.transform, _1.IsFollow, _1.IsLockRotation, transform, _1.Offset, vector);
			if (transform2 != null && _1.AddActorContainer)
			{
				ParticleActor component = transform2.GetComponent<ParticleActor>();
				if (component != null)
				{
					sceneActor.AddSocketParticle(_1.SocketType, transform2);
					component._0024uob(sceneActor);
				}
			}
			return transform2;
		}
		if (sceneActor == null)
		{
			Debug.LogError($"[ParticleManager] pActor == null ActorId：{_1.ActorId}");
		}
		return null;
	}

	public Transform _0024zob(int _1, GameObject _1, Vector3 _1, bool _1 = false)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (_1 != null && configDataCharacterEffectInfo != null)
		{
			GameObject gameObject = _0024fOb(configDataCharacterEffectInfo.ResPath) as GameObject;
			if (gameObject == null)
			{
				Debug.LogError("[ParticleManager] particlePrefab == null ");
				return null;
			}
			return _0024aOb(gameObject.transform, configDataCharacterEffectInfo, _1.transform, _1, Vector3.one, _1);
		}
		Debug.LogError("[ParticleManager] pActor != null && efxInfo != null!");
		return null;
	}

	public Transform _0024Zob(Transform _1, int _1, int _1, Vector3 _1, bool _1 = false, bool _1 = false)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (sceneActor != null && configDataCharacterEffectInfo != null)
		{
			Transform transform = sceneActor.GetComponent<CharacterBoneBinder>()._0024Jub(configDataCharacterEffectInfo.CharacterSocketType);
			int characterId = sceneActor.CharacterId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			Vector3 vector = Vector3.one;
			if (configDataCharacterEffectInfo.IsBScale)
			{
				vector = new Vector3(configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale);
			}
			Transform transform2 = _0024aOb(_1, configDataCharacterEffectInfo, transform, _1, vector, _1);
			if ((transform2 != null) & _1)
			{
				ParticleActor component = transform2.GetComponent<ParticleActor>();
				if (component != null)
				{
					sceneActor.AddSocketParticle(configDataCharacterEffectInfo.CharacterSocketType, transform2);
					component._0024uob(sceneActor);
				}
			}
			return transform2;
		}
		Debug.LogError("[ParticleManager] pActor != null && efxInfo != null!");
		return null;
	}

	public Transform _0024aOb(Transform _1, ConfigDataCharacterEffectInfo _1, Transform _1, Vector3 _1, Vector3 _1, bool _1 = false)
	{
		if (_1 != null)
		{
			return _0024AOb(_1, _1.IsFollow, _1.IsLockRotation, _1, _1, _1, _1);
		}
		Debug.LogError("[ParticleManager] pInfo || attachObj is null!");
		return null;
	}

	public Transform _0024AOb(Transform _1, bool _1, bool _1, Transform _1, Vector3 _1, Vector3 _1, bool _1 = false)
	{
		if (_1 != null && _1 != null)
		{
			Transform transform = ((!_1) ? _0024EOb(_1, _1.position + _1, _1.rotation, _1, null, _1: true, _1) : _0024EOb(_1, _1, Quaternion.identity, _1, _1, _1: false, _1));
			if (_1)
			{
				LockRotation component = transform.GetComponent<LockRotation>();
				if (component == null)
				{
					transform.gameObject.AddComponent<LockRotation>();
				}
				else
				{
					component.enabled = true;
				}
			}
			return transform;
		}
		Debug.LogError("[ParticleManager] pInfo || attachObj is null!");
		return null;
	}

	public Transform _0024bOb(Transform _1, Vector3 _1, Transform _1 = null, bool _1 = false)
	{
		if (_1 == null)
		{
			return _0024EOb(_1, _1, Quaternion.identity, Vector3.one, null, _1: true, _1);
		}
		return _0024EOb(_1, _1, Quaternion.identity, Vector3.one, _1, _1: false, _1);
	}

	public Transform _0024BOb(EfxOptions _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1.EfxId);
		if (configDataCharacterEffectInfo != null)
		{
			_1.EfxId = 0;
			_1.EfxPath = configDataCharacterEffectInfo.ResPath;
			return _0024cOb(_1);
		}
		return null;
	}

	public Transform _0024cOb(EfxOptions _1)
	{
		string text = _0024FOb(_1);
		GameObject gameObject = _0024fOb(text) as GameObject;
		if (gameObject != null)
		{
			Transform transform = null;
			transform = ((!(_1.Parent == null)) ? _0024EOb(gameObject.transform, _1.Offset, Quaternion.identity, Vector3.one, _1.Parent, _1: false, _1.AutoRelease) : _0024EOb(gameObject.transform, _1.Offset, Quaternion.identity, Vector3.one, null, _1: true, _1.AutoRelease));
			if (_1.IsLockRotation)
			{
				LockRotation component = transform.GetComponent<LockRotation>();
				if (component == null)
				{
					transform.gameObject.AddComponent<LockRotation>();
				}
				else
				{
					component.enabled = true;
				}
			}
			return transform;
		}
		return null;
	}

	public void _0024COb(Transform _1)
	{
		if (_1 == null)
		{
			return;
		}
		ParticleActor component = _1.GetComponent<ParticleActor>();
		if (component != null)
		{
			LockRotation component2 = _1.GetComponent<LockRotation>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			if (component.actor != null)
			{
				component.actor.RemoveSocketParticle(_1);
			}
			component._0024xob();
		}
		else
		{
			EZ_PoolManager.Despawn(_1);
		}
	}

	public bool _0024dOb(int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (configDataCharacterEffectInfo != null)
		{
			return _0024DOb(configDataCharacterEffectInfo.ResPath);
		}
		return false;
	}

	public bool _0024DOb(string _1)
	{
		GameObject gameObject = _0024fOb(_1) as GameObject;
		if (gameObject != null)
		{
			return gameObject.transform.CheckParticleLoop();
		}
		return false;
	}

	public float _0024eOb(int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (configDataCharacterEffectInfo != null)
		{
			GameObject gameObject = _0024fOb(configDataCharacterEffectInfo.ResPath) as GameObject;
			if (gameObject != null)
			{
				return gameObject.transform.GetParticleDuration();
			}
		}
		return 0f;
	}

	private Transform _0024EOb(Transform _1, Vector3 _1, Quaternion _1, Vector3 _1, Transform _1 = null, bool _1 = true, bool _1 = false)
	{
		if (_1 == null)
		{
			Debug.LogError("[ParticleManager] Can't Create particle null !");
			return null;
		}
		Vector3 vector = _1;
		if (_1 != null)
		{
			vector = _1.transform.position + _1;
		}
		Transform transform = EZ_PoolManager.Spawn(_1, vector, _1);
		if (transform == null)
		{
			Debug.LogError("[ParticleManager] Can't Create particle: " + _1.name);
			return null;
		}
		if (_1 != null)
		{
			transform.SetParent(_1, worldPositionStays: false);
		}
		if (!_1)
		{
			transform.localPosition = _1;
			transform.localRotation = _1;
		}
		ParticleActor particleActor = transform.GetComponent<ParticleActor>();
		if (particleActor == null)
		{
			particleActor = transform.gameObject.AddComponent<ParticleActor>();
		}
		particleActor._0024vob(_1);
		if (_1)
		{
			transform.gameObject.GetOrAddComponent<ParticleAutoRelease>();
		}
		return transform;
	}

	private Object _0024fOb(string _1)
	{
		if (Singleton<BattleSceneManager>.Instance != null)
		{
			Object resource = Singleton<LoaderManager>.Instance.GetResource<Object>(_1);
			if (resource != null)
			{
				return resource;
			}
		}
		Debug.LogError("[ResourceManager]: Load Particle at runtime(Maybe at cache.): " + _1);
		return ResourceManager.Instance.LoadAssetSync<GameObject>(_1);
	}

	private string _0024FOb(EfxOptions _1)
	{
		string efxPath = _1.EfxPath;
		if (_1.OwnerActorId <= 0)
		{
			return efxPath;
		}
		return CommonUtility.GetBattleEffectSkinPath(BattleSceneActorManager.Instance.GetSceneActor(_1.OwnerActorId), efxPath);
	}
}
