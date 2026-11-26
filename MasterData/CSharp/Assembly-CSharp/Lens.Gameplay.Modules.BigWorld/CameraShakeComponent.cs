using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraShakeComponent : CameraComponent, IClass
{
	private int m_shakerIndex;

	private CinemachineFramingTransposer m_transposer;

	private const float m_baseXOffset = 0.5f;

	private const float m_baseYOffset = 0.5f;

	private Vector3 m_currentRotation = Vector3.zero;

	private float m_screenXOffset;

	private float m_screenYOffset;

	private float m_cameraDistance;

	private float m_defaultScreenXOffset = 0.5f;

	private float m_defaultScreenYOffset = 0.4f;

	private float m_defaultFov = 65f;

	private float m_currentFov;

	private float m_fadeOut;

	private Dictionary<int, CameraShaker> m_cameraShakers = new Dictionary<int, CameraShaker>();

	private List<int> m_toRemoveList = new List<int>();

	private float lastUpdateTime;

	private CinemachineBasicMultiChannelPerlin m_shakeComponent;

	private float m_shakeTime;

	private float m_amp;

	private static bool m_isLoadShakeAsset;

	private static NoiseSettings m_6dShakeNoiseSettings;

	private static NoiseSettings m_customNoiseSettings;

	private CinemachineVirtualCamera m_camera;

	private const string camera6dShake = "Config/Battle/CameraShake/ast_camera6DShake.asset";

	private const string cameraCustom = "Config/Battle/CameraShake/ast_cameraCustomShake.asset";

	private static AssetOperation m_6DShakeAssetHandler;

	private static AssetOperation m_CustomShakeAssetHandler;

	private float m_transposerRealCameraDistance;

	private Vector3 m_defaultDamping;

	private float m_defaultSoftZoneWidth;

	private float m_defaultSoftZoneHeight;

	public Vector3 currentRotation => m_currentRotation;

	public float screenXOffset => m_screenXOffset;

	public float screenYOffset => m_screenYOffset;

	public float defaultScreenXOffset => m_defaultScreenXOffset;

	public float defaultScreenYOffset => m_defaultScreenYOffset;

	public float cameraDistance => m_cameraDistance;

	public float currentFov => m_currentFov;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		m_camera = option as CinemachineVirtualCamera;
		m_shakeComponent = m_camera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		m_transposer = m_camera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineFramingTransposer;
		m_shakerIndex = 0;
		m_shakeTime = 0f;
		m_defaultFov = m_camera.m_Lens.FieldOfView;
		if (!m_isLoadShakeAsset)
		{
			m_6DShakeAssetHandler = AssetManager.Instance.LoadAssetSync<Object>("Config/Battle/CameraShake/ast_camera6DShake.asset", EAssetOperationModule.Battle);
			if (m_6DShakeAssetHandler.Success)
			{
				m_6dShakeNoiseSettings = m_6DShakeAssetHandler.GetAsset<NoiseSettings>();
			}
			m_CustomShakeAssetHandler = AssetManager.Instance.LoadAssetSync<Object>("Config/Battle/CameraShake/ast_cameraCustomShake.asset", EAssetOperationModule.Battle);
			if (m_CustomShakeAssetHandler.Success)
			{
				m_customNoiseSettings = m_CustomShakeAssetHandler.GetAsset<NoiseSettings>();
			}
			m_isLoadShakeAsset = true;
		}
		if (m_transposer != null)
		{
			m_defaultDamping = new Vector3(m_transposer.m_XDamping, m_transposer.m_YDamping, m_transposer.m_ZDamping);
			m_defaultSoftZoneWidth = m_transposer.m_SoftZoneWidth;
			m_defaultSoftZoneHeight = m_transposer.m_SoftZoneHeight;
			m_defaultScreenXOffset = m_transposer.m_ScreenX;
			m_defaultScreenYOffset = m_transposer.m_ScreenY;
		}
	}

	public void SetDefaultScreenOffset(float x, float y)
	{
		m_defaultScreenXOffset = x;
		m_defaultScreenYOffset = y;
	}

	public void SetTransposerCameraDistance(float d)
	{
		m_transposerRealCameraDistance = d;
	}

	public override void Update()
	{
		if (m_shakeTime > 0f)
		{
			m_shakeTime -= Time.deltaTime;
			if (m_shakeTime < m_fadeOut)
			{
				m_shakeComponent.m_AmplitudeGain = Mathf.Lerp(0f, m_amp, m_shakeTime / m_fadeOut);
			}
			if (m_shakeTime <= 0f || TimeManager.pause)
			{
				StopShake();
			}
		}
		if (InShaking())
		{
			Shake();
		}
	}

	public void Shake()
	{
		UpdateShaking();
		if (m_transposer != null)
		{
			m_transposer.m_CameraDistance = m_transposerRealCameraDistance + cameraDistance;
			m_transposer.m_ScreenX = defaultScreenXOffset + screenXOffset;
			m_transposer.m_ScreenY = defaultScreenYOffset + screenYOffset;
		}
		m_camera.m_Lens.FieldOfView = m_defaultFov + m_currentFov;
		Transform parent = m_camera.transform.parent;
		if (parent != null)
		{
			parent.transform.localEulerAngles = currentRotation;
		}
	}

	public void UpdateShaking()
	{
		m_screenXOffset = 0f;
		m_screenYOffset = 0f;
		m_cameraDistance = 0f;
		m_currentFov = 0f;
		m_currentRotation = Vector3.zero;
		for (int i = 0; i < m_toRemoveList.Count; i++)
		{
			if (m_cameraShakers.TryGetValue(m_toRemoveList.get_Item(i), out var value))
			{
				ClassManager.Free(value);
				m_cameraShakers.Remove(m_toRemoveList.get_Item(i));
			}
		}
		m_toRemoveList.Clear();
		bool flag = false;
		foreach (KeyValuePair<int, CameraShaker> cameraShaker in m_cameraShakers)
		{
			CameraShaker value2 = cameraShaker.Value;
			float a = Time.time - lastUpdateTime;
			lastUpdateTime = Time.time;
			a = Mathf.Min(a, Time.deltaTime);
			value2.Update(a);
			if (!value2.IsPlaying())
			{
				m_toRemoveList.Add(cameraShaker.Key);
			}
			else if (!flag)
			{
				flag = true;
				m_screenXOffset += value2.screenXOffset;
				m_screenYOffset += value2.screenYOffset;
				m_cameraDistance += value2.cameraDistance;
				m_currentRotation += value2.currentRotation;
				m_currentFov += value2.fov;
			}
		}
	}

	public bool InShaking()
	{
		return m_cameraShakers.Count > 0;
	}

	public void StopAll()
	{
		foreach (KeyValuePair<int, CameraShaker> cameraShaker in m_cameraShakers)
		{
			CameraShaker value = cameraShaker.Value;
			value.Stop();
			ClassManager.Free(value);
		}
		m_cameraShakers.Clear();
	}

	public int Add(List<MyVector3> rotations, List<MyVector3> offsets, List<MyVector3> infos, MyFloat duration, int index = -1)
	{
		if (m_cameraShakers.ContainsKey(index))
		{
			return -1;
		}
		CameraShaker cameraShaker = ClassManager.Get<CameraShaker>();
		cameraShaker.cameraIndex = GetIndex();
		cameraShaker.duration = duration;
		cameraShaker.Initialize(rotations, offsets, infos);
		m_cameraShakers.Add(cameraShaker.cameraIndex, cameraShaker);
		cameraShaker.Start();
		return cameraShaker.cameraIndex;
	}

	public void Remove(int index)
	{
		if (m_cameraShakers.ContainsKey(index))
		{
			m_toRemoveList.Add(index);
		}
	}

	private int GetIndex()
	{
		return -114514 + m_shakerIndex++;
	}

	public void ShakeCameraByLogic(CameraShakeData shakeData, MyFloat time)
	{
		ShakeCamera(shakeData, time);
	}

	public void ShakeCamera(CameraShakeData shakeData, float time = -1f)
	{
		if (!(m_shakeComponent != null))
		{
			return;
		}
		if (shakeData.type == 2)
		{
			if (shakeData.isRandom)
			{
				m_shakeComponent.m_NoiseProfile = m_6dShakeNoiseSettings;
			}
			else
			{
				m_shakeComponent.m_NoiseProfile = m_customNoiseSettings;
				m_shakeComponent.m_AmplitudeGain = shakeData.amplitudeGain;
				m_shakeComponent.m_FrequencyGain = shakeData.frequencyGain;
				m_shakeComponent.m_PivotOffset = shakeData.offset.ToVector3();
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].X.Constant = true;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].X.Frequency = shakeData.posFreParam.x;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].X.Amplitude = shakeData.posAmpParam.x;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].Y.Constant = true;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].Y.Frequency = shakeData.posFreParam.y;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].Y.Amplitude = shakeData.posAmpParam.y;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].Z.Constant = true;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].Z.Frequency = shakeData.posFreParam.z;
				m_shakeComponent.m_NoiseProfile.PositionNoise[0].Z.Amplitude = shakeData.posAmpParam.z;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].X.Constant = true;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].X.Frequency = shakeData.rotFreParam.x;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].X.Amplitude = shakeData.rotAmpParam.x;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].Y.Constant = true;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].Y.Frequency = shakeData.rotFreParam.y;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].Y.Amplitude = shakeData.rotAmpParam.y;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].Z.Constant = true;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].Z.Frequency = shakeData.rotFreParam.z;
				m_shakeComponent.m_NoiseProfile.OrientationNoise[0].Z.Amplitude = shakeData.rotAmpParam.z;
			}
		}
		else
		{
			m_shakeComponent.m_NoiseProfile = m_6dShakeNoiseSettings;
		}
		m_amp = shakeData.amplitudeGain;
		m_fadeOut = shakeData.fadeOut;
		m_shakeComponent.m_AmplitudeGain = shakeData.amplitudeGain;
		m_shakeComponent.m_FrequencyGain = shakeData.frequencyGain;
		m_shakeComponent.m_PivotOffset = shakeData.offset.ToVector3();
		m_shakeTime = time;
	}

	public int ShakeCamera(List<MyVector3> rotations, List<MyVector3> offsets, List<MyVector3> infos, MyFloat duration, int index = -1)
	{
		return Add(rotations, offsets, infos, duration, index);
	}

	public void StopShakeCamera(int index)
	{
		Remove(index);
	}

	public void StopShake()
	{
		m_shakeTime = 0f;
		if (m_shakeComponent != null)
		{
			m_shakeComponent.m_AmplitudeGain = 0f;
			m_shakeComponent.m_FrequencyGain = 0f;
		}
		if (m_transposer != null && (m_Owner == null || !CameraManager.IsCameraTypeDampingOverridden(m_Owner.cameraType)))
		{
			m_transposer.m_YDamping = m_defaultDamping.y;
			m_transposer.m_ZDamping = m_defaultDamping.z;
		}
	}

	private void ClearAllShakeState()
	{
		StopAll();
		StopShake();
	}

	public void OnReset()
	{
		foreach (KeyValuePair<int, CameraShaker> cameraShaker in m_cameraShakers)
		{
			CameraShaker value = cameraShaker.Value;
			value.Stop();
			ClassManager.Free(value);
		}
		StopShake();
		m_camera = null;
		m_cameraShakers.Clear();
		m_toRemoveList.Clear();
		m_shakerIndex = 0;
		if (!m_6DShakeAssetHandler.IsNull() && m_6DShakeAssetHandler.IsValid)
		{
			m_6DShakeAssetHandler.Dispose();
		}
		if (!m_CustomShakeAssetHandler.IsNull() && m_CustomShakeAssetHandler.IsValid)
		{
			m_CustomShakeAssetHandler.Dispose();
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		ClearAllShakeState();
	}

	public override void OnExit()
	{
		base.OnExit();
		ClearAllShakeState();
	}
}
