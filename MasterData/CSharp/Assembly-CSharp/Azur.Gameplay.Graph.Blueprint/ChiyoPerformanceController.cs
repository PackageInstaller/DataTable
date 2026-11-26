using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class ChiyoPerformanceController : IClass
{
	public const float CURRENT_WAVE_RADIUS = 15f;

	public const float NEXT_WAVE_RADIUS = 17f;

	private int m_CurWaveIndex;

	private List<TDPlayableChiyoWave> m_WaveConfigs = new List<TDPlayableChiyoWave>();

	internal ChiyoPerformanceWave m_CurWave;

	internal ChiyoPerformanceWave m_PreWave;

	internal ChiyoPerformanceWave m_NextWave;

	private int m_WaveScore;

	internal Transform m_RootTransform;

	private NewCameraTacticsBase m_VirtualCamera;

	private ChiyoPerformanceView m_View;

	private Vector2 m_BallStartPos;

	private Vector2 m_BallStartVelocity;

	internal Vector2 m_LastTickBallPos;

	internal Vector2 m_BallPos;

	private Vector2 m_BallVelocityVec2;

	private float m_BallDragDeltaVel;

	private float m_BallMaxVelocity;

	private Vector2 m_BallGravityVec2;

	private EChiyoBallState m_BallState;

	private float m_BallBaffleStayTime;

	private float m_LastDeltaAngleRad;

	private float m_RotateVelocityRad;

	private float m_RotateDeltaVelocityRad;

	private float m_MaxRotateVelocityRad;

	private float m_Timer;

	private float m_PrepareTime;

	private float m_LoseDelayTime;

	private int m_Score;

	private EInputMapType m_PrevInputMapType;

	private bool m_InputEnable;

	private Vector2 m_OriginMoveAxis;

	private Action<bool> m_OnSettleCb;

	private Action m_OnOutOfGameCb;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EChiyoPerformanceState state { get; private set; }

	public int curDisplayWaveIndex
	{
		get
		{
			if (state <= EChiyoPerformanceState.Idle)
			{
				return 0;
			}
			return m_CurWaveIndex + 1;
		}
	}

	public float ballVelocity
	{
		get
		{
			return m_BallVelocityVec2.magnitude;
		}
		private set
		{
			if (!Mathf.Approximately(m_BallVelocityVec2.magnitude, value))
			{
				m_BallVelocityVec2 = m_BallVelocityVec2.normalized * value;
			}
		}
	}

	public float angleRad { get; private set; }

	public void OnReset()
	{
		CutOutGame();
		state = EChiyoPerformanceState.Invalid;
		m_CurWaveIndex = 0;
		m_WaveConfigs.Clear();
		if (m_CurWave != null)
		{
			ClassManager.Free(m_CurWave);
			m_CurWave = null;
		}
		if (m_PreWave != null)
		{
			ClassManager.Free(m_PreWave);
			m_PreWave = null;
		}
		if (m_NextWave != null)
		{
			ClassManager.Free(m_NextWave);
			m_NextWave = null;
		}
		m_WaveScore = 0;
		m_RootTransform = null;
		if (m_VirtualCamera != null)
		{
			CameraManager.RemoveTactics(m_VirtualCamera);
			m_VirtualCamera = null;
		}
		if (m_View != null)
		{
			ClassManager.Free(m_View);
			m_View = null;
		}
		m_BallStartPos = Vector2.zero;
		m_BallStartVelocity = Vector2.zero;
		m_LastTickBallPos = Vector2.zero;
		m_BallPos = Vector2.zero;
		m_BallVelocityVec2 = Vector2.zero;
		m_BallDragDeltaVel = 0f;
		m_BallMaxVelocity = 0f;
		m_BallGravityVec2 = Vector2.zero;
		m_BallState = EChiyoBallState.Invalid;
		m_BallBaffleStayTime = 0f;
		angleRad = 0f;
		m_LastDeltaAngleRad = 0f;
		m_RotateVelocityRad = 0f;
		m_RotateDeltaVelocityRad = 0f;
		m_MaxRotateVelocityRad = 0f;
		m_Timer = 0f;
		m_PrepareTime = 0f;
		m_LoseDelayTime = 0f;
		m_Score = 0;
		m_PrevInputMapType = EInputMapType.BlanketInputMap;
		m_InputEnable = false;
		m_OriginMoveAxis = Vector2.zero;
		m_OnSettleCb = null;
		m_OnOutOfGameCb = null;
	}

	public void Init(List<int> waveIdList, AliveEntity rootEntity, ChiyoViewInitData viewInitData, ChiyoInitData initData, Action<bool> onSettle, Action onOutOfGame)
	{
		if (state != EChiyoPerformanceState.Invalid)
		{
			MJLog.LogError("千代行艺演 控制器发现重复初始化,检查流程", ELogModule.Playable);
			return;
		}
		if (rootEntity == null || !rootEntity.IsValid() || !rootEntity.transform.IsTransformValid())
		{
			MJLog.LogError("千代行艺演 控制器初始化根位置物体entity不合法,初始化失败", ELogModule.Playable);
			return;
		}
		m_RootTransform = rootEntity.transform.GetRawTransform();
		if (waveIdList == null || waveIdList.Count == 0)
		{
			MJLog.LogError("千代行艺演 控制器初始化无波次id,初始化失败", ELogModule.Playable);
			return;
		}
		m_WaveConfigs.Clear();
		for (int i = 0; i < waveIdList.Count; i++)
		{
			int num = waveIdList.get_Item(i);
			TDPlayableChiyoWave data = TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetData(num);
			if (data == null)
			{
				MJLog.LogError("千代行艺演 控制器初始化第{0}个波次配置id:{1}找不到对应的配表配置,将跳过该波次", i + 1, num, ELogModule.Playable);
			}
			else
			{
				m_WaveConfigs.Add(data);
			}
		}
		if (m_WaveConfigs.Count == 0)
		{
			MJLog.LogError("千代行艺演 控制器初始化没有合法的波次配表配置,初始化失败", ELogModule.Playable);
			return;
		}
		m_BallStartPos = initData.startPoint;
		m_BallStartVelocity = initData.startVelocity;
		m_PrepareTime = initData.prepareTime;
		m_LoseDelayTime = initData.loseDelayTime;
		m_WaveScore = initData.waveScore;
		InitWaves();
		InitBall();
		InitRotate();
		ChangeState(EChiyoPerformanceState.Idle);
		EChiyoPerformanceViewType key = viewInitData?.viewType ?? EChiyoPerformanceViewType.None;
		if (ChiyoPerformanceView.viewTypeDic.TryGetValue(key, out var value))
		{
			m_View = ClassManager.Get(value) as ChiyoPerformanceView;
			if (m_View == null)
			{
				MJLog.LogError("千代行艺演 控制器初始化显示失败,显示类{0}类型不合法", value, ELogModule.Playable);
			}
			else
			{
				m_View.Init(viewInitData, this);
			}
		}
	}

	public void Start(bool skipPrepare = false)
	{
		if (state == EChiyoPerformanceState.Idle)
		{
			ChangeState(EChiyoPerformanceState.Preparing);
			m_View?.Show(isShow: true);
			SwitchCamera(inGame: true);
			SwitchInputMap(inGame: true);
			if (skipPrepare)
			{
				CutToPlaying();
			}
			else
			{
				BeginPlayCountDown();
			}
		}
	}

	public void Stop()
	{
		CutOutGame(reInitData: true);
	}

	public void Update(float deltaTime)
	{
		switch (state)
		{
		case EChiyoPerformanceState.Invalid:
		case EChiyoPerformanceState.Idle:
			return;
		case EChiyoPerformanceState.Preparing:
			if (m_Timer <= 0f)
			{
				CutToPlaying();
			}
			else
			{
				m_Timer -= deltaTime;
			}
			break;
		case EChiyoPerformanceState.Playing:
			UpdateRotateKinematic(deltaTime);
			m_LastDeltaAngleRad = m_RotateVelocityRad * deltaTime;
			angleRad += m_LastDeltaAngleRad;
			angleRad %= MathF.PI * 2f;
			if (angleRad < 0f)
			{
				angleRad += MathF.PI * 2f;
			}
			UpdateBallKinematicAndPos(deltaTime);
			UpdateBallState(deltaTime);
			UpdateWaves(deltaTime);
			break;
		}
		m_View?.Update(deltaTime);
	}

	private void InitWaves()
	{
		m_CurWave = ClassManager.Get<ChiyoPerformanceWave>();
		m_CurWave.Init(m_WaveConfigs.get_Item(0), 0, 15f);
		m_CurWaveIndex = 0;
		if (m_WaveConfigs.Count > 1)
		{
			m_NextWave = ClassManager.Get<ChiyoPerformanceWave>();
			m_NextWave.Init(m_WaveConfigs.get_Item(1), 1, 17f);
		}
	}

	private void InitBall()
	{
		m_BallState = EChiyoBallState.Idle;
		m_LastTickBallPos = m_BallStartPos;
		m_BallPos = m_BallStartPos;
		m_BallVelocityVec2 = Vector2.zero;
		m_BallDragDeltaVel = 0f;
		m_BallMaxVelocity = 0f;
		m_BallGravityVec2 = Vector2.zero;
		SetBallData(1);
	}

	private void InitRotate()
	{
		angleRad = 0f;
		m_RotateVelocityRad = 0f;
		SetRotateData(1);
	}

	private void CutToPlaying()
	{
		ChangeState(EChiyoPerformanceState.Playing);
		AzurWorld.ChallengeMgr.CloseAllPage();
		EnableGameInput(enable: true);
		m_BallVelocityVec2 = m_BallStartVelocity;
		m_LastTickBallPos = m_BallStartPos;
		m_BallPos = m_BallStartPos;
		m_BallState = EChiyoBallState.InRange;
	}

	private void CutToSettle(bool isWin)
	{
		ChangeState(EChiyoPerformanceState.Settle);
		EnableGameInput(enable: false);
		m_OnSettleCb?.Invoke(isWin);
	}

	private void CutOutGame(bool reInitData = false)
	{
		ChangeState(EChiyoPerformanceState.Idle);
		SwitchCamera(inGame: false);
		SwitchInputMap(inGame: false);
		m_View?.Show(isShow: false);
		if (reInitData)
		{
			if (m_CurWave != null)
			{
				ClassManager.Free(m_CurWave);
				m_CurWave = null;
			}
			if (m_PreWave != null)
			{
				ClassManager.Free(m_PreWave);
				m_PreWave = null;
			}
			if (m_NextWave != null)
			{
				ClassManager.Free(m_NextWave);
				m_NextWave = null;
			}
			InitWaves();
			InitBall();
			InitRotate();
			m_Timer = 0f;
			m_Score = 0;
			m_InputEnable = false;
			m_OriginMoveAxis = Vector2.zero;
			m_OnOutOfGameCb?.Invoke();
		}
	}

	private void SwitchCamera(bool inGame)
	{
		if (inGame)
		{
			m_VirtualCamera = CameraManager.CreateTactics<NewCameraTacticsBase>(ECameraType.PlayableFixPointLookDown);
			m_VirtualCamera.SetEnabled(isEnable: true);
			m_VirtualCamera.cineMachineCamera.Follow = m_RootTransform;
			m_VirtualCamera.cineMachineCamera.LookAt = m_RootTransform;
		}
		else if (m_VirtualCamera != null)
		{
			m_VirtualCamera.SetEnabled(isEnable: false);
			m_VirtualCamera = null;
		}
	}

	private void SwitchInputMap(bool inGame)
	{
		if (inGame)
		{
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EChiyoPerformanceRotate, OnMainMovement);
			InputManager.AddAxisListener(InputManager.EInputAxisType.EChiyoPerformanceRotate, OnMainMovement);
			m_PrevInputMapType = InputManager.GetCurrentInputMapType();
			InputManager.SetInputmap(EInputMapType.ChiyoPerformance, enableUI: true);
			InputManager.SetCameraFollowMouse(isFollow: false, MouseControlSource.Gameplay, this);
			return;
		}
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.EChiyoPerformanceRotate, OnMainMovement);
		if (InputManager.currentInputMapType == EInputMapType.ChiyoPerformance)
		{
			InputManager.SetInputmap(m_PrevInputMapType, enableUI: true);
		}
		InputManager.SetCameraFollowMouse(isFollow: true, MouseControlSource.Gameplay, this);
		m_PrevInputMapType = EInputMapType.BlanketInputMap;
	}

	private void EnableGameInput(bool enable)
	{
		m_InputEnable = enable;
	}

	private void BeginPlayCountDown()
	{
		m_Timer = m_PrepareTime;
		m_Timer = 3.3f;
		AzurWorld.ChallengeMgr.PlayStartAnim(ChallengeConst.EChallengeStartPageType.StartThreeTwoOne);
	}

	private void OnMainMovement(Vector2 axis)
	{
		if (m_InputEnable)
		{
			m_OriginMoveAxis = axis;
		}
	}

	private void UpdateRotateKinematic(float deltaTime)
	{
		float x = m_OriginMoveAxis.x;
		if (Mathf.Approximately(x, 0f))
		{
			m_RotateVelocityRad = 0f;
			return;
		}
		float num = deltaTime * m_RotateDeltaVelocityRad;
		int num2 = ((x < 0f) ? 1 : (-1));
		m_RotateVelocityRad += num * (float)num2;
		m_RotateVelocityRad = Mathf.Min(m_RotateVelocityRad, m_MaxRotateVelocityRad);
		m_RotateVelocityRad = Mathf.Max(m_RotateVelocityRad, 0f - m_MaxRotateVelocityRad);
	}

	private void UpdateBallKinematicAndPos(float deltaTime)
	{
		switch (m_BallState)
		{
		case EChiyoBallState.Invalid:
			break;
		case EChiyoBallState.Idle:
			m_BallVelocityVec2 = Vector2.zero;
			break;
		case EChiyoBallState.InRange:
		case EChiyoBallState.BetweenBaffle:
		case EChiyoBallState.OutOfRange:
		{
			m_BallVelocityVec2 += m_BallGravityVec2 * deltaTime;
			float a = ballVelocity - m_BallDragDeltaVel * deltaTime;
			a = Mathf.Max(a, 0f);
			ballVelocity = Mathf.Min(m_BallMaxVelocity, a);
			m_LastTickBallPos = m_BallPos;
			m_BallPos += m_BallVelocityVec2 * deltaTime;
			break;
		}
		case EChiyoBallState.OnBaffle:
			break;
		}
	}

	private void UpdateBallState(float deltaTime)
	{
		switch (m_BallState)
		{
		case EChiyoBallState.Invalid:
		case EChiyoBallState.Idle:
			break;
		case EChiyoBallState.OutOfRange:
			m_Timer -= deltaTime;
			if (m_Timer <= 0f)
			{
				m_Timer = 0f;
				CutToSettle(isWin: false);
			}
			break;
		case EChiyoBallState.InRange:
			m_BallState = m_CurWave.CheckAndUpdateBallState(m_LastTickBallPos, m_BallPos, m_BallVelocityVec2, setOnBaffle: true);
			if (m_BallState == EChiyoBallState.OnBaffle)
			{
				m_Timer = m_BallBaffleStayTime;
			}
			else if (m_BallState == EChiyoBallState.OutOfRange)
			{
				m_Timer = m_LoseDelayTime;
			}
			break;
		case EChiyoBallState.BetweenBaffle:
			m_BallState = m_CurWave.CheckAndUpdateBallState(m_LastTickBallPos, m_BallPos, m_BallVelocityVec2);
			if (m_BallState == EChiyoBallState.OutOfRange)
			{
				m_Timer = m_LoseDelayTime;
			}
			break;
		case EChiyoBallState.OnBaffle:
			m_Timer -= deltaTime;
			if (m_Timer <= 0f)
			{
				m_Timer = 0f;
				if (!m_CurWave.TryMarkBallLeaveBaffle(out m_BallPos, out m_BallVelocityVec2, out var baffleScore))
				{
					MJLog.LogError("千代行艺演 球离开挡板失败！", ELogModule.Playable);
				}
				m_LastTickBallPos = m_BallPos;
				m_Score += baffleScore;
				m_BallState = EChiyoBallState.InRange;
			}
			break;
		}
	}

	private void UpdateWaves(float deltaTime)
	{
		if (m_CurWave.remainBaffleCount == 0)
		{
			MoveToNextWave();
			m_CurWave?.UpdateAngleRad(m_LastDeltaAngleRad, m_RotateVelocityRad);
		}
		else
		{
			m_CurWave.UpdateAngleRad(m_LastDeltaAngleRad, m_RotateVelocityRad);
		}
		m_NextWave?.UpdateAngleRad(m_LastDeltaAngleRad, m_RotateVelocityRad);
	}

	private void MoveToNextWave()
	{
		if (m_CurWave.remainBaffleCount == 0)
		{
			m_Score += m_WaveScore;
		}
		ClassManager.Free(m_PreWave);
		m_PreWave = m_CurWave;
		m_CurWave = m_NextWave;
		m_CurWave?.SetRadius(15f);
		m_NextWave = null;
		m_CurWaveIndex++;
		if (m_CurWaveIndex >= m_WaveConfigs.Count)
		{
			m_View?.OnMovedToNextWave();
			CutToSettle(isWin: true);
			return;
		}
		int num = m_CurWaveIndex + 1;
		if (num < m_WaveConfigs.Count)
		{
			m_NextWave = ClassManager.Get<ChiyoPerformanceWave>();
			m_NextWave.Init(m_WaveConfigs.get_Item(num), num, 17f);
		}
		m_View?.OnMovedToNextWave();
	}

	private void SetBallData(int waveIndex)
	{
		if (m_WaveConfigs.Count > waveIndex)
		{
			TDPlayableChiyoWave tDPlayableChiyoWave = m_WaveConfigs.get_Item(waveIndex - 1);
			m_BallBaffleStayTime = tDPlayableChiyoWave.reboundStayTime;
			m_BallDragDeltaVel = tDPlayableChiyoWave.dragDeltaVelocity;
			m_BallMaxVelocity = tDPlayableChiyoWave.maxVelocity;
			if (ballVelocity > m_BallMaxVelocity)
			{
				ballVelocity = m_BallMaxVelocity;
			}
			float gravityDirectionAngle = tDPlayableChiyoWave.gravityDirectionAngle;
			gravityDirectionAngle %= 360f;
			if (gravityDirectionAngle > 180f)
			{
				gravityDirectionAngle -= 360f;
			}
			if (gravityDirectionAngle <= -180f)
			{
				gravityDirectionAngle += 360f;
			}
			float f = gravityDirectionAngle * (MathF.PI / 180f);
			m_BallGravityVec2 = new Vector2(0f - Mathf.Sin(f), 0f - Mathf.Cos(f));
			m_BallGravityVec2 *= tDPlayableChiyoWave.gravityDeltaVelocity;
		}
	}

	private void SetRotateData(int waveIndex)
	{
		if (m_WaveConfigs.Count > waveIndex)
		{
			TDPlayableChiyoWave tDPlayableChiyoWave = m_WaveConfigs.get_Item(waveIndex - 1);
			m_RotateDeltaVelocityRad = MathF.PI / 180f * tDPlayableChiyoWave.rotateDeltaVelocity;
			m_MaxRotateVelocityRad = MathF.PI / 180f * tDPlayableChiyoWave.maxRotateVelocity;
			if (m_RotateVelocityRad > m_MaxRotateVelocityRad)
			{
				m_RotateVelocityRad = m_MaxRotateVelocityRad;
			}
		}
	}

	private void ChangeState(EChiyoPerformanceState newState)
	{
		EChiyoPerformanceState prevState = state;
		state = newState;
		m_View?.OnStateChanged(prevState);
	}
}
