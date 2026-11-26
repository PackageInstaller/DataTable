using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraShaker : IClass
{
	private List<CameraShakeFrameData> m_frameDatas = new List<CameraShakeFrameData>();

	private float m_currentDuration;

	public float duration;

	private float m_screenXOffset;

	private float m_screenYOffset;

	private float m_fov;

	private float m_cameraDistance;

	private Vector3 m_currentRotation = Vector3.zero;

	public int cameraIndex;

	private bool m_shaking;

	public Vector3 currentRotation => m_currentRotation;

	public float screenXOffset => m_screenXOffset;

	public float screenYOffset => m_screenYOffset;

	public float cameraDistance => m_cameraDistance;

	public float fov => m_fov;

	public bool Shaking => m_shaking;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(List<MyVector3> rotations, List<MyVector3> offsets, List<MyVector3> infos)
	{
		for (int i = 0; i < rotations.Count; i++)
		{
			CameraShakeFrameData cameraShakeFrameData = ClassManager.Get<CameraShakeFrameData>();
			cameraShakeFrameData.rotEuler = rotations.get_Item(i).ToVector3();
			cameraShakeFrameData.screenXOffset = offsets.get_Item(i).x;
			cameraShakeFrameData.screenYOffset = offsets.get_Item(i).y;
			cameraShakeFrameData.cameraDistance = offsets.get_Item(i).z;
			cameraShakeFrameData.fov = infos.get_Item(i).z;
			cameraShakeFrameData.time = infos.get_Item(i).x * TimeManager.fixedDeltaTime;
			m_frameDatas.Add(cameraShakeFrameData);
		}
	}

	public void Start()
	{
		m_shaking = true;
		m_currentDuration = 0f - TimeManager.fixedDeltaTime;
	}

	public void Update(float dt)
	{
		if (!m_shaking)
		{
			return;
		}
		m_currentDuration += dt;
		m_screenXOffset = 0f;
		m_screenYOffset = 0f;
		m_cameraDistance = 0f;
		m_fov = 0f;
		m_currentRotation = Vector3.zero;
		if (m_currentDuration >= duration)
		{
			Stop();
		}
		else if (m_frameDatas.Count != 0)
		{
			CameraShakeFrameData lastFrameData = GetLastFrameData(m_currentDuration);
			CameraShakeFrameData nextFrameData = GetNextFrameData(m_currentDuration);
			if (lastFrameData == null)
			{
				float num = nextFrameData.time - 0f;
				float t = (m_currentDuration - 0f) / num;
				m_currentRotation = Vector3.Lerp(Vector3.zero, nextFrameData.rotEuler, t);
				m_cameraDistance = Mathf.Lerp(0f, nextFrameData.cameraDistance, t);
				m_screenXOffset = Mathf.Lerp(0f, nextFrameData.screenXOffset, t);
				m_screenYOffset = Mathf.Lerp(0f, nextFrameData.screenYOffset, t);
				m_fov = Mathf.Lerp(0f, nextFrameData.fov, t);
			}
			else if (nextFrameData == null)
			{
				float num2 = duration - lastFrameData.time;
				float t2 = (m_currentDuration - lastFrameData.time) / num2;
				m_currentRotation = Vector3.Lerp(lastFrameData.rotEuler, Vector3.zero, t2);
				m_cameraDistance = Mathf.Lerp(lastFrameData.cameraDistance, 0f, t2);
				m_screenXOffset = Mathf.Lerp(lastFrameData.screenXOffset, 0f, t2);
				m_screenYOffset = Mathf.Lerp(lastFrameData.screenYOffset, 0f, t2);
				m_fov = Mathf.Lerp(lastFrameData.fov, 0f, t2);
			}
			else
			{
				float num3 = nextFrameData.time - lastFrameData.time;
				float b = (m_currentDuration - lastFrameData.time) / num3;
				b = Mathf.Max(0f, b);
				m_currentRotation = Vector3.Lerp(lastFrameData.rotEuler, nextFrameData.rotEuler, b);
				m_screenXOffset = Mathf.Lerp(lastFrameData.screenXOffset, nextFrameData.screenXOffset, b);
				m_screenYOffset = Mathf.Lerp(lastFrameData.screenYOffset, nextFrameData.screenYOffset, b);
				m_cameraDistance = Mathf.Lerp(lastFrameData.cameraDistance, nextFrameData.cameraDistance, b);
				m_fov = Mathf.Lerp(lastFrameData.fov, nextFrameData.fov, b);
			}
		}
	}

	public CameraShakeFrameData GetLastFrameData(float time)
	{
		CameraShakeFrameData result = null;
		for (int i = 0; i < m_frameDatas.Count; i++)
		{
			CameraShakeFrameData cameraShakeFrameData = m_frameDatas.get_Item(i);
			if (time >= cameraShakeFrameData.time)
			{
				result = cameraShakeFrameData;
			}
		}
		return result;
	}

	public CameraShakeFrameData GetNextFrameData(float time)
	{
		CameraShakeFrameData result = null;
		for (int i = 0; i < m_frameDatas.Count; i++)
		{
			CameraShakeFrameData cameraShakeFrameData = m_frameDatas.get_Item(i);
			if (time < cameraShakeFrameData.time)
			{
				result = cameraShakeFrameData;
			}
		}
		return result;
	}

	public void Pause()
	{
		m_shaking = false;
	}

	public void Resume()
	{
		m_shaking = true;
	}

	public void Stop()
	{
		m_shaking = false;
		m_currentDuration = 0f;
	}

	public bool IsPlaying()
	{
		return m_shaking;
	}

	public void OnReset()
	{
		for (int i = 0; i < m_frameDatas.Count; i++)
		{
			ClassManager.Free(m_frameDatas.get_Item(i));
		}
		m_frameDatas.Clear();
		cameraIndex = 0;
	}
}
