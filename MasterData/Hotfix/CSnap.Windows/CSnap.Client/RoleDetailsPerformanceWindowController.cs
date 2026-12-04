using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsPerformanceWindowController : AWindowController
{
	private enum StreakKillLanguageID
	{
		Default = 2252,
		DoubleKill = 18032,
		QuadraKill = 18087
	}

	private MonoRoleDetailsPerformanceWindowController monoData;

	private ModelSkin _modelSkin;

	private int _uiType;

	private int _roleId;

	private int _weaponId;

	private int _skinId;

	private WeaponVariantData _useVariant;

	private uint _playVoiceId;

	private ComTitleBar _comTitleBar;

	private TweenerCore<string, string, StringOptions> _voiceTextDoTween;

	private WeaponSkinsPerformance _tbWeaponConfig;

	private LobbyMemberGObjInfo _lobbyMemberGObjInfo;

	private List<LobbyVFXGObjInfo> lobbyVFXGObjInfo = new List<LobbyVFXGObjInfo>();

	private int _normalListIndex;

	private GameObject targetGo;

	private List<UINormalSkinPerformanceCell.SkinPerformanceData> _skinPerformanceDatas = new List<UINormalSkinPerformanceCell.SkinPerformanceData>();

	private List<CommonTabData> _propertyList;

	private uint _showTimerId;

	private uint _spTimerId;

	private const int HITNUM = 3;

	private const float HITGAP = 0.3f;

	private Vector3[] hitVector3s = new Vector3[3]
	{
		new Vector3(0f, 0.5f, 0f),
		new Vector3(0.4f, 0f, 0f),
		new Vector3(-0.3f, -0.5f, 0f)
	};

	private UISkinPerformanceData _skinData;

	private SkinAttrUIState _uiState;

	private int _performanceType;

	private WeaponSkinKillFeedbackManager _killFeedBackManager;

	private uint _streakKillNum;

	private uint _killFeedBackTimerId;

	private int _curIndex;

	protected override void OnOpen()
	{
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
		if (_modelSkin == null)
		{
			_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		}
		_comTitleBar = monoData.transComTitleBar.GetComponent<ComTitleBar>();
		_comTitleBar.SetReturnCallBack(OnReturnClick);
		if (Data is UISkinPerformanceData uISkinPerformanceData)
		{
			_uiType = uISkinPerformanceData.uiType;
			_roleId = uISkinPerformanceData.roleId;
			_skinId = uISkinPerformanceData.skinId;
			_weaponId = uISkinPerformanceData.weaponId;
			_useVariant = uISkinPerformanceData.weaponVariant;
			_skinData = uISkinPerformanceData;
			_killFeedBackManager = GenericPool<WeaponSkinKillFeedbackManager>.Get();
			_killFeedBackManager.OnInit();
			RoleDetailsGoController.Instance.SetRoleRandomAnim(triggerRandom: false);
			RefreshUI();
			UIUtils.SetActive(monoData.contentModel.gameObject, flag: false);
			UIUtils.SetActive(monoData.transFloatingTxtBox.gameObject, flag: false);
			Signals.Get<RoleWeaponPerformanceListOnClick>().AddListener(OnClickListCallback);
			_normalListIndex = -1;
			AddUpdate();
		}
	}

	protected override void OnClose()
	{
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
		Signals.Get<RoleWeaponPerformanceListOnClick>().RemoveListener(OnClickListCallback);
		if (_propertyList != null)
		{
			CollectionPool<List<CommonTabData>, CommonTabData>.Release(_propertyList);
			_propertyList = null;
		}
		if (_killFeedBackManager != null)
		{
			_killFeedBackManager.OnRelease();
			GenericPool<WeaponSkinKillFeedbackManager>.Release(_killFeedBackManager);
			_killFeedBackManager = null;
		}
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnOutTransitionBegin(IUIScreenController screen)
	{
		RoleDetailsGoController.Instance.SetRoleRandomAnim(triggerRandom: true);
		if (_curIndex >= 0)
		{
			ClearState(_uiState, _curIndex);
		}
	}

	private void OnReturnClick()
	{
		OnClickListCallback(-1);
		MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleDetailsPerformanceWindowController");
	}

	protected override void OnReset()
	{
	}

	protected override void OnUpdate()
	{
		if (_killFeedBackManager != null)
		{
			float deltaTime = Time.deltaTime;
			_killFeedBackManager.OnLobbyUpdate(deltaTime);
		}
	}

	private void RefreshCameraRolePos(bool isDuration)
	{
		float duration = (isDuration ? 0.5f : 0f);
		if (_uiType == 0)
		{
			FormationCamera performanceRoleSkinCameraData = TbFormationCamera.Instance.GetPerformanceRoleSkinCameraData();
			RoleDetailsGoController.Instance.SetCameraPos(performanceRoleSkinCameraData, duration);
			FormationCamera performanceRolePosData = TbFormationCamera.Instance.GetPerformanceRolePosData();
			RoleDetailsGoController.Instance.UpdateRolePos(performanceRolePosData);
			RoleDetailsGoController.Instance.ChangeRoleSkin(_roleId, _skinId);
		}
		else if (_uiType == 1 || _uiType == 2)
		{
			FormationCamera performanceWeaponSkinCameraData = TbFormationCamera.Instance.GetPerformanceWeaponSkinCameraData();
			RoleDetailsGoController.Instance.SetCameraPos(performanceWeaponSkinCameraData, duration);
			RoleDetailsGoController.Instance.RefreshWeaponInfo(_roleId, _skinId, isShowEffect: false, playKillEffect: false);
			if (_useVariant != null && _useVariant.variantId != 0)
			{
				RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(_useVariant);
			}
			RoleDetailsGoController.Instance.UpdateWeaponPos(3);
			RoleDetailsGoController.Instance.SetWeaponOffsetPointType(4);
		}
	}

	private void RefreshUI()
	{
		bool flag = _uiType == 0;
		RefreshCameraRolePos(flag);
		ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoById(E_LobbyScene_Type.Lobby, flag ? 8 : 17);
		if (flag)
		{
			RefreshRoleAtrList(_skinId);
		}
		else if (_uiType == 1 || _uiType == 2)
		{
			RefreshWeaponAtrList(_skinId);
		}
	}

	private void RefreshRoleAtrList(int skinId)
	{
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
		_comTitleBar.SetTitle(291);
		GetPropertyList(roleSkin.Property, ref _propertyList);
		int num = 0;
		for (int i = 0; i < _propertyList.Count; i++)
		{
			if (_propertyList.get_Item(i).index == _skinData.performanceId)
			{
				num = i;
			}
		}
		_comTitleBar.ScrollClear();
		_comTitleBar.UpdateScrollView(_propertyList, num);
		_comTitleBar.SetSelectChangeCallback(AtrRoleListSelectChangeCallback);
		AtrRoleListSelectChangeCallback(-1, num);
	}

	private void RefreshWeaponAtrList(int SkinId)
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(SkinId);
		_comTitleBar.SetTitle(291);
		GetPropertyList(weaponSkin.Property, ref _propertyList);
		int num = 0;
		for (int i = 0; i < _propertyList.Count; i++)
		{
			if (_propertyList.get_Item(i).index == _skinData.performanceId)
			{
				num = i;
			}
		}
		_comTitleBar.ScrollClear();
		_comTitleBar.SetSelectChangeCallback(AtrWeaponListSelectChangeCallback);
		_comTitleBar.UpdateScrollView(_propertyList, num);
		_comTitleBar.SetSelectChangeCallback(AtrWeaponListSelectChangeCallback);
		AtrWeaponListSelectChangeCallback(-1, num);
	}

	private void GetPropertyList(List<int> property, ref List<CommonTabData> propertyList)
	{
		if (propertyList == null)
		{
			propertyList = CollectionPool<List<CommonTabData>, CommonTabData>.Get();
		}
		else
		{
			propertyList.Clear();
		}
		for (int i = 0; i < property.Count; i++)
		{
			if (property.get_Item(i) != 30002 && property.get_Item(i) != 30005)
			{
				propertyList.Add(new CommonTabData(property.get_Item(i), (ulong)_modelSkin.GetSkinAttrNameId(property.get_Item(i))));
			}
		}
	}

	private void AtrRoleListSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= -1)
		{
			if (oldIndex >= 0)
			{
				OnClickListCallback(-1);
			}
			RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
			if (roleSkin != null && roleSkin.Property.Count != 0)
			{
				_performanceType = _propertyList.get_Item(newIndex).index;
				_normalListIndex = -1;
				RefreshRolePerformanceList(_performanceType);
			}
		}
	}

	private void AtrWeaponListSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= -1)
		{
			if (oldIndex >= 0)
			{
				OnClickListCallback(-1);
			}
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(_skinId);
			if (weaponSkin != null && weaponSkin.Property.Count != 0)
			{
				_performanceType = weaponSkin.Property.get_Item(newIndex);
				_normalListIndex = -1;
				RefreshWeaponPerformanceList(newIndex);
			}
		}
	}

	private void RefreshRolePerformanceList(int performanceId)
	{
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(_skinId);
		_skinPerformanceDatas.Clear();
		if (roleSkin == null)
		{
			return;
		}
		if (performanceId == 30003)
		{
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
			RoleSkin roleSkin2 = ((roleBaseConfig != null) ? PbConfigManager.GetTables().TbRoleSkin.Get(roleBaseConfig.InitialSkin) : null);
			if (roleSkin2 != null && _skinId != roleBaseConfig.InitialSkin)
			{
				AddPerformanceData(performanceId, roleSkin2);
			}
		}
		AddPerformanceData(performanceId, roleSkin);
		monoData.scrollNormalList.ClearSelect();
		monoData.scrollNormalList.UpdateScrollView(_skinPerformanceDatas);
		OnClickListCallback(-1);
	}

	private void AddPerformanceData(int performanceId, RoleSkin tbRoleSkin)
	{
		for (int i = 0; i < tbRoleSkin.Property.Count; i++)
		{
			if (performanceId != tbRoleSkin.Property.get_Item(i) || tbRoleSkin.PerformanceList.Count <= i)
			{
				continue;
			}
			for (int j = 0; j < tbRoleSkin.PerformanceList.get_Item(i).Count; j++)
			{
				int num = tbRoleSkin.PerformanceList.get_Item(i).get_Item(j);
				if (num != 0)
				{
					UINormalSkinPerformanceCell.SkinPerformanceData item = new UINormalSkinPerformanceCell.SkinPerformanceData
					{
						performanceId = _performanceType,
						tbId = num,
						skinId = tbRoleSkin.Id,
						roleId = tbRoleSkin.RoleId,
						isSkin = _modelSkin.HasSkinNavigateId(tbRoleSkin.Id, _uiType)
					};
					_skinPerformanceDatas.Add(item);
				}
			}
		}
	}

	private int SortRolePerformanceData(UINormalSkinPerformanceCell.SkinPerformanceData a, UINormalSkinPerformanceCell.SkinPerformanceData b)
	{
		int num = (_modelSkin.HasRoleSkin(a.skinId, a.roleId) ? 1 : 0);
		int num2 = (_modelSkin.HasRoleSkin(b.skinId, a.roleId) ? 1 : 0);
		if (num != num2)
		{
			return num2 - num;
		}
		return a.tbId - b.tbId;
	}

	private void RefreshWeaponPerformanceList(int index)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (WeaponSkin data in PbConfigManager.GetTables().TbWeaponSkin.DataList)
		{
			if (_skinData.skinId == data.Id && data.PerformanceList.Count >= index + 1)
			{
				hashSet.UnionWith(data.PerformanceList.get_Item(index));
				break;
			}
		}
		List<int> list = hashSet.ToList();
		_skinPerformanceDatas = new List<UINormalSkinPerformanceCell.SkinPerformanceData>();
		for (int i = 0; i < list.Count; i++)
		{
			UINormalSkinPerformanceCell.SkinPerformanceData item = new UINormalSkinPerformanceCell.SkinPerformanceData
			{
				performanceId = _performanceType,
				tbId = list.get_Item(i)
			};
			if (item.tbId == 0)
			{
				return;
			}
			item.roleId = _roleId;
			_skinPerformanceDatas.Add(item);
		}
		monoData.scrollNormalList.ClearSelect();
		monoData.scrollNormalList.UpdateScrollView(_skinPerformanceDatas);
		OnClickListCallback(-1);
	}

	private void OnClickListCallback(int index)
	{
		int normalListIndex = _normalListIndex;
		_normalListIndex = index;
		_curIndex = index;
		OnSelectChangeCallback(normalListIndex, index);
	}

	private void OnSelectChangeCallback(int oldIndex, int NewIndex)
	{
		if (oldIndex > -1)
		{
			ClearState(_uiState, oldIndex);
		}
		_uiState = (SkinAttrUIState)_performanceType;
		if (NewIndex > -1)
		{
			RefreshState(_uiState);
		}
	}

	private void RefreshState(SkinAttrUIState uiState)
	{
		int normalListIndex = _normalListIndex;
		_skinPerformanceDatas.get_Item(normalListIndex);
		monoData.goSkinKillDesc.SetActive(value: false);
		switch (uiState)
		{
		case SkinAttrUIState.RoleSpecialForm:
			RefreshRoleState();
			break;
		case SkinAttrUIState.RoleAnimation:
			RefreshRoleState();
			break;
		case SkinAttrUIState.RoleVoice:
			RefreshRoleState();
			break;
		case SkinAttrUIState.WeaponAct:
			RefreshWeaponState();
			break;
		case SkinAttrUIState.WeaponEffect:
			RefreshWeaponState();
			break;
		}
	}

	private void ClearState(SkinAttrUIState uiState, int index)
	{
		_skinPerformanceDatas.get_Item(index);
		switch (uiState)
		{
		case SkinAttrUIState.RoleSpecialForm:
			ClearRoleState(index);
			break;
		case SkinAttrUIState.RoleAnimation:
			ClearRoleState(index);
			break;
		case SkinAttrUIState.RoleVoice:
			ClearRoleState(index);
			break;
		case SkinAttrUIState.WeaponAct:
			ClearWeaponState(index);
			break;
		case SkinAttrUIState.WeaponEffect:
			ClearWeaponState(index);
			break;
		}
	}

	private void RefreshRoleState()
	{
		int normalListIndex = _normalListIndex;
		RoleSkinsPerformance roleSkinsPerformance = PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_skinPerformanceDatas.get_Item(normalListIndex).tbId);
		if (roleSkinsPerformance != null)
		{
			switch ((RoleAttrType)roleSkinsPerformance.Type)
			{
			case RoleAttrType.RoleVoice:
				RefreshRoleVoiceState();
				break;
			case RoleAttrType.SpecialForm:
				RefreshRoleSpecialForm();
				break;
			case RoleAttrType.Timeline:
				RefreshRoleTimeline();
				break;
			case RoleAttrType.Action:
				RefreshRoleAnimation();
				break;
			}
		}
	}

	private void ClearRoleState(int index)
	{
		_skinPerformanceDatas.get_Item(index);
		switch ((RoleAttrType)PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_skinPerformanceDatas.get_Item(index).tbId).Type)
		{
		case RoleAttrType.RoleVoice:
			ClearRoleVoiceState();
			break;
		case RoleAttrType.SpecialForm:
			ClearRoleSpecialForm();
			break;
		case RoleAttrType.Timeline:
			ClearRoleTimeline();
			break;
		case RoleAttrType.Action:
			ClearRoleAnimation();
			break;
		}
	}

	private void RefreshRoleVoiceState()
	{
		int index = _normalListIndex;
		RoleSkinsPerformance roleSkinsPerformance = PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_skinPerformanceDatas.get_Item(index).tbId);
		VoiceConfig voiceConfig = PbConfigManager.GetTables().TbVoiceConfig.Get(roleSkinsPerformance.Voice);
		_playVoiceId = AudioManager.Instance.PostVOXEvent(voiceConfig.Voice, () =>
		{
			if (index == _normalListIndex)
			{
				Signals.Get<RoleWeaponPerformanceListOnClick>().Dispatch(-1);
			}
		});
		if (voiceConfig.LanguageId > 0)
		{
			PbConfigManager.GetTables().TbRoleBase.Get(_skinData.roleId);
			LocalizationManager.Instance.TryGetLanguage((ulong)voiceConfig.LanguageId.Value, out var value);
			_voiceTextDoTween = DOTween.To(() => string.Empty, (string text) =>
			{
				monoData.txtDes.text = text;
			}, value, 1f).SetEase(Ease.Linear);
			UIUtils.SetActive(monoData.transFloatingTxtBox.gameObject, flag: true);
		}
	}

	private void ClearRoleVoiceState()
	{
		if (_playVoiceId != 0)
		{
			AudioManager.Instance.StopPlayingID(_playVoiceId);
			_playVoiceId = 0u;
		}
		if (_voiceTextDoTween != null)
		{
			_voiceTextDoTween.Kill();
			_voiceTextDoTween = null;
		}
		UIUtils.SetActive(monoData.transFloatingTxtBox.gameObject, flag: false);
	}

	private void RefreshRoleSpecialForm()
	{
		RoleDetailsGoController.Instance.SetBrokenState(isSpecial: true, useCurve: true);
	}

	private void ClearRoleSpecialForm()
	{
		bool roleSkinBreaking = _modelSkin.GetRoleSkinBreaking(_skinId);
		RoleDetailsGoController.Instance.SetBrokenState(roleSkinBreaking, useCurve: false);
	}

	private void RefreshRoleTimeline()
	{
		int normalListIndex = _normalListIndex;
		RoleSkinsPerformance roleSkinsPerformance = PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_skinPerformanceDatas.get_Item(normalListIndex).tbId);
		if (roleSkinsPerformance != null && !roleSkinsPerformance.Animation.Equals(""))
		{
			RoleDetailsGoController.Instance.PlayRoleTimeline(roleSkinsPerformance.Animation, hideUI: false);
		}
	}

	private void ClearRoleTimeline()
	{
		RoleDetailsGoController.Instance.StopRoleTimeline();
	}

	private void RefreshRoleAnimation()
	{
		int normalListIndex = _normalListIndex;
		RoleSkinsPerformance tbConfig = PbConfigManager.GetTables().TbRoleSkinsPerformance.Get(_skinPerformanceDatas.get_Item(normalListIndex).tbId);
		if (tbConfig == null || tbConfig.Animation.Equals(""))
		{
			return;
		}
		RemoveShowTimer();
		if (tbConfig.CyclingCD > 0f)
		{
			_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				RoleDetailsGoController.Instance.PlayRoleAnim(tbConfig.Animation);
			}, 0f, -1, tbConfig.CyclingCD);
		}
		else
		{
			RoleDetailsGoController.Instance.PlayRoleAnim(tbConfig.Animation);
		}
	}

	private void ClearRoleAnimation()
	{
		RemoveShowTimer();
		RoleDetailsGoController.Instance.PlayRoleIdleAnim();
	}

	private void RefreshWeaponState()
	{
		if (_normalListIndex < 0)
		{
			return;
		}
		UINormalSkinPerformanceCell.SkinPerformanceData skinPerformanceData = _skinPerformanceDatas.get_Item(_normalListIndex);
		_tbWeaponConfig = PbConfigManager.GetTables().TbWeaponSkinsPerformance.Get(skinPerformanceData.tbId);
		switch ((WeaponAttrType)_tbWeaponConfig.Type)
		{
		case WeaponAttrType.Reload:
			RoleDetailsGoController.Instance.ClearAll();
			RefreshWeaponRoleAct();
			break;
		case WeaponAttrType.Switch:
			RoleDetailsGoController.Instance.ClearAll();
			RefreshWeaponRoleAct();
			break;
		case WeaponAttrType.Kill:
			RefreshWeaponVFX();
			break;
		case WeaponAttrType.Fire:
			RoleDetailsGoController.Instance.ClearAll();
			RefreshWeaponRoleAct();
			break;
		case WeaponAttrType.ContKill:
			RoleDetailsGoController.Instance.ClearAll();
			RefreshContKillWeaponVFX();
			break;
		case WeaponAttrType.Hit:
			RoleDetailsGoController.Instance.ClearAll();
			RefreshWeaponTargetHitSPVFX();
			break;
		case WeaponAttrType.EnemyDeath:
			RoleDetailsGoController.Instance.ClearAll();
			RefreshWeaponTargetVFX();
			break;
		case WeaponAttrType.KillFeedBack:
			RoleDetailsGoController.Instance.ClearAll();
			_killFeedBackManager.SetKillFeedBackShow(bIsShow: true);
			_streakKillNum = 1u;
			_killFeedBackManager.PlayLobbyKillFeedback(_skinId, _streakKillNum, monoData.transKillFeedBack as RectTransform);
			if (_tbWeaponConfig.CyclingCD > 0f)
			{
				_killFeedBackTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(KillFeedBackTimerCallBack, _tbWeaponConfig.CyclingCD, -1, _tbWeaponConfig.CyclingCD);
			}
			break;
		case WeaponAttrType.KillTips:
			RoleDetailsGoController.Instance.ClearAll();
			RemoveShowTimer();
			if (_tbWeaponConfig.CyclingCD > 0f)
			{
				_killFeedBackManager.PlayLobbyKillTip(_skinId, monoData.transKillFeedBack as RectTransform);
				_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
				{
					_killFeedBackManager.StopLobbyKillTip(_skinId);
					_killFeedBackManager.PlayLobbyKillTip(_skinId, monoData.transKillFeedBack as RectTransform);
				}, 0f, -1, _tbWeaponConfig.CyclingCD);
			}
			else
			{
				_killFeedBackManager.PlayLobbyKillTip(_skinId, monoData.transKillFeedBack as RectTransform);
			}
			break;
		case WeaponAttrType.KillElit:
			_killFeedBackManager.SetKillElitShow(bIsShow: true);
			RoleDetailsGoController.Instance.ClearAll();
			_killFeedBackManager.PlayKillElit(_skinId, monoData.transKillFeedBack as RectTransform);
			break;
		}
	}

	private void ClearWeaponState(int index)
	{
		UINormalSkinPerformanceCell.SkinPerformanceData skinPerformanceData = _skinPerformanceDatas.get_Item(index);
		_tbWeaponConfig = PbConfigManager.GetTables().TbWeaponSkinsPerformance.Get(skinPerformanceData.tbId);
		switch ((WeaponAttrType)_tbWeaponConfig.Type)
		{
		case WeaponAttrType.Reload:
			ClearWeaponAct();
			RefreshCameraRolePos(isDuration: false);
			break;
		case WeaponAttrType.Switch:
			ClearWeaponAct();
			RefreshCameraRolePos(isDuration: false);
			break;
		case WeaponAttrType.Kill:
			ClearWeaponVFX();
			break;
		case WeaponAttrType.Fire:
			ClearWeaponAct();
			RefreshCameraRolePos(isDuration: false);
			break;
		case WeaponAttrType.ContKill:
			ClearRefreshContKillWeaponVFX();
			RefreshCameraRolePos(isDuration: false);
			break;
		case WeaponAttrType.Hit:
			ClearWeaponTargetVFX();
			RefreshCameraRolePos(isDuration: false);
			break;
		case WeaponAttrType.EnemyDeath:
			ClearWeaponTargetVFX();
			RefreshCameraRolePos(isDuration: false);
			break;
		case WeaponAttrType.KillFeedBack:
			if (_killFeedBackTimerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_killFeedBackTimerId);
				_killFeedBackTimerId = 0u;
			}
			_killFeedBackManager.SetKillFeedBackShow(bIsShow: false);
			break;
		case WeaponAttrType.KillTips:
			_killFeedBackManager.StopLobbyKillTip(_skinId);
			if (_showTimerId != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(_showTimerId);
				_showTimerId = 0u;
			}
			break;
		case WeaponAttrType.KillElit:
			_killFeedBackManager.SetKillElitShow(bIsShow: false);
			break;
		}
	}

	private void RefreshWeaponRoleAct()
	{
		if (_normalListIndex < 0)
		{
			return;
		}
		FormationCamera performanceWeaponSkinShowCameraData = TbFormationCamera.Instance.GetPerformanceWeaponSkinShowCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(performanceWeaponSkinShowCameraData, 0.5f);
		FormationCamera performanceWeaponSkinShowRolePosData = TbFormationCamera.Instance.GetPerformanceWeaponSkinShowRolePosData();
		Vector3 position = new Vector3(performanceWeaponSkinShowRolePosData.Position[0], performanceWeaponSkinShowRolePosData.Position[1], performanceWeaponSkinShowRolePosData.Position[2]);
		Vector3 rotation = new Vector3(performanceWeaponSkinShowRolePosData.Rotation[0], performanceWeaponSkinShowRolePosData.Rotation[1], performanceWeaponSkinShowRolePosData.Rotation[2]);
		Vector3 scale = new Vector3(performanceWeaponSkinShowRolePosData.Scale[0], performanceWeaponSkinShowRolePosData.Scale[1], performanceWeaponSkinShowRolePosData.Scale[2]);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(_roleId);
		_lobbyMemberGObjInfo = MonoSingleton<LobbyFactory>.Instance.PopRoleWithWeaponGobj(_roleId, position, rotation, scale, roleBaseConfig.InitialSkin, isBroken: false, _skinId);
		_lobbyMemberGObjInfo.role.SetMagicaClothOpen(open: false);
		_lobbyMemberGObjInfo.role.PlayAnim(_tbWeaponConfig.Animation);
		if (_uiType == 1)
		{
			AddWeaponVFX(ref lobbyVFXGObjInfo, _lobbyMemberGObjInfo.weapon_1);
		}
		else if (_uiType == 2)
		{
			AddWeaponVFX(ref lobbyVFXGObjInfo, _lobbyMemberGObjInfo.weapon_2);
		}
		if (!(_tbWeaponConfig.CyclingCD > 0f))
		{
			return;
		}
		_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			_lobbyMemberGObjInfo.role.PlayAnim(_tbWeaponConfig.Animation);
			for (int i = 0; i < this.lobbyVFXGObjInfo.Count; i++)
			{
				LobbyVFXGObjInfo lobbyVFXGObjInfo = this.lobbyVFXGObjInfo.get_Item(i);
				lobbyVFXGObjInfo.gObj.SetActive(value: false);
				lobbyVFXGObjInfo.gObj.SetActive(value: true);
				lobbyVFXGObjInfo.Play();
			}
		}, 0f, -1, _tbWeaponConfig.CyclingCD);
	}

	private void AddWeaponVFX(ref List<LobbyVFXGObjInfo> vfxList, LobbyWeaponGObjInfo weaponGo)
	{
		foreach (KeyValuePair<int, string> item3 in _tbWeaponConfig.Effect)
		{
			if (weaponGo.mainWeapon.socketMap.m_SocketMap.Count != 0 && weaponGo.mainWeapon.socketMap.m_SocketMap.ContainsKey(item3.Value))
			{
				LobbyVFXGObjInfo item = MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(item3.Key);
				item.gObj.transform.SetParent(((Dictionary<string, Transform>)weaponGo.mainWeapon.socketMap.m_SocketMap).get_Item(item3.Value));
				item.gObj.transform.localPosition = Vector3.zero;
				item.gObj.transform.localEulerAngles = Vector3.zero;
				item.gObj.transform.localScale = Vector3.one;
				vfxList.Add(item);
			}
		}
		if (!weaponGo.bIsDual)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item4 in _tbWeaponConfig.EffectL)
		{
			if (weaponGo.dualWeapon.socketMap.m_SocketMap.Count != 0 && weaponGo.dualWeapon.socketMap.m_SocketMap.ContainsKey(item4.Value))
			{
				LobbyVFXGObjInfo item2 = MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(item4.Key);
				item2.gObj.transform.SetParent(((Dictionary<string, Transform>)weaponGo.dualWeapon.socketMap.m_SocketMap).get_Item(item4.Value));
				item2.gObj.transform.localPosition = Vector3.zero;
				item2.gObj.transform.localEulerAngles = Vector3.zero;
				item2.gObj.transform.localScale = Vector3.one;
				vfxList.Add(item2);
			}
		}
	}

	private void ClearWeaponAct()
	{
		if (_showTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_showTimerId);
			_showTimerId = 0u;
		}
		_lobbyMemberGObjInfo.role.SetMagicaClothOpen(open: true);
		MonoSingleton<LobbyFactory>.Instance.RecycleLobbyGobj(_lobbyMemberGObjInfo);
		for (int i = 0; i < lobbyVFXGObjInfo.Count; i++)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleVFXGObj(lobbyVFXGObjInfo.get_Item(i));
		}
		lobbyVFXGObjInfo.Clear();
	}

	private void RefreshContKillWeaponVFX()
	{
		if (_normalListIndex < 0)
		{
			monoData.goSkinKillDesc.SetActive(value: false);
			return;
		}
		RoleDetailsGoController.Instance.RefreshPureWeaponInfo(_roleId, _skinId);
		RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(_skinData.weaponVariant);
		List<int> effectList = new List<int>();
		foreach (KeyValuePair<int, Dictionary<int, string>> killPhase in _tbWeaponConfig.KillPhases)
		{
			effectList.Add(killPhase.Key);
		}
		int index = 0;
		if (!(_tbWeaponConfig.CyclingCD > 0f))
		{
			return;
		}
		_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			if (index < effectList.Count)
			{
				int key = effectList.get_Item(index);
				RoleDetailsGoController.Instance.UpdateWeaponVFX(_tbWeaponConfig.KillPhases.get_Item(key), showNormalVfx: false);
			}
			Signals.Get<RoleDetailWeaponStreakKillChanged>().Dispatch(index);
			RefreshCurWeaponKillDesc(index);
			index++;
			if (index >= RoleDetailsGoController.streakKillPhase)
			{
				index = 0;
			}
		}, 0f, -1, _tbWeaponConfig.CyclingCD);
	}

	private void RefreshCurWeaponKillDesc(int streakState)
	{
		monoData.goSkinKillDesc.SetActive(value: true);
		switch (streakState)
		{
		case 0:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakKillLanguageID.Default));
			break;
		case 1:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakKillLanguageID.DoubleKill));
			break;
		case 2:
			monoData.txtKillDesc.SetText(Util.EnumValue(StreakKillLanguageID.QuadraKill));
			break;
		}
	}

	private void ClearRefreshContKillWeaponVFX()
	{
		RemoveShowTimer();
		RoleDetailsGoController.Instance.UpdateWeaponVFX(null);
	}

	private void RefreshWeaponVFX()
	{
		if (_normalListIndex < 0 || _tbWeaponConfig.Effect.Count == 0)
		{
			return;
		}
		RoleDetailsGoController.Instance.RefreshPureWeaponInfo(_roleId, _skinId);
		RoleDetailsGoController.Instance.RefreshWeaponVariantInfo(_skinData.weaponVariant);
		RoleDetailsGoController.Instance.UpdateWeaponVFX(_tbWeaponConfig.Effect);
		if (_tbWeaponConfig.CyclingCD > 0f)
		{
			_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				RoleDetailsGoController.Instance.WeaponVFXPlay();
			}, 0f, -1, _tbWeaponConfig.CyclingCD);
		}
	}

	private void ClearWeaponVFX()
	{
		if (_showTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_showTimerId);
			_showTimerId = 0u;
		}
		RoleDetailsGoController.Instance.UpdateWeaponVFX(null);
	}

	private void RefreshWeaponTargetHitSPVFX()
	{
		if (_normalListIndex < 0)
		{
			return;
		}
		targetGo = new GameObject();
		FormationCamera performanceWeaponSkinTargetCameraData = TbFormationCamera.Instance.GetPerformanceWeaponSkinTargetCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(performanceWeaponSkinTargetCameraData, 0.5f);
		List<float> list = _tbWeaponConfig.Transform;
		Vector3 localPosition = Vector3.zero;
		Vector3 localEulerAngles = Vector3.zero;
		Vector3 localScale = Vector3.one;
		if (list != null && list.Count >= 3)
		{
			localPosition = new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2));
		}
		if (list != null && list.Count >= 6)
		{
			localEulerAngles = new Vector3(list.get_Item(3), list.get_Item(4), list.get_Item(5));
		}
		if (list != null && list.Count >= 9)
		{
			localScale = new Vector3(list.get_Item(6), list.get_Item(7), list.get_Item(8));
		}
		targetGo.transform.localPosition = localPosition;
		targetGo.transform.localEulerAngles = localEulerAngles;
		targetGo.transform.localScale = localScale;
		if (_tbWeaponConfig.CyclingCD > 0f)
		{
			_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				ShowHitVFX();
			}, 0f, -1, _tbWeaponConfig.CyclingCD);
		}
		else
		{
			ShowHitVFX();
		}
	}

	private void ShowHitVFX()
	{
		int index = 0;
		if (_spTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_spTimerId);
			_spTimerId = 0u;
		}
		for (int i = 0; i < lobbyVFXGObjInfo.Count; i++)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleVFXGObj(lobbyVFXGObjInfo.get_Item(i));
		}
		lobbyVFXGObjInfo.Clear();
		_spTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			foreach (KeyValuePair<int, string> item2 in _tbWeaponConfig.Effect)
			{
				LobbyVFXGObjInfo item = MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(item2.Key);
				item.gObj.transform.SetParent(targetGo.transform);
				item.gObj.transform.localPosition = Vector3.zero + hitVector3s[index % 3];
				item.gObj.transform.localEulerAngles = Vector3.zero;
				item.gObj.transform.localScale = Vector3.one;
				lobbyVFXGObjInfo.Add(item);
			}
			index++;
		}, 0f, 3, 0.3f);
	}

	private void RefreshWeaponTargetVFX()
	{
		if (_normalListIndex < 0)
		{
			return;
		}
		targetGo = new GameObject();
		FormationCamera performanceWeaponSkinTargetCameraData = TbFormationCamera.Instance.GetPerformanceWeaponSkinTargetCameraData();
		RoleDetailsGoController.Instance.SetCameraPos(performanceWeaponSkinTargetCameraData, 0.5f);
		List<float> list = _tbWeaponConfig.Transform;
		Vector3 localPosition = Vector3.zero;
		Vector3 localEulerAngles = Vector3.zero;
		Vector3 localScale = Vector3.one;
		if (list != null && list.Count >= 3)
		{
			localPosition = new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2));
		}
		if (list != null && list.Count >= 6)
		{
			localEulerAngles = new Vector3(list.get_Item(3), list.get_Item(4), list.get_Item(5));
		}
		if (list != null && list.Count >= 9)
		{
			localScale = new Vector3(list.get_Item(6), list.get_Item(7), list.get_Item(8));
		}
		targetGo.transform.localPosition = localPosition;
		targetGo.transform.localEulerAngles = localEulerAngles;
		targetGo.transform.localScale = localScale;
		foreach (KeyValuePair<int, string> item2 in _tbWeaponConfig.Effect)
		{
			LobbyVFXGObjInfo item = MonoSingleton<LobbyFactory>.Instance.PopVFXGObj(item2.Key);
			item.gObj.transform.SetParent(targetGo.transform);
			item.gObj.transform.localPosition = Vector3.zero;
			item.gObj.transform.localEulerAngles = Vector3.zero;
			item.gObj.transform.localScale = Vector3.one;
			lobbyVFXGObjInfo.Add(item);
		}
		if (lobbyVFXGObjInfo.Count <= 0 || !(_tbWeaponConfig.CyclingCD > 0f))
		{
			return;
		}
		_showTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			for (int i = 0; i < lobbyVFXGObjInfo.Count; i++)
			{
				lobbyVFXGObjInfo.get_Item(i).gObj.GetComponent<VFXBase>().ReplayVFX();
			}
		}, 0f, -1, _tbWeaponConfig.CyclingCD);
	}

	private void ClearWeaponTargetVFX()
	{
		if (_spTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_spTimerId);
			_spTimerId = 0u;
		}
		if (_showTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_showTimerId);
			_showTimerId = 0u;
		}
		for (int i = 0; i < lobbyVFXGObjInfo.Count; i++)
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleVFXGObj(lobbyVFXGObjInfo.get_Item(i));
		}
		lobbyVFXGObjInfo.Clear();
		if (targetGo != null)
		{
			UnityEngine.Object.Destroy(targetGo);
			targetGo = null;
		}
	}

	private void KillFeedBackTimerCallBack()
	{
		if (++_streakKillNum > 5)
		{
			_streakKillNum = 1u;
		}
		_killFeedBackManager.PlayLobbyKillFeedback(_skinId, _streakKillNum, monoData.transKillFeedBack as RectTransform);
	}

	private void RemoveShowTimer()
	{
		if (_showTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_showTimerId);
			_showTimerId = 0u;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsPerformanceWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
