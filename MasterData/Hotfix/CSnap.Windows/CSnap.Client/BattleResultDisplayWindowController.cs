#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Cinemachine;
using CustomGamePlay;
using MagicaCloth;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleResultDisplayWindowController : AWindowController
{
	private enum eLanguageId
	{
		NextSec = 12107,
		Tag_Progress = 12110,
		Tag_Score = 12111,
		Progress_Reward = 12112,
		Progress_User = 12113,
		Progress_PVE = 12114,
		Progress_PVP = 12115,
		Progress_Pass = 12116,
		Progress_Role = 12117
	}

	private enum eAudioStage
	{
		None,
		Mvp_1_Start,
		Mvp_1_End,
		Mvp_2_Start,
		Mvp_2_End,
		Owner_1,
		Owner_Scroll,
		Owner_AddExp,
		Owner_AddExp_End
	}

	private const float DelaySwitchTime = 0.16f;

	private float DelaySwitchPageTime = 5f;

	private const string BattleSettleSceneName = "BattleResultBg_2";

	private MonoBattleResultDisplayWindowController monoData;

	private ModelBattleSettle _modelBattleSettle;

	private ModelPlayer _modelPlayer;

	private int cur_stage = -1;

	private float cur_time;

	private bool isScorePanel;

	private bool isPve;

	private BattleUserData cur_mvpData;

	private BattleUserData cur_Data;

	private FormationCamera cur_tbCamera;

	private BattleSettleSceneComponent _sceneComp;

	private bool _hideRoleModelOnLoadFlag;

	private List<BattleResultOwnerInfoData> m_dataList;

	private List<MonoBattleResultOwnerStatisticsItem> _listStatisticsItem;

	private List<MonoBattleResultOwnerStatisticsItem> _listStatisticsItem_user;

	private float _scaleDenominator;

	private float _sinceTimer;

	private float _delayShowTabTime;

	private float _delaySwichTabTime;

	private int _remainSec;

	private uint cur_playingAudioId;

	private bool isMvpAudioPlaying;

	private static Color32 Color_TXTName => new Color32(0, byte.MaxValue, 217, byte.MaxValue);

	protected override void OnOpen()
	{
		GameConst gameConst = PbConfigManager.GetTables()?.TbGameConst.Get(60011);
		if (gameConst != null && gameConst.IntData > 0)
		{
			DelaySwitchPageTime = gameConst.IntData;
		}
		_modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		Signals.Get<TimelinePlayStop>().AddListener(OnTimelineStop);
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.BattleSettle_Display);
		Debug.LogFormat("[BattleSettle][UI] Create Scene...");
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("BattleResultBg_2");
		if (gameObject != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = Camera.main.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = default;
			if (gameObject.TryGetComponent<BattleSettleSceneComponent>(out _sceneComp))
			{
				_sceneComp.SetForceRenderingOff(isOff: false);
			}
		}
		ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		cur_tbCamera = TbFormationCamera.Instance.GetBattleSettleMvpCameraData();
		_scaleDenominator = Mathf.Tan(0.5f * cur_tbCamera.Fov * (MathF.PI / 180f));
		UIUtils.DoCamera(cur_tbCamera, isTween: false, 0f);
		m_dataList = CollectionPool<List<BattleResultOwnerInfoData>, BattleResultOwnerInfoData>.Get();
		cur_stage = -1;
		AddLateUpdate();
	}

	protected override void OnClose()
	{
		RemoveLateUpdate();
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdate);
		Signals.Get<TimelinePlayStop>().RemoveListener(OnTimelineStop);
		cur_mvpData = null;
		RoleDetailsGoController.Instance.ClearAll();
		AssetFacade4Lobby.DestroyGameObject(_sceneComp.gameObject);
		_sceneComp = null;
		CollectionPool<List<BattleResultOwnerInfoData>, BattleResultOwnerInfoData>.Release(m_dataList);
	}

	protected override void OnShow()
	{
		InitView();
		UIUtils.SetActive(monoData.contentMvp.gameObject, flag: true);
		UIUtils.SetActive(monoData.contentOwner.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnSkip.gameObject, flag: false);
		UIUtils.SetActive(monoData.contentName.gameObject, flag: false);
		UIUtils.SetActive(monoData.decoration1.gameObject, flag: false);
		UIUtils.SetActive(monoData.decoration2.gameObject, flag: false);
		cur_stage = 0;
		EnterStage1();
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (cur_stage == 0)
		{
			if (_sceneComp.isPlaying)
			{
				cur_time += Time.deltaTime;
				if (cur_time > 0.5f)
				{
					PlayStageAudio(1);
				}
				return;
			}
			LobbyRoleGObjInfo role = RoleDetailsGoController.Instance.GObjInfo.role;
			if (role != null && role.bLoadFinished)
			{
				cur_stage++;
				EnterStage2();
			}
		}
		else if (cur_stage == 2)
		{
			_sinceTimer += Time.deltaTime;
			if (_sinceTimer > DelaySwitchPageTime)
			{
				EnterStage4();
			}
		}
		else if (cur_stage == 3)
		{
			_sinceTimer += Time.deltaTime;
			if (_sinceTimer > 0.16f)
			{
				if (_modelBattleSettle.Source == eBattleSettleSource.GameOver)
				{
					EnterStage5();
				}
				else
				{
					OnBtnNextClick();
				}
			}
		}
		else if (cur_stage == 5)
		{
			_sinceTimer += Time.deltaTime;
			if (_sinceTimer > _delayShowTabTime)
			{
				EnterStage7();
			}
		}
		else if (cur_stage == 6)
		{
			_sinceTimer += Time.deltaTime;
			float remainTime = DelaySwitchPageTime - _sinceTimer;
			RefereshTimer(remainTime);
			if (_sinceTimer > _delaySwichTabTime)
			{
				EnterStage8();
			}
		}
		else if (cur_stage == 7)
		{
			_sinceTimer += Time.deltaTime;
			float num = DelaySwitchPageTime - _sinceTimer;
			RefereshTimer(num);
			if (num < 0f)
			{
				cur_stage = 8;
				OnBtnNextClick();
			}
		}
	}

	private void InitView()
	{
		BattleSettleData curBattleData = _modelBattleSettle.CurBattleData;
		BattleUserData battleUserData = null;
		switch (curBattleData.battleResult)
		{
		case eBattleResult.Victory:
			foreach (BattleUserData userData in curBattleData.userDatas)
			{
				if (userData.isMvp)
				{
					battleUserData = userData;
					break;
				}
			}
			break;
		case eBattleResult.Defeat:
			if (curBattleData.userDatas_enemy == null)
			{
				break;
			}
			foreach (BattleUserData item in curBattleData.userDatas_enemy)
			{
				if (item.isMvp)
				{
					battleUserData = item;
					break;
				}
			}
			break;
		default:
		{
			bool flag = false;
			foreach (BattleUserData userData2 in curBattleData.userDatas)
			{
				if (userData2.isMvp)
				{
					if (_modelBattleSettle.CurMvpUserId == userData2.userData.UserId)
					{
						flag = true;
						battleUserData = userData2;
					}
					break;
				}
			}
			if (flag || curBattleData.userDatas_enemy == null)
			{
				break;
			}
			foreach (BattleUserData item2 in curBattleData.userDatas_enemy)
			{
				if (item2.isMvp)
				{
					battleUserData = item2;
					break;
				}
			}
			break;
		}
		}
		cur_mvpData = battleUserData;
		if (cur_mvpData == null)
		{
			cur_mvpData = curBattleData.userDatas.get_Item(0);
		}
		monoData.txtName.SetText(UIUtils.ClientDisplayUserName(cur_mvpData.userData.UserName));
		TroopMemberInfo troopMemberInfo = null;
		for (int i = 0; i < cur_mvpData.roles.Length; i++)
		{
			if (cur_mvpData.roles[i].id == cur_mvpData.mainRoleId)
			{
				troopMemberInfo = cur_mvpData.roles[i];
			}
		}
		FormationCamera outScreenRoleData = TbFormationCamera.Instance.GetOutScreenRoleData();
		_hideRoleModelOnLoadFlag = true;
		CreateModel(cur_mvpData.mainRoleId, troopMemberInfo.skinId, troopMemberInfo.isBroken, troopMemberInfo.weaponSkinId_1, troopMemberInfo.weaponSkinId_2, outScreenRoleData, troopMemberInfo.weaponData, troopMemberInfo.avatar);
		int roleShadowIcon = GetRoleShadowIcon(troopMemberInfo);
		_sceneComp.SetMvpRoleImg(roleShadowIcon);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(cur_mvpData.mainRoleId);
		if (roleBaseConfig != null && roleBaseConfig.Name.HasValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.Value, out var value);
			stringBuilder.Append(value);
			int skinId = troopMemberInfo.skinId;
			if (skinId > 0 && skinId != roleBaseConfig.InitialSkin)
			{
				RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
				if (roleSkin != null && roleSkin.Name.HasValue)
				{
					LocalizationManager.Instance.TryGetLanguage((ulong)roleSkin.Name.Value, out var value2);
					stringBuilder.Append("-");
					stringBuilder.Append(value2);
				}
			}
			monoData.txtRoleSkin.SetText(stringBuilder.ToString());
		}
		else
		{
			monoData.txtRoleSkin.SetText(string.Empty);
		}
	}

	private void CreateModel(int roleId, int skinId, bool isBroken, int weaponSkinId_1, int weaponSkinId_2, FormationCamera tbFC, WeaponSkinData weaponSkin = null, Dictionary<int, int> avatar = null)
	{
		Debug.LogFormat($"[BattleSettle][UI] ChangeRoleSkin {roleId}");
		RoleDetailsGoController.Instance.ChangeRoleSkin(roleId, skinId, weaponSkinId_1, tbFC, () =>
		{
			OnModelLoaded(isBroken, avatar);
		}, loadRoleSubpackage: false);
	}

	private void OnModelLoaded(bool isBroken, Dictionary<int, int> avatar)
	{
		RoleDetailsGoController.Instance.SetBrokenState(isBroken, useCurve: false);
		MonoSingleton<LobbyFactory>.Instance.PopRoleAD(RoleDetailsGoController.Instance.GObjInfo, avatar);
		if (_hideRoleModelOnLoadFlag)
		{
			_hideRoleModelOnLoadFlag = false;
		}
	}

	private int GetRoleShadowIcon(TroopMemberInfo roleData)
	{
		if (roleData == null)
		{
			Log.Error("[BattleSettle] roleData == null, " + cur_Data.userData.UserName + " ！");
			return 0;
		}
		int num = 0;
		if (roleData.skinId != 0)
		{
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleData.skinId);
			if (roleSkin == null)
			{
				Log.Error($"[BattleSettle] tbRoleBase is null, {roleData.skinId} ！");
			}
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
			if (roleAvatarConfig != null)
			{
				num = roleAvatarConfig.MatchCardGreen;
			}
		}
		if (num == 0)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleData.id);
			if (roleBaseConfig == null)
			{
				Log.Error($"[BattleSettle] tbRoleBase is null, {roleData.id} ！");
			}
			RoleAvatarConfig roleAvatarConfig2 = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig2 == null)
			{
				Log.Error($"[BattleSettle] tbRoleAvatar is null, {roleData.id} ！");
			}
			else
			{
				num = roleAvatarConfig2.MatchCardGreen;
			}
		}
		return num;
	}

	private float CalcuScale(float fov)
	{
		return Mathf.Tan(0.5f * fov * (MathF.PI / 180f)) / _scaleDenominator;
	}

	private void EnterStage1()
	{
		if (_sceneComp != null)
		{
			_sceneComp.PlayAnimation(0);
			cur_time = 0f;
			StopAudio();
		}
	}

	private void EnterStage2()
	{
		Debug.LogFormat("[BattleSettle][UI] EnterStage2");
		UIUtils.SetActive(monoData.btnSkip.gameObject, flag: true);
		UIUtils.SetActive(monoData.contentName.gameObject, flag: true);
		UIUtils.SetActive(monoData.decoration1.gameObject, flag: true);
		UIUtils.SetActive(monoData.decoration2.gameObject, flag: false);
		monoData.txtTitle.color = Color.white;
		monoData.txtName.color = Color_TXTName;
		monoData.txtRoleSkin.color = Color.white;
		Color32 color_TXTName = Color_TXTName;
		color_TXTName.a = 25;
		monoData.rawimgDec.color = color_TXTName;
		if (_sceneComp != null)
		{
			_sceneComp.PlayAnimation(1);
		}
		CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdate);
		FormationCamera battleSettleOwnerRoleData = TbFormationCamera.Instance.GetBattleSettleOwnerRoleData();
		float[] position = battleSettleOwnerRoleData.Position;
		Vector3 pos = ((position != null && position.Length >= 3) ? new Vector3(battleSettleOwnerRoleData.Position[0], battleSettleOwnerRoleData.Position[1], battleSettleOwnerRoleData.Position[2]) : Vector3.zero);
		position = battleSettleOwnerRoleData.Rotation;
		Vector3 rot = ((position != null && position.Length >= 3) ? new Vector3(battleSettleOwnerRoleData.Rotation[0], battleSettleOwnerRoleData.Rotation[1], battleSettleOwnerRoleData.Rotation[2]) : Vector3.zero);
		position = battleSettleOwnerRoleData.Scale;
		Vector3 scale = ((position != null && position.Length >= 3) ? new Vector3(battleSettleOwnerRoleData.Scale[0], battleSettleOwnerRoleData.Scale[1], battleSettleOwnerRoleData.Scale[2]) : Vector3.one);
		RoleDetailsGoController.Instance.GObjInfo.role.ResetTransform(pos, rot, scale);
		RoleDetailsGoController.Instance.GObjInfo.role.PlayEnterTimeline(showTimelineScene: false);
	}

	private void EnterStage3()
	{
		cur_stage = 2;
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdate);
		DoTimelineCamera(cur_tbCamera, RoleDetailsGoController.Instance.GObjInfo);
		_sceneComp.PlayAnimation(2);
		PlayStageAudio(3);
		UIUtils.SetActive(monoData.decoration1.gameObject, flag: false);
		UIUtils.SetActive(monoData.decoration2.gameObject, flag: true);
		monoData.txtTitle.color = Color.black;
		monoData.txtName.color = Color.black;
		monoData.txtRoleSkin.color = Color.black;
		Color black = Color.black;
		black.a = 0.1f;
		monoData.rawimgDec.color = black;
		_sinceTimer = 0f;
	}

	private void EnterStage4()
	{
		cur_stage = 3;
		RoleDetailsGoController.Instance.StopRoleTimeline();
		monoData.BlackFx.GetComponent<Animation>().Play();
		_sinceTimer = 0f;
		PlayStageAudio(5);
	}

	private void EnterStage5()
	{
		cur_stage = 4;
		InitView_Owner();
		isScorePanel = false;
		DrawProgressPanel();
		UIUtils.SetActive(monoData.contentMvp.gameObject, flag: false);
		UIUtils.SetActive(monoData.contentOwner.gameObject, flag: true);
		UIUtils.DoCamera(TbFormationCamera.Instance.GetBattleSettleOwnerCameraData(), isTween: true, 1f);
		_sceneComp.PlayAnimation(3);
		EnterStage6();
	}

	private void OnCameraUpdate(CinemachineBrain brain)
	{
		float num = CalcuScale(Camera.main.fieldOfView);
		_sceneComp.transform.localScale = new Vector3(num, num, 1f);
	}

	private void DoTimelineCamera(FormationCamera tbCamera, LobbyMemberGObjInfo gObjInfo)
	{
		UIUtils.DoTimelineCamera(tbCamera, gObjInfo, (float fov) =>
		{
			float num = CalcuScale(fov);
			_sceneComp.transform.localScale = new Vector3(num, num, 1f);
			MainCamera.inst.SetLobbyNearClip();
		});
	}

	private void OnBtnSkipClick()
	{
		StopAudio();
		EnterStage4();
	}

	private void OnClickTab(int old, int newIndex)
	{
		cur_stage = 7;
		if (newIndex == 0)
		{
			UIUtils.SetActive(monoData.contentProgress.gameObject, flag: true);
			UIUtils.SetActive(monoData.contentData.gameObject, flag: false);
			DrawProgressPanel();
		}
		else if (monoData.scrollPlayerInfo.willUpdateData == 0)
		{
			UIUtils.SetActive(monoData.contentProgress.gameObject, flag: false);
			UIUtils.SetActive(monoData.contentData.gameObject, flag: true);
			DrawScorePanel();
		}
	}

	private void OnBtnShareClick()
	{
		ShareManager.OpenSharePanel(cur_mvpData.isMvp ? ShareDataAnalyticsType.BattleMVP : ShareDataAnalyticsType.BattleResult, _modelBattleSettle.CurBattleData.battleId.ToString());
	}

	private void OnBtnNextClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultMainWindowController");
	}

	private void OnTimelineStop()
	{
		if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = true;
		}
		EnterStage3();
	}

	private void InitView_Owner()
	{
		isPve = GameModeUtils.IsPVEMode(_modelBattleSettle.CurGameMode);
		BattleSettleData curBattleData = _modelBattleSettle.CurBattleData;
		if (curBattleData.userDatas != null)
		{
			BattleUserData battleUserData = null;
			foreach (BattleUserData userData in curBattleData.userDatas)
			{
				if (userData.isOwner)
				{
					battleUserData = userData;
					break;
				}
			}
			cur_Data = battleUserData;
		}
		if (cur_Data == null)
		{
			Log.Error($"[BattleSettle] cur_Data == null, {curBattleData.roomId}！");
			return;
		}
		TroopMemberInfo troopMemberInfo = null;
		for (int i = 0; i < cur_Data.roles.Length; i++)
		{
			if (cur_Data.roles[i].id == cur_Data.mainRoleId)
			{
				troopMemberInfo = cur_Data.roles[i];
			}
		}
		if (troopMemberInfo == null)
		{
			Log.Error("[BattleSettle] roleData == null, " + cur_Data.userData.UserName + " ！");
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(troopMemberInfo.id);
		if (roleBaseConfig == null)
		{
			Log.Error($"[BattleSettle] tbRoleBase is null, {troopMemberInfo.id} ！");
		}
		int roleShadowIcon = GetRoleShadowIcon(troopMemberInfo);
		_sceneComp.SetOwnerRoleImg(roleShadowIcon);
		monoData.txtOwnerName.SetText((ulong)roleBaseConfig.Name.Value);
		long num = 0L;
		List<RewardData> list = new List<RewardData>();
		if (curBattleData.exRewardList != null)
		{
			foreach (RewardData exReward in curBattleData.exRewardList)
			{
				if (exReward.id == 5)
				{
					num = exReward.count;
				}
				else
				{
					list.Add(exReward);
				}
			}
		}
		if (curBattleData.rewardList != null)
		{
			foreach (RewardData reward in curBattleData.rewardList)
			{
				if (reward.id == 5)
				{
					num = reward.count;
				}
				else
				{
					list.Add(reward);
				}
			}
		}
		string value = string.Empty;
		if (isPve)
		{
			TowerRewardRes towerRewardRes = PbConfigManager.GetTables().TbTowerRewardRes.Get(cur_Data.grade);
			if (towerRewardRes != null)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)towerRewardRes.GName, out value);
			}
		}
		else
		{
			value = ((float)cur_Data.score / 1000f).ToString("0.0");
		}
		bool flag = false;
		if (cur_Data.userStatistic.TryGetValue(30, out var value2) && value2 == 0L)
		{
			flag = true;
		}
		BattleResultOwnerInfoData item = new BattleResultOwnerInfoData
		{
			titleId = 12112uL,
			levelOrGrade = value,
			rewardList = list,
			flag = flag
		};
		m_dataList.Add(item);
		int level = _modelPlayer.UserData.Level;
		int num2 = (int)_modelPlayer.UserData.exp;
		int num3 = 0;
		AccountConfig accountConfig = PbConfigManager.GetTables().TbAccount.Get(level + 1);
		if (accountConfig != null)
		{
			num3 = accountConfig.Exp;
		}
		else
		{
			accountConfig = PbConfigManager.GetTables().TbAccount.Get(level);
			if (accountConfig != null)
			{
				num3 = accountConfig.Exp;
				num2 += num3;
			}
		}
		BattleResultOwnerInfoData item2 = new BattleResultOwnerInfoData
		{
			titleId = 12113uL,
			levelOrGrade = IntToStringCache.ToStringCached(_modelPlayer.UserData.Level),
			addExp = curBattleData.addExp,
			curExp = num2,
			maxExp = num3
		};
		m_dataList.Add(item2);
		_delayShowTabTime = (float)m_dataList.Count * monoData.scrollPlayerInfo.progressiveShowTime + 0.3f;
		_delaySwichTabTime = 1f;
		BattleResultOwnerInfoData roleInfoData = GetRoleInfoData(cur_Data.mainRoleId);
		if (roleInfoData.addExp > 0)
		{
			m_dataList.Add(roleInfoData);
		}
		if (isPve)
		{
			BattleResultOwnerInfoData modeInfoData = GetModeInfoData((int)num);
			if (modeInfoData.addExp > 0)
			{
				m_dataList.Add(modeInfoData);
			}
		}
		monoData.txtName.SetText((ulong)roleBaseConfig.Name.Value);
		List<CommonTabData> list2 = new List<CommonTabData>();
		CommonTabData item3 = new CommonTabData(0, 12110uL);
		list2.Add(item3);
		CommonTabData item4 = new CommonTabData(1, 12111uL);
		list2.Add(item4);
		monoData.scrollMenuTab.SetSelectChangeCallback(OnClickTab);
		monoData.scrollMenuTab.UpdateScrollView(list2);
		monoData.scrollMenuTab.SetSelect(0);
		FormationCamera battleSettleOwnerRoleData = TbFormationCamera.Instance.GetBattleSettleOwnerRoleData();
		CreateModel(cur_Data.mainRoleId, troopMemberInfo.skinId, troopMemberInfo.isBroken, troopMemberInfo.weaponSkinId_1, troopMemberInfo.weaponSkinId_2, battleSettleOwnerRoleData, troopMemberInfo.weaponData, troopMemberInfo.avatar);
		if (_listStatisticsItem == null)
		{
			_listStatisticsItem = new List<MonoBattleResultOwnerStatisticsItem>();
			_listStatisticsItem_user = new List<MonoBattleResultOwnerStatisticsItem>();
			for (int j = 0; j < _modelBattleSettle.ShowStatisticTypes.Count; j++)
			{
				GameObject gameObject = monoData.listDetail.AddListItem();
				if (gameObject != null && gameObject.TryGetComponent<MonoBattleResultOwnerStatisticsItem>(out var component))
				{
					_listStatisticsItem.Add(component);
				}
			}
			for (int k = 0; k < _modelBattleSettle.ShowStatisticTypes_User.Count; k++)
			{
				GameObject gameObject2 = monoData.listDetail.AddListItem();
				if (gameObject2 != null && gameObject2.TryGetComponent<MonoBattleResultOwnerStatisticsItem>(out var component2))
				{
					_listStatisticsItem_user.Add(component2);
				}
			}
		}
		monoData.scrollPlayerInfo.Clear();
	}

	private void OnUpdateCell(int arg1, AUILoopCell arg2)
	{
		BattleResultOwnerInfoData battleResultOwnerInfoData = m_dataList.get_Item(arg1);
		PlayStageAudio(6);
		if (battleResultOwnerInfoData.titleId == 12113 && battleResultOwnerInfoData.addExp > 0)
		{
			PlayStageAudio(7);
			MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				StopAudio();
			}, 0.65f);
		}
	}

	private void RefereshTimer(float remainTime)
	{
		int num = Mathf.CeilToInt(remainTime);
		if (num != _remainSec)
		{
			_remainSec = num;
			monoData.txtNext.SetText(12107uL, IntToStringCache.ToStringCached(_remainSec));
		}
	}

	private void EnterStage6()
	{
		cur_stage = 5;
		_sinceTimer = 0f;
		UIUtils.SetActive(monoData.scrollMenuTab.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnShare.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnNext.gameObject, flag: false);
	}

	private void EnterStage7()
	{
		cur_stage = 6;
		_sinceTimer = 0f;
		RefereshTimer(DelaySwitchPageTime);
		UIUtils.SetActive(monoData.scrollMenuTab.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnNext.gameObject, flag: true);
	}

	private void EnterStage8()
	{
		cur_stage = 7;
		if (monoData.scrollMenuTab.selectIndex != 1)
		{
			monoData.scrollMenuTab.SetSelect(1);
			PlayStageAudio(6);
		}
	}

	private void DrawProgressPanel()
	{
		monoData.scrollPlayerInfo.SetUpdateFunc(OnUpdateCell);
		monoData.scrollPlayerInfo.UpdateScrollView(m_dataList);
	}

	private void DrawScorePanel()
	{
		if (isPve)
		{
			TowerRewardRes towerRewardRes = PbConfigManager.GetTables().TbTowerRewardRes.Get(cur_Data.grade);
			if (towerRewardRes != null)
			{
				monoData.txtGrade.SetText((ulong)towerRewardRes.GName);
			}
			monoData.txtScore.SetText(cur_Data.score.ToString());
		}
		else
		{
			float num = (float)cur_Data.score / 1000f;
			monoData.txtGrade.SetText(num.ToString("0.0"));
			monoData.txtScore.SetText("");
		}
		if (_listStatisticsItem != null && _listStatisticsItem.Count == _modelBattleSettle.ShowStatisticTypes.Count)
		{
			for (int i = 0; i < _modelBattleSettle.ShowStatisticTypes.Count; i++)
			{
				PLAYER_STATISTIC_TYPE pLAYER_STATISTIC_TYPE = _modelBattleSettle.ShowStatisticTypes.get_Item(i);
				MonoBattleResultOwnerStatisticsItem monoBattleResultOwnerStatisticsItem = _listStatisticsItem.get_Item(i);
				cur_Data.battleStatistic.TryGetValue((int)pLAYER_STATISTIC_TYPE, out var value);
				monoBattleResultOwnerStatisticsItem.txtTitle.SetText(_modelBattleSettle.GetStatisticName(pLAYER_STATISTIC_TYPE));
				monoBattleResultOwnerStatisticsItem.txtValue.SetText(UIUtils.Num2Wan(value));
			}
		}
		if (_listStatisticsItem_user != null && _listStatisticsItem_user.Count == _modelBattleSettle.ShowStatisticTypes_User.Count)
		{
			for (int j = 0; j < _modelBattleSettle.ShowStatisticTypes_User.Count; j++)
			{
				USER_STATISTIC_TYPE uSER_STATISTIC_TYPE = _modelBattleSettle.ShowStatisticTypes_User.get_Item(j);
				cur_Data.userStatistic.TryGetValue((int)uSER_STATISTIC_TYPE, out var value2);
				MonoBattleResultOwnerStatisticsItem monoBattleResultOwnerStatisticsItem2 = _listStatisticsItem_user.get_Item(j);
				monoBattleResultOwnerStatisticsItem2.txtTitle.SetText(_modelBattleSettle.GetStatisticLanId(uSER_STATISTIC_TYPE));
				monoBattleResultOwnerStatisticsItem2.txtValue.SetText(UIUtils.Num2Wan(value2));
			}
		}
	}

	private BattleResultOwnerInfoData GetRoleInfoData(int roleId)
	{
		cur_Data.userStatistic.TryGetValue(14, out var value);
		BattleResultOwnerInfoData result = new BattleResultOwnerInfoData
		{
			titleId = 12117uL,
			addExp = (int)value,
			roleId = roleId
		};
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		if (!model.TryGetRole(roleId, out var role))
		{
			return result;
		}
		List<RoleUpgradeData> _listUpgradeItem = CollectionPool<List<RoleUpgradeData>, RoleUpgradeData>.Get();
		model.GetRoleGradeStatusList(roleId, ref _listUpgradeItem, role.grade);
		result.levelOrGrade = IntToStringCache.ToStringCached(role.grade);
		result.curExp = (int)role.gradeExp;
		if (_listUpgradeItem.Count > 0)
		{
			result.maxExp = (int)_listUpgradeItem.get_Item(0).tarExp;
		}
		return result;
	}

	private BattleResultOwnerInfoData GetModeInfoData(int pveExp)
	{
		BattleResultOwnerInfoData result;
		if (isPve)
		{
			result = new BattleResultOwnerInfoData
			{
				titleId = 12114uL
			};
			ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
			ModelFacade4Lobby.GetModel<ModelTower>().GetDefaultInfinityModeMain();
			result.curExp = model.UserData.ExploreExp;
			result.addExp = pveExp;
			List<InfinityModeExporeLevel> dataList = PbConfigManager.GetTables().TbInfinityModeExporeLevel.DataList;
			for (int i = 0; i < dataList.Count; i++)
			{
				InfinityModeExporeLevel infinityModeExporeLevel = dataList.get_Item(i);
				if (!model.IsExploreGained(infinityModeExporeLevel.Id))
				{
					if (model.UserData.ExploreLevel >= infinityModeExporeLevel.Id)
					{
						continue;
					}
				}
				else if (2u != 0)
				{
					continue;
				}
				result.levelOrGrade = IntToStringCache.ToStringCached(infinityModeExporeLevel.Id - 1);
				result.maxExp = infinityModeExporeLevel.Exp;
				break;
			}
		}
		else
		{
			result = new BattleResultOwnerInfoData
			{
				titleId = 12115uL
			};
			ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
			ModelBattleSeason model3 = ModelFacade4All.GetModel<ModelBattleSeason>();
			ModelFacade4Lobby.GetModel<ModelTask>();
			cur_Data.userStatistic.TryGetValue(12, out var value);
			cur_Data.userStatistic.TryGetValue(13, out var value2);
			result.addExp = (int)(value2 - value);
			GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(model2.selectGameMode);
			if (gameModeLobby != null)
			{
				long modelScore = model3.GetModelScore(gameModeLobby.Id);
				result.curExp = (int)modelScore;
			}
		}
		return result;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultDisplayWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSkip.onClick.AddListener(OnBtnSkipClick);
		monoData.btnShare.onClick.AddListener(OnBtnShareClick);
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSkip.onClick.RemoveListener(OnBtnSkipClick);
		monoData.btnShare.onClick.RemoveListener(OnBtnShareClick);
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
	}

	public void PlayStageAudio(int i)
	{
		switch ((eAudioStage)i)
		{
		case eAudioStage.Mvp_1_Start:
			if (!isMvpAudioPlaying)
			{
				isMvpAudioPlaying = true;
				StopAudio();
				cur_playingAudioId = AudioManager.Instance.PostVFXEvent("play_ui_inside_mvp_1");
			}
			break;
		case eAudioStage.Mvp_2_Start:
			StopAudio();
			cur_playingAudioId = AudioManager.Instance.PostVFXEvent("play_ui_inside_mvp_2");
			break;
		case eAudioStage.Owner_1:
			AudioManager.Instance.PostVFXEvent("play_ui_inside_settle");
			break;
		case eAudioStage.Owner_Scroll:
			AudioManager.Instance.PostVFXEvent("play_ui_inside_settle_clip");
			break;
		case eAudioStage.Owner_AddExp:
			StopAudio();
			cur_playingAudioId = AudioManager.Instance.PostVFXEvent("play_ui_outside_proficency_rise_loop");
			break;
		case eAudioStage.Mvp_1_End:
		case eAudioStage.Mvp_2_End:
		case eAudioStage.Owner_AddExp_End:
			StopAudio();
			break;
		case eAudioStage.None:
			break;
		}
	}

	private void StopAudio()
	{
		if (cur_playingAudioId != 0)
		{
			AudioManager.Instance.StopPlayingID(cur_playingAudioId);
			cur_playingAudioId = 0u;
			isMvpAudioPlaying = false;
		}
	}
}
