using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace Live2D.Cubism.Framework.MotionFade;

public class CubismFadeStateObserver : StateMachineBehaviour, GMEEIGJNPDB
{
	private CubismFadeMotionList _cubismFadeMotionList;

	private List<MBCLOJJHOBE> _playingMotions;

	private bool _isDefaulState;

	private int _layerIndex;

	private float _layerWeight;

	private bool _isStateTransitionFinished;

	public float GFLIIJJKJKH()
	{
		return _layerWeight;
	}

	public override void OnStateExit(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		_isStateTransitionFinished = true;
	}

	private void OnEnable()
	{
		_isStateTransitionFinished = false;
		if (_playingMotions == null)
		{
			_playingMotions = new List<MBCLOJJHOBE>();
		}
	}

	public bool PPJDGGHGMBD()
	{
		return _isDefaulState;
	}

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB, AnimatorControllerPlayable OINGEAGOEFI)
	{
		CubismFadeController component = JODIKCJCEIP.gameObject.GetComponent<CubismFadeController>();
		if (component == null)
		{
			return;
		}
		_cubismFadeMotionList = component.CubismFadeMotionList;
		_layerIndex = DBCJOJGIAGB;
		_layerWeight = ((_layerIndex == 0) ? 1f : JODIKCJCEIP.GetLayerWeight(_layerIndex));
		AnimatorClipInfo[] array = OINGEAGOEFI.GetNextAnimatorClipInfo(DBCJOJGIAGB);
		_isDefaulState = array.Length == 0;
		if (_isDefaulState)
		{
			array = OINGEAGOEFI.GetCurrentAnimatorClipInfo(DBCJOJGIAGB);
		}
		if (_playingMotions.Count > 0 && _playingMotions.get_Item(_playingMotions.Count - 1).Motion != null)
		{
			MBCLOJJHOBE value = _playingMotions.get_Item(_playingMotions.Count - 1);
			float time = Time.time;
			float endTime = time + value.Motion.FadeOutTime;
			value.EndTime = endTime;
			while (value.IsLooping && !(value.StartTime + value.Motion.MotionLength >= time))
			{
				value.StartTime += value.Motion.MotionLength;
			}
			_playingMotions.set_Item(_playingMotions.Count - 1, value);
		}
		MBCLOJJHOBE item = default;
		for (int i = 0; i < array.Length; i++)
		{
			int num = -1;
			AnimationEvent[] events = array[i].clip.events;
			for (int j = 0; j < events.Length; j++)
			{
				if (!(events[j].functionName != "InstanceId"))
				{
					num = events[j].intParameter;
					break;
				}
			}
			int num2 = -1;
			for (int k = 0; k < _cubismFadeMotionList.MotionInstanceIds.Length; k++)
			{
				if (_cubismFadeMotionList.MotionInstanceIds[k] == num)
				{
					num2 = k;
					break;
				}
			}
			item.Motion = ((num2 == -1) ? null : _cubismFadeMotionList.CubismFadeMotionObjects[num2]);
			item.Speed = 1f;
			item.StartTime = Time.time;
			item.FadeInStartTime = Time.time;
			item.EndTime = ((item.Motion.MotionLength <= 0f) ? (-1f) : (item.StartTime + item.Motion.MotionLength));
			item.IsLooping = array[i].clip.isLooping;
			item.OIHOGHDOJED = 0f;
			_playingMotions.Add(item);
		}
	}

	public bool FAEGDNFPKJC()
	{
		return _isStateTransitionFinished;
	}

	public void FIODBBGCHFP(bool OGLKPEKPCIA)
	{
		_isStateTransitionFinished = OGLKPEKPCIA;
	}

	public List<MBCLOJJHOBE> KILLPFHMHOO()
	{
		return _playingMotions;
	}

	public void MONEBKPEEGH(int JFDBEBMJNEE)
	{
		_playingMotions.RemoveAt(JFDBEBMJNEE);
	}
}
