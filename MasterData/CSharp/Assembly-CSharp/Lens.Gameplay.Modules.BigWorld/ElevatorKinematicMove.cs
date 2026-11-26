using System;
using AK.Wwise;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElevatorKinematicMove : KinematicBase
{
	private enum EAudioState
	{
		None,
		Audio1,
		Audio2,
		Audio3
	}

	public Transform airWall;

	private float _moveTime = 3f;

	private Rigidbody _rigidbody;

	private Vector3 m_StartPosition;

	private Vector3 m_TargetPosition;

	private MoveMode m_MoveMode;

	private Action m_EndCb;

	private bool m_IsPlay;

	private float m_CurrentMoveTime;

	private string m_StartAudioName;

	private string m_RunningAudioName;

	private string m_EndAudioName;

	private float m_StartAudioTime;

	private float m_RunningAudioTime;

	private bool m_IsPlayAudio;

	private EAudioState m_AudioState;

	private AudioSourceWrap m_audioSourceWrap;

	public float moveTime
	{
		get
		{
			return _moveTime;
		}
		set
		{
			_moveTime = Mathf.Max(0.0001f, value);
		}
	}

	public static float EaseInOut(float time, float duration)
	{
		return -0.5f * (Mathf.Cos(MathF.PI * time / duration) - 1f);
	}

	public void OnValidate()
	{
		moveTime = _moveTime;
	}

	protected override void OnInit(float speed, Vector3 startPos, Vector3 endPos, MoveMode moveMode)
	{
		m_CurrentMoveTime = 0f;
		m_StartPosition = transform.parent.TransformPoint(startPos);
		m_TargetPosition = transform.parent.TransformPoint(endPos);
		_moveTime = Vector3.Distance(m_StartPosition, m_TargetPosition) / speed;
		m_MoveMode = moveMode;
		SetAirWallSize(Vector3.Distance(m_StartPosition, m_TargetPosition));
	}

	protected override void OnInit(VehicleEventData data, MoveMode moveMode)
	{
		m_CurrentMoveTime = 0f;
		m_StartPosition = transform.parent.TransformPoint(data.startPos);
		m_TargetPosition = transform.parent.TransformPoint(data.endPos);
		_moveTime = Vector3.Distance(m_StartPosition, m_TargetPosition) / data.speed;
		m_MoveMode = moveMode;
		SetAirWallSize(Vector3.Distance(m_StartPosition, m_TargetPosition));
		InitAudio(data);
	}

	private void InitAudio(VehicleEventData data)
	{
		m_EndAudioName = data.endAudioName;
		m_RunningAudioName = data.runningAudioName;
		m_StartAudioName = data.startAudioName;
		m_StartAudioTime = data.startAudioTime;
		m_RunningAudioTime = data.runningAudioTime;
		if (!string.IsNullOrEmpty(data.startAudioName))
		{
			m_IsPlayAudio = true;
		}
		m_AudioState = EAudioState.None;
	}

	protected override void OnPlay(Action endCb)
	{
		m_EndCb = endCb;
		m_IsPlay = true;
		if (m_TargetPosition.y < m_StartPosition.y && (bool)airWall)
		{
			airWall.gameObject.SetActive(value: true);
		}
		StopAudio();
		AzurWorld.EngineFunctionWrapMgr.EnableEngineFunction(EEngineFunctionBoolean.ShadowForceUpdate);
	}

	protected override void OnSetPos()
	{
		m_IsPlay = false;
		UpdatePosition(m_StartPosition);
	}

	public override void Init()
	{
	}

	public override void BeforeUpdate()
	{
		if (AzurWorld.WorldElapseMgr.IsPauseState() || AzurWorld.PetCatchManagerMgr.IsPlayerInPetCatchState() || !m_IsPlay)
		{
			return;
		}
		m_CurrentMoveTime += Time.deltaTime;
		Vector3 vector = Vector3.zero;
		switch (m_MoveMode)
		{
		case MoveMode.One:
			vector = OneMove();
			if (vector == Vector3.zero)
			{
				m_CurrentMoveTime = 0f;
				AzurWorld.EngineFunctionWrapMgr.DisableEngineFunction(EEngineFunctionBoolean.ShadowForceUpdate);
				m_EndCb?.Invoke();
				if ((bool)airWall)
				{
					airWall.gameObject.SetActive(value: false);
				}
				StopAudio();
				m_EndCb = null;
				return;
			}
			break;
		case MoveMode.PingPong:
			vector = PingPongMove();
			break;
		}
		UpdatePosition(vector);
		PlayAudio();
	}

	protected override void OnReset()
	{
		UpdatePosition(m_TargetPosition);
		m_IsPlayAudio = false;
		m_IsPlay = false;
		m_AudioState = EAudioState.None;
		m_EndCb?.Invoke();
		m_EndCb = null;
		if ((bool)airWall)
		{
			airWall.gameObject.SetActive(value: false);
		}
		StopAudio();
		AzurWorld.EngineFunctionWrapMgr.DisableEngineFunction(EEngineFunctionBoolean.ShadowForceUpdate);
	}

	private void PlayAudio()
	{
		if (m_IsPlayAudio && !string.IsNullOrEmpty(m_StartAudioName) && !string.IsNullOrEmpty(m_EndAudioName) && !string.IsNullOrEmpty(m_RunningAudioName))
		{
			if (m_CurrentMoveTime < m_StartAudioTime && m_AudioState != EAudioState.Audio1)
			{
				m_AudioState = EAudioState.Audio1;
				m_audioSourceWrap = AudioManager.Play(m_StartAudioName, gameObject);
			}
			if (m_CurrentMoveTime >= m_StartAudioTime && m_CurrentMoveTime < m_StartAudioTime + m_RunningAudioTime && m_AudioState != EAudioState.Audio2)
			{
				m_AudioState = EAudioState.Audio2;
				m_audioSourceWrap = AudioManager.Play(m_RunningAudioName, gameObject);
			}
			if (m_CurrentMoveTime >= m_StartAudioTime + m_RunningAudioTime && m_AudioState != EAudioState.Audio3)
			{
				m_AudioState = EAudioState.Audio3;
				m_audioSourceWrap = AudioManager.Play(m_EndAudioName, gameObject);
			}
		}
	}

	private void StopAudio()
	{
		m_audioSourceWrap.Stop();
	}

	private Vector3 PingPongMove()
	{
		float t = EaseInOut(Mathf.PingPong(Time.time, _moveTime), _moveTime);
		return Vector3.Lerp(m_StartPosition, m_TargetPosition, t);
	}

	private Vector3 OneMove()
	{
		if (m_CurrentMoveTime > _moveTime)
		{
			m_IsPlay = false;
			return Vector3.zero;
		}
		float t = m_CurrentMoveTime / _moveTime;
		return Vector3.Lerp(m_StartPosition, m_TargetPosition, t);
	}

	private void SetAirWallSize(float height)
	{
		if ((bool)airWall)
		{
			Vector3 localScale = airWall.transform.localScale;
			localScale.y = height;
			airWall.transform.localScale = localScale;
			airWall.transform.localPosition = new Vector3(airWall.transform.localPosition.x, (0f - height) / 2f - 0.5f, airWall.transform.localPosition.z);
		}
	}
}
