using System;
using UnityEngine;

namespace Lens.Framework.Managers;

[Serializable]
public class RecordCameraPOVValue : IRecordValue
{
	[SerializeField]
	private float m_frameTime;

	[SerializeField]
	private float m_H;

	[SerializeField]
	private float m_V;

	public float frameTime => m_frameTime;

	public RecordCameraPOVValue(float frameTime)
	{
		m_frameTime = frameTime;
		m_H = CameraManager.GetTactics().GetCameraPovH();
		m_V = CameraManager.GetTactics().GetCameraPovV();
	}

	public void Playback(InputManager inputManager)
	{
		CameraManager.GetTactics().SetCameraPOVHV(m_H, m_V);
	}
}
