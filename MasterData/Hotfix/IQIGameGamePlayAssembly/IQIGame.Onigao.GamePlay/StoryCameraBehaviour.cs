using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryCameraBehaviour : PlayableBehaviour
{
	public string curvePath;

	public Vector3 startPos;

	public Vector3 startRot;

	public float cameraMoveTime;

	private double startTime = -1.0;

	private const float DefaultFov = 26.2f;

	private CameraCurveConfig cameraCofnig;

	private CinemachineVirtualCamera vc;

	private bool _startLoading;

	public static ScriptPlayable<StoryCameraBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<StoryCameraBehaviour>.Null;
		}
		return ScriptPlayable<StoryCameraBehaviour>.Create(graph);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!(startTime < 0.0))
		{
			if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
			{
				EndMove();
				return;
			}
			if (cameraCofnig == null)
			{
				StartMove().Forget();
				return;
			}
			float cameraPos = (float)playable.GetTime();
			SetCameraPos(cameraPos);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		startTime = playable.GetTime();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		EndMove();
	}

	private async UniTaskVoid StartMove()
	{
		if (string.IsNullOrEmpty(curvePath) || _startLoading)
		{
			return;
		}
		_startLoading = true;
		cameraCofnig = await CameraCurveFactory.GetConfig(curvePath);
		if (cameraCofnig == null)
		{
			_startLoading = false;
			return;
		}
		vc = Singleton<StoryManager>.Instance.storyVisualCamera;
		if (!vc)
		{
			_startLoading = false;
			return;
		}
		Transform parent = vc.transform.parent;
		Transform parent2 = parent.parent;
		parent2.transform.position = startPos;
		parent2.transform.rotation = Quaternion.Euler(startRot);
		parent.localRotation = cameraCofnig.rootRotation;
		if (cameraMoveTime > 0f && !StoryClientUtil.IsEditorMode)
		{
			if (!ManagerCenter.UI.MainCamera)
			{
				cameraCofnig = null;
				return;
			}
			CinemachineBrain rCameraBrain = ManagerCenter.UI.MainCamera.GetComponent<CinemachineBrain>();
			if ((bool)rCameraBrain)
			{
				float oldTime = rCameraBrain.m_DefaultBlend.m_Time;
				rCameraBrain.m_DefaultBlend.m_Time = cameraMoveTime;
				parent.gameObject.SetActive(value: true);
				vc.gameObject.SetActive(value: true);
				await Singleton<TimerManager>.Instance.StartOneTimer(cameraMoveTime).AwaitTimer();
				rCameraBrain.m_DefaultBlend.m_Time = oldTime;
			}
		}
		else
		{
			parent.gameObject.SetActive(value: true);
			vc.gameObject.SetActive(value: true);
		}
		SetCameraPos(0f);
		_startLoading = false;
	}

	private void EndMove()
	{
		_ = cameraCofnig != null;
		vc = null;
		cameraCofnig = null;
	}

	private void SetCameraPos(float time)
	{
		if (!(cameraCofnig == null) && (bool)vc)
		{
			CameraCurveConfig.TryGetVector3(cameraCofnig.pos, time, out var value);
			CameraCurveConfig.TryGetQuaternion(cameraCofnig.rot, time, out var value2);
			vc.transform.localPosition = value;
			vc.transform.localRotation = value2;
			float curveValue = CameraCurveConfig.GetCurveValue(cameraCofnig.fov, time);
			vc.m_Lens.FieldOfView = ((curveValue > 0f) ? curveValue : 26.2f);
		}
	}
}
