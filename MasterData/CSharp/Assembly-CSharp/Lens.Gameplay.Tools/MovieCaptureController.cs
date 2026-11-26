using System;
using RenderHeads.Media.AVProMovieCapture;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class MovieCaptureController : MonoBehaviour
{
	[SerializeField]
	private CaptureBase m_Capture;

	[SerializeField]
	private float m_MaxTime = -1f;

	private string m_LastFilePath;

	private Action<bool, string> m_CaptureComplateCallBack;

	public CaptureBase Capture
	{
		get
		{
			return m_Capture;
		}
		set
		{
			if (m_Capture != value)
			{
				RemoveCapture();
			}
			m_Capture = value;
			InitCapture();
		}
	}

	public string LastFilePath => m_LastFilePath;

	public bool StartCapture(Action<bool, string> complateCB = null)
	{
		if (m_Capture != null)
		{
			m_CaptureComplateCallBack = complateCB;
			return m_Capture.StartCapture();
		}
		return false;
	}

	public void StopCapture()
	{
		if (m_Capture != null)
		{
			m_Capture.StopCapture();
		}
	}

	public void CancelCapture()
	{
		if (m_Capture != null)
		{
			m_Capture.CancelCapture();
		}
	}

	public void PauseCapture()
	{
		if (m_Capture != null)
		{
			m_Capture.PauseCapture();
		}
	}

	public void ResumeCapture()
	{
		if (m_Capture != null)
		{
			m_Capture.ResumeCapture();
		}
	}

	public void SetMaxMovieTime(float time)
	{
		m_MaxTime = time;
		RefreshCaptureStopSeconds();
	}

	private void RefreshCaptureStopSeconds()
	{
		if (m_Capture != null)
		{
			if (m_MaxTime > 0f)
			{
				m_Capture.StopMode = StopMode.SecondsEncoded;
				m_Capture.StopAfterSecondsElapsed = m_MaxTime;
			}
			else
			{
				m_Capture.StopMode = StopMode.None;
			}
		}
	}

	private void OnCaptureFinish(FileWritingHandler handler)
	{
		bool flag = handler.Status == FileWritingHandler.CompletionStatus.Completed;
		m_LastFilePath = (flag ? handler.FinalPath : null);
		m_CaptureComplateCallBack?.Invoke(flag, handler.FinalPath);
		m_CaptureComplateCallBack = null;
	}

	private void InitCapture()
	{
		if (!(m_Capture == null))
		{
			CaptureBase capture = m_Capture;
			capture.CompletedFileWritingAction = (Action<FileWritingHandler>)Delegate.Combine(capture.CompletedFileWritingAction, new Action<FileWritingHandler>(OnCaptureFinish));
			RefreshCaptureStopSeconds();
		}
	}

	private void RemoveCapture()
	{
		if (!(m_Capture == null))
		{
			CaptureBase capture = m_Capture;
			capture.CompletedFileWritingAction = (Action<FileWritingHandler>)Delegate.Remove(capture.CompletedFileWritingAction, new Action<FileWritingHandler>(OnCaptureFinish));
			m_CaptureComplateCallBack = null;
			if (m_Capture.IsCapturing())
			{
				m_Capture.CancelCapture();
			}
			m_Capture = null;
			m_LastFilePath = null;
		}
	}

	private void Awake()
	{
		InitCapture();
	}

	private void OnDestroy()
	{
		RemoveCapture();
	}
}
