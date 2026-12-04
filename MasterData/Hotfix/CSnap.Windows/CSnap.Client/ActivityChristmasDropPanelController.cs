namespace CSnap.Client;

public class ActivityChristmasDropPanelController : ActivityPanelBase
{
	private MonoActivityChristmasDropPanelController monoData;

	private ActivityMouldBase _titleItem;

	private ActivityMouldBase _funcDropItem;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_titleItem == null)
		{
			_titleItem = monoData.transTitle.GetComponent<ActivityMouldBase>();
		}
		if (_funcDropItem == null)
		{
			_funcDropItem = monoData.transFuncDrop.GetComponent<ActivityMouldBase>();
		}
		_titleItem?.MouldInit();
		_funcDropItem?.MouldInit();
	}

	protected override void OnClose()
	{
		base.OnClose();
		_titleItem?.MouldDispose();
		_funcDropItem?.MouldDispose();
	}

	protected override void OnReset()
	{
		_titleItem?.SetActId(_actId);
		_funcDropItem?.SetActId(_actId);
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		_titleItem?.SetActId(_actId);
		_funcDropItem?.SetActId(_actId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityChristmasDropPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
