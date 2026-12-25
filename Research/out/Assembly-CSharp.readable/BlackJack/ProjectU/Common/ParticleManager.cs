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
	public Transform _0024epb(EfxOptions p1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1.EfxId);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.ActorId);
		if (sceneActor != null && configDataCharacterEffectInfo != null)
		{
			CharacterBoneBinder boneBinder = sceneActor.BoneBinder;
			if (boneBinder == null)
			{
				return null;
			}
			Transform transform = boneBinder._0024rUb(configDataCharacterEffectInfo.CharacterSocketType);
			if (transform == null)
			{
				Debug.LogErrorFormat("[ParticleManager] attachObj == null actorName = {0}, efxId = {1}", sceneActor.BattleActorInfo.Name, p1.EfxId);
				return null;
			}
			int characterId = sceneActor.CharacterId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			Vector3 p2 = Vector3.one;
			if (configDataCharacterEffectInfo.IsBScale)
			{
				p2 = new Vector3(configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale);
			}
			p1.EfxPath = configDataCharacterEffectInfo.ResPath;
			string p3 = _0024Lpb(p1);
			GameObject gameObject = _0024lpb(p3) as GameObject;
			if (gameObject == null)
			{
				Debug.LogErrorFormat("[ParticleManager] particlePrefab == null actorName = {0}, efxId = {1}", sceneActor.BattleActorInfo.Name, p1.EfxId);
				return null;
			}
			Transform transform2 = _0024gpb(gameObject.transform, configDataCharacterEffectInfo, transform, p1.Offset, p2, p1.AutoRelease);
			if (transform2 != null && p1.AddActorContainer)
			{
				ParticleActor component = transform2.GetComponent<ParticleActor>();
				if (component != null)
				{
					sceneActor.AddSocketParticle(configDataCharacterEffectInfo.CharacterSocketType, transform2);
					component._0024apb(sceneActor);
				}
			}
			return transform2;
		}
		if (sceneActor == null)
		{
			Debug.LogError($"[ParticleManager] pActor == null ActorId：{p1.ActorId}");
		}
		if (configDataCharacterEffectInfo == null)
		{
			Debug.LogError($"[ParticleManager] efxInfo == null EfxId：{p1.EfxId} ");
		}
		return null;
	}

	public Transform _0024Epb(EfxOptions p1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1.ActorId);
		if (sceneActor != null)
		{
			CharacterBoneBinder boneBinder = sceneActor.BoneBinder;
			if (boneBinder == null)
			{
				return null;
			}
			Transform transform = null;
			transform = ((p1.SocketType != CharacterSocketType.CharacterSocketType_HudRoot) ? boneBinder._0024rUb(p1.SocketType) : sceneActor.HudRoot);
			string text = _0024Lpb(p1);
			if (transform == null)
			{
				Debug.LogErrorFormat("[ParticleManager] attachObj == null actorName = {0}, efxPath = {1}", sceneActor.BattleActorInfo.Name, text);
				return null;
			}
			int characterId = sceneActor.CharacterId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			Vector3 p2 = Vector3.one;
			if (p1.IsBScale)
			{
				p2 = new Vector3(configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale);
			}
			GameObject gameObject = _0024lpb(text) as GameObject;
			if (gameObject == null)
			{
				Debug.LogErrorFormat("[ParticleManager] particlePrefab == null actorName = {0}, efxPath = {1}", sceneActor.BattleActorInfo.Name, text);
				return null;
			}
			Transform transform2 = _0024Gpb(gameObject.transform, p1.IsFollow, p1.IsLockRotation, transform, p1.Offset, p2);
			if (transform2 != null && p1.AddActorContainer)
			{
				ParticleActor component = transform2.GetComponent<ParticleActor>();
				if (component != null)
				{
					sceneActor.AddSocketParticle(p1.SocketType, transform2);
					component._0024apb(sceneActor);
				}
			}
			return transform2;
		}
		if (sceneActor == null)
		{
			Debug.LogError($"[ParticleManager] pActor == null ActorId：{p1.ActorId}");
		}
		return null;
	}

	public Transform _0024fpb(int p1, GameObject p2, Vector3 p3, bool p4 = false)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1);
		if (p2 != null && configDataCharacterEffectInfo != null)
		{
			GameObject gameObject = _0024lpb(configDataCharacterEffectInfo.ResPath) as GameObject;
			if (gameObject == null)
			{
				Debug.LogError("[ParticleManager] particlePrefab == null ");
				return null;
			}
			return _0024gpb(gameObject.transform, configDataCharacterEffectInfo, p2.transform, p3, Vector3.one, p4);
		}
		Debug.LogError("[ParticleManager] pActor != null && efxInfo != null!");
		return null;
	}

	public Transform _0024Fpb(Transform p1, int p2, int p3, Vector3 p4, bool p5 = false, bool p6 = false)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p3);
		if (sceneActor != null && configDataCharacterEffectInfo != null)
		{
			Transform p7 = sceneActor.GetComponent<CharacterBoneBinder>()._0024rUb(configDataCharacterEffectInfo.CharacterSocketType);
			int characterId = sceneActor.CharacterId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			Vector3 p8 = Vector3.one;
			if (configDataCharacterEffectInfo.IsBScale)
			{
				p8 = new Vector3(configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale, configDataCharacterShowInfo.EfxScale);
			}
			Transform transform = _0024gpb(p1, configDataCharacterEffectInfo, p7, p4, p8, p6);
			if ((transform != null) & p5)
			{
				ParticleActor component = transform.GetComponent<ParticleActor>();
				if (component != null)
				{
					sceneActor.AddSocketParticle(configDataCharacterEffectInfo.CharacterSocketType, transform);
					component._0024apb(sceneActor);
				}
			}
			return transform;
		}
		Debug.LogError("[ParticleManager] pActor != null && efxInfo != null!");
		return null;
	}

	public Transform _0024gpb(Transform p1, ConfigDataCharacterEffectInfo p2, Transform p3, Vector3 p4, Vector3 p5, bool p6 = false)
	{
		if (p2 != null)
		{
			return _0024Gpb(p1, p2.IsFollow, p2.IsLockRotation, p3, p4, p5, p6);
		}
		Debug.LogError("[ParticleManager] pInfo || attachObj is null!");
		return null;
	}

	public Transform _0024Gpb(Transform p1, bool p2, bool p3, Transform p4, Vector3 p5, Vector3 p6, bool p7 = false)
	{
		if (p4 != null && p1 != null)
		{
			Transform transform = ((!p2) ? _0024Kpb(p1, p4.position + p5, p4.rotation, p6, null, p6: true, p7) : _0024Kpb(p1, p5, Quaternion.identity, p6, p4, p6: false, p7));
			if (p3)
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

	public Transform _0024hpb(Transform p1, Vector3 p2, Transform p3 = null, bool p4 = false)
	{
		if (p3 == null)
		{
			return _0024Kpb(p1, p2, Quaternion.identity, Vector3.one, null, p6: true, p4);
		}
		return _0024Kpb(p1, p2, Quaternion.identity, Vector3.one, p3, p6: false, p4);
	}

	public Transform _0024Hpb(EfxOptions p1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1.EfxId);
		if (configDataCharacterEffectInfo != null)
		{
			p1.EfxId = 0;
			p1.EfxPath = configDataCharacterEffectInfo.ResPath;
			return _0024ipb(p1);
		}
		return null;
	}

	public Transform _0024ipb(EfxOptions p1)
	{
		string p2 = _0024Lpb(p1);
		GameObject gameObject = _0024lpb(p2) as GameObject;
		if (gameObject != null)
		{
			Transform transform = null;
			transform = ((!(p1.Parent == null)) ? _0024Kpb(gameObject.transform, p1.Offset, Quaternion.identity, Vector3.one, p1.Parent, p6: false, p1.AutoRelease) : _0024Kpb(gameObject.transform, p1.Offset, Quaternion.identity, Vector3.one, null, p6: true, p1.AutoRelease));
			if (p1.IsLockRotation)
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

	public void _0024Ipb(Transform p1)
	{
		if (p1 == null)
		{
			return;
		}
		ParticleActor component = p1.GetComponent<ParticleActor>();
		if (component != null)
		{
			LockRotation component2 = p1.GetComponent<LockRotation>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			if (component.actor != null)
			{
				component.actor.RemoveSocketParticle(p1);
			}
			component._0024dpb();
		}
		else
		{
			EZ_PoolManager.Despawn(p1);
		}
	}

	public bool _0024jpb(int p1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1);
		if (configDataCharacterEffectInfo != null)
		{
			return _0024Jpb(configDataCharacterEffectInfo.ResPath);
		}
		return false;
	}

	public bool _0024Jpb(string p1)
	{
		GameObject gameObject = _0024lpb(p1) as GameObject;
		if (gameObject != null)
		{
			return gameObject.transform.CheckParticleLoop();
		}
		return false;
	}

	public float _0024kpb(int p1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p1);
		if (configDataCharacterEffectInfo != null)
		{
			GameObject gameObject = _0024lpb(configDataCharacterEffectInfo.ResPath) as GameObject;
			if (gameObject != null)
			{
				return gameObject.transform.GetParticleDuration();
			}
		}
		return 0f;
	}

	private Transform _0024Kpb(Transform p1, Vector3 p2, Quaternion p3, Vector3 p4, Transform p5 = null, bool p6 = true, bool p7 = false)
	{
		if (p1 == null)
		{
			Debug.LogError("[ParticleManager] Can't Create particle null !");
			return null;
		}
		Vector3 p8 = p2;
		if (p5 != null)
		{
			p8 = p5.transform.position + p2;
		}
		Transform transform = EZ_PoolManager.Spawn(p1, p8, p3);
		if (transform == null)
		{
			Debug.LogError("[ParticleManager] Can't Create particle: " + p1.name);
			return null;
		}
		if (p5 != null)
		{
			transform.SetParent(p5, worldPositionStays: false);
		}
		if (!p6)
		{
			transform.localPosition = p2;
			transform.localRotation = p3;
		}
		ParticleActor particleActor = transform.GetComponent<ParticleActor>();
		if (particleActor == null)
		{
			particleActor = transform.gameObject.AddComponent<ParticleActor>();
		}
		particleActor._0024bpb(p4);
		if (p7)
		{
			transform.gameObject.GetOrAddComponent<ParticleAutoRelease>();
		}
		return transform;
	}

	private Object _0024lpb(string p1)
	{
		if (Singleton<BattleSceneManager>.Instance != null)
		{
			Object resource = Singleton<LoaderManager>.Instance.GetResource<Object>(p1);
			if (resource != null)
			{
				return resource;
			}
		}
		Debug.LogError("[ResourceManager]: Load Particle at runtime(Maybe at cache.): " + p1);
		return ResourceManager.Instance.LoadAssetSync<GameObject>(p1);
	}

	private string _0024Lpb(EfxOptions p1)
	{
		string efxPath = p1.EfxPath;
		if (p1.OwnerActorId <= 0)
		{
			return efxPath;
		}
		return CommonUtility.GetBattleEffectSkinPath(BattleSceneActorManager.Instance.GetSceneActor(p1.OwnerActorId), efxPath);
	}
}
