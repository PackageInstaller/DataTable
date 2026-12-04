using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl.Component;

public class TailingUIViewComponent : TComponent
{
	private UILightDialog dialogWindow;

	private UIAlertItem _uiAlertItem;

	private TailingNpcEntity _tailingNpcEntity;

	public override void OnCreate(TEntity entity)
	{
		if (entity is TailingNpcEntity tailingNpcEntity)
		{
			_tailingNpcEntity = tailingNpcEntity;
		}
		else
		{
			LogGame.LogError("entity 不是 TailingNpcEntity");
		}
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_uiAlertItem != null && _uiAlertItem.gameObject.activeSelf)
		{
			_uiAlertItem.RefreshPosition();
		}
	}

	protected override void OnDispose()
	{
	}
}
