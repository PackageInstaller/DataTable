using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class DeadViewComponent : TComponent
{
	public const float DeadAnimeDuration = 2f;

	private UnitView _unit;

	public bool realDead;

	private bool _callRelive;

	private bool _fakeDead;

	private AutoResetUniTaskCompletionSource _deadTask;

	private uint _deadAnimTimer;

	protected override void OnDispose()
	{
		StopTimer();
		if (_deadTask != null)
		{
			AutoResetUniTaskCompletionSource deadTask = _deadTask;
			_deadTask = null;
			deadTask.TrySetCanceled();
		}
		if (_callRelive)
		{
			_unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent)?.Relive();
			_callRelive = false;
		}
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as UnitView;
	}

	public void Initialize(bool fakeDead)
	{
		_fakeDead = fakeDead;
		_unit.GetComponent<HaloViewComponent>(ETComponentType.HaloViewComponent)?.OnDead(fakeDead);
		_unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).Die();
		StopTimer();
		_deadAnimTimer = Singleton<TimerManager>.Instance.StartTimer(Dead, 2f);
	}

	private void Dead()
	{
		realDead = true;
		if (!_unit.disposed && !_fakeDead)
		{
			_unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).enabled = false;
		}
		if (_deadTask != null)
		{
			AutoResetUniTaskCompletionSource deadTask = _deadTask;
			_deadTask = null;
			deadTask.TrySetResult();
		}
	}

	public void Relive()
	{
		_callRelive = true;
	}

	public UniTask RealDeadAwait()
	{
		if (realDead)
		{
			return UniTask.CompletedTask;
		}
		if (_deadTask == null)
		{
			_deadTask = AutoResetUniTaskCompletionSource.Create();
		}
		return _deadTask.Task;
	}

	private void StopTimer()
	{
		if (_deadAnimTimer != 0)
		{
			uint deadAnimTimer = _deadAnimTimer;
			_deadAnimTimer = 0u;
			deadAnimTimer.StopTimer();
		}
	}
}
