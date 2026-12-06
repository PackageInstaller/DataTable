using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;
using GameLogic.UI;

public class UI_AbyssStamp : UIBase
{
	public DList_AbyssStamp _dListBackPackStamp;

	private StampFilterData _stampFilter;

	private Ctrl_AbyssStamp _ctrl;

	public StampFilterData StampFilter => _stampFilter;

	public override void Init()
	{
		base.Init();
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssStamp>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssStamp_RefreshList>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssStamp_RefreshList>(CallBack_RefreshPanel);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RequestData();
		_dListBackPackStamp.InitList();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		_dListBackPackStamp.InitList();
	}

	private void CallBack_RefreshPanel()
	{
		_dListBackPackStamp.InitList();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
