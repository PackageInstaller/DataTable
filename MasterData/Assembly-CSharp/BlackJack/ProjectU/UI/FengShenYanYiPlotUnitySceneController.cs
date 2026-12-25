using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class FengShenYanYiPlotUnitySceneController : UIControllerBase
{
	private GameObject m_activeCamera;

	private int m_currentChapterNum;

	private const float FXTimeDuration = 2.5f;

	private ParticleSystem m_currentLoopFx;

	private ConfigDataUnrealSeaInfo m_unrealSeaInfo;

	private List<GameObject> m_virtualCamerasList = new List<GameObject>();

	private List<GameObject> m_lookAtList = new List<GameObject>();

	[AutoBind("./MainCamera", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mainCamera;

	[AutoBind("./DingRoot/QianNv01_1536_Ironware_01_Stc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dingGO;

	[AutoBind("./Environment/Props03/QianNv01_1536_Object_01_Stc", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_heartGO;

	[AutoBind("./DingRoot/QianNv01_1536_Ironware_01_Stc/QianNv01_1536_Ironware_01B_Stc", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_greyGO;

	[AutoBind("./DingRoot/QianNv01_1536_Ironware_01_Stc/QianNv01_1536_Ironware_01C_Stc", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_boneGO;

	[AutoBind("./DingRoot/VCMS/CM1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_farFrontCamera;

	[AutoBind("./DingRoot/VCMS/CM2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nearFrontCamera;

	[AutoBind("./DingRoot/VCMS/CM3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightCamera;

	[AutoBind("./DingRoot/VCMS/CM4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rearCamera;

	[AutoBind("./DingRoot/VCMS/CM5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftCamera;

	[AutoBind("./DingRoot/VCMS/CM6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upCamera;

	[AutoBind("./FX", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxRoot;

	[AutoBind("./FX/FX_bihua_01_birth/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_frontEfxBirth01;

	[AutoBind("./FX/FX_bihua_01_loop/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_frontEfxLoop01;

	[AutoBind("./FX/FX_bihua_02_birth/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_frontEfxBirth02;

	[AutoBind("./FX/FX_bihua_02_loop/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_frontEfxLoop02;

	[AutoBind("./FX/FX_bihua_03_birth/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_rightEfxBirth;

	[AutoBind("./FX/FX_bihua_03_loop/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_rightEfxLoop;

	[AutoBind("./FX/FX_bihua_04_birth/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_rearEfxBirth01;

	[AutoBind("./FX/FX_bihua_05_birth/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_rearEfxBirth02;

	[AutoBind("./FX/FX_bihua_04_loop/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_rearEfxLoop01;

	[AutoBind("./FX/FX_bihua_05_loop/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_rearEfxLoop02;

	[AutoBind("./FX/FX_bihua_06_birth/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_leftEfxBirth;

	[AutoBind("./FX/FX_bihua_06_loop/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_leftEfxLoop;

	[AutoBind("./FX/FX_bihua_07_fire/Efx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_fireEfxLoop;

	public event Action EventOnDingClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	public void UpdateView(int p1)
	{
		m_currentChapterNum = p1;
		m_unrealSeaInfo = FengShenYanYiPlotUtil.GetAllUnrealSeaInfos().get_Item(m_currentChapterNum - 1);
		m_activeCamera = GetChapterCamera(p1);
		m_activeCamera.SetActiveSafely(p2: true);
		UpdateDingFx();
		SwitchFX();
	}

	public void SwitchChapter(int p1)
	{
		if (m_currentChapterNum != p1)
		{
			m_currentChapterNum = p1;
			m_unrealSeaInfo = FengShenYanYiPlotUtil.GetAllUnrealSeaInfos().get_Item(m_currentChapterNum - 1);
			SwitchCamera();
			SwitchFX();
		}
	}

	private void Init()
	{
		if (m_mainCamera != null)
		{
			m_mainCamera.AddComponent<PhysicsRaycaster>();
		}
		ParticleSystem[] componentsInChildren = m_fxRoot.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
		EventTrigger eventTrigger = m_dingGO.AddComponent<EventTrigger>();
		EventTrigger.Entry entry = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerClick
		};
		entry.callback.AddListener((BaseEventData p1) =>
		{
			if (EventOnDingClick != null)
			{
				EventOnDingClick();
			}
		});
		eventTrigger.triggers.Add(entry);
		m_virtualCamerasList.AddRange(new List<GameObject> { m_farFrontCamera, m_nearFrontCamera, m_rightCamera, m_rearCamera, m_leftCamera, m_upCamera });
		foreach (GameObject virtualCameras in m_virtualCamerasList)
		{
			Transform lookAt = virtualCameras.GetComponent<CinemachineVirtualCamera>().LookAt;
			m_lookAtList.Add(lookAt.gameObject);
		}
		AdjustScreen();
	}

	private void SwitchCamera()
	{
		GameObject chapterCamera = GetChapterCamera(m_currentChapterNum);
		if (m_activeCamera != chapterCamera)
		{
			chapterCamera.SetActiveSafely(p2: true);
			m_activeCamera.SetActiveSafely(p2: false);
			m_activeCamera = chapterCamera;
		}
	}

	private GameObject GetChapterCamera(int p1)
	{
		switch (p1)
		{
		case 1:
		case 2:
			return m_farFrontCamera;
		case 3:
		case 4:
		case 5:
			return m_nearFrontCamera;
		default:
			if (p1 >= 6 && p1 <= 7)
			{
				return m_rightCamera;
			}
			if (p1 >= 8 && p1 <= 10)
			{
				return m_rearCamera;
			}
			if (p1 >= 11 && p1 <= 12)
			{
				return m_leftCamera;
			}
			return m_upCamera;
		}
	}

	private void UpdateDingFx()
	{
		List<ConfigDataUnrealSeaInfo> allUnrealSeaInfos = FengShenYanYiPlotUtil.GetAllUnrealSeaInfos();
		for (int i = 1; i <= allUnrealSeaInfos.Count; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = allUnrealSeaInfos.get_Item(i - 1);
			bool flag = FengShenYanYiPlotUtil.IsUnlockedSectionVisited(configDataUnrealSeaInfo.ID);
			ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(configDataUnrealSeaInfo.ID);
			bool flag2 = GameStaticVar.gamePlayer._0024qae(unrealSeaLevelInfo.ID);
			if (flag | flag2)
			{
				PlayDingFx(i, p2: true);
			}
		}
	}

	private void SwitchFX()
	{
		ClearFx();
		ConfigDataUnrealSeaLevelInfo unrealSeaLevelInfo = FengShenYanYiPlotUtil.GetUnrealSeaLevelInfo(m_unrealSeaInfo.ID);
		bool flag = GameStaticVar.gamePlayer._0024qae(unrealSeaLevelInfo.ID);
		bool flag2 = FengShenYanYiPlotUtil.IsUnlockedSectionVisited(m_unrealSeaInfo.ID);
		switch (m_currentChapterNum)
		{
		case 14:
			m_boneGO.SetActiveSafely(p2: true);
			break;
		case 15:
			if (!flag)
			{
				m_fireEfxLoop.Play();
				break;
			}
			m_greyGO.SetActiveSafely(p2: true);
			m_heartGO.SetActiveSafely(p2: true);
			break;
		default:
			if (!flag2 && !flag)
			{
				PlayDingFx(m_currentChapterNum);
			}
			break;
		case 13:
			break;
		}
		FengShenYanYiPlotUtil.SetUnlockedSectionVisited(m_unrealSeaInfo.ID);
	}

	private void PlayDingFx(int p1, bool p2 = false)
	{
		switch (p1)
		{
		case 4:
			PlayAndStopConflictFx(m_frontEfxBirth01, m_frontEfxLoop01, m_frontEfxBirth02, m_frontEfxLoop02, p2);
			break;
		case 5:
			PlayAndStopConflictFx(m_frontEfxBirth02, m_frontEfxLoop02, m_frontEfxBirth01, m_frontEfxLoop01, p2);
			break;
		case 7:
			PlayAndStopConflictFx(m_rightEfxBirth, m_rightEfxLoop, null, null, p2);
			break;
		case 9:
			PlayAndStopConflictFx(m_rearEfxBirth01, m_rearEfxLoop01, m_rearEfxBirth02, m_rearEfxLoop02, p2);
			break;
		case 10:
			PlayAndStopConflictFx(m_rearEfxBirth02, m_rearEfxLoop02, m_rearEfxBirth01, m_rearEfxLoop01, p2);
			break;
		case 12:
			PlayAndStopConflictFx(m_leftEfxBirth, m_leftEfxLoop, null, null, p2);
			break;
		case 1:
		case 2:
		case 3:
		case 6:
		case 8:
		case 11:
			break;
		}
	}

	private void PlayAndStopConflictFx(ParticleSystem p1, ParticleSystem p2, ParticleSystem p3 = null, ParticleSystem p4 = null, bool p5 = false)
	{
		if (p5)
		{
			if ((bool)p4)
			{
				p4.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			p2.Play(withChildren: true);
		}
		else
		{
			if (p2.isPlaying)
			{
				return;
			}
			if ((bool)p3)
			{
				p3.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			if (p1.isPlaying)
			{
				return;
			}
			p1.Play(withChildren: true);
			StartCoroutine(WaitBirthFx(p1, () =>
			{
				if ((bool)p4)
				{
					p4.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
				}
				p2.Play(withChildren: true);
			}));
		}
	}

	private void ClearFx()
	{
		m_fireEfxLoop.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		m_heartGO.SetActiveSafely(p2: false);
		m_greyGO.SetActiveSafely(p2: false);
		m_boneGO.SetActiveSafely(p2: false);
	}

	private IEnumerator WaitBirthFx(ParticleSystem p1, Action p2)
	{
		yield return new WaitForSeconds(2.5f);
		p2?.Invoke();
	}

	private void AdjustScreen()
	{
		Vector3[] array = new Vector3[6]
		{
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1.4f),
			new Vector3(1.4f, 0f, 0f),
			new Vector3(0f, 0f, 1.4f),
			new Vector3(-1.4f, 0f, 0f),
			new Vector3(-0.3f, 0f, 0f)
		};
		if ((float)Screen.width / (float)Screen.height <= 1.45f)
		{
			for (int i = 0; i < m_virtualCamerasList.Count; i++)
			{
				GameObject gameObject = m_virtualCamerasList.get_Item(i);
				GameObject gameObject2 = m_lookAtList.get_Item(i);
				Vector3 position = m_virtualCamerasList.get_Item(i).transform.position;
				Vector3 position2 = gameObject2.transform.position;
				position += array[i];
				position2 += array[i];
				gameObject.transform.position = position;
				gameObject2.transform.position = position2;
			}
		}
	}
}
