using System;
using System.Globalization;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class NestTeamScene : UISceneModule
{
	private int[] m_charactorIdList = new int[3];

	private int[] m_unitIdList = new int[3];

	private Transform[] cameraRootList = new Transform[3];

	private NestTeamSceneConfig _sceneConfig;

	private Transform[] characterModleRootList = new Transform[3];

	public GameObject[] characterGoList = new GameObject[3];

	private LuaTable[] m_entityList = new LuaTable[3];

	public GameObject[] m_characterFakeLightDirGo = new GameObject[3];

	public GameObject[] m_characterShadowReceiveSetterGo = new GameObject[3];

	private bool[] m_callback = new bool[3];

	private int[] m_playerId = new int[3];

	private int[] m_clothingIdList = new int[3];

	private const int avatarAnimatorConfigIndex_UIPREVIEW = 3;

	private Action<int> m_SwitchCharacterCallBack;

	private float curPlaySpeed = 1f;

	public int[] CharactorIdList => m_charactorIdList;

	public int[] UnitIdList => m_unitIdList;

	public Transform[] CameraRootList => cameraRootList;

	public void SetData(int Pos, int charactorId, int PlayerId, int clothingId)
	{
		m_charactorIdList[Pos] = charactorId;
		m_unitIdList[Pos] = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId).unitId;
		m_playerId[Pos] = PlayerId;
		m_clothingIdList[Pos] = clothingId;
	}

	private static Vector3[] ParseVectors(string s)
	{
		string[] array = s.Split('|');
		Vector3[] array2 = new Vector3[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split('#');
			array2[i] = new Vector3(float.Parse(array3[0], CultureInfo.InvariantCulture), float.Parse(array3[1], CultureInfo.InvariantCulture), float.Parse(array3[2], CultureInfo.InvariantCulture));
		}
		return array2;
	}

	public override void Created()
	{
		_sceneConfig = sceneRoot.GetComponent<NestTeamSceneConfig>();
		cameraRoot.ActiveTrans(isActive: false);
		characterModleRootList[0] = sceneRoot.transform.FindInChildren("ModelRoot1", includeHidden: true);
		characterModleRootList[1] = sceneRoot.transform.FindInChildren("ModelRoot2", includeHidden: true);
		characterModleRootList[2] = sceneRoot.transform.FindInChildren("ModelRoot3", includeHidden: true);
		cameraRootList[0] = sceneRoot.transform.FindInChildren("camera_capture_slot1", includeHidden: true);
		cameraRootList[1] = sceneRoot.transform.FindInChildren("camera_capture_slot2", includeHidden: true);
		cameraRootList[2] = sceneRoot.transform.FindInChildren("camera_capture_slot3", includeHidden: true);
		cameraRootList[0].GetComponent<Camera>().depth = 0f;
		cameraRootList[1].GetComponent<Camera>().depth = 50f;
		cameraRootList[2].GetComponent<Camera>().depth = 100f;
	}

	public async UniTask LoadPosCharacter(int Pos, Action<int> onCharacterAllPartLoaded, TimerComponent m_TimerComponent)
	{
		m_TimerComponent.RemoveTimer("loadPosCharacter" + Pos);
		m_callback[Pos] = true;
		if (Pos < m_unitIdList.Length)
		{
			if (TDBaseTable<TDUnitTable, TDUnit, int>.GetData(m_unitIdList[Pos]) == null)
			{
				MJLog.LogError("未找到角色模型资源地址: unitId: {0} Pos: {1}", m_unitIdList[Pos], Pos);
				return;
			}
			int heroId = m_charactorIdList.SafeGetDataSlient(Pos, 0);
			bool isSelfRole = GameUtil.IsMainHero(heroId);
			AvatarData avatarData = null;
			if (isSelfRole)
			{
				if (m_playerId[Pos] == AzurWorld.playerMgr.myPlayerId)
				{
					avatarData = AzurWorld.avatarMgr.GetSelfData();
				}
				else
				{
					avatarData = await AzurWorld.avatarMgr.GetOtherData(m_playerId[Pos], sceneRoot.GetCancellationTokenOnDestroy());
					if (avatarData.Sex != (int)GameUtil.GetSexByHeroId(heroId))
					{
						avatarData = await AzurWorld.avatarMgr.ReqOtherData(m_playerId[Pos], sceneRoot.GetCancellationTokenOnDestroy());
					}
				}
			}
			if (avatarData != null && m_clothingIdList[Pos] > 0)
			{
				avatarData = avatarData.Clone();
				avatarData.SetClothesId(m_clothingIdList[Pos]);
			}
			string text;
			if (isSelfRole)
			{
				text = avatarData?.GetModelPath(heroId);
				if (string.IsNullOrEmpty(text))
				{
					text = GameUtil.GetMainHeroPath(heroId, avatarData);
				}
			}
			else
			{
				text = GameUtil.GetAvatarModelPathByUnitId(m_unitIdList[Pos], 0);
			}
			if (characterModleRootList[Pos] != null)
			{
				GameObject[] array = characterGoList;
				int num = Pos;
				array[num] = await loader.LoadAsync(text, characterModleRootList[Pos], defaulActive: true, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
			}
			if ((bool)characterGoList[Pos])
			{
				if (!TryGetClothingNestCoopData(m_charactorIdList[Pos], avatarData, out var nestCoopTeam, out var nestCoopTeamAction))
				{
					TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_charactorIdList[Pos]);
					nestCoopTeam = data.nestCoopTeam;
					nestCoopTeamAction = data.nestCoopTeamAction;
				}
				characterGoList[Pos].AddComponent<UISceneModelTool>().SetCharacterBounds();
				characterGoList[Pos].transform.localPosition = new Vector3(0f, 0f, 0f);
				m_entityList[Pos] = (isSelfRole ? UIManager.luaMiddleware.CreatePreviewMainHeroEntity(m_unitIdList[Pos], characterGoList[Pos], heroId, avatarData, new string[1] { nestCoopTeamAction }) : UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitIdList[Pos], characterGoList[Pos], new string[1] { nestCoopTeamAction }));
				m_entityList[Pos].Get<LuaFunction>("play")?.Action(m_entityList[Pos], nestCoopTeamAction);
				_ = characterGoList[Pos].transform.GetComponent<ModelControl>().GetTransByName("Head").position;
				Vector3[] array2 = ParseVectors(nestCoopTeam);
				Vector3 vector = array2[0];
				Vector3 vector2 = array2[1];
				_ = ref array2[2];
				characterGoList[Pos].transform.position += vector;
				Vector3 euler = vector2 + characterGoList[Pos].transform.rotation.eulerAngles;
				characterGoList[Pos].transform.SetLocalEulerAngles(euler);
				EnablePlayerEntityFakeLightFeature(Pos);
				characterGoList[Pos].SetActive(value: false);
				if (onCharacterAllPartLoaded == null)
				{
					return;
				}
				BiologyAvatar comp = characterGoList[Pos].GetComponentInChildren<BiologyAvatar>();
				if (comp != null)
				{
					comp.Init();
					Action onAllPartsLoaded = () =>
					{
						if (m_callback[Pos] && comp.part.IsAllLoaded())
						{
							m_callback[Pos] = false;
							onCharacterAllPartLoaded(Pos);
						}
					};
					comp.AddPartUpdateListener((PartAsset.PartType partType, PartAsset.LodLv lodLv) =>
					{
						onAllPartsLoaded();
					});
					comp.AddAllPartUpdateListener(onAllPartsLoaded);
				}
				else
				{
					m_callback[Pos] = false;
					onCharacterAllPartLoaded(Pos);
				}
				m_TimerComponent.RemoveTimer("loadPosCharacter" + Pos);
				m_TimerComponent.AddTimerOnce("loadPosCharacter" + Pos, (float timerOut) =>
				{
					if (m_callback[Pos])
					{
						m_callback[Pos] = false;
						onCharacterAllPartLoaded(Pos);
					}
				}, 15f);
			}
			else
			{
				MJLog.LogError("NestError: NestTeamScene LoadPosCharactor 角色GameObject加载失败 charactorId: {0} unitId: {1} Pos: {2} PlayerId: {3}", m_charactorIdList[Pos], m_unitIdList[Pos], Pos, m_playerId[Pos]);
				onCharacterAllPartLoaded(Pos);
			}
		}
		else
		{
			MJLog.LogError("NestError: NestTeamScene LoadPosCharactor 传入Pos错误");
		}
	}

	private bool TryGetClothingNestCoopData(int heroId, AvatarData avatarData, out string nestCoopTeam, out string nestCoopTeamAction)
	{
		nestCoopTeam = null;
		nestCoopTeamAction = null;
		if (!GameUtil.IsMainHero(heroId))
		{
			return false;
		}
		int num = avatarData?.GetClothId() ?? HeroSkinHelper.GetHeroSkinId(0uL, heroId);
		if (num == 0)
		{
			num = 10001;
		}
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(num);
		EPlayerSexType sexByHeroId = GameUtil.GetSexByHeroId(heroId);
		nestCoopTeam = ((sexByHeroId == EPlayerSexType.Male) ? data.nestCoopTeamM : data.nestCoopTeamF);
		nestCoopTeamAction = ((sexByHeroId == EPlayerSexType.Male) ? data.nestCoopTeamActionM : data.nestCoopTeamActionF);
		if (!string.IsNullOrEmpty(nestCoopTeam))
		{
			return !string.IsNullOrEmpty(nestCoopTeamAction);
		}
		return false;
	}

	public void SwitchCharacter(int Pos)
	{
		if ((bool)characterGoList[Pos])
		{
			characterGoList[Pos].SetActive(value: true);
		}
		if (characterModleRootList[Pos] != null && characterModleRootList[Pos].childCount > 1)
		{
			for (int i = 0; i < characterModleRootList[Pos].childCount; i++)
			{
				if (characterModleRootList[Pos].GetChild(i).gameObject != characterGoList[Pos])
				{
					UnityEngine.Object.Destroy(characterModleRootList[Pos].GetChild(i).gameObject);
				}
			}
		}
		m_SwitchCharacterCallBack?.Invoke(Pos);
	}

	public void SetSwitchCharacterCallBack(Action<int> callback)
	{
		m_SwitchCharacterCallBack = callback;
	}

	public bool IsAllLoadedPosActive()
	{
		bool result = true;
		for (int i = 0; i < characterGoList.Length; i++)
		{
			GameObject gameObject = characterGoList[i];
			if (gameObject != null && !gameObject.activeSelf)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void destroyPosCharacter(int Pos)
	{
		if (Pos < m_unitIdList.Length)
		{
			if ((bool)characterGoList[Pos])
			{
				m_entityList[Pos].Get<LuaFunction>("clearAnim")?.Action(m_entityList[Pos]);
				UnityEngine.Object.Destroy(characterGoList[Pos]);
				characterGoList[Pos] = null;
			}
			else
			{
				MJLog.LogError("NestError: NestTeamScene destroyPosCharacter 角色GameObject加载失败");
			}
		}
		else
		{
			MJLog.LogError("NestError: NestTeamScene destroyPosCharacter 传入Pos错误");
		}
	}

	private void EnablePlayerEntityFakeLightFeature(int Pos)
	{
		Transform transByName = characterGoList[Pos].transform.GetComponent<ModelControl>().GetTransByName("Head");
		Transform child = characterGoList[Pos].transform.GetChild(0);
		if (m_characterFakeLightDirGo[Pos] != null)
		{
			UnityEngine.Object.Destroy(m_characterFakeLightDirGo[Pos]);
			m_characterFakeLightDirGo[Pos] = null;
		}
		CharacterFakeLightDir characterFakeLightDir = new GameObject("CharacterFakeLightDir").transform.gameObject.AddComponent<CharacterFakeLightDir>();
		characterFakeLightDir.transform.parent = transByName ?? characterGoList[Pos].transform;
		characterFakeLightDir.transform.ResetLocal();
		characterFakeLightDir.transform.localEulerAngles = ((_sceneConfig != null) ? _sceneConfig.FakeLightLocalEulerAngles : new Vector3(76.66f, 104.4f, 0f));
		characterFakeLightDir.SetCharacterList(child.gameObject);
		characterFakeLightDir.isGlobal = false;
		characterFakeLightDir.fakeLightMode = CharacterFakeLightDir.EFakeLightMode.Mul;
		characterFakeLightDir.lightColor = new Color(0.85f, 0.85f, 0.85f, 1f);
		m_characterFakeLightDirGo[Pos] = characterFakeLightDir.gameObject;
		if (m_characterShadowReceiveSetterGo[Pos] != null)
		{
			UnityEngine.Object.Destroy(m_characterShadowReceiveSetterGo[Pos]);
			m_characterShadowReceiveSetterGo[Pos] = null;
		}
		CharacterShadowReceiveSetter characterShadowReceiveSetter = new GameObject("CharacterShadowReceiveSetter").transform.gameObject.AddComponent<CharacterShadowReceiveSetter>();
		characterShadowReceiveSetter.transform.parent = child;
		characterShadowReceiveSetter.transform.ResetLocal();
		characterShadowReceiveSetter.characterList.Clear();
		characterShadowReceiveSetter.characterList.Add(child.gameObject);
		m_characterShadowReceiveSetterGo[Pos] = characterShadowReceiveSetter.gameObject;
	}

	public override void OnShow()
	{
		base.OnShow();
		if ((bool)sceneRoot)
		{
			sceneRoot.ActiveTrans(isActive: true);
		}
		UpdateAnimSpeed(1f);
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public void UpdateAnimSpeed(float playSpeed)
	{
		int num = m_entityList.Length;
		curPlaySpeed = playSpeed;
		for (int i = 0; i < num; i++)
		{
			if (m_entityList[i] != null)
			{
				m_entityList[i].Get<LuaFunction>("updateAnimSpeed")?.Action(m_entityList[i], playSpeed);
			}
		}
	}

	public void UpdateCamerasActiveState(bool isActive)
	{
		if (cameraRootList == null)
		{
			return;
		}
		for (int i = 0; i < cameraRootList.Length; i++)
		{
			GameObject gameObject = cameraRootList[i]?.gameObject;
			if ((bool)gameObject)
			{
				gameObject.SetActive(isActive);
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		m_SwitchCharacterCallBack = null;
		for (int i = 0; i < m_entityList.Length; i++)
		{
			if (m_entityList[i] != null)
			{
				m_entityList[i].Get<LuaFunction>("clearAnim")?.Action(m_entityList[i]);
			}
		}
		for (int j = 0; j < characterGoList.Length; j++)
		{
			if (characterGoList[j] != null)
			{
				UnityEngine.Object.Destroy(characterGoList[j]);
				characterGoList[j] = null;
			}
		}
		for (int k = 0; k < m_characterFakeLightDirGo.Length; k++)
		{
			if (m_characterFakeLightDirGo[k] != null)
			{
				UnityEngine.Object.Destroy(m_characterFakeLightDirGo[k]);
				m_characterFakeLightDirGo[k] = null;
			}
		}
		for (int l = 0; l < m_characterShadowReceiveSetterGo.Length; l++)
		{
			if (m_characterShadowReceiveSetterGo[l] != null)
			{
				UnityEngine.Object.Destroy(m_characterShadowReceiveSetterGo[l]);
				m_characterShadowReceiveSetterGo[l] = null;
			}
		}
		base.Destroy();
	}
}
