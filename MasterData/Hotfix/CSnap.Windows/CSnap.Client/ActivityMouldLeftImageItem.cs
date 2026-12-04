using cfg.common;

namespace CSnap.Client;

public class ActivityMouldLeftImageItem : ActivityMouldBase
{
	private MonoActivityMouldLeftImageItem _monoData;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldLeftImageItem>();
		}
	}

	public override void __RefreshUI()
	{
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
		if (activityMould != null)
		{
			UIUtils.SetImageAsync(activityMould.PictureParam, _monoData.rawImgMascot);
		}
	}
}
