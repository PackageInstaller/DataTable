using System.Collections.Generic;
using System.IO;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class CameraControl : MonoBehaviour
{
	private string generatePath = "ResourcesAssets/Config/Battle/BattleCameraConfig.bytes";

	public LText[] texts;

	public LSlider[] siSliders;

	public GameObject node;

	public Transform scrollViewContent;

	public DebugCameraConfigItem itemPrefab;

	public LInputField inputField;

	public GameObject btnNode;

	private CinemachinePOV cameraPov;

	private CinemachineFramingTransposer framingTransposer;

	private List<BattleCameraConfig> configs = new List<BattleCameraConfig>();

	private List<DebugCameraConfigItem> itemsList = new List<DebugCameraConfigItem>();

	private CinemachineVirtualCamera camera;

	public void OnEnable()
	{
	}

	public void Init()
	{
		camera = CameraManager.GetTactics().cineMachineCamera;
		cameraPov = camera.GetCinemachineComponent<CinemachinePOV>();
		framingTransposer = camera.GetCinemachineComponent<CinemachineFramingTransposer>();
		siSliders[0].value = cameraPov.m_VerticalAxis.Value;
		siSliders[1].value = cameraPov.m_HorizontalAxis.Value;
		siSliders[2].value = camera.m_Lens.FieldOfView;
		siSliders[3].value = framingTransposer.m_CameraDistance;
		siSliders[4].value = framingTransposer.m_TrackedObjectOffset.y;
		texts[0].text = cameraPov.m_VerticalAxis.Value.ToString();
		texts[1].text = cameraPov.m_HorizontalAxis.Value.ToString();
		texts[2].text = camera.m_Lens.FieldOfView.ToString();
		texts[3].text = framingTransposer.m_CameraDistance.ToString();
		texts[4].text = framingTransposer.m_TrackedObjectOffset.y.ToString();
		siSliders[0].onValueChanged.RemoveAllListeners();
		siSliders[1].onValueChanged.RemoveAllListeners();
		siSliders[2].onValueChanged.RemoveAllListeners();
		siSliders[3].onValueChanged.RemoveAllListeners();
		siSliders[4].onValueChanged.RemoveAllListeners();
		siSliders[0].onValueChanged.AddListener(OnXSliderChange);
		siSliders[1].onValueChanged.AddListener(OnYSliderChange);
		siSliders[2].onValueChanged.AddListener(OnFovSliderChange);
		siSliders[3].onValueChanged.AddListener(OnDistanceSliderChange);
		siSliders[4].onValueChanged.AddListener(OnTrackedOffsetSliderChange);
	}

	public void ShowNode()
	{
		if (camera == null)
		{
			Init();
		}
		node.SetActive(value: true);
	}

	public void CloseNode()
	{
		node.SetActive(value: false);
	}

	public void OnXSliderChange(float value)
	{
		cameraPov.m_VerticalAxis.Value = value;
		texts[0].text = cameraPov.m_VerticalAxis.Value.ToString();
	}

	public void OnYSliderChange(float value)
	{
		cameraPov.m_HorizontalAxis.Value = value;
		texts[1].text = cameraPov.m_HorizontalAxis.Value.ToString();
	}

	public void OnFovSliderChange(float value)
	{
		camera.m_Lens.FieldOfView = value;
		texts[2].text = camera.m_Lens.FieldOfView.ToString();
	}

	public void OnDistanceSliderChange(float value)
	{
		framingTransposer.m_CameraDistance = value;
		texts[3].text = framingTransposer.m_CameraDistance.ToString();
	}

	public void OnTrackedOffsetSliderChange(float value)
	{
		framingTransposer.m_TrackedObjectOffset.y = value;
		texts[4].text = framingTransposer.m_TrackedObjectOffset.y.ToString();
	}

	public void SaveConfig()
	{
		if (Application.isEditor)
		{
			byte[] bytes = BinaryUtility.Serialize(configs);
			File.WriteAllBytes(Path.Combine(Application.dataPath, generatePath), bytes);
			return;
		}
		string dataPath = Application.dataPath;
		dataPath += "/../Saves";
		if (!Directory.Exists(dataPath))
		{
			Directory.CreateDirectory(dataPath);
		}
		dataPath += "/CameraConfig.txt";
		if (!File.Exists(dataPath))
		{
			File.Create(dataPath).Dispose();
		}
		string contents = JsonUtility.ToJson(new BattleCameraConfigJson
		{
			list = configs
		});
		File.WriteAllText(dataPath, contents);
	}

	public void SaveBtnClick()
	{
		BattleCameraConfig battleCameraConfig = new BattleCameraConfig();
		battleCameraConfig.name = inputField.text;
		if (string.IsNullOrEmpty(battleCameraConfig.name))
		{
			battleCameraConfig.name = "存档" + Random.Range(0, 114514);
		}
		battleCameraConfig.verticalAxis = cameraPov.m_VerticalAxis.Value;
		battleCameraConfig.horizontalAxis = cameraPov.m_HorizontalAxis.Value;
		battleCameraConfig.fov = camera.m_Lens.FieldOfView;
		battleCameraConfig.cameraDistance = framingTransposer.m_CameraDistance;
		battleCameraConfig.trackedObjectOffsetY = framingTransposer.m_TrackedObjectOffset.y;
		SaveNewConfig(battleCameraConfig);
		ReCreateConfigItem();
	}

	private void SaveNewConfig(BattleCameraConfig newConfig)
	{
		for (int i = 0; i < configs.Count; i++)
		{
			if (configs.get_Item(i).name == newConfig.name)
			{
				configs.set_Item(i, newConfig);
				SaveConfig();
				return;
			}
		}
		configs.Add(newConfig);
		SaveConfig();
	}

	private void ReCreateConfigItem()
	{
		ClearConfigItem();
		for (int i = 0; i < configs.Count; i++)
		{
			BattleCameraConfig config = configs.get_Item(i);
			DebugCameraConfigItem debugCameraConfigItem = Object.Instantiate(itemPrefab, scrollViewContent);
			debugCameraConfigItem.gameObject.SetActive(value: true);
			debugCameraConfigItem.Set(config.name);
			debugCameraConfigItem.loadBtn.onClick.AddListener(() =>
			{
				LoadConfig(config.name);
			});
			debugCameraConfigItem.delBtn.onClick.AddListener(() =>
			{
				DelConfig(config.name);
			});
			itemsList.Add(debugCameraConfigItem);
		}
	}

	private void ClearConfigItem()
	{
		for (int i = 0; i < itemsList.Count; i++)
		{
			Object.Destroy(itemsList.get_Item(i).gameObject);
		}
		itemsList.Clear();
	}

	private void LoadConfig(string name)
	{
		for (int i = 0; i < configs.Count; i++)
		{
			if (configs.get_Item(i).name == name)
			{
				siSliders[0].value = configs.get_Item(i).verticalAxis;
				siSliders[1].value = configs.get_Item(i).horizontalAxis;
				siSliders[2].value = configs.get_Item(i).fov;
				siSliders[3].value = configs.get_Item(i).cameraDistance;
				siSliders[4].value = configs.get_Item(i).trackedObjectOffsetY;
				inputField.text = configs.get_Item(i).name;
				break;
			}
		}
	}

	private void DelConfig(string name)
	{
		for (int i = 0; i < configs.Count; i++)
		{
			if (configs.get_Item(i).name == name)
			{
				configs.RemoveAt(i);
				break;
			}
		}
		SaveConfig();
		ReCreateConfigItem();
	}
}
