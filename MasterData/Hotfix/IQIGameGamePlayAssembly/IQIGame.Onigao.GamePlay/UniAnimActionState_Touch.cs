using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_Touch(UniAnim uniAnim) : UniAnimActionFsmBaseState(uniAnim)
{
	private const float TouchStartTimeout = 1f;

	private readonly List<int> _touchTags = new List<int>();

	private float _touchStartTimer;

	private bool _touchStarted;

	public override EUniAnimActionState stateId => EUniAnimActionState.Touch;

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		_touchTags.Clear();
		_touchStartTimer = 0f;
		_touchStarted = false;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!_touchStarted)
		{
			_touchStartTimer += deltaTime;
			if (_touchStartTimer >= 1f)
			{
				ChangeState(EUniAnimActionState.Idle);
			}
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		_touchTags.Clear();
		_touchStarted = false;
		_touchStartTimer = 0f;
	}

	public override void OnEvent(EUniAnimActionEvent eventId, params object[] args)
	{
		base.OnEvent(eventId, args);
		if ((eventId == EUniAnimActionEvent.TouchClick || eventId == EUniAnimActionEvent.TouchLongPress) && args.Length != 0 && args[0] is IReadOnlyList<int> readOnlyList)
		{
			_touchTags.Clear();
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				_touchTags.Add(readOnlyList.get_Item(i));
			}
			OnTouch().Forget();
		}
	}

	private async UniTaskVoid OnTouch()
	{
		_touchStarted = true;
		await PlayAction(_touchTags);
		ChangeState(EUniAnimActionState.Idle);
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle && nextId != EUniAnimActionState.Gift && nextId != EUniAnimActionState.NewMsg)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}
}
