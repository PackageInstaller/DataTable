using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Cinemachine;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.World.Tools;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.SceneManagement;
using UnityEngine.Sprites;
using UnityEngine.Timeline;
using UnityEngine.U2D;
using XLua;
using YooAsset;

namespace Lens.Framework.Utility;

public class LuaUtility
{
	public struct AsyncOperationHandleGameObject
	{
		public AssetOperation handle;

		public GameObject gameObject;
	}

	public struct AsyncOperationHandleGameObjectInstance
	{
		public InstantiateHandle handle;

		public GameObject gameObject;

		public bool IsValid()
		{
			return handle?.IsValid ?? false;
		}
	}

	public struct AsyncOperationHandleTextAsset
	{
		public AssetOperation handle;

		public byte[] bytes;

		public string text;
	}

	public struct AsyncOperationHandleSceneInstance
	{
		public SceneHandle handle;
	}

	public struct AsyncOperationHandleMat
	{
		public AssetOperation handle;
	}

	public struct AsyncOperationHandleNavMeshData
	{
		public AssetOperation handle;
	}

	public struct AsyncOperationHandleAnimationClipData
	{
		public AssetOperation handle;

		public AnimationClip clip;
	}

	public struct AsyncOperationHandleAnimatorController
	{
		public AssetOperation handle;
	}

	public struct AsyncOperationHandleAnimatorConfig
	{
		public AssetOperation handle;

		public AnimatorConfig config;
	}

	public struct AsyncOperationHandleAniNameConfig
	{
		public AssetOperation handle;

		public AniNameConfig config;
	}

	public struct AsyncOperationHandleTimelineAsset
	{
		public AssetOperation handle;

		public TimelineAsset config;
	}

	public struct AsyncOperationHandleAniClipTemplate
	{
		public AssetOperation handle;

		public AniClipTemplate config;
	}

	public class AsyncOperationHandlePlayableController
	{
		public int animCtrlId = -1;

		public AssetOperation handle;

		public AnimatorController config;
	}

	public struct AsyncOperationHandleBattleConfig
	{
		public AssetOperation handle;

		public BattleConfig config;
	}

	public struct AsyncOperationHandleCinemachineBlenderSettings
	{
		public AssetOperation handle;

		public CinemachineBlenderSettings config;
	}

	public static bool ExistsAsset(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return AzurAssets.CheckLocationValid(key);
	}

	public static AsyncOperationHandleGameObject LoadGameObjectAsync(string key, Action<GameObject> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<GameObject>(key, EAssetOperationModule.Lua, (AssetOperation obj) =>
		{
			if (obj.Success)
			{
				callback?.Invoke(obj.GetAsset<GameObject>());
			}
			else
			{
				callback?.Invoke(null);
			}
		});
		return new AsyncOperationHandleGameObject
		{
			handle = handle
		};
	}

	public static AsyncOperationHandleGameObject LoadGameObjectSync(string key)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<GameObject>(key, EAssetOperationModule.UI);
		return new AsyncOperationHandleGameObject
		{
			handle = handle,
			gameObject = handle.GetAsset<GameObject>()
		};
	}

	public static AsyncOperationHandleGameObjectInstance InstantiateAsync(string key, Action<GameObject> callback, Transform parent = null, LoadPriority priority = LoadPriority.Extra)
	{
		InstantiateHandle instantiateHandle = AzurAssets.InstantiateAsync(key, parent, priority);
		instantiateHandle.Completed += (InstantiateHandle handler1) =>
		{
			if (handler1.Status == EOperationStatus.Succeed)
			{
				callback?.Invoke(handler1?.Result);
			}
			else
			{
				callback?.Invoke(null);
			}
		};
		return new AsyncOperationHandleGameObjectInstance
		{
			handle = instantiateHandle
		};
	}

	public static AsyncOperationHandleTextAsset LoadBytes(string key, Action<byte[]> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.Lua);
		byte[] obj = handle.GetAsset<TextAsset>()?.bytes;
		callback?.Invoke(obj);
		return new AsyncOperationHandleTextAsset
		{
			handle = handle
		};
	}

	public static AsyncOperationHandleTextAsset LoadText(string key, Action<string> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.Lua);
		callback?.Invoke(handle.GetAsset<TextAsset>().text);
		return new AsyncOperationHandleTextAsset
		{
			handle = handle
		};
	}

	public static AsyncOperationHandleTextAsset LoadTextSync(string key)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.Lua);
		return new AsyncOperationHandleTextAsset
		{
			handle = handle,
			bytes = handle.GetAsset<TextAsset>()?.bytes,
			text = handle.GetAsset<TextAsset>()?.text
		};
	}

	public static string LoadRawTextSync(string location)
	{
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(location);
		string result = string.Empty;
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			result = rawFileHandle.GetRawFileText();
		}
		rawFileHandle?.Release();
		return result;
	}

	public static AsyncOperationHandleTextAsset LoadBytesSync(string key)
	{
		return LoadTextSync(key);
	}

	public static void DestroyObject(AsyncOperationHandleGameObject obj)
	{
		obj.handle.Dispose();
	}

	public static void DestroyObject(AsyncOperationHandleGameObjectInstance obj)
	{
		obj.handle?.Release();
	}

	public static void DestroyTextAsset(AsyncOperationHandleTextAsset obj)
	{
		obj.handle.Dispose();
	}

	public static AsyncOperationHandleSceneInstance LoadSceneAsyncAdditive(string key, Action<Scene> callback)
	{
		SceneHandle sceneHandle = AzurAssets.LoadSceneAsync(key, LoadSceneMode.Additive);
		sceneHandle.Completed += (SceneHandle handle) =>
		{
			if (handle.Status == EOperationStatus.Succeed)
			{
				callback?.Invoke(handle.SceneObject);
			}
			else
			{
				callback?.Invoke(default);
			}
		};
		return new AsyncOperationHandleSceneInstance
		{
			handle = sceneHandle
		};
	}

	public static void UnloadSceneAsync(AsyncOperationHandleSceneInstance scene, Action<bool> callback)
	{
		scene.handle.UnloadAsync().Completed += (AsyncOperationBase handle) =>
		{
			callback?.Invoke(handle.Status == EOperationStatus.Succeed);
		};
	}

	public static void ErrorTrack(string log)
	{
		Debug.LogError(log);
	}

	public static void ExcuteGC()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public static void SafeGetTableData<T>(LuaTable tab, string key, ref T value)
	{
		if (tab.ContainsKey(key))
		{
			value = tab.Get<T>(key);
		}
	}

	public static AsyncOperationHandleMat LoadMaterialAsync(string path, Action<Material> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<Material>(path, EAssetOperationModule.UI, (AssetOperation obj) =>
		{
			if (obj.Success)
			{
				callback?.Invoke(obj.GetAsset<Material>());
			}
			else
			{
				callback?.Invoke(null);
			}
		});
		return new AsyncOperationHandleMat
		{
			handle = handle
		};
	}

	public static AsyncOperationHandleNavMeshData LoadNavMeshData(string key, Action<NavMeshData> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<NavMeshData>(key, EAssetOperationModule.Lua, (AssetOperation assetOperation) =>
		{
			if (assetOperation.Success)
			{
				callback?.Invoke(assetOperation.GetAsset<NavMeshData>());
			}
			else
			{
				callback?.Invoke(null);
			}
		});
		return new AsyncOperationHandleNavMeshData
		{
			handle = handle
		};
	}

	public static void DestroyNavmeshData(AsyncOperationHandleNavMeshData navMeshData, Action<bool> callback)
	{
		navMeshData.handle.Dispose();
	}

	public static AsyncOperationHandleAnimatorController LoadAnimatorController(string key, Action<UnityEngine.RuntimeAnimatorController> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<UnityEngine.RuntimeAnimatorController>(key, EAssetOperationModule.Lua, (AssetOperation assetOperation) =>
		{
			if (assetOperation.Success)
			{
				callback?.Invoke(assetOperation.GetAsset<UnityEngine.RuntimeAnimatorController>());
			}
			else
			{
				callback?.Invoke(null);
			}
		});
		return new AsyncOperationHandleAnimatorController
		{
			handle = handle
		};
	}

	public static void DestroyAnimatorController(AsyncOperationHandleAnimatorController data, Action<bool> callback)
	{
		data.handle.Dispose();
	}

	public static AsyncOperationHandleAnimatorConfig LoadAnimatorConfig(string key, Action<AnimatorConfig> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<AnimatorConfig>(key, EAssetOperationModule.Lua, (AssetOperation assetOperation) =>
		{
			if (assetOperation.Success)
			{
				callback?.Invoke(assetOperation.GetAsset<AnimatorConfig>());
			}
			else
			{
				callback?.Invoke(null);
			}
		});
		return new AsyncOperationHandleAnimatorConfig
		{
			handle = handle
		};
	}

	public static AsyncOperationHandleAniNameConfig LoadAniNameConfig(string key, Action<AniNameConfig> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<AniNameConfig>(key, EAssetOperationModule.Lua, (AssetOperation assetOperation) =>
		{
			if (assetOperation.Success)
			{
				callback?.Invoke(assetOperation.GetAsset<AniNameConfig>());
			}
			else
			{
				callback?.Invoke(null);
			}
		});
		return new AsyncOperationHandleAniNameConfig
		{
			handle = handle
		};
	}

	public static AsyncOperationHandleTimelineAsset LoadTimelineAsset(string key, Action<TimelineAsset> callback, LoadPriority priority = LoadPriority.Low)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetAsync<TimelineAsset>(key, EAssetOperationModule.Lua, (AssetOperation assetOperation) =>
		{
			if (assetOperation.Success)
			{
				TimelineAsset asset = assetOperation.GetAsset<TimelineAsset>();
				TimelineAsset timelineAsset = AssetManager.Instance.Instantiate("LuaUtility", asset);
				timelineAsset.name = asset.name;
				callback?.Invoke(timelineAsset);
			}
			else
			{
				callback?.Invoke(null);
			}
		}, priority);
		return new AsyncOperationHandleTimelineAsset
		{
			handle = handle
		};
	}

	public static void DestroyTimelineAsset(AsyncOperationHandleTimelineAsset data, Action<bool> callback = null, bool isForceDisposeImi = false)
	{
		if (isForceDisposeImi)
		{
			data.handle.Dispose(AssetManager.forceDisposeDelay);
		}
		else
		{
			data.handle.Dispose();
		}
	}

	public static void ReleaseTimelineAsset(TimelineAsset timelineAsset)
	{
		AssetManager.Instance.DestroyNewAsset(timelineAsset);
	}

	public static AsyncOperationHandleAniClipTemplate LoadAniClipTemplate(string key, Action<AniClipTemplate> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<AniClipTemplate>(key, EAssetOperationModule.Lua);
		if (handle.Success)
		{
			return new AsyncOperationHandleAniClipTemplate
			{
				handle = handle,
				config = handle.GetAsset<AniClipTemplate>()
			};
		}
		Debug.LogError("加载AniClipTemplate失败: " + key);
		return default;
	}

	public static AsyncOperationHandlePlayableController LoadPlayableController(string key, string[] loadStateNames)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<AnimatorController>(key, EAssetOperationModule.Lua);
		if (handle.Success)
		{
			AnimatorController asset = handle.GetAsset<AnimatorController>();
			int avatarAnimatorControllerId = AnimatorControllerManager.GetAvatarAnimatorControllerId();
			if (loadStateNames == null)
			{
				AnimatorControllerManager.AddAvatarAnimatorController(avatarAnimatorControllerId, asset, StateModeTypeMask.Hero3C | StateModeTypeMask.Kibo3CGround, 0, isUseLoadTaskPool: false);
			}
			else
			{
				AnimatorControllerManager.AddAvatarAnimatorController(avatarAnimatorControllerId, asset, loadStateNames, isUseLoadTaskPool: false);
			}
			return new AsyncOperationHandlePlayableController
			{
				handle = handle,
				config = asset,
				animCtrlId = avatarAnimatorControllerId
			};
		}
		Debug.LogError("加载PlayableAnimator失败: " + key);
		return new AsyncOperationHandlePlayableController();
	}

	public static AssetOperation LoadPlayableControllerAsync(string key, string[] loadStateNames, Action<AsyncOperationHandlePlayableController> callback, bool isHighPriority = false)
	{
		return AssetManager.Instance.LoadAssetAsync<AnimatorController>(key, EAssetOperationModule.Lua, (AssetOperation assetHandle) =>
		{
			if (assetHandle.Success)
			{
				AnimatorController asset = assetHandle.GetAsset<AnimatorController>();
				int avatarAnimatorControllerId = AnimatorControllerManager.GetAvatarAnimatorControllerId();
				if (loadStateNames == null)
				{
					AnimatorControllerManager.AddAvatarAnimatorController(avatarAnimatorControllerId, asset, StateModeTypeMask.Hero3C | StateModeTypeMask.Kibo3CGround, 0, isUseLoadTaskPool: false);
				}
				else
				{
					AnimatorControllerManager.AddAvatarAnimatorController(avatarAnimatorControllerId, asset, loadStateNames, isUseLoadTaskPool: false);
				}
				if (callback != null)
				{
					callback(new AsyncOperationHandlePlayableController
					{
						handle = assetHandle,
						config = asset,
						animCtrlId = avatarAnimatorControllerId
					});
				}
			}
			else
			{
				Debug.LogError("加载PlayableAnimator失败: " + key);
			}
		}, isHighPriority ? LoadPriority.High : LoadPriority.Low);
	}

	public static void ReleasePlayableController(AsyncOperationHandlePlayableController handle)
	{
		AnimatorControllerManager.RemoveAvatarAnimatorController(handle.animCtrlId);
		handle.handle.Dispose();
		handle.handle = default;
		handle.config = null;
	}

	public static void RecipeAnimatorOverrideControllerClip(AnimatorOverrideController controller, AnimationClip oldClip, AnimationClip newClip)
	{
		controller.set_Item(oldClip, newClip);
	}

	public static AssetOperation LoadTexture(string key, Action<Texture> callback)
	{
		AssetOperation result = AssetManager.Instance.LoadAssetSync<Texture>(key, EAssetOperationModule.Lua);
		Texture asset = result.GetAsset<Texture>();
		callback?.Invoke(asset);
		return result;
	}

	public static AssetOperation LoadAtlasTextureAsync(string spritePath, Action<Texture, Vector4, Vector4> callback)
	{
		int num = spritePath.LastIndexOf("/");
		int num2 = spritePath.LastIndexOf("/", num - 1);
		string text = spritePath.Substring(num2 + 1, num - num2 - 1);
		string atlasName = "UI/Atlas/" + text + ".spriteatlas";
		return AssetManager.Instance.LoadAssetAsync<SpriteAtlas>(atlasName, EAssetOperationModule.UI, (AssetOperation op) =>
		{
			if (op.Success)
			{
				SpriteAtlas asset = op.GetAsset<SpriteAtlas>();
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(spritePath);
				Sprite sprite = asset.GetSprite(fileNameWithoutExtension);
				if (sprite == null)
				{
					MJLog.LogError("sprite load fail, spritePath = {0}", spritePath);
					callback(null, default, default);
				}
				else
				{
					Vector4 outerUV = DataUtility.GetOuterUV(sprite);
					Vector4 padding = DataUtility.GetPadding(sprite);
					Rect rect = sprite.rect;
					Rect textureRect = sprite.textureRect;
					Vector4 arg = new Vector4(padding.x, padding.y, 1f - (rect.width - textureRect.width) / rect.width, 1f - (rect.height - textureRect.height) / rect.height);
					Vector4 arg2 = new Vector4(outerUV.z - outerUV.x, outerUV.w - outerUV.y, outerUV.x, outerUV.y);
					callback(sprite.texture, arg2, arg);
				}
			}
			else
			{
				MJLog.LogError("load atlas {0} failed : {1}", atlasName, op.Success);
			}
		});
	}

	public static void DestroyAnimatorConfig(AsyncOperationHandleAnimatorConfig AnimationConfig, Action<bool> callback)
	{
		AnimationConfig.handle.Dispose();
	}

	public static AsyncOperationHandleAnimatorConfig LoadAnimatorConfig(string key)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<AnimatorConfig>(key, EAssetOperationModule.Lua);
		return new AsyncOperationHandleAnimatorConfig
		{
			handle = handle,
			config = handle.GetAsset<AnimatorConfig>()
		};
	}

	public static void DestroyAnimatorConfig(AsyncOperationHandleAnimatorConfig data)
	{
		data.handle.Dispose();
	}

	public static AsyncOperationHandleBattleConfig LoadBattleConfig(string key)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<BattleConfig>(key, EAssetOperationModule.Lua);
		return new AsyncOperationHandleBattleConfig
		{
			handle = handle,
			config = handle.GetAsset<BattleConfig>()
		};
	}

	public static AsyncOperationHandleCinemachineBlenderSettings LoadBattleCinemachineBlenderSettingsConfig(string key)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<CinemachineBlenderSettings>(key, EAssetOperationModule.Lua);
		return new AsyncOperationHandleCinemachineBlenderSettings
		{
			handle = handle,
			config = handle.GetAsset<CinemachineBlenderSettings>()
		};
	}

	public static void DestroyBattleConfig(AsyncOperationHandleAnimatorConfig data)
	{
		data.handle.Dispose();
	}

	public static void DestroyBattleCinemachineBlenderSettingsConfig(AsyncOperationHandleCinemachineBlenderSettings data)
	{
		data.handle.Dispose();
	}

	public static Color ParseHtmlStringColor(string colorValue)
	{
		ColorUtility.TryParseHtmlString(colorValue, out var color);
		return color;
	}

	public static AsyncOperationHandleAnimationClipData LoadAnimationClip(string key, Action<AnimationClip> callback)
	{
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<AnimationClip>(key, EAssetOperationModule.Lua);
		if (handle.Success)
		{
			callback?.Invoke(handle.GetAsset<AnimationClip>());
		}
		else
		{
			callback?.Invoke(null);
		}
		return new AsyncOperationHandleAnimationClipData
		{
			handle = handle,
			clip = handle.GetAsset<AnimationClip>()
		};
	}

	public static void DestroyAnimationClip(AsyncOperationHandleAnimationClipData data)
	{
		data.handle.Dispose();
	}

	public static void DestroyAniClipTemplate(AsyncOperationHandleAniClipTemplate data)
	{
		data.handle.Dispose();
	}

	public static byte[] LoadText(string key)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.Lua);
		byte[] array = null;
		if (!assetOperation.IsValid)
		{
			Debug.LogError("load lua failed:" + key);
		}
		else
		{
			byte[] bytes = assetOperation.GetAsset<TextAsset>().bytes;
			int num = bytes.Length;
			array = new byte[num];
			Array.Copy(bytes, array, num);
		}
		assetOperation.Dispose();
		return array;
	}

	public static byte[] LoadBytes(string key)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.Lua);
		byte[] array = null;
		if (!assetOperation.IsValid)
		{
			Debug.LogError("load lua failed:" + key);
		}
		else
		{
			byte[] bytes = assetOperation.GetAsset<TextAsset>().bytes;
			int num = bytes.Length;
			array = new byte[num];
			Array.Copy(bytes, array, num);
		}
		assetOperation.Dispose();
		return array;
	}

	public static string LoadTexts(string key)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TextAsset>(key, EAssetOperationModule.Lua);
		string result = string.Empty;
		byte[] array = null;
		if (!assetOperation.IsValid)
		{
			Debug.LogError("load lua failed:" + key);
		}
		else
		{
			byte[] bytes = assetOperation.GetAsset<TextAsset>().bytes;
			int num = bytes.Length;
			array = new byte[num];
			Array.Copy(bytes, array, num);
			result = Encoding.UTF8.GetString(array);
		}
		assetOperation.Dispose();
		return result;
	}

	public static int StringLength(string text)
	{
		int num = 0;
		Regex regex = new Regex("[一-龥ࠀ-一가-\ud7ff]", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant);
		for (int i = 0; i < text.Length; i++)
		{
			if (regex.IsMatch(text.get_Chars(i).ToString()))
			{
				num++;
			}
			num++;
		}
		return num;
	}

	public static string StringSub(string text, int startIndex, int length)
	{
		Regex regex = new Regex("[一-龥ࠀ-一가-\ud7ff]", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant);
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		for (int i = 0; i < text.Length; i++)
		{
			if (i >= startIndex)
			{
				if (regex.IsMatch(text.get_Chars(i).ToString()))
				{
					num++;
				}
				num++;
				if (num > length)
				{
					break;
				}
				stringBuilder.Append(text.get_Chars(i));
			}
		}
		return stringBuilder.ToString();
	}

	public static Transform GetRootNode()
	{
		return UniversalRenderPipeline.rootNode;
	}

	public static void GetRootTransformPoint(float x1, float y1, float z1, out float x, out float y, out float z)
	{
		Vector3 vector = GetRootNode().TransformPoint(x1, y1, z1);
		x = vector.x;
		y = vector.y;
		z = vector.z;
	}

	public static void GetRootTransformPoint(Transform target, out float x, out float y, out float z)
	{
		Vector3 vector = GetRootNode().TransformPoint(target.position);
		x = vector.x;
		y = vector.y;
		z = vector.z;
	}

	public static void SetGrounderIKWeight(GameObject obj, float weight)
	{
		GrounderIK component = obj.GetComponent<GrounderIK>();
		if (component != null)
		{
			IK[] legs = component.legs;
			for (int i = 0; i < legs.Length; i++)
			{
				legs[i].enabled = false;
			}
			component.weight = weight;
		}
	}

	public static bool PointInBounds(Vector3 boundCenter, Vector3 boundSize, Vector3 pos)
	{
		return new Bounds(boundCenter, boundSize).Contains(pos);
	}

	public static int GetRangeMonsterSpecialTypeSet(float range, ref List<int> specialTypes)
	{
		specialTypes.Clear();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.entity == null)
		{
			return 0;
		}
		Vector3 position = controllingEntity.entity.data.GetPosition();
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		float num = range * range;
		HashSet<int> hashSet = AzurCollectionPool<HashSet<int>, int>.Get();
		for (int i = 0; i < allEntities.Count; i++)
		{
			if (allEntities.get_Item(i).entity is MonsterEntity monsterEntity && monsterEntity.data.SpecialTypeParam > EMonsterSpecialType.Normal && (position - monsterEntity.transform.position).sqrMagnitude <= num)
			{
				hashSet.Add((int)monsterEntity.data.SpecialTypeParam);
			}
		}
		specialTypes.AddRange(hashSet);
		AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
		return specialTypes.Count;
	}

	public static void SetDynamicBinds(PlayableDirector director, Animator petAnim, Animator uiAnim, GameObject petRoot, GameObject cameraRoot)
	{
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (output.streamName == "petAnimationTrack")
			{
				director.SetGenericBinding(output.sourceObject, petAnim);
			}
			else if (output.streamName == "petGetTrack")
			{
				director.SetGenericBinding(output.sourceObject, uiAnim);
			}
			else if (output.streamName == "petRootActivation")
			{
				director.SetGenericBinding(output.sourceObject, petRoot);
			}
			else if (output.streamName == "cameraActivation")
			{
				director.SetGenericBinding(output.sourceObject, cameraRoot);
			}
		}
	}

	public static AssetOperation LoadAtlasLoadAtlasTextureSync(string spritePath, Action<Texture> callback)
	{
		int num = spritePath.LastIndexOf("/");
		int num2 = spritePath.LastIndexOf("/", num - 1);
		string text = spritePath.Substring(num2 + 1, num - num2 - 1);
		string address = "UI/Atlas/" + text + ".spriteatlas";
		AssetOperation result = AssetManager.Instance.LoadAssetSync<SpriteAtlas>(address, EAssetOperationModule.Lua);
		Texture2D obj;
		if (result.Success)
		{
			SpriteAtlas asset = result.GetAsset<SpriteAtlas>();
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(spritePath);
			Sprite sprite = asset.GetSprite(fileNameWithoutExtension);
			if (sprite == null)
			{
				MJLog.LogError("sprite load fail, spritePath = {0}", spritePath);
				obj = null;
			}
			else
			{
				obj = sprite.texture;
			}
		}
		else
		{
			MJLog.LogError("load failed : {0}", result.IsValid);
			obj = null;
		}
		callback?.Invoke(obj);
		return result;
	}

	public static bool RayCast(Vector3 start, Vector3 direction, out RaycastHit hitInfo, float distance, string[] layerNames, bool ignoreTrigger)
	{
		int mask = LayerMask.GetMask(layerNames);
		return Physics.Raycast(start, direction, out hitInfo, distance, mask, ignoreTrigger ? QueryTriggerInteraction.Ignore : QueryTriggerInteraction.UseGlobal);
	}

	public static void EnableEntityGrounderIK(EntityHandle entityHandle, bool isOn)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity != null)
		{
			HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
			heroSetIKWeightTransmitArgs.weight = (isOn ? 1f : 0f);
			entity.Transmit(ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
			heroSetIKWeightTransmitArgs.Free();
		}
	}

	public static bool CheckIsInSwitchHero()
	{
		EntityHandle entityHandle = AzurWorld.playerMgr.myPlayerData?.playerEntity;
		if (entityHandle?.GetEntity<PlayerEntity>() != null)
		{
			return entityHandle.GetEntity<PlayerEntity>().CheckIsInSwitchHero();
		}
		return false;
	}
}
