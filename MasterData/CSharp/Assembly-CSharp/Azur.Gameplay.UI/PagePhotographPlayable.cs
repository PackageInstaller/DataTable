using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePhotographPlayable")]
public class PagePhotographPlayable : PagePhotograph, IUpdateSystem
{
	private const int RegionPhotoTimesCondId = 13033;

	private const string IndicatorAngle = "indicatorAngle";

	private const string ACTIVE_TARGET_NODE = "targetNode";

	private const string ACTIVE_TARGET_SUCCESS_NODE = "targetSuccessNode";

	private const string ACTIVE_TARGET_SUCCESS_NODE_ANI = "targetSuccessAni";

	private const string ACTIVE_TARGET_FOCUS_BG = "TEMP_focus_mask";

	private const string SFX_CAMERA_DOT_CLICK = "Play_SFX_System_UI_General_Icon_Dot_Click_L4";

	private const string SFX_VIEW_SWITCH = "Play_SFX_World_GPO_Puzzle_XMQY_ViewSwitch";

	private const string SFX_FOCUS_START = "Play_SFX_World_GPO_Puzzle_XMQY_Focus_Start";

	private const string SFX_FOCUS_STOP = "Play_SFX_World_GPO_Puzzle_XMQY_Focus_Stop";

	private const string SFX_DISCOVERY = "Play_SFX_World_GPO_Puzzle_XMQY_Discovery";

	private const string SFX_CAPTURE = "Play_SFX_System_UI_Photograph_Take";

	private int m_PlayableId;

	private readonly List<int> m_PlayableObjectIds = new List<int>();

	private readonly List<float> m_CameraAngles = new List<float>();

	private readonly List<float> m_CameraOffsets = new List<float>();

	private readonly List<float> m_CameraFovRanges = new List<float>();

	private readonly List<float> m_OtherParams = new List<float>();

	private int m_PlayableObjectIndex;

	private bool m_IsSearchTarget;

	private bool m_IsInTarget;

	private bool m_IsRecord;

	private bool m_CameraValid;

	private GameObject m_TargetGo;

	private Action<bool> m_PhotoCallback;

	private Action<bool> m_TargetAlertCallback;

	private bool? m_LastTargetAlertState;

	protected override int m_ViewIndex => m_PlayableObjectIndex;

	public override void Created()
	{
		base.Created();
	}

	public override void OnPreOpen()
	{
		ResetPlayableData();
		if (options is PagePhotographPlayableOption pagePhotographPlayableOption)
		{
			m_PlayableId = pagePhotographPlayableOption.playableId;
			m_PlayableObjectIds.AddRange(pagePhotographPlayableOption.playableObjectList);
			m_CameraAngles.AddRange(pagePhotographPlayableOption.cameraAngleList);
			m_CameraOffsets.AddRange(pagePhotographPlayableOption.cameraOffsetList);
			m_CameraFovRanges.AddRange(pagePhotographPlayableOption.cameraFovRangeList);
			m_OtherParams.AddRange(pagePhotographPlayableOption.otherParams);
			m_IsSearchTarget = pagePhotographPlayableOption.isSearchTarget;
			m_TargetGo = pagePhotographPlayableOption.targetGo;
			m_PhotoCallback = pagePhotographPlayableOption.photoCallback;
			m_TargetAlertCallback = pagePhotographPlayableOption.targetAlertCallback;
		}
		base.OnPreOpen();
		if (options is PagePhotographPlayableOption pagePhotographPlayableOption2)
		{
			bind.SetString("txt_inRangeTip", GetWords(pagePhotographPlayableOption2.keyInRange));
			bind.SetString("txt_outRangeTip", GetWords(pagePhotographPlayableOption2.keyOutRange));
			bind.SetString("txt_title", TDWordsTable.GetValue("residual_code_pagephotographplayable_01"));
			bind.SetBool("targetSearchTipNode", m_IsSearchTarget);
			bind.SetBool("targetSuccessNode", val: false);
			bind.SetBool("targetSuccessAni", val: false);
			bind.SetBool("TEMP_focus_mask", val: false);
			bind.SetBool("targetAniActive", val: false);
		}
		Page page = UIManager.GetPage(pageName);
		if (page != null)
		{
			page.overrideInputMap = EInputMapType.PagePhotoTask;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		DispatchTargetAlert(isAlert: false);
		if (!m_IsRecord)
		{
			DispatchPhotoResult(success: false);
		}
		ResetPlayableData();
	}

	public void OnUpdate(float time)
	{
		if (m_IsSearchTarget)
		{
			UpdateTargetTip();
		}
	}

	protected override Transform GetCamTargetTrans()
	{
		m_CameraValid = false;
		if (m_PlayableObjectIds.Count == 0 || m_PlayableObjectIndex < 0 || m_PlayableObjectIndex >= m_PlayableObjectIds.Count)
		{
			return null;
		}
		Transform transform = (AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId)?.FindPlayableObject(m_PlayableObjectIds.get_Item(m_PlayableObjectIndex)))?.entity?.GetTransform();
		if (transform == null)
		{
			return null;
		}
		m_MaxOffset = GetListValueOrDefault(m_CameraOffsets, m_PlayableObjectIndex, 4f);
		m_FovRange = GetListValueOrDefault(m_CameraFovRanges, m_PlayableObjectIndex, 15f);
		m_Angle = GetListValueOrDefault(m_CameraAngles, m_PlayableObjectIndex, 30f);
		float otherParam = GetOtherParam(0);
		float otherParam2 = GetOtherParam(1);
		m_CameraValid = otherParam <= 0f || Vector3.Distance(transform.position, m_TargetPos) < otherParam;
		if (!Mathf.Approximately(otherParam2, 0f) && !Mathf.Approximately(otherParam2, m_PlayableObjectIndex + 1))
		{
			m_CameraValid = false;
		}
		return transform;
	}

	protected override bool OnSetPreCameraPos()
	{
		if (m_PlayableObjectIds.Count <= 1)
		{
			return false;
		}
		DisableCurVirCam();
		m_PlayableObjectIndex--;
		if (m_PlayableObjectIndex < 0)
		{
			m_PlayableObjectIndex = m_PlayableObjectIds.Count - 1;
		}
		return true;
	}

	protected override bool OnSetNextCameraPos()
	{
		if (m_PlayableObjectIds.Count <= 1)
		{
			return false;
		}
		DisableCurVirCam();
		m_PlayableObjectIndex++;
		if (m_PlayableObjectIndex >= m_PlayableObjectIds.Count)
		{
			m_PlayableObjectIndex = 0;
		}
		return true;
	}

	protected override void UpdateViewText()
	{
		int num = m_PlayableObjectIndex + 1;
		string value = TDWordsTable.GetValue("residual_code_pagephotographplayable_02");
		bind.SetString("txt_title", (num < 10) ? $"{value}0{num}" : $"{value}{num}");
	}

	protected override void OnPreBtnClick()
	{
		AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		base.OnPreBtnClick();
	}

	protected override void OnNextBtnClick()
	{
		AudioManager.Play("Play_SFX_System_UI_General_Icon_Dot_Click_L4");
		base.OnNextBtnClick();
	}

	protected override void SetPreCameraPos()
	{
		if (OnSetPreCameraPos())
		{
			UpdateViewText();
			UpdateCameraPos();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_XMQY_ViewSwitch");
		}
	}

	protected override void SetNextCameraPos()
	{
		if (OnSetNextCameraPos())
		{
			UpdateViewText();
			UpdateCameraPos();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_XMQY_ViewSwitch");
		}
	}

	protected override void OnSliderBeginDrag()
	{
		base.OnSliderBeginDrag();
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_XMQY_Focus_Start");
	}

	protected override void OnSliderEndDrag()
	{
		base.OnSliderEndDrag();
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_XMQY_Focus_Stop");
	}

	protected override void OnScreenCaptureClick()
	{
		bind.SetBool("goWhiteCut", val: true);
		AudioManager.Play("Play_SFX_System_UI_Photograph_Take");
		LuaShitManager.PhotoManager.DoAction<Action<RenderTexture>>("capture", OnCaptured);
	}

	private void OnCaptured(RenderTexture texture)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("rt", texture);
		luaOptions.Set("isPhotoTask", val: true);
		UIManager.Open("pagePhotoPreview", luaOptions, OnPagePreviewOpened);
		int curWorldId = AzurWorld.proxyCenter.curWorldId;
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		AchievementStore.GetStore().Req_clientBehaviourRecord(13033, new int[3] { curWorldId, mapAreaId, 1 }, null);
	}

	private void OnPagePreviewOpened(bool succeed)
	{
		bind.SetBool("goWhiteCut", val: false);
		if (m_IsInTarget)
		{
			m_IsRecord = true;
			DispatchPhotoResult(success: true);
			UIManager.Close(pageName);
		}
	}

	private void UpdateTargetTip()
	{
		bool? searchTargetState = GetSearchTargetState();
		if (searchTargetState.HasValue)
		{
			m_IsInTarget = searchTargetState.Value;
			DispatchTargetAlert(m_IsInTarget);
			bind.SetBool("searchActive", m_IsInTarget);
			bind.SetBool("targetNode", !m_IsInTarget);
			bind.SetBool("targetAniActive", m_IsInTarget);
			bind.SetBool("targetSuccessNode", m_IsInTarget);
			bind.SetBool("targetSuccessAni", m_IsInTarget);
			bind.SetBool("TEMP_focus_mask", m_IsInTarget);
		}
	}

	private bool? GetSearchTargetState()
	{
		Camera mainCamera = MainCamera;
		if (mainCamera == null)
		{
			return null;
		}
		if (!m_CameraValid)
		{
			return false;
		}
		Transform transform = mainCamera.transform;
		Vector3 position = transform.position;
		Vector3 forward = transform.forward;
		Vector3 to = Vector3.ProjectOnPlane(m_TargetPos - position, forward);
		float z = Vector3.SignedAngle(transform.up, to, forward);
		bind.SetVector3("indicatorAngle", new Vector3(0f, 0f, z));
		Vector3 to2 = m_TargetPos - position;
		float num = Vector3.Angle(forward, to2);
		float num2 = 4.5f;
		float otherParam = GetOtherParam(2);
		if (otherParam > 0.001f)
		{
			num2 = otherParam;
		}
		float num3 = Mathf.Max(0.1f, OriginalFov);
		float num4 = Mathf.Max(0.1f, GetCurrentCameraFov()) / num3;
		num2 *= num4;
		bool flag = m_TargetGo != null && transform.IsPointToPointBlock(m_TargetPos, m_TargetGo);
		return num < num2 && !flag;
	}

	private void DispatchPhotoResult(bool success)
	{
		m_PhotoCallback?.Invoke(success);
	}

	private void DispatchTargetAlert(bool isAlert)
	{
		if (!m_LastTargetAlertState.HasValue || m_LastTargetAlertState.Value != isAlert)
		{
			m_LastTargetAlertState = isAlert;
			if (isAlert)
			{
				AudioManager.Play("Play_SFX_World_GPO_Puzzle_XMQY_Discovery");
			}
			m_TargetAlertCallback?.Invoke(isAlert);
		}
	}

	private void ResetPlayableData()
	{
		m_PlayableId = 0;
		m_PlayableObjectIds.Clear();
		m_CameraAngles.Clear();
		m_CameraOffsets.Clear();
		m_CameraFovRanges.Clear();
		m_OtherParams.Clear();
		m_PlayableObjectIndex = 0;
		m_IsSearchTarget = false;
		m_IsInTarget = false;
		m_IsRecord = false;
		m_CameraValid = false;
		m_TargetGo = null;
		m_PhotoCallback = null;
		m_TargetAlertCallback = null;
		m_LastTargetAlertState = null;
	}

	private static string GetWords(string key)
	{
		if (!string.IsNullOrEmpty(key))
		{
			return TDWordsTable.GetValue(key);
		}
		return string.Empty;
	}

	private float GetOtherParam(int index)
	{
		return GetListValueOrDefault(m_OtherParams, index, 0f);
	}

	private static float GetListValueOrDefault(IReadOnlyList<float> list, int index, float defaultValue)
	{
		if (list == null || index < 0 || index >= list.Count)
		{
			return defaultValue;
		}
		return list.get_Item(index);
	}
}
