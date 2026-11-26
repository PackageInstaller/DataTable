using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class KiboArenaLoadingScene : UISceneModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCaptureCharacter_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool isPlayer;

		public KiboArenaLoadingScene _003C_003E4__this;

		private GameObject _003CshowGo_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KiboArenaLoadingScene kiboArenaLoadingScene = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00bc;
				}
				_003CshowGo_003E5__2 = (isPlayer ? kiboArenaLoadingScene.charaGo_Player : kiboArenaLoadingScene.charaGo_Enemy);
				GameObject hideGo = (isPlayer ? kiboArenaLoadingScene.charaGo_Enemy : kiboArenaLoadingScene.charaGo_Player);
				RenderTexture renderTexture = (isPlayer ? kiboArenaLoadingScene.m_rtPlayer : kiboArenaLoadingScene.m_rtEnemy);
				Transform showRoot = (isPlayer ? kiboArenaLoadingScene.modelRoot_Player : kiboArenaLoadingScene.modelRoot_Enemy);
				if (!kiboArenaLoadingScene.m_isDestroyed && !kiboArenaLoadingScene.m_isCapturing && !(kiboArenaLoadingScene.m_captureCamera == null) && !(_003CshowGo_003E5__2 == null) && !(renderTexture == null))
				{
					kiboArenaLoadingScene.m_isCapturing = true;
					goto IL_00bc;
				}
				result = false;
				goto end_IL_000e;
				IL_00bc:
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = kiboArenaLoadingScene.CaptureOneSide(_003CshowGo_003E5__2, hideGo, renderTexture, showRoot).GetAwaiter();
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
					awaiter.GetResult();
					result = !kiboArenaLoadingScene.m_isDestroyed;
				}
				finally
				{
					if (num < 0)
					{
						if (kiboArenaLoadingScene.cameraRoot != null)
						{
							kiboArenaLoadingScene.SetCameraActive(isActive: false);
						}
						if (_003CshowGo_003E5__2 != null)
						{
							_003CshowGo_003E5__2.transform.localPosition = CHARA_HIDE_OFFSET;
						}
						kiboArenaLoadingScene.m_isCapturing = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CshowGo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CshowGo_003E5__2 = null;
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

	private int m_charactorId_Player = -1;

	private int m_unitId_Player;

	private Transform modelRoot_Player;

	private GameObject charaGo_Player;

	private LuaTable m_entity_Player;

	private LuaTable m_ikComp_Player;

	private Action<bool, bool> m_onModelLoadWaitOverCallback;

	private float m_playerAnchorHeight;

	private int m_charactorId_Enemy = -1;

	private int m_unitId_Enemy;

	private Transform modelRoot_Enemy;

	public GameObject charaGo_Enemy;

	private LuaTable m_entity_Enemy;

	private LuaTable m_ikComp_Enemy;

	private bool m_playerLoadEnd;

	private bool m_enemyLoadEnd;

	private bool m_playerLoading;

	private bool m_enemyLoading;

	private bool m_isCapturing;

	private int m_enemyPlayerId;

	private int maleConfigId;

	private int femaleConfigId;

	private float m_enemyAnchorHeight;

	private bool m_isDestroyed;

	private bool m_deferEnemyLoading;

	private bool m_isNpcEnemy;

	private static readonly Vector3 CHARA_HIDE_OFFSET = new Vector3(0f, -1000f, 0f);

	private const float WAIST_ANCHOR_LINE_Y = 1.2f;

	private const string WAIST_BONE_NAME = "Spine";

	private const string PAMI_CHEST_BONE_NAME = "Spine1";

	private const int PAMI_BODY_TYPE = 1;

	private const float PAMI_MODEL_SCALE = 0.9f;

	private const float MIN_ANCHOR_HEIGHT = 0.2f;

	private const float MAX_ANCHOR_HEIGHT = 1.6f;

	private const float WAIST_FALLBACK_RATIO = 0.55f;

	private const float REFERENCE_CHAR_HEIGHT = 1.7f;

	private Transform m_post;

	private Camera m_captureCamera;

	private Vector3 m_captureCamBasePos;

	private RenderTexture m_rtPlayer;

	private RenderTexture m_rtEnemy;

	private const int CAPTURE_WARMUP_FRAMES = 5;

	private static Mesh s_measureBakeMesh;

	public int CharactorId_Player => m_charactorId_Player;

	public int UnitId_Player => m_unitId_Player;

	public int CharactorId_Enemy => m_charactorId_Enemy;

	public int UnitId_Enemy => m_unitId_Enemy;

	public void SetPlayerData(int charactorId)
	{
		m_charactorId_Player = charactorId;
		if (m_charactorId_Player <= 0)
		{
			m_unitId_Player = -1;
			return;
		}
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(0uL, m_charactorId_Player));
		if (data == null)
		{
			MJLog.LogError("KiboArenaLoadingScene SetPlayerData: clothingTpl is null for charactorId {0}, skip model", m_charactorId_Player);
			m_unitId_Player = -1;
		}
		else
		{
			m_unitId_Player = data.unitId;
		}
	}

	public void SetEnemyData(int charactorId, int playerId, int clothingId, int enemySpawnerId)
	{
		m_charactorId_Enemy = charactorId;
		m_enemyPlayerId = playerId;
		m_isNpcEnemy = clothingId == 0 && enemySpawnerId != 0;
		if (m_charactorId_Enemy <= 0 && enemySpawnerId == 0)
		{
			m_unitId_Enemy = -1;
		}
		else if (clothingId != 0)
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
			if (data == null)
			{
				MJLog.LogError("KiboArenaLoadingScene SetEnemyData: clothingTpl is null for clothingId {0}, skip model", clothingId);
				m_unitId_Enemy = -1;
			}
			else
			{
				m_unitId_Enemy = data.unitId;
			}
		}
		else if (enemySpawnerId != 0)
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(enemySpawnerId);
			if (data2 == null)
			{
				MJLog.LogError("KiboArenaLoadingScene SetEnemyData: spawnerTpl is null for enemySpawnerId {0}, skip model", enemySpawnerId);
				m_unitId_Enemy = -1;
			}
			else
			{
				m_unitId_Enemy = data2.resourceId;
			}
		}
		else
		{
			MJLog.LogError("KiboArenaLoadingScene SetEnemyData: clothingId = 0 and enemySpawnerId = 0, skip model");
			m_unitId_Enemy = -1;
		}
	}

	public void SetNpcEnemyData(int charactorId)
	{
		m_charactorId_Enemy = charactorId;
		m_isNpcEnemy = true;
		if (m_charactorId_Enemy <= 0)
		{
			m_unitId_Enemy = -1;
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_charactorId_Enemy);
		if (data == null)
		{
			MJLog.LogError("KiboArenaLoadingScene SetNpcEnemyData: spawnerData is null for charactorId {0}, skip model", m_charactorId_Enemy);
			m_unitId_Enemy = -1;
		}
		else
		{
			m_unitId_Enemy = data.resourceId;
		}
	}

	public void SetOnModelLoadWaitOverCallback(Action<bool, bool> callback)
	{
		m_onModelLoadWaitOverCallback = callback;
	}

	public void SetDeferEnemyLoading()
	{
		m_deferEnemyLoading = true;
	}

	public void StartEnemyLoading()
	{
		if (!m_isDestroyed)
		{
			m_deferEnemyLoading = false;
			if (sceneRoot != null)
			{
				LoadCharactorEnemy().Forget();
			}
		}
	}

	public void SkipEnemyLoading()
	{
		m_deferEnemyLoading = false;
		LoadOverCallBack(isPlayer: false, result: false);
	}

	public override void Created()
	{
		if (!m_isDestroyed)
		{
			cameraRoot = sceneRoot.transform.FindInChildren("camera_capture", includeHidden: true);
			cameraRoot.ActiveTrans(isActive: false);
			m_captureCamera = cameraRoot.GetComponent<Camera>();
			m_captureCamBasePos = cameraRoot.localPosition;
			maleConfigId = GameUtil.GetDefaultHeroId(DataConst.SexType.male);
			femaleConfigId = GameUtil.GetDefaultHeroId(DataConst.SexType.female);
			m_post = sceneRoot.transform.FindInChildren("post", includeHidden: true);
			LoadCharactorPlayer().Forget();
			if (!m_deferEnemyLoading)
			{
				LoadCharactorEnemy().Forget();
			}
		}
	}

	private async UniTask LoadCharactorPlayer()
	{
		if (m_isDestroyed || m_playerLoading || m_playerLoadEnd)
		{
			return;
		}
		m_playerLoading = true;
		if (m_unitId_Player <= 0)
		{
			LoadOverCallBack(isPlayer: true, result: false);
			return;
		}
		bool isSelfRole = GameUtil.IsMainHero(m_charactorId_Player);
		AvatarData avatarData = null;
		if (isSelfRole)
		{
			avatarData = AzurWorld.avatarMgr.GetSelfData();
		}
		TDUnitTable.GetModelPath(m_unitId_Player, 1);
		string text;
		if (isSelfRole)
		{
			text = avatarData?.GetModelPath(m_charactorId_Player);
			if (string.IsNullOrEmpty(text))
			{
				text = GameUtil.GetMainHeroPath(m_charactorId_Player, avatarData);
			}
		}
		else
		{
			text = GameUtil.GetAvatarModelPathByUnitId(m_unitId_Player, 0);
		}
		modelRoot_Player = sceneRoot.transform.FindInChildren("ModelRootPlayer", includeHidden: true);
		await loader.LoadAsync(text, modelRoot_Player, (uint instanceId, GameObject go) =>
		{
			if (m_isDestroyed || go == null)
			{
				LoadOverCallBack(isPlayer: true, result: false);
			}
			else
			{
				charaGo_Player = go;
				BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), go) as BiologyAvatar;
				if (biologyAvatar != null)
				{
					biologyAvatar.isSync = true;
				}
				go.AddComponent<UISceneModelTool>().SetCharacterBounds();
				go.transform.localPosition = CHARA_HIDE_OFFSET;
				m_entity_Player = (isSelfRole ? UIManager.luaMiddleware.CreatePreviewMainHeroEntity(m_unitId_Player, go, m_charactorId_Player, avatarData, new string[1] { "Idle" }, EUIEntityEntranceType.PetDuel) : UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId_Player, go, new string[1] { "Idle" }, EUIEntityEntranceType.PetDuel));
				using (LuaFunction luaFunction = m_entity_Player.Get<LuaFunction>("play"))
				{
					luaFunction?.Action(m_entity_Player, "Idle");
				}
				ForceEvaluateAnimator(go);
				bool flag = CheckIsPamiUnit(m_unitId_Player);
				m_playerAnchorHeight = MeasureAnchorHeight(go, flag);
				ApplyModelRootHeightOffset(modelRoot_Player, m_playerAnchorHeight, flag ? 0.9f : 1f);
				EnablePlayerEntityFakeLightFeature(go, isPlayer: true);
				if (m_onModelLoadWaitOverCallback != null)
				{
					if (biologyAvatar != null)
					{
						biologyAvatar.AddAllPartUpdateListener(() =>
						{
							LoadOverCallBack(isPlayer: true);
						});
					}
					else
					{
						LoadOverCallBack(isPlayer: true);
					}
				}
			}
		}, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	private async UniTask LoadCharactorEnemy()
	{
		if (m_isDestroyed || m_enemyLoading || m_enemyLoadEnd)
		{
			return;
		}
		m_enemyLoading = true;
		if (m_unitId_Enemy <= 0)
		{
			LoadOverCallBack(isPlayer: false, result: false);
			return;
		}
		bool isSelfRole = GameUtil.IsMainHero(m_charactorId_Enemy);
		AvatarData avatarData = null;
		if (isSelfRole)
		{
			int sex = (int)GameUtil.GetSexByHeroId(m_charactorId_Enemy);
			uint playerId = (uint)m_enemyPlayerId;
			CancellationToken token = sceneRoot.GetCancellationTokenOnDestroy();
			while (!m_isDestroyed)
			{
				avatarData = StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyAvatarData(playerId);
				if (avatarData == null || avatarData.Sex != sex)
				{
					avatarData = await AzurWorld.avatarMgr.ReqOtherData(playerId, token);
				}
				if (m_isDestroyed || token.IsCancellationRequested)
				{
					return;
				}
				if (avatarData != null && avatarData.Sex == sex)
				{
					break;
				}
				await UniTask.Delay(1000, ignoreTimeScale: true);
				if (m_isDestroyed || token.IsCancellationRequested)
				{
					return;
				}
			}
			if (m_isDestroyed)
			{
				return;
			}
		}
		TDUnitTable.GetModelPath(m_unitId_Enemy, 1);
		string text;
		if (isSelfRole)
		{
			text = avatarData.GetModelPath(m_charactorId_Enemy);
			if (string.IsNullOrEmpty(text))
			{
				text = GameUtil.GetMainHeroPath(m_charactorId_Enemy, avatarData);
			}
		}
		else
		{
			text = GameUtil.GetAvatarModelPathByUnitId(m_unitId_Enemy, 0);
		}
		modelRoot_Enemy = sceneRoot.transform.FindInChildren("ModelRootEnemy", includeHidden: true);
		await loader.LoadAsync(text, modelRoot_Enemy, (uint instanceId, GameObject go) =>
		{
			if (m_isDestroyed || go == null)
			{
				LoadOverCallBack(isPlayer: false, result: false);
			}
			else
			{
				charaGo_Enemy = go;
				BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), go) as BiologyAvatar;
				if (biologyAvatar != null)
				{
					biologyAvatar.isSync = true;
				}
				go.AddComponent<UISceneModelTool>().SetCharacterBounds();
				go.transform.localPosition = CHARA_HIDE_OFFSET;
				if (isSelfRole)
				{
					m_entity_Enemy = UIManager.luaMiddleware.CreatePreviewMainHeroEntity(m_unitId_Enemy, go, m_charactorId_Enemy, avatarData, new string[1] { "Idle" }, EUIEntityEntranceType.PetDuel);
				}
				else if (m_isNpcEnemy)
				{
					m_entity_Enemy = UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId_Enemy, go, new string[1] { "Idle" }, EUIEntityEntranceType.PetDuel);
				}
				else
				{
					m_entity_Enemy = UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId_Enemy, go, new string[1] { "Idle" }, EUIEntityEntranceType.PetDuel);
				}
				using (LuaFunction luaFunction = m_entity_Enemy.Get<LuaFunction>("play"))
				{
					luaFunction?.Action(m_entity_Enemy, "Idle");
				}
				ForceEvaluateAnimator(go);
				bool flag = CheckIsPamiUnit(m_unitId_Enemy);
				m_enemyAnchorHeight = MeasureAnchorHeight(go, flag);
				ApplyModelRootHeightOffset(modelRoot_Enemy, m_enemyAnchorHeight, flag ? 0.9f : 1f);
				EnablePlayerEntityFakeLightFeature(go, isPlayer: false);
				if (m_onModelLoadWaitOverCallback != null)
				{
					if (biologyAvatar != null)
					{
						biologyAvatar.AddAllPartUpdateListener(() =>
						{
							LoadOverCallBack(isPlayer: false);
						});
					}
					else
					{
						LoadOverCallBack(isPlayer: false);
					}
				}
			}
		}, defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	private void LoadOverCallBack(bool isPlayer, bool result = true)
	{
		if (!m_isDestroyed && !(isPlayer ? m_playerLoadEnd : m_enemyLoadEnd))
		{
			if (isPlayer)
			{
				m_playerLoadEnd = true;
				m_playerLoading = false;
			}
			else
			{
				m_enemyLoadEnd = result;
				m_enemyLoading = false;
			}
			m_onModelLoadWaitOverCallback?.Invoke(isPlayer, result);
		}
	}

	private static void ApplyModelRootHeightOffset(Transform modelRoot, float anchorHeight, float modelScale)
	{
		if (!(modelRoot == null) && !(anchorHeight <= 0f))
		{
			modelRoot.localScale = Vector3.one * modelScale;
			Vector3 localPosition = modelRoot.localPosition;
			localPosition.y = 1.2f - anchorHeight * modelScale;
			modelRoot.localPosition = localPosition;
		}
	}

	public void SetCameraActive(bool isActive)
	{
		cameraRoot.ActiveTrans(isActive);
	}

	public void SetRenderTargets(RenderTexture rtPlayer, RenderTexture rtEnemy)
	{
		m_rtPlayer = rtPlayer;
		m_rtEnemy = rtEnemy;
		ClearRenderTexture(m_rtPlayer);
		ClearRenderTexture(m_rtEnemy);
	}

	private static void ClearRenderTexture(RenderTexture rt)
	{
		if (!(rt == null))
		{
			if (!rt.IsCreated())
			{
				rt.Create();
			}
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			GL.Clear(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
			RenderTexture.active = active;
		}
	}

	[AsyncStateMachine(typeof(_003CCaptureCharacter_003Ed__65))]
	public UniTask<bool> CaptureCharacter(bool isPlayer)
	{
		_003CCaptureCharacter_003Ed__65 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.isPlayer = isPlayer;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask CaptureOneSide(GameObject showGo, GameObject hideGo, RenderTexture rt, Transform showRoot)
	{
		if (hideGo != null)
		{
			hideGo.transform.localPosition = CHARA_HIDE_OFFSET;
		}
		if (showGo != null)
		{
			showGo.transform.localPosition = Vector3.zero;
		}
		if (rt != null)
		{
			m_captureCamera.targetTexture = rt;
		}
		float x = ((showRoot != null) ? (showRoot.localPosition.x * 2f) : m_captureCamBasePos.x);
		cameraRoot.localPosition = new Vector3(x, m_captureCamBasePos.y, m_captureCamBasePos.z);
		SetCameraActive(isActive: true);
		await UniTask.DelayFrame(5);
	}

	private static bool CheckIsPamiUnit(int unitId)
	{
		if (unitId > 0)
		{
			return TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId).kiboArenaBodyType == 1;
		}
		return false;
	}

	private static float MeasureAnchorHeight(GameObject charaGo, bool isPami)
	{
		string name = (isPami ? "Spine1" : "Spine");
		Transform transform = null;
		ModelControl component = charaGo.GetComponent<ModelControl>();
		if (component != null)
		{
			transform = component.GetTransByName(name);
		}
		if (transform != null)
		{
			float num = transform.position.y - charaGo.transform.position.y;
			if (num >= 0.2f && num <= 1.6f)
			{
				return num;
			}
		}
		return MeasureCharacterHeight(charaGo) * 0.55f;
	}

	private static float MeasureCharacterHeight(GameObject charaGo)
	{
		float num = float.MinValue;
		Renderer[] componentsInChildren = charaGo.GetComponentsInChildren<Renderer>(includeInactive: false);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
			{
				if (s_measureBakeMesh == null)
				{
					s_measureBakeMesh = new Mesh();
				}
				skinnedMeshRenderer.BakeMesh(s_measureBakeMesh);
				Bounds bounds = s_measureBakeMesh.bounds;
				for (int j = 0; j < 8; j++)
				{
					Vector3 position = new Vector3(((j & 1) == 0) ? bounds.min.x : bounds.max.x, ((j & 2) == 0) ? bounds.min.y : bounds.max.y, ((j & 4) == 0) ? bounds.min.z : bounds.max.z);
					num = Mathf.Max(num, skinnedMeshRenderer.transform.TransformPoint(position).y);
				}
			}
			else if (renderer is MeshRenderer)
			{
				num = Mathf.Max(num, renderer.bounds.max.y);
			}
		}
		float num2 = num - charaGo.transform.position.y;
		if (num == float.MinValue || num2 <= 0.01f)
		{
			return 1.7f;
		}
		return num2;
	}

	private void ForceEvaluateAnimator(GameObject go)
	{
		PlayableAnimator playableAnimator = GameUtil.GetModComponent(typeof(PlayableAnimator), go) as PlayableAnimator;
		if (playableAnimator != null)
		{
			playableAnimator.Update(0f);
		}
	}

	private void EnablePlayerEntityFakeLightFeature(GameObject go, bool isPlayer)
	{
		Transform child = go.transform.GetChild(0);
		CharacterFakeLightDir characterFakeLightDir = new GameObject("CharacterFakeLightDir").AddComponent<CharacterFakeLightDir>();
		characterFakeLightDir.transform.parent = go.transform;
		characterFakeLightDir.transform.ResetLocal();
		characterFakeLightDir.isGlobal = false;
		if (isPlayer)
		{
			characterFakeLightDir.transform.localEulerAngles = new Vector3(140.9f, 49.8f, 0f);
			characterFakeLightDir.lightColor = Color.HSVToRGB(7f / 12f, 0.2f, 0.05f);
		}
		else
		{
			characterFakeLightDir.transform.localEulerAngles = new Vector3(124.3f, -46.5f, 0f);
			characterFakeLightDir.lightColor = Color.HSVToRGB(0f, 0.23f, 0.05f);
		}
		characterFakeLightDir.SetCharacterList(child.gameObject);
		characterFakeLightDir.fakeLightMode = CharacterFakeLightDir.EFakeLightMode.Add;
		CharacterShadowReceiveSetter characterShadowReceiveSetter = new GameObject("CharacterShadowReceiveSetter").AddComponent<CharacterShadowReceiveSetter>();
		characterShadowReceiveSetter.transform.parent = child;
		characterShadowReceiveSetter.transform.ResetLocal();
		characterShadowReceiveSetter.characterList.Clear();
		characterShadowReceiveSetter.characterList.Add(child.gameObject);
	}

	public override void Destroy()
	{
		m_isDestroyed = true;
		if (cameraRoot != null)
		{
			SetCameraActive(isActive: false);
		}
		m_deferEnemyLoading = false;
		m_playerLoadEnd = false;
		m_enemyLoadEnd = false;
		m_onModelLoadWaitOverCallback = null;
		m_captureCamera = null;
		m_rtPlayer = null;
		m_rtEnemy = null;
		if (m_entity_Player != null)
		{
			using (LuaFunction luaFunction = m_entity_Player.Get<LuaFunction>("clearAnim"))
			{
				luaFunction?.Action(m_entity_Player);
			}
			m_entity_Player.Dispose();
			m_entity_Player = null;
		}
		if (m_ikComp_Player != null)
		{
			using (LuaFunction luaFunction2 = m_ikComp_Player.Get<LuaFunction>("disableIK"))
			{
				luaFunction2?.Action(m_ikComp_Player);
			}
			m_ikComp_Player.Dispose();
			m_ikComp_Player = null;
		}
		if ((bool)charaGo_Player)
		{
			UnityEngine.Object.Destroy(charaGo_Player);
			charaGo_Player = null;
		}
		if (m_entity_Enemy != null)
		{
			using (LuaFunction luaFunction3 = m_entity_Enemy.Get<LuaFunction>("clearAnim"))
			{
				luaFunction3?.Action(m_entity_Enemy);
			}
			m_entity_Enemy.Dispose();
			m_entity_Enemy = null;
		}
		if (m_ikComp_Enemy != null)
		{
			using (LuaFunction luaFunction4 = m_ikComp_Enemy.Get<LuaFunction>("disableIK"))
			{
				luaFunction4?.Action(m_ikComp_Enemy);
			}
			m_ikComp_Enemy.Dispose();
			m_ikComp_Enemy = null;
		}
		if ((bool)charaGo_Enemy)
		{
			UnityEngine.Object.Destroy(charaGo_Enemy);
			charaGo_Enemy = null;
		}
		base.Destroy();
	}
}
