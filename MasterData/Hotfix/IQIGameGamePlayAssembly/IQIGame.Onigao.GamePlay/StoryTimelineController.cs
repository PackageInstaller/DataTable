using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Extension.Transfer;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class StoryTimelineController : TController
{
	public class EntityInfo : IReusableClass
	{
		public TViewEntity entity;

		public Vector3 pos;

		public Quaternion rot;

		private List<Renderer> _enableRenderers;

		public uint MaxStore => 5u;

		public static EntityInfo Create(TViewEntity entity)
		{
			EntityInfo entityInfo = ClassPool<EntityInfo>.Get();
			entityInfo.entity = entity;
			entityInfo.pos = entity.transform.position;
			entityInfo.rot = entity.transform.rotation;
			entity.onDisposeEvent += entityInfo.OnEntityDisposed;
			return entityInfo;
		}

		private void OnEntityDisposed(TEntity disposedEntity)
		{
			if (entity == disposedEntity)
			{
				disposedEntity.onDisposeEvent -= OnEntityDisposed;
				entity = null;
				Show();
			}
		}

		public void Show()
		{
			if (_enableRenderers != null)
			{
				for (int i = 0; i < _enableRenderers.Count; i++)
				{
					if (_enableRenderers.get_Item(i) != null)
					{
						_enableRenderers.get_Item(i).enabled = true;
					}
				}
				ListPool<Renderer>.Put(_enableRenderers);
				_enableRenderers = null;
			}
			if (entity is MainCityPlayerAvatarEntity mainCityPlayerAvatarEntity)
			{
				mainCityPlayerAvatarEntity.SetVisible(value: true);
			}
			else if (entity is LevelCharacterEntity levelCharacterEntity)
			{
				levelCharacterEntity.SetVisible(value: true);
			}
		}

		public void Hide()
		{
			if (_enableRenderers == null)
			{
				_enableRenderers = ListPool<Renderer>.Get();
			}
			CharacterToneShading component = entity.transform.gameObject.GetComponent<CharacterToneShading>();
			Renderer[] array = ((component != null && component.meshRenderers != null) ? component.meshRenderers : entity.transform.gameObject.GetComponentsInChildren<Renderer>(includeInactive: true));
			foreach (Renderer renderer in array)
			{
				if (renderer.enabled)
				{
					renderer.enabled = false;
					_enableRenderers.Add(renderer);
				}
			}
			if (entity is MainCityPlayerAvatarEntity mainCityPlayerAvatarEntity)
			{
				mainCityPlayerAvatarEntity.SetVisible(value: false);
			}
			else if (entity is LevelCharacterEntity levelCharacterEntity)
			{
				levelCharacterEntity.SetVisible(value: false);
			}
		}

		public void OnReset()
		{
			if (entity != null)
			{
				entity.onDisposeEvent -= OnEntityDisposed;
			}
			if (entity != null && entity.transform != null)
			{
				entity.transform.position = pos;
				entity.transform.rotation = rot;
			}
			Show();
			entity = null;
			pos = Vector3.zero;
			rot = default;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetNpcGameObject_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public StoryTimelineController _003C_003E4__this;

		public int npcId;

		private StoryNpc _003CrNpc_003E5__2;

		private CfgStoryNpc _003CrNpcConfig_003E5__3;

		private string _003CrPrefabAssetPath_003E5__4;

		private StoryNpcEntity _003CrEntity_003E5__5;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			StoryTimelineController storyTimelineController = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0140;
				}
				if (!storyTimelineController.npcMap.TryGetValue(npcId, out _003CrNpc_003E5__2))
				{
					_003CrNpcConfig_003E5__3 = TableCenter.storyNpc.Get(npcId);
					if (_003CrNpcConfig_003E5__3.EntityType == 1)
					{
						_003CrPrefabAssetPath_003E5__4 = PathConstant.GetCharacterStoryPrefabPath(_003CrNpcConfig_003E5__3.EntityAsset);
					}
					else
					{
						_003CrPrefabAssetPath_003E5__4 = PathConstant.GetEntityStoryPrefabPath(_003CrNpcConfig_003E5__3.EntityAsset);
					}
					_003CrNpc_003E5__2 = ClassPool<StoryNpc>.Get();
					storyTimelineController.npcMap.set_Item(npcId, _003CrNpc_003E5__2);
					_003CrEntity_003E5__5 = ManagerCenter.Entity.Get(_003CrPrefabAssetPath_003E5__4, 12) as StoryNpcEntity;
					_003CrNpc_003E5__2.entity = _003CrEntity_003E5__5;
					awaiter = _003CrEntity_003E5__5.Load().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0140;
				}
				result = _003CrNpc_003E5__2.gameObject;
				goto end_IL_000e;
				IL_0140:
				EntityLoadState result2 = awaiter.GetResult();
				if (storyTimelineController._isDisposed)
				{
					result = null;
				}
				else if (result2 == EntityLoadState.Error)
				{
					result = null;
				}
				else if (_003CrNpc_003E5__2.entity == null || _003CrNpc_003E5__2.entity != _003CrEntity_003E5__5)
				{
					result = null;
				}
				else
				{
					_003CrNpc_003E5__2.gameObject = _003CrEntity_003E5__5.gameObject;
					_003CrNpc_003E5__2.transform = _003CrEntity_003E5__5.transform;
					if ((bool)_003CrNpc_003E5__2.transform)
					{
						_003CrEntity_003E5__5.transform.SetParent(storyTimelineController.context.playable.transform);
						_003CrEntity_003E5__5.transform.position = Vector3.zero;
						Transform transform = _003CrNpc_003E5__2.transform.Find("model");
						if ((bool)transform)
						{
							_003CrNpc_003E5__2.animator = transform.GetComponent<Animator>();
						}
						_003CrEntity_003E5__5 = null;
						GameObject gameObject = _003CrNpc_003E5__2.gameObject;
						storyTimelineController.entityNameMap.set_Item(gameObject, _003CrNpcConfig_003E5__3.Name);
						storyTimelineController._driverNpcMap.set_Item(gameObject, npcId);
						result = gameObject;
					}
					else
					{
						LogGame.LogError("剧情加载NPC失败，路径：" + _003CrPrefabAssetPath_003E5__4 + ", storyName = " + storyTimelineController.context.storyName);
						result = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrNpc_003E5__2 = null;
				_003CrNpcConfig_003E5__3 = null;
				_003CrPrefabAssetPath_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrNpc_003E5__2 = null;
			_003CrNpcConfig_003E5__3 = null;
			_003CrPrefabAssetPath_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTimelineAsset_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TimelineAssetInfo> _003C_003Et__builder;

		public string path;

		public StoryTimelineController _003C_003E4__this;

		private UniTask<TimelineAssetInfo>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			StoryTimelineController storyTimelineController = _003C_003E4__this;
			TimelineAssetInfo result2;
			try
			{
				UniTask<TimelineAssetInfo>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = ManagerCenter.Timeline.Get(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TimelineAssetInfo result = awaiter.GetResult();
				if (storyTimelineController._isDisposed)
				{
					if (result != null)
					{
						ManagerCenter.Timeline.HideAsset(result);
					}
					result2 = null;
				}
				else
				{
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public readonly Dictionary<int, StoryNpc> npcMap = new Dictionary<int, StoryNpc>();

	private Dictionary<int, EntityInfo> _entities = new Dictionary<int, EntityInfo>();

	public Dictionary<GameObject, string> entityNameMap = new Dictionary<GameObject, string>();

	private Dictionary<GameObject, int> _driverNpcMap = new Dictionary<GameObject, int>();

	private Dictionary<GameObject, int> _driverEntityMap = new Dictionary<GameObject, int>();

	private TimelineAssetInfo _curAsset;

	public bool isPlaying;

	public bool stopClickToNext;

	private bool _isDisposed;

	private StoryContext context => Singleton<StoryManager>.Instance.playController?.context;

	public async UniTask PlayTimeline()
	{
		isPlaying = true;
		try
		{
			if (_curAsset == null || !(_curAsset.asset != null))
			{
				return;
			}
			context.playable.playableAsset = _curAsset.asset;
			if ((bool)context.behavior)
			{
				context.behavior.AddTimelineAsset(_curAsset.asset);
			}
			await context.playable.PlayAsync(context.behavior);
			if (!_isDisposed)
			{
				if ((bool)context.behavior && _curAsset != null)
				{
					context.behavior.RemoveTimelineAsset(_curAsset.asset);
				}
				Stop();
			}
		}
		finally
		{
			isPlaying = false;
		}
	}

	public void Stop()
	{
		StoryContext storyContext = context;
		if (storyContext != null && storyContext.playable != null && storyContext.playable.playableAsset != null)
		{
			double time = storyContext.playable.playableAsset.duration - 9.999999747378752E-05;
			storyContext.playable.time = time;
			storyContext.playable.Stop();
			storyContext.playable.playableAsset = null;
		}
		if (_curAsset != null)
		{
			ManagerCenter.Timeline.HideAsset(_curAsset);
			_curAsset = null;
		}
	}

	public async UniTask PrepareTimelineAsset(string name, Action showLoading)
	{
		Stop();
		string rTimelinePath = PathConstant.GetStoryTimelinePath(name);
		entityNameMap.Clear();
		TimelineAssetInfo rAsset = await LoadTimelineAsset(rTimelinePath);
		if (_isDisposed)
		{
			return;
		}
		if (rAsset == null || rAsset.asset == null)
		{
			_curAsset = null;
			LogGame.LogError("加载Timeline" + rTimelinePath + "失败，跳过不播");
			return;
		}
		_curAsset = rAsset;
		List<TrackAsset> rAllTracks = new List<TrackAsset>(rAsset.asset.GetRootTracks());
		for (int i = 0; i < rAllTracks.Count; i++)
		{
			TrackAsset rRootTrack = rAllTracks.get_Item(i);
			if (rRootTrack == null)
			{
				continue;
			}
			IEnumerable<TrackAsset> rTracks;
			GameObject gameObject;
			EntityInfo rMainPlayerInfo;
			if (rRootTrack is GroupTrack groupTrack && !rRootTrack.muted)
			{
				rTracks = groupTrack.GetChildTracks();
				string name2 = groupTrack.name;
				gameObject = null;
				if (Singleton<GameplayAreaManager>.Instance.curSceneArea != null && name2.StartsWith("E_"))
				{
					int length = name2.Length;
					int num = 2;
					int length2 = length - num;
					if (!int.TryParse(name2.Substring(num, length2), out var result))
					{
						continue;
					}
					TViewEntity tViewEntity;
					if (_entities.TryGetValue(result, out var value) && value.entity != null)
					{
						tViewEntity = value.entity;
					}
					else
					{
						if (value != null)
						{
							_entities.Remove(result);
							ClassPool.Put(value);
						}
						tViewEntity = Singleton<GameplayAreaManager>.Instance.curSceneArea.GetEntityById(result);
						if (tViewEntity == null || tViewEntity.transform == null || tViewEntity.transform.isValueNull)
						{
							LogGame.LogError($"加载剧情Entity失败，未找到ID为{result}的Entity, storyName = {context.storyName}, timeline = {rTimelinePath}");
							continue;
						}
						_entities.set_Item(result, EntityInfo.Create(tViewEntity));
					}
					gameObject = tViewEntity.transform.gameObject;
					_driverEntityMap.set_Item(gameObject, result);
				}
				else
				{
					if (Singleton<GameplayAreaManager>.Instance.curSceneArea != null && name2.StartsWith("M_"))
					{
						if (!_entities.TryGetValue(0, out rMainPlayerInfo) || rMainPlayerInfo.entity == null)
						{
							if (rMainPlayerInfo != null)
							{
								_entities.Remove(0);
								ClassPool.Put(rMainPlayerInfo);
							}
							TViewEntity playerAvatarEntity = Singleton<GameplayAreaManager>.Instance.curSceneArea.GetPlayerAvatarEntity();
							if (playerAvatarEntity == null || playerAvatarEntity.transform == null || playerAvatarEntity.transform.isValueNull)
							{
								LogGame.LogError("加载剧情Entity失败，未找到主角的Entity, storyName = " + context.storyName + ", timeline = " + rTimelinePath);
								continue;
							}
							rMainPlayerInfo = EntityInfo.Create(playerAvatarEntity);
							_entities.set_Item(0, rMainPlayerInfo);
						}
						if (name2.Length > 2)
						{
							int length3 = name2.Length;
							int length2 = 2;
							int num = length3 - length2;
							if (int.TryParse(name2.Substring(length2, num), out var result2))
							{
								rMainPlayerInfo.Hide();
								result2 = Singleton<StoryManager>.Instance.CheckMale(result2);
								gameObject = await GetNpcGameObject(result2);
								if (_isDisposed)
								{
									break;
								}
								if (gameObject != null)
								{
									gameObject.transform.position = rMainPlayerInfo.pos;
									gameObject.transform.rotation = rMainPlayerInfo.rot;
								}
								goto IL_0493;
							}
						}
						gameObject = rMainPlayerInfo.entity.transform.gameObject;
						goto IL_0493;
					}
					if (int.TryParse(name2, out var result3))
					{
						if (result3 == -1)
						{
							result3 = 100101;
							HeroData heroData = GameDataCenter.PlayerData?.hero?.mainCharacterHero;
							if (heroData != null && heroData.skinCid != 0)
							{
								result3 = TableCenter.skin.Get(heroData.skinCid).StoryNpcId;
							}
							result3 = Singleton<StoryManager>.Instance.CheckMale(result3);
						}
						gameObject = await GetNpcGameObject(result3);
						if (_isDisposed)
						{
							break;
						}
					}
				}
				goto IL_057e;
			}
			if (rRootTrack is CriwareAudioTrack && context.playable.GetGenericBinding(rRootTrack) == null && (bool)ManagerCenter.Audio)
			{
				CriAudioSource audioSource = ManagerCenter.Audio.GetAudioSource(AudioSourceType.SfxSource);
				context.playable.SetGenericBinding(rRootTrack, audioSource.Source);
			}
			continue;
			IL_0493:
			rMainPlayerInfo = null;
			goto IL_057e;
			IL_057e:
			if (gameObject == null)
			{
				continue;
			}
			foreach (TrackAsset item in rTracks)
			{
				TimelineAssetInfoHandler timelineAssetInfoHandler;
				TimelineAssetInfoHandler timelineAssetInfoHandler2;
				if (!(item is AnimationTrack key))
				{
					if (!(item is UnitEffectTrack))
					{
						if (!(item is StoryTalkTrack))
						{
							if (!(item is StoryPosTrack) && !(item is StoryRotTrack) && !(item is StoryHideTrack) && !(item is DataTransferTrackBase))
							{
								if (item is CriwareAudioTrack && context.playable.GetGenericBinding(rRootTrack) == null)
								{
									CriAudioSource audioSource2 = ManagerCenter.Audio.GetAudioSource(AudioSourceType.SfxSource);
									context.playable.SetGenericBinding(rRootTrack, audioSource2.Source);
								}
							}
							else
							{
								context.playable.SetGenericBinding(item, gameObject);
							}
							continue;
						}
						context.playable.SetGenericBinding(item, gameObject);
						UnityEngine.Object referenceValue = context.playable.GetReferenceValue(1, out var idValid);
						if (idValid)
						{
							timelineAssetInfoHandler = referenceValue as TimelineAssetInfoHandler;
							if ((object)timelineAssetInfoHandler != null)
							{
								goto IL_0766;
							}
						}
						timelineAssetInfoHandler = ScriptableObject.CreateInstance<TimelineAssetInfoHandler>();
						context.playable.SetReferenceValue(1, timelineAssetInfoHandler);
						goto IL_0766;
					}
					EntityDriver component = gameObject.GetComponent<EntityDriver>();
					if (context.playable.GetGenericBinding(item) == null)
					{
						context.playable.SetGenericBinding(item, component);
					}
					UnityEngine.Object referenceValue2 = context.playable.GetReferenceValue(1, out var idValid2);
					if (idValid2)
					{
						timelineAssetInfoHandler2 = referenceValue2 as TimelineAssetInfoHandler;
						if ((object)timelineAssetInfoHandler2 != null)
						{
							goto IL_06f6;
						}
					}
					timelineAssetInfoHandler2 = ScriptableObject.CreateInstance<TimelineAssetInfoHandler>();
					context.playable.SetReferenceValue(1, timelineAssetInfoHandler2);
					goto IL_06f6;
				}
				Transform transform = gameObject.transform.Find("model");
				if (!transform)
				{
					LogGame.LogError("模型" + gameObject.name + "未找到model节点, storyName = " + context.storyName);
					continue;
				}
				Animator component2 = transform.GetComponent<Animator>();
				context.playable.SetGenericBinding(key, component2);
				continue;
				IL_0766:
				timelineAssetInfoHandler.assetInfo = rAsset;
				continue;
				IL_06f6:
				timelineAssetInfoHandler2.assetInfo = rAsset;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CGetNpcGameObject_003Ed__14))]
	private UniTask<GameObject> GetNpcGameObject(int npcId)
	{
		_003CGetNpcGameObject_003Ed__14 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.npcId = npcId;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTimelineAsset_003Ed__15))]
	private UniTask<TimelineAssetInfo> LoadTimelineAsset(string path)
	{
		_003CLoadTimelineAsset_003Ed__15 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<TimelineAssetInfo>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void RemoveNpc(int npcId)
	{
		if (npcMap.Remove(npcId, out var value))
		{
			ClassPool.Put(value);
		}
	}

	public void SetNpcIdleState(int npcId, string idleName)
	{
		if (npcMap.TryGetValue(npcId, out var value) && value?.animator != null)
		{
			value.animator.CrossFade(idleName, 0.5f);
		}
	}

	public bool TryGetEntityByDriver(GameObject gameObject, out EntityInfo entity)
	{
		if (_driverEntityMap.TryGetValue(gameObject, out var value) && _entities.TryGetValue(value, out entity) && entity.entity != null && entity.entity.transform?.gameObject == gameObject)
		{
			return true;
		}
		entity = null;
		return false;
	}

	public bool TryGetNpcByDriver(GameObject gameObject, out StoryNpc npc)
	{
		if (_driverNpcMap.TryGetValue(gameObject, out var value) && npcMap.TryGetValue(value, out npc))
		{
			return true;
		}
		npc = null;
		return false;
	}

	protected override void OnDispose()
	{
		_isDisposed = true;
		Stop();
		foreach (StoryNpc value in npcMap.Values)
		{
			ClassPool.Put(value);
		}
		foreach (KeyValuePair<int, EntityInfo> entity in _entities)
		{
			if (entity.Value != null)
			{
				ClassPool.Put(entity.Value);
			}
		}
		_entities.Clear();
		_driverNpcMap.Clear();
		_driverEntityMap.Clear();
		npcMap.Clear();
		entityNameMap.Clear();
		ManagerCenter.Timeline?.ClearAudioSheet();
	}
}
