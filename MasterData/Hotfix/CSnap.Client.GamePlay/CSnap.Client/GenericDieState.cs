using System.Collections;
using Animancer;
using Entitas;

namespace CSnap.Client;

public class GenericDieState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private MotionTransition _dieMontage;

	public GenericDieState(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		_dieMontage = new MotionTransition();
		_dieMontage.FadeDuration = 0.1f;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		if (_dieMontage != null && _dieMontage.Clip != null)
		{
			Parameter.BaseLayer.Play(_dieMontage, fadeinTime, FadeMode.FromStart);
		}
	}

	private IEnumerator Co_StartRagdoll()
	{
		yield return null;
		EnableRagdoll();
	}

	public void EnableRagdoll()
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
