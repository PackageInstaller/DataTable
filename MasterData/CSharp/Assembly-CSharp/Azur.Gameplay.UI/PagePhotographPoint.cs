using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePhotographPoint")]
public class PagePhotographPoint : PagePhotograph
{
	public const int REGION_PHOTO_TIMES_COND_ID = 13033;

	public const int EXPLORE_PHOTO_COND_ID = 13059;

	private const string ACTIVE_TARGET_FOCUS_BG = "TEMP_focus_mask";

	private List<int> m_PlayableIds;

	private int m_PlayableIndex;

	private int m_PlayableId;

	private Action<bool> m_PhotoCallback;

	private bool m_IsCapturing;

	protected override int m_ViewIndex => m_PlayableIndex;

	public override void OnPreOpen()
	{
		m_PlayableIds.Clear();
		m_PlayableIndex = 0;
		if (options is PagePhotographPointOption pagePhotographPointOption)
		{
			m_PlayableIds.AddRange(pagePhotographPointOption.indexIds);
			m_PlayableId = pagePhotographPointOption.playableId;
			m_PhotoCallback = pagePhotographPointOption.photoCallback;
			bind.SetBool("TEMP_focus_mask", val: false);
		}
		base.OnPreOpen();
		UIManager.GetPage(pageName).overrideInputMap = EInputMapType.PagePhotoTask;
	}

	public override void Created()
	{
		base.Created();
		m_PlayableIds = AzurCollectionPool<List<int>, int>.Get();
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_PlayableIds != null)
		{
			m_PlayableIds.Clear();
			AzurCollectionPool<List<int>, int>.Release(m_PlayableIds);
			m_PlayableIds = null;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_PlayableIds.Clear();
		m_PlayableId = 0;
		m_PhotoCallback?.Invoke(m_IsCapturing);
		m_IsCapturing = false;
		m_PhotoCallback = null;
	}

	protected override Transform GetCamTargetTrans()
	{
		if (m_PlayableIds != null && m_PlayableIds.Count > m_PlayableIndex)
		{
			int index = m_PlayableIds.get_Item(m_PlayableIndex);
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId);
			if (unit == null)
			{
				return null;
			}
			PlayableObject playableObject = unit.FindPlayableObject(index);
			if (playableObject == null)
			{
				return null;
			}
			if (!playableObject.GetBlueprintParamFloat("angle", out m_Angle) || m_Angle <= 0f)
			{
				m_Angle = 15f;
			}
			bind.SetFloat("angle", m_Angle);
			m_FovRange = 7.5f;
			m_MaxOffset = 2f;
			return playableObject.entity.GetTransform();
		}
		return null;
	}

	protected override bool OnSetPreCameraPos()
	{
		if (m_PlayableIds == null || m_PlayableIds.Count <= 1)
		{
			return false;
		}
		DisableCurVirCam();
		m_PlayableIndex--;
		if (m_PlayableIndex < 0)
		{
			m_PlayableIndex = m_PlayableIds.Count - 1;
		}
		return true;
	}

	protected override bool OnSetNextCameraPos()
	{
		if (m_PlayableIds == null || m_PlayableIds.Count <= 1)
		{
			return false;
		}
		DisableCurVirCam();
		m_PlayableIndex++;
		m_PlayableIndex %= m_PlayableIds.Count;
		return true;
	}

	protected override void OnScreenCaptureClick()
	{
		bind.SetBool("goWhiteCut", val: true);
		LuaShitManager.PhotoManager.DoAction<Action<RenderTexture>>("capture", OnCaptured);
	}

	private void OnCaptured(RenderTexture texture2D)
	{
		m_IsCapturing = true;
		AudioManager.Play("Play_SFX_System_UI_Photograph_Take");
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("rt", texture2D);
		UIManager.Open("pagePhotoPreview", luaOptions, OnPagePreviewOpened);
		int curWorldId = AzurWorld.proxyCenter.curWorldId;
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		AchievementStore.GetStore().Req_clientBehaviourRecord(13033, new int[3] { curWorldId, mapAreaId, 1 }, null);
		AchievementStore.GetStore().Req_clientBehaviourRecord(13059, new int[3]
		{
			curWorldId,
			PlayableWorldMapId(),
			1
		}, null);
	}

	private void OnPagePreviewOpened(bool succeed)
	{
		bind.SetBool("goWhiteCut", val: false);
	}

	private int PlayableWorldMapId()
	{
		return AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId)?.worldmapId ?? 0;
	}
}
