using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public class ObstructArea : BaseTailingArea
{
	private TailingObstruct obstruct;

	private bool _initState;

	public override void Init(TailingAreaMono tailingAreaMono)
	{
		base.Init(tailingAreaMono);
		obstruct = ClassPool<TailingObstruct>.Get();
		if (tailingAreaMono is TailingObstructAreaMono tailingObstructAreaMono)
		{
			obstruct.Init(tailingObstructAreaMono.obstruct);
			obstruct.SetDoorOpen(tailingObstructAreaMono.isOpen);
			_initState = tailingObstructAreaMono.isOpen;
		}
		else
		{
			LogGame.LogError("ObstructArea Init error, tailingAreaMono is " + tailingAreaMono.name);
		}
	}

	public override void Restart()
	{
		base.Restart();
		obstruct?.SetDoorOpen(_initState);
	}

	protected override void OnEnterArea(TEntity entity)
	{
		if (entity is TailingNpcEntity { isTrackingTarget: not false })
		{
			obstruct.SetDoorOpen(!_initState);
		}
	}

	protected override void OnExitArea(TEntity entity)
	{
	}

	protected override void OnDispose()
	{
		if (obstruct != null)
		{
			ClassPool.PutAutoType(obstruct);
			obstruct = null;
			_initState = false;
		}
	}
}
