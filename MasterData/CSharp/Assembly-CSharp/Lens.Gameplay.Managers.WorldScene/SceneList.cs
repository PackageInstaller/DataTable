using System;
using System.Collections.Generic;
using CAT;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Internal;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class SceneList : MonoBehaviour
{
	public const string sceneRootPath = "Assets/ResourcesAssets/Scene/Standalone/StreamingScene/";

	public string[] platformNames = new string[2] { "Standalone", "Mobile" };

	public int platformIndex;

	public bool isPakageMode = true;

	public List<string> sceneNames = new List<string>();

	private int m_currentSceneIndex;

	private GameObject m_button;

	private GameObject m_content;

	private GameObject m_scrollView;

	private GameObject m_mainCamera;

	private WorldSceneTest m_worldSceneTest;

	private GameObject m_debugButton;

	private GameObject m_debugPanel;

	private GameObject m_gpuDrivenToggle;

	private GameObject m_cullingDetectLengthSlider;

	private GameObject m_validInstancingCountSlider;

	private GameObject m_minLodLevelSlider;

	private GameObject m_minLodShadowLevelSlider;

	private GameObject m_visibleObjectCount;

	private GameObject m_shadowinfo;

	private GameObject m_sceneListCanvas;

	public static string _PlatformName;

	private GameObject m_inspectorButton;

	private GameObject m_runtimeHierarchy;

	private GameObject m_runtimeInspector;

	private GameObject m_runtimeHierarchyInspector;

	private Vector3 m_cameraInitialPosition = new Vector3(0f, 100f, 0f);

	private bool m_managersInitialized;

	private bool m_uiInitialized;

	private CameraManager cameraManager;

	private ScenePipelineAssetManager ScenePipelineAssetManager;

	private static InstantiateHandle m_instantiateHandle;

	public static void LoadSceneList()
	{
		m_instantiateHandle = AzurAssets.InstantiateSync("Scene/SceneListPrefab/pre_SceneList.prefab");
		if (Camera.main.gameObject.GetComponent<ScenePipelineAssetManager>() == null)
		{
			Camera.main.gameObject.AddComponent<ScenePipelineAssetManager>();
		}
	}

	private void Awake()
	{
		LoginMovieHelper.StopLoginMovie();
		cameraManager = Camera.main.gameObject.AddComponent<CameraManager>();
		cameraManager.Initialize();
		m_sceneListCanvas = transform.FindInChildrenTransform("Canvas", includeHidden: false).gameObject;
		m_sceneListCanvas.SetActive(value: false);
		m_runtimeHierarchyInspector = GameObject.Find("runtimeHierarchyInspector");
		m_runtimeHierarchyInspector.SetActive(value: false);
		InitManagers();
		m_sceneListCanvas.SetActive(value: true);
		m_runtimeHierarchyInspector.SetActive(value: true);
		platformIndex = (Application.isMobilePlatform ? 1 : 0);
		_PlatformName = platformNames[platformIndex];
		if (Camera.main.gameObject.GetComponent<ScenePipelineAssetManager>() == null)
		{
			Camera.main.gameObject.AddComponent<ScenePipelineAssetManager>();
		}
	}

	private void InitManagers()
	{
		FrameworkEntry.Initialize(transform);
		cameraManager.InitCameraConfig();
		CameraManager.GetMainCameraBrain().enabled = false;
		m_managersInitialized = true;
	}

	private void PreInitUI()
	{
		m_debugPanel = GameObject.Find("DebugPanel");
		m_scrollView = GameObject.Find("SceneScrollView");
		m_inspectorButton = GameObject.Find("Button");
		m_runtimeHierarchy = GameObject.Find("RuntimeHierarchy");
		m_runtimeInspector = GameObject.Find("RuntimeInspector");
		m_runtimeHierarchy.SetActive(value: false);
		m_runtimeInspector.SetActive(value: false);
		m_inspectorButton.GetComponent<LButton>().onClick.AddListener(() =>
		{
			if (m_runtimeHierarchy.activeSelf)
			{
				m_runtimeHierarchy.SetActive(value: false);
				m_runtimeInspector.SetActive(value: false);
			}
			else
			{
				m_runtimeHierarchy.SetActive(value: true);
				m_runtimeInspector.SetActive(value: true);
			}
		});
		Screen.sleepTimeout = -1;
		WorldSceneManager.SetPlatformName(_PlatformName);
		Application.runInBackground = true;
	}

	private void OnUpdateComplete()
	{
		InitUi();
	}

	private void Update()
	{
		if (m_managersInitialized && !m_uiInitialized)
		{
			PreInitUI();
			InitUi();
			m_uiInitialized = true;
		}
		int shadowCascades = QualitySettings.shadowCascades;
		float shadowDistance = QualitySettings.shadowDistance;
		int shadowResolution = (int)QualitySettings.shadowResolution;
		if (m_shadowinfo != null)
		{
			m_shadowinfo.GetComponent<Text>().text = $"阴影级联层数: {shadowCascades}\n" + $"阴影距离: {shadowDistance}\n" + $"阴影分辨率: {shadowResolution}";
		}
	}

	private void OnDestroy()
	{
		m_instantiateHandle?.Release();
	}

	private void InitUi(bool success = true)
	{
		if (!success)
		{
			return;
		}
		m_debugPanel.SetActive(value: true);
		m_scrollView.SetActive(value: true);
		GameObject gameObject = GameObject.Find("[UI Root]");
		if (gameObject != null && gameObject.transform.childCount > 0)
		{
			gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
		}
		sceneNames.Add("null");
		m_currentSceneIndex = 0;
		m_button = GameObject.Find("SceneButton");
		m_content = GameObject.Find("SceneContent");
		m_mainCamera = GameObject.Find("[Main Camera]");
		m_mainCamera.AddComponent<MouseKeybordTouchControlUtillity>();
		m_button.GetComponentInChildren<Text>().text = sceneNames.get_Item(m_currentSceneIndex);
		m_button.GetComponent<LButton>().onClick.AddListener(ButtonEvent);
		for (int i = 0; i < sceneNames.Count; i++)
		{
			string text = sceneNames.get_Item(i);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(m_button);
			gameObject2.GetComponentInChildren<Text>().text = text;
			gameObject2.transform.parent = m_content.transform;
			gameObject2.transform.localScale = Vector3.one * 0.8f;
			int tempIndex = i;
			gameObject2.GetComponent<LButton>().onClick.AddListener(() =>
			{
				m_currentSceneIndex = tempIndex;
				SwitchScene();
			});
		}
		m_debugButton = GameObject.Find("DebugButton");
		m_gpuDrivenToggle = GameObject.Find("GpuDrivenToggle");
		m_cullingDetectLengthSlider = GameObject.Find("cullingDetectLengthSlider");
		m_validInstancingCountSlider = GameObject.Find("ValidInstancingCountSlider");
		m_minLodLevelSlider = GameObject.Find("MinLodLevelSlider");
		m_minLodShadowLevelSlider = GameObject.Find("MinLodShadowLevelSlider");
		m_visibleObjectCount = GameObject.Find("VisibleObjectCount");
		m_shadowinfo = GameObject.Find("Shadowinfo");
		m_debugPanel.SetActive(value: false);
		m_debugButton.GetComponent<LButton>().onClick.AddListener(() =>
		{
			if (m_debugPanel.activeSelf)
			{
				m_debugPanel.SetActive(value: false);
			}
			else
			{
				m_debugPanel.SetActive(value: true);
			}
		});
		int shadowCascades = QualitySettings.shadowCascades;
		float shadowDistance = QualitySettings.shadowDistance;
		int shadowResolution = (int)QualitySettings.shadowResolution;
		if (m_shadowinfo != null)
		{
			m_shadowinfo.GetComponent<Text>().text = $"阴影级联层数: {shadowCascades}\n" + $"阴影距离: {shadowDistance}\n" + $"阴影分辨率: {shadowResolution}";
		}
		LToggle gpuDriven = m_gpuDrivenToggle.GetComponent<LToggle>();
		gpuDriven.isOn = CullingConstants.gpuDriven;
		gpuDriven.onValueChanged.AddListener(delegate
		{
			CullingConstants.gpuDriven = gpuDriven.isOn;
		});
		LSlider cullingDetectLengthSlider = m_cullingDetectLengthSlider.GetComponent<LSlider>();
		string qualityValue = DeviceGradingManager.GetQualityValue("BigworldCullingDetectLength");
		cullingDetectLengthSlider.value = ((qualityValue != null) ? int.Parse(qualityValue) : 20);
		cullingDetectLengthSlider.onValueChanged.AddListener(delegate
		{
			DeviceGradingManager.SetQualityValue("BigworldCullingDetectLength", cullingDetectLengthSlider.value.ToString() ?? "");
		});
		LSlider validInstancingCount = m_validInstancingCountSlider.GetComponent<LSlider>();
		string qualityValue2 = DeviceGradingManager.GetQualityValue("BigworldValidInstanceCount");
		if (qualityValue2 != null)
		{
			validInstancingCount.value = Convert.ToInt32(qualityValue2);
		}
		validInstancingCount.onValueChanged.AddListener(delegate
		{
			DeviceGradingManager.SetQualityValue("BigworldValidInstanceCount", ((int)validInstancingCount.value).ToString());
		});
		LSlider minLodLevelSlider = m_minLodLevelSlider.GetComponent<LSlider>();
		string qualityValue3 = DeviceGradingManager.GetQualityValue("BigworldSceneLOD");
		minLodLevelSlider.value = ((qualityValue3 != null) ? int.Parse(qualityValue3) : 0);
		minLodLevelSlider.onValueChanged.AddListener(delegate
		{
			DeviceGradingManager.SetQualityValue("BigworldSceneLOD", minLodLevelSlider.value.ToString() ?? "");
		});
		LSlider minLodShadowLevelSlider = m_minLodShadowLevelSlider.GetComponent<LSlider>();
		string qualityValue4 = DeviceGradingManager.GetQualityValue("BigworldShadowLOD");
		minLodShadowLevelSlider.value = ((qualityValue4 != null) ? int.Parse(qualityValue4) : 0);
		minLodShadowLevelSlider.onValueChanged.AddListener(delegate
		{
			DeviceGradingManager.SetQualityValue("BigworldShadowLOD", minLodShadowLevelSlider.value.ToString() ?? "");
		});
	}

	public void ButtonEvent()
	{
		if (m_scrollView.activeSelf)
		{
			m_scrollView.SetActive(value: false);
		}
		else
		{
			m_scrollView.SetActive(value: true);
		}
	}

	public void SwitchScene()
	{
		m_scrollView.SetActive(value: false);
		m_button.GetComponentInChildren<Text>().text = "加载中................";
		if (m_worldSceneTest == null)
		{
			m_worldSceneTest = gameObject.AddComponent<WorldSceneTest>();
			m_worldSceneTest.platformName = platformNames[platformIndex];
		}
		if (sceneNames.get_Item(m_currentSceneIndex) != "null")
		{
			m_mainCamera.transform.position = m_cameraInitialPosition;
			m_mainCamera.transform.rotation = Quaternion.Euler(3f, 170f, 0f);
			m_worldSceneTest.sceneName = sceneNames.get_Item(m_currentSceneIndex);
			m_worldSceneTest.loadingProgress = (float progress) =>
			{
				if ((double)progress >= 1.0)
				{
					m_button.GetComponentInChildren<Text>().text = sceneNames.get_Item(m_currentSceneIndex);
				}
				else
				{
					m_button.GetComponentInChildren<Text>().text = "加载进度：" + progress * 100f + "%";
				}
			};
			m_mainCamera.transform.localPosition = m_cameraInitialPosition;
		}
		else
		{
			m_worldSceneTest.sceneName = null;
			WorldSceneManager.Clear();
			m_button.GetComponentInChildren<Text>().text = sceneNames.get_Item(m_currentSceneIndex);
		}
	}
}
