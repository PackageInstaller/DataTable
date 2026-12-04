namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;

public class SaveArea : BaseTailingArea
{
	protected override void OnEnterArea(TEntity entity)
	{
		if (entity is TailingNpcEntity { isTrackingTarget: not false } tailingNpcEntity)
		{
			MsgDispatcher.Broadcast(MsgEventType.TailingSave, tailingNpcEntity.CurrentSavePathIndex, myPos);
		}
	}

	protected override void OnExitArea(TEntity entity)
	{
	}

	protected override void OnDispose()
	{
	}
}
