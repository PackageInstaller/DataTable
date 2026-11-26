using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageMOD")]
public class PageCreatePlayer : Page, IUpdateSystem, IEscSystem, IUISystem, ICheckable
{
	private enum Sex
	{
		Female,
		Male
	}

	private enum CreatePlayerUploadState
	{
		Idle,
		Pending,
		Sent,
		Done
	}

	private CreatePlayerUploadState _uploadState;

	private int _uploadSeq;

	private bool _pageClosed;

	private bool _isNewPlayer;

	private CreatePlayerHelper _timelineCtrl;

	private bool _isSelect;

	private int _curSex;

	private bool _capturing;

	private bool _canClick = true;

	private string _name = string.Empty;

	private bool _inputed;

	private bool _canAllClick = true;

	private CameraClearFlags _flagCache = CameraClearFlags.Nothing;

	private Canvas sceneNode;

	private RectTransform moduleName;

	private RectTransform notConfirm;

	private LButton btnConfirm;

	private LButton btnSelectMale;

	private LButton btnSelectFemale;

	private Animator _animator;

	private float malePosX;

	private float femalePosX;

	private float maleSizeX;

	private float femaleSizeX;

	private TimerComponent m_timer;

	public ModuleCommonTop moduleCommonTop { get; private set; }

	public void OnEsc()
	{
		if (!_isNewPlayer)
		{
			UIManager.Close("pageMOD");
		}
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			return false;
		}
		return true;
	}

	public override void Created()
	{
		UISceneManager.SetSceneVisible();
		m_timer = AddComponent<TimerComponent>();
		moduleCommonTop = AddModule<ModuleCommonTop, GameObject>(this, bind.GetComponent<RectTransform>("moduleCommonTop").gameObject);
		RegisterShortCutKey();
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		sceneNode = bind.GetComponent<Canvas>("SceneNode");
		btnSelectMale = bind.GetComponent<LButton>("btnSelectMale");
		btnSelectFemale = bind.GetComponent<LButton>("btnSelectFemale");
		LuaTable table = LuaShitManager.GetTable("L_PlayerStore");
		_isNewPlayer = table.DoFunc<bool>("getIsNewPlayer");
		if (!_isNewPlayer)
		{
			_curSex = AzurWorld.avatarMgr.GetSelfData().Sex;
		}
		_pageClosed = false;
		_uploadState = CreatePlayerUploadState.Idle;
		sceneNode.transform.parent = null;
		sceneNode.worldCamera = CameraManager.mainCamera;
		sceneNode.transform.localScale = Vector3.one;
		sceneNode.transform.position = UIManager.SceneLoadDefaultPosition;
		_timelineCtrl = bind.GetComponent<CreatePlayerHelper>("TimelineController");
		_flagCache = CameraManager.mainCamera.clearFlags;
		CameraManager.mainCamera.clearFlags = CameraClearFlags.Skybox;
		_timelineCtrl.AddTimelineCb(CreatePlayerState.Female2Male, (PlayableDirector pd) =>
		{
			_canAllClick = true;
			btnSelectFemale.gameObject.SetActive(value: true);
		});
		_timelineCtrl.AddTimelineCb(CreatePlayerState.SelectMale, (PlayableDirector pd) =>
		{
			_canAllClick = true;
			btnSelectFemale.gameObject.SetActive(value: true);
		});
		_timelineCtrl.AddTimelineCb(CreatePlayerState.Male2Female, (PlayableDirector pd) =>
		{
			_canAllClick = true;
			btnSelectMale.gameObject.SetActive(value: true);
		});
		_timelineCtrl.AddTimelineCb(CreatePlayerState.SelectFemale, (PlayableDirector pd) =>
		{
			_canAllClick = true;
			btnSelectMale.gameObject.SetActive(value: true);
		});
		_timelineCtrl.AddTimelineCb(CreatePlayerState.MainInterface, (PlayableDirector pd) =>
		{
			bind.GetComponent<Transform>("effectIn").gameObject.SetActive(value: false);
			btnSelectFemale.gameObject.SetActive(value: true);
			btnSelectMale.gameObject.SetActive(value: true);
		});
		bool openInterim = LoginManager.GetOpenInterim();
		if (_isNewPlayer && !openInterim)
		{
			AudioManager.PlayBackground("Play_Music_Dressing", 0L);
		}
		else
		{
			AudioManager.Play("Play_Music_Dressing");
		}
		AddShortKeyFlag();
		UISceneManager.SetUISceneEntryType(EUISceneType.CreatePlayer);
	}

	public override void OnShow()
	{
		base.OnShow();
		UISceneManager.SetUISceneEntryType(EUISceneType.CreatePlayer);
		m_timer.AddTimerOnce("initMaskTimer", (float deltaTime) =>
		{
			if (_isNewPlayer)
			{
				_timelineCtrl.PlayTimeline(CreatePlayerState.MainInterface);
				bind.GetComponent<RectTransform>("moduleCommonTop").gameObject.SetActive(value: false);
				AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
				m_timer.AddTimerOnce("timelineEffect", (float num) =>
				{
					bind.GetComponent<Transform>("effectLoop").gameObject.SetActive(value: true);
				}, 1f);
			}
			else
			{
				bind.GetComponent<Transform>("effectIn").gameObject.SetActive(value: false);
				bind.GetComponent<Transform>("effectLoop").gameObject.SetActive(value: true);
				bind.GetComponent<RectTransform>("fxMale").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("fxFemale").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("moduleCommonTop").gameObject.SetActive(value: true);
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				string value = TDWordsTable.GetValue("notice_pageBigMap_02");
				luaTable.Set("name", value);
				luaTable.Set<string, Action>("closeCurPage", () =>
				{
					UIManager.Close("pageMOD");
				});
				moduleCommonTop.scriptObject.DoAction("initModule", luaTable);
				bind.GetComponent<RectTransform>("moduleCommonTop").GetComponent<Animation>().Play("anim_commontop_show");
				luaTable.Dispose();
				_isSelect = true;
				_canClick = false;
				if (_curSex == 1)
				{
					_timelineCtrl.AddTimelineCb(CreatePlayerState.SelectMale, (PlayableDirector pd) =>
					{
						bind.GetComponent<Animator>("moduleMale").Play("In");
						_canClick = true;
					});
					_timelineCtrl.PlayTimeline(CreatePlayerState.SelectMale);
					StartNameStep(Sex.Male);
					btnSelectFemale.gameObject.SetActive(value: true);
				}
				else
				{
					_timelineCtrl.AddTimelineCb(CreatePlayerState.SelectFemale, (PlayableDirector pd) =>
					{
						bind.GetComponent<Animator>("moduleFemale").Play("In");
						_canClick = true;
					});
					_timelineCtrl.PlayTimeline(CreatePlayerState.SelectFemale);
					StartNameStep(Sex.Female);
					btnSelectMale.gameObject.SetActive(value: true);
				}
			}
			bind.GetComponent<RectTransform>("HideAll").gameObject.SetActive(value: false);
			RefreshBottomGamepadShortcuts(null);
		}, 0.05f);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UIManager.GetPage("pageMainCity")?.gameObject.ActiveTrans(isActive: false);
		bind.GetComponent<LTMPInputField>("TxtName").onValueChanged.AddListener(OnNameChange);
		bind.GetComponent<LTMPInputField>("TxtNameFemale").onValueChanged.AddListener(OnNameChange);
		bind.GetComponent<LButton>("btnConfirm").onClick.AddListener(() =>
		{
			if (_curSex == 1)
			{
				OnClickBtnConfirm();
			}
		});
		bind.GetComponent<LButton>("btnConfirmFemale").onClick.AddListener(() =>
		{
			if (_curSex == 2)
			{
				OnClickBtnConfirm();
			}
		});
		bind.GetComponent<LButton>("btnConfirm").onPointerEnter.AddListener(() =>
		{
			AudioManager.Play("Play_Music_Dressing_Confirm_Glide");
		});
		bind.GetComponent<LButton>("btnConfirmFemale").onPointerEnter.AddListener(() =>
		{
			AudioManager.Play("Play_Music_Dressing_Confirm_Glide");
		});
		btnSelectMale.onClick.AddListener(OnClickSelectMale);
		btnSelectFemale.onClick.AddListener(OnClickSelectFemale);
		bind.GetComponent<LButton>("btnRandom").onClick.AddListener(OnClickRandom);
		bind.GetComponent<LButton>("btnRandomFemale").onClick.AddListener(OnClickRandom);
		bind.GetComponent<LTMPInputField>("TxtName").onSelect.AddListener((string str) =>
		{
			if (_canAllClick)
			{
				bind.GetComponent<Animator>("moduleMale").Play("Input");
			}
			RefreshBottomGamepadShortcuts(true);
		});
		bind.GetComponent<LTMPInputField>("TxtNameFemale").onSelect.AddListener((string str) =>
		{
			if (_canAllClick)
			{
				bind.GetComponent<Animator>("moduleFemale").Play("Input");
			}
			RefreshBottomGamepadShortcuts(true);
		});
		bind.GetComponent<LTMPInputField>("TxtName").onDeselect.AddListener((string str) =>
		{
			RefreshBottomGamepadShortcuts(false);
		});
		bind.GetComponent<LTMPInputField>("TxtNameFemale").onDeselect.AddListener((string str) =>
		{
			RefreshBottomGamepadShortcuts(false);
		});
		bind.GetComponent<RectTransform>("ModuleName").gameObject.SetActive(value: false);
		bind.GetComponent<RectTransform>("notConfirm").gameObject.SetActive(value: false);
		bind.GetComponent<LButton>("btnConfirm").gameObject.SetActive(value: false);
		bind.GetComponent<RectTransform>("ModuleNameFemale").gameObject.SetActive(value: false);
		bind.GetComponent<RectTransform>("notConfirmFemale").gameObject.SetActive(value: false);
		bind.GetComponent<LButton>("btnConfirmFemale").gameObject.SetActive(value: false);
		btnSelectFemale.gameObject.SetActive(value: false);
		btnSelectMale.gameObject.SetActive(value: false);
		malePosX = btnSelectMale.gameObject.GetComponent<RectTransform>().anchoredPosition.x;
		maleSizeX = btnSelectMale.gameObject.GetComponent<RectTransform>().sizeDelta.x;
		femalePosX = btnSelectFemale.gameObject.GetComponent<RectTransform>().anchoredPosition.x;
		femaleSizeX = btnSelectFemale.gameObject.GetComponent<RectTransform>().sizeDelta.x;
		LuaShitManager.LoadingManager.DoAction("closeLoading");
		AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_Enter");
	}

	public override void OnClose()
	{
		_pageClosed = true;
		TryUploadCustomData("pageClose");
		CameraManager.mainCamera.clearFlags = _flagCache;
		sceneNode.transform.parent = gameObject.transform;
		bind.GetComponent<LTMPInputField>("TxtName").onValueChanged.RemoveListener(OnNameChange);
		bind.GetComponent<LTMPInputField>("TxtNameFemale").onValueChanged.RemoveListener(OnNameChange);
		bind.GetComponent<LButton>("btnConfirm").onClick.RemoveAllListeners();
		bind.GetComponent<LButton>("btnConfirmFemale").onClick.RemoveAllListeners();
		btnSelectMale.onClick.RemoveListener(OnClickSelectMale);
		btnSelectFemale.onClick.RemoveListener(OnClickSelectFemale);
		bool openInterim = LoginManager.GetOpenInterim();
		if (!_isNewPlayer | openInterim)
		{
			AudioManager.Play("Stop_Music_Dressing");
		}
		UnregisterShortCutKey();
		ClearShortKeyFlag();
		base.OnClose();
	}

	public override void Destroy()
	{
		_pageClosed = true;
		TryUploadCustomData("destroy");
		base.Destroy();
		UISceneManager.SetSceneVisible();
	}

	private void OnClickRandom()
	{
		if (_canAllClick)
		{
			if (_curSex == 1)
			{
				Animation component = bind.GetComponent<LButton>("btnRandom").transform.parent.gameObject.GetComponent<Animation>();
				component.Stop();
				component.Play("anim_createplayer_btn");
			}
			else
			{
				Animation component2 = bind.GetComponent<LButton>("btnRandomFemale").transform.parent.gameObject.GetComponent<Animation>();
				component2.Stop();
				component2.Play("anim_createplayer_btn");
			}
			_name = TDRandomNameTable.GetOneRandomName();
			bind.GetComponent<LTMPInputField>("TxtName").text = _name;
			bind.GetComponent<LTMPInputField>("TxtNameFemale").text = _name;
			AudioManager.Play("Play_SFX_System_UI_Dressing_Dice_Click");
		}
	}

	private void OnClickBtnConfirm()
	{
		if (!_canClick || !_canAllClick)
		{
			return;
		}
		AudioManager.Play("Play_Music_Dressing_Confirm_Click");
		_name = ((_curSex == 1) ? bind.GetComponent<LTMPInputField>("TxtName").text : bind.GetComponent<LTMPInputField>("TxtNameFemale").text);
		if (_isNewPlayer && _name.Length <= 0)
		{
			string value = TDWordsTable.GetValue("notice_makeplayer_emptyname");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		int count = Regex.Matches(_name, "[0-9]").Count;
		int num = Regex.Matches(_name, "\\p{Nd}").Count - count;
		if (_isNewPlayer && count + num * 2 > 6)
		{
			string value2 = TDWordsTable.GetValue("notice_createplayer_name_max_number_limit");
			AzurWorld.FlymsgManager.ShowNormalMsg(value2);
			return;
		}
		bind.GetComponent<LTMPInputField>("TxtName").onSelect.RemoveAllListeners();
		bind.GetComponent<LTMPInputField>("TxtNameFemale").onSelect.RemoveAllListeners();
		btnSelectMale.gameObject.SetActive(value: false);
		btnSelectFemale.gameObject.SetActive(value: false);
		CreatePlayerState state = CreatePlayerState.EnterFemale;
		_animator = bind.GetComponent<Animator>("moduleFemale");
		if (_curSex == 1)
		{
			state = CreatePlayerState.EnterMale;
			_animator = bind.GetComponent<Animator>("moduleMale");
		}
		if (_isNewPlayer)
		{
			_uploadSeq++;
			CSChangeName cSChangeName = ProtoFactory.Get<CSChangeName>();
			cSChangeName.name = Encoding.UTF8.GetBytes(_name);
			cSChangeName.check = 1u;
			NetManager.SendMessage(CSProtoIDType.CSProtoChangeName, cSChangeName, (int errorCode, object rspData) =>
			{
				if (errorCode == 0)
				{
					GameUtil.LogClientADEvent("naming_complete");
					SetSdkInfo();
					_uploadState = CreatePlayerUploadState.Pending;
					_animator.Play("Out");
					AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_In_L2");
					_timelineCtrl.AddTimelineCb(state, OnEnterTimelineEnd);
					_timelineCtrl.PlayTimeline(state);
				}
				else
				{
					if (_curSex == 1)
					{
						btnSelectFemale.gameObject.SetActive(value: true);
					}
					else
					{
						btnSelectMale.gameObject.SetActive(value: true);
					}
					string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(errorCode);
					AzurWorld.FlymsgManager.ShowNormalMsg(nameByErrCode);
					_canClick = true;
				}
			});
		}
		else
		{
			_timelineCtrl.AddTimelineCb(state, (PlayableDirector pd) =>
			{
				bind.GetComponent<RectTransform>("HideAll").gameObject.SetActive(value: true);
				PageCustomPlayerParams pageCustomPlayerParams = new PageCustomPlayerParams();
				_timelineCtrl.gameObject.ActiveTrans(isActive: false);
				pageCustomPlayerParams.sex = _curSex;
				UIManager.Open("pageCustomPlayer", pageCustomPlayerParams, (bool isSucc) =>
				{
					if (isSucc)
					{
						sceneNode.transform.parent = gameObject.transform;
						UIManager.Close("pageMOD");
					}
				});
			});
			_timelineCtrl.PlayTimeline(state);
		}
		_canClick = false;
	}

	private void ReqPlayerCustomData()
	{
		int sex = ((_curSex < 1) ? 2 : _curSex);
		AvatarData defaultData = AzurWorld.avatarMgr.GetDefaultData(sex);
		CSPlayerCustomData cSPlayerCustomData = ProtoFactory.Get<CSPlayerCustomData>();
		cSPlayerCustomData.name = Encoding.UTF8.GetBytes(_name);
		cSPlayerCustomData.wardrobeInfo = StoreManager.GetStore<ModStore>().GetCaptureInfo(defaultData, new Dictionary<string, string>(), "");
		int uploadSeq = _uploadSeq;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerCustomData, cSPlayerCustomData, (int errorCode, object rspData) =>
		{
			if (uploadSeq == _uploadSeq)
			{
				if (errorCode == 0)
				{
					OnPlayerCustomDataSuccess();
				}
				else
				{
					OnPlayerCustomDataFail();
				}
			}
		});
	}

	private void TryUploadCustomData(string reason)
	{
		if (_uploadState == CreatePlayerUploadState.Pending)
		{
			_uploadState = CreatePlayerUploadState.Sent;
			ReqPlayerCustomData();
		}
	}

	private void OnEnterTimelineEnd(PlayableDirector pd)
	{
		pd.stopped -= OnEnterTimelineEnd;
		bind.GetComponent<RectTransform>("HideAll").gameObject.SetActive(value: true);
		TryUploadCustomData("timelineEnd");
	}

	private void OnPlayerCustomDataSuccess()
	{
		_uploadState = CreatePlayerUploadState.Done;
		GameUtil.LogClientADEvent("role_create");
		if (!_pageClosed)
		{
			sceneNode.transform.parent = gameObject.transform;
			UIManager.Close("pageMOD");
			CameraManager.mainCamera.GetComponent<CinemachineBrain>().ManualUpdate();
			if (AzurWorld.Instance.CurWorldId < 0)
			{
				int nextWorldId = (LoginManager.GetOpenInterim() ? AzurWorld.proxyCenter.defaultSceneId : TDGameTable.GetDataByDefaultInt("SKIP_PRELUDE_SWITCHSCENE_ID", 251));
				AzurWorld.proxyCenter.RequestTransfer(nextWorldId);
			}
		}
	}

	private void OnPlayerCustomDataFail()
	{
		_uploadState = CreatePlayerUploadState.Pending;
		if (!_pageClosed)
		{
			bind.GetComponent<RectTransform>("HideAll").gameObject.SetActive(value: false);
			if (_curSex == 1)
			{
				btnSelectFemale.gameObject.SetActive(value: true);
			}
			else
			{
				btnSelectMale.gameObject.SetActive(value: true);
			}
			_animator.Play("In");
			_canClick = true;
		}
	}

	private void SetSdkInfo()
	{
		string apiArgs = MJMiniJsonMapper.Serialize(new Dictionary<string, object>
		{
			["roleId"] = AzurWorld.playerMgr.myPlayerId,
			["roleName"] = _name,
			["roleLevel"] = AzurWorld.playerMgr.myPlayerData.baseInfoData.level
		});
		MJSDKManager.SetData(EMJSDKParamType.ESDKCreateRole, apiArgs);
		MJSDKManager.SetData(EMJSDKParamType.ESDKEnterServer, apiArgs);
	}

	private void OnClickSelectMale()
	{
		_canAllClick = false;
		btnSelectMale.gameObject.SetActive(value: false);
		btnSelectFemale.gameObject.SetActive(value: false);
		if (_isSelect)
		{
			_timelineCtrl.PlayTimeline(CreatePlayerState.Female2Male);
			AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_Turn");
			bind.GetComponent<Animator>("moduleFemale").Play("Out");
		}
		else
		{
			_timelineCtrl.PlayTimeline(CreatePlayerState.SelectMale);
			AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_In_L1");
		}
		StartNameStep(Sex.Male);
		_isSelect = true;
		_curSex = 1;
		if (EventSystem.current.currentSelectedGameObject != null)
		{
			SelectNameInputField();
		}
		RefreshBottomGamepadShortcuts(null);
	}

	private void OnClickSelectFemale()
	{
		_canAllClick = false;
		btnSelectFemale.gameObject.SetActive(value: false);
		btnSelectMale.gameObject.SetActive(value: false);
		if (_isSelect)
		{
			_timelineCtrl.PlayTimeline(CreatePlayerState.Male2Female);
			AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_Turn");
			bind.GetComponent<Animator>("moduleMale").Play("Out");
		}
		else
		{
			_timelineCtrl.PlayTimeline(CreatePlayerState.SelectFemale);
			AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_In_L1");
		}
		StartNameStep(Sex.Female);
		_isSelect = true;
		_curSex = 2;
		if (EventSystem.current.currentSelectedGameObject != null)
		{
			SelectNameInputField();
		}
		RefreshBottomGamepadShortcuts(null);
	}

	private void OnNameChange(string nameString)
	{
		if (!_inputed && nameString.Length > 0)
		{
			if (_curSex == 1)
			{
				bind.GetComponent<Animator>("moduleMale").Play("Comp");
			}
			else
			{
				bind.GetComponent<Animator>("moduleFemale").Play("Comp");
			}
			AudioManager.Play("Play_SFX_System_UI_Dressing_Naming");
			bind.GetComponent<LButton>("btnConfirm").gameObject.SetActive(value: true);
			bind.GetComponent<LButton>("btnConfirmFemale").gameObject.SetActive(value: true);
			RuntimeAnimatorController runtimeAnimatorController = bind.GetComponent<Animator>("moduleFemale").runtimeAnimatorController;
			float interval = 0f;
			AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
			foreach (AnimationClip animationClip in animationClips)
			{
				if (animationClip.name == "Comp")
				{
					interval = animationClip.length;
					break;
				}
			}
			m_timer.AddTimerOnce("clipComp", (float deltaTime) =>
			{
				bind.GetComponent<RectTransform>("notConfirm").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("notConfirmFemale").gameObject.SetActive(value: false);
			}, interval);
			_inputed = true;
		}
		int characterLimit = bind.GetComponent<LTMPInputField>("TxtName").characterLimit;
		bind.GetComponent<LTMPInputField>("TxtName").text = LTextMeshProUtilty.UnicodeWhiteFilterWithFullWidthLength(bind.GetComponent<LTMPInputField>("TxtName").text, characterLimit, 1);
		bind.GetComponent<LTMPInputField>("TxtNameFemale").text = LTextMeshProUtilty.UnicodeWhiteFilterWithFullWidthLength(bind.GetComponent<LTMPInputField>("TxtNameFemale").text, characterLimit, 1);
	}

	private void StartNameStep(Sex sex)
	{
		RectTransform component = btnSelectMale.gameObject.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(-2f * malePosX, component.anchoredPosition.y);
		component.sizeDelta = new Vector2(2f * maleSizeX, component.sizeDelta.y);
		RectTransform component2 = btnSelectFemale.gameObject.GetComponent<RectTransform>();
		component2.anchoredPosition = new Vector2(-2f * femalePosX, component2.anchoredPosition.y);
		component2.sizeDelta = new Vector2(2f * femaleSizeX, component2.sizeDelta.y);
		if (sex == Sex.Male)
		{
			bind.GetComponent<LTMPInputField>("TxtName").text = bind.GetComponent<LTMPInputField>("TxtNameFemale").text;
			bind.GetComponent<Animator>("moduleMale").gameObject.SetActive(value: true);
			RuntimeAnimatorController runtimeAnimatorController = bind.GetComponent<Animator>("moduleFemale").runtimeAnimatorController;
			float interval = 0f;
			AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
			foreach (AnimationClip animationClip in animationClips)
			{
				if (animationClip.name == "Out")
				{
					interval = animationClip.length;
					break;
				}
			}
			m_timer.AddTimerOnce("clipOut", (float deltaTime) =>
			{
			}, interval);
			_animator = bind.GetComponent<Animator>("moduleMale");
			moduleName = bind.GetComponent<RectTransform>("ModuleName");
			notConfirm = bind.GetComponent<RectTransform>("notConfirm");
			btnConfirm = bind.GetComponent<LButton>("btnConfirm");
		}
		else
		{
			bind.GetComponent<LTMPInputField>("TxtNameFemale").text = bind.GetComponent<LTMPInputField>("TxtName").text;
			bind.GetComponent<Animator>("moduleFemale").gameObject.SetActive(value: true);
			RuntimeAnimatorController runtimeAnimatorController2 = bind.GetComponent<Animator>("moduleFemale").runtimeAnimatorController;
			float interval2 = 0f;
			AnimationClip[] animationClips = runtimeAnimatorController2.animationClips;
			foreach (AnimationClip animationClip2 in animationClips)
			{
				if (animationClip2.name == "Out")
				{
					interval2 = animationClip2.length;
					break;
				}
			}
			m_timer.AddTimerOnce("clipOut", (float deltaTime) =>
			{
			}, interval2);
			_animator = bind.GetComponent<Animator>("moduleFemale");
			moduleName = bind.GetComponent<RectTransform>("ModuleNameFemale");
			notConfirm = bind.GetComponent<RectTransform>("notConfirmFemale");
			btnConfirm = bind.GetComponent<LButton>("btnConfirmFemale");
		}
		RefreshShortKeyFlag(sex);
		if (_isNewPlayer)
		{
			moduleName.gameObject.SetActive(value: true);
			if (!_inputed && bind.GetComponent<LTMPInputField>("TxtName").text.Length == 0)
			{
				notConfirm.gameObject.SetActive(value: true);
				btnConfirm.gameObject.SetActive(value: false);
			}
			_ = 1;
		}
		else
		{
			moduleName.gameObject.SetActive(value: false);
			notConfirm.gameObject.SetActive(value: false);
			btnConfirm.gameObject.SetActive(value: true);
			_ = 1;
		}
	}

	private void SelectNameInputField()
	{
		LTMPInputField lTMPInputField = null;
		switch (_curSex)
		{
		case 1:
			lTMPInputField = bind.GetComponent<LTMPInputField>("TxtName");
			break;
		case 2:
			lTMPInputField = bind.GetComponent<LTMPInputField>("TxtNameFemale");
			break;
		}
		if (lTMPInputField != null && lTMPInputField.gameObject.activeInHierarchy)
		{
			lTMPInputField.Select();
		}
	}

	private void OnEventSelectLeft(bool isPress)
	{
		if (!_canAllClick)
		{
			return;
		}
		switch (_curSex)
		{
		case 1:
			if (btnSelectFemale != null && btnSelectFemale.gameObject.activeInHierarchy)
			{
				OnClickSelectFemale();
			}
			break;
		default:
			if (btnSelectMale != null && btnSelectMale.gameObject.activeInHierarchy)
			{
				OnClickSelectMale();
			}
			break;
		case 2:
			break;
		}
	}

	private void OnEventSelectRight(bool isPress)
	{
		if (!_canAllClick)
		{
			return;
		}
		switch (_curSex)
		{
		case 2:
			if (btnSelectMale != null && btnSelectMale.gameObject.activeInHierarchy)
			{
				OnClickSelectMale();
			}
			break;
		default:
			if (btnSelectFemale != null && btnSelectFemale.gameObject.activeInHierarchy)
			{
				OnClickSelectFemale();
			}
			break;
		case 1:
			break;
		}
	}

	private void OnEventRandomName(bool isPress)
	{
		if (_canAllClick)
		{
			LButton lButton = null;
			switch (_curSex)
			{
			case 1:
				lButton = bind.GetComponent<LButton>("btnRandom");
				break;
			case 2:
				lButton = bind.GetComponent<LButton>("btnRandomFemale");
				break;
			}
			if (lButton != null && lButton.gameObject.activeInHierarchy)
			{
				OnClickRandom();
			}
		}
	}

	private void OnEventEnterName(bool isPress)
	{
		if (_canAllClick)
		{
			SelectNameInputField();
		}
	}

	private void OnEventReturn(bool isPress)
	{
		if (_canAllClick)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	private void OnEventConfirm(bool isPress)
	{
		if (_canAllClick)
		{
			LButton lButton = null;
			switch (_curSex)
			{
			case 1:
				lButton = bind.GetComponent<LButton>("btnConfirm");
				break;
			case 2:
				lButton = bind.GetComponent<LButton>("btnConfirmFemale");
				break;
			}
			if (lButton != null && lButton.gameObject.activeInHierarchy)
			{
				OnClickBtnConfirm();
			}
		}
	}

	private void RegisterShortCutKey()
	{
		InputManager.AddKeyListener(EInputKeyType.EPlayerCreationSelectLeft, OnEventSelectLeft);
		InputManager.AddKeyListener(EInputKeyType.EPlayerCreationSelectRight, OnEventSelectRight);
		InputManager.AddKeyListener(EInputKeyType.EPlayerCreationRandomName, OnEventRandomName);
		InputManager.AddKeyListener(EInputKeyType.EPlayerCreationEnterName, OnEventEnterName);
		InputManager.AddKeyListener(EInputKeyType.EPlayerCreationReturn, OnEventReturn);
		InputManager.AddKeyListener(EInputKeyType.EPlayerCreationConfirm, OnEventConfirm);
	}

	private void UnregisterShortCutKey()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EPlayerCreationSelectLeft, OnEventSelectLeft);
		InputManager.RemoveKeyListener(EInputKeyType.EPlayerCreationSelectRight, OnEventSelectRight);
		InputManager.RemoveKeyListener(EInputKeyType.EPlayerCreationRandomName, OnEventRandomName);
		InputManager.RemoveKeyListener(EInputKeyType.EPlayerCreationEnterName, OnEventEnterName);
		InputManager.RemoveKeyListener(EInputKeyType.EPlayerCreationReturn, OnEventReturn);
		InputManager.RemoveKeyListener(EInputKeyType.EPlayerCreationConfirm, OnEventConfirm);
	}

	private void RefreshShortKeyFlag(Sex sex)
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		if (isPcPlatformForUI || (isMobilePlatformForUI & isEnableGamePad))
		{
			LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, "PageMOD_RandomName", LuaCallMode.Self);
			LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, "PageMOD_EnterName", LuaCallMode.Self);
			LuaShitManager.ShortCutManager.DoAction("removeShortKeyFlag", (object)this, "PageMOD_Confirm", LuaCallMode.Self);
			LButton component = bind.GetComponent<LButton>((sex == Sex.Male) ? "btnRandom" : "btnRandomFemale");
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "PageMOD_RandomName", 5, component.transform.parent.transform as RectTransform, component.transform.localPosition.xy() + new Vector2(0f, -60f), 1f, LuaCallMode.Self);
			LTMPInputField component2 = bind.GetComponent<LTMPInputField>((sex == Sex.Male) ? "TxtName" : "TxtNameFemale");
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "PageMOD_EnterName", 5, component2.transform as RectTransform, new Vector2((sex == Sex.Male) ? (-150) : 150, -60f), 1f, LuaCallMode.Self);
			if (btnConfirm != null)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "PageMOD_Confirm", 5, btnConfirm.transform as RectTransform, new Vector2(0f, -60f), 1f, LuaCallMode.Self);
			}
		}
	}

	private void RefreshBottomGamepadShortcuts(bool? showReturn)
	{
		if (gameObject.TryGetComponent<UIInputActionBinding>(out var _))
		{
			string text = "";
			LTMPInputField lTMPInputField = null;
			new List<EInputKeyType>();
			switch (_curSex)
			{
			case 1:
				lTMPInputField = bind.GetComponent<LTMPInputField>("TxtName");
				text = "SelectLeft";
				break;
			case 2:
				lTMPInputField = bind.GetComponent<LTMPInputField>("TxtNameFemale");
				text = "SelectRight";
				break;
			default:
				text = "SelectLeft;SelectRight";
				break;
			}
			if ((showReturn.HasValue && showReturn.Value) || (!showReturn.HasValue && lTMPInputField != null && EventSystem.current.currentSelectedGameObject == lTMPInputField.gameObject))
			{
				text += ";Return";
			}
			if (text != "")
			{
				BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
				{
					moduleOrPageName = name,
					changeGroupName = text
				};
				ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
			}
		}
	}

	private void AddShortKeyFlag()
	{
	}

	private void ClearShortKeyFlag()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}
}
