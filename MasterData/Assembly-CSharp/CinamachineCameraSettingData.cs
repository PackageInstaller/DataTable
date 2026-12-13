using System;
using System.IO;
using BlackJack.BJFramework.Runtime.Resource;
using Cinemachine;
using UnityEngine;

public class CinamachineCameraSettingData : ScriptableObject
{
	[Serializable]
	public class CameraSettingData
	{
		public string m_name;

		[Header("基础设置")]
		public CameraBasicSetting m_cameraBasicSetting;

		[Header("战斗摄像机1(己方)与地面夹角，以及旋转信息")]
		public BattleCameraPositionSetting m_battleCamera1PositionSetting;

		[Header("战斗摄像机2(敌方)与地面夹角，以及旋转信息")]
		public BattleCameraPositionSetting m_battleCamera2PositionSetting;

		[Header("战斗摄像机TargetGroup组设置")]
		public BattleCameraTargetGroup m_battleCameraTargetGroup;

		[Header("摄像机Blend样式")]
		public CameraBlendSetting[] m_mainCameraBlendSettings;
	}

	[Serializable]
	public class CameraBasicSetting
	{
		[Header("基础摄像机FOV")]
		public float m_baseCameraFieldOfView = 30f;

		[Header("战斗摄像机FOV")]
		public float m_battleCameraFieldOfView = 55f;

		[Header("奥义摄像机FOV")]
		public float m_ougiCameraFieldOfView = 55f;

		[Header("相机自动移动时的速度（单位：m/s）")]
		[HideInInspector]
		public float m_cameraAutoMoveSpeed = 13f;

		[Header("手动拖动相机时的移动速度因子，微调相机")]
		[HideInInspector]
		public float m_cameraManualMoveSpeedFactor = 0.0125f;

		[Header("Zoom拉近拉远速度因子，微调相机")]
		[HideInInspector]
		public float m_cameraManualZoomSpeedFactor = 3f;

		[Header("左右旋转速度因子，微调相机")]
		[HideInInspector]
		public float m_cameraManualRotationSpeedFactor = 0.003f;
	}

	[Serializable]
	public class BattleCameraPositionSetting
	{
		[Header("战斗摄像机与地表角（单位：角度）")]
		public float m_battleCameraElevationAngel = 40f;

		[Header("战斗状态屏幕左右倾斜，值为0不倾斜，大于0向右")]
		public float m_battleCameraDutch;

		[Header("战斗摄像机Y轴上角度的偏移（World Space）")]
		public float m_battleCameraRotationY;
	}

	[Serializable]
	public class BattleCameraTargetGroup
	{
		[Header("权重、半径列表; 顺序为攻击者、受击者和其他")]
		public Target[] m_targets;
	}

	[Serializable]
	public class Target
	{
		public string m_name;

		public float m_weight;

		public float m_radius;
	}

	[Serializable]
	public class CameraBlendSetting
	{
		[Header("样式名字标识")]
		public string m_name;

		[Header("程序提供的源相机名字")]
		public string m_from;

		[Header("程序提供的目标相机名字")]
		public string m_to;

		public CinemachineBlendDefinition m_style;
	}

	[Header("有效组下标(从0开始)")]
	[SerializeField]
	protected int m_index;

	[Header("摄像机设置组")]
	public CameraSettingData[] m_cameraSettingDatas;

	private static CinamachineCameraSettingData m_instance;

	private int Index
	{
		get
		{
			if (m_cameraSettingDatas != null && m_cameraSettingDatas.Length > m_index)
			{
				return m_index;
			}
			return 0;
		}
	}

	public int Count => m_cameraSettingDatas.Length;

	public CameraSettingData SettingData
	{
		get
		{
			if (m_cameraSettingDatas == null || m_cameraSettingDatas.Length == 0)
			{
				return null;
			}
			return m_cameraSettingDatas[Index];
		}
	}

	public static CinamachineCameraSettingData Instance
	{
		get
		{
			string text = "Assets/GameProject/RuntimeAssets/Resources_ABS/CinamachineCameraSetting.asset";
			if (!m_instance)
			{
				m_instance = ResourceManager.Instance.LoadAssetSync<CinamachineCameraSettingData>(text);
			}
			return m_instance;
		}
	}

	public static void LoadFromJson(string _1)
	{
		if (!m_instance)
		{
			UnityEngine.Object.DestroyImmediate(m_instance);
		}
		m_instance = ScriptableObject.CreateInstance<CinamachineCameraSettingData>();
		JsonUtility.FromJsonOverwrite(File.ReadAllText(_1), m_instance);
		m_instance.hideFlags = HideFlags.HideAndDontSave;
	}

	public void SaveToJson(string _1)
	{
		UnityEngine.Debug.LogFormat("Saving game settings to {0}", _1);
		File.WriteAllText(_1, JsonUtility.ToJson(this, prettyPrint: true));
	}

	public static void InitializeFromDefault(CinamachineCameraSettingData _1)
	{
		if ((bool)m_instance)
		{
			UnityEngine.Object.DestroyImmediate(m_instance);
		}
		m_instance = GameObjectInstanteUtil.Instantiate(_1);
		m_instance.hideFlags = HideFlags.HideAndDontSave;
	}
}
