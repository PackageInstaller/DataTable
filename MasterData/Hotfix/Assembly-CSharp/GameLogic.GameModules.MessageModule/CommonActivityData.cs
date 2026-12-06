using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;

namespace GameLogic.GameModules.MessageModule;

public class CommonActivityData
{
	public GameData_Activity csvData;

	private long _startTimestamp;

	private long _endTimestamp;

	private string _start_date;

	private string _end_date;

	private bool _isExpired;

	private bool _isActive;

	private bool _isOpen;

	private bool _showMainBanner;

	private bool _completed;

	private string _open_condition;

	private string _close_condition;

	private int _sort;

	private bool _isRechrage;

	public int Sort => _sort;

	public long StartTimestamp => _startTimestamp;

	public long EndTimestamp => _endTimestamp;

	public string StartDate => _start_date;

	public string EndDate => _end_date;

	public bool ShowMainBanner => _showMainBanner;

	public bool IsExpired => _isExpired;

	public bool IsActive => _isActive;

	public bool IsOpen => _isOpen;

	public bool IsRecharge => _isRechrage;

	public bool IsTimeCtrlClose => _endTimestamp != 0;

	public CommonActivityData(GameData_Activity csvData, CSV_Activity serverData)
	{
		this.csvData = csvData;
		string text = "yyyy/MM/dd";
		if (serverData.expiration != 0)
		{
			_startTimestamp = Singleton<PlayerManager>.Get().Master.CreateTime / 1000;
			_start_date = Misc.Timestamp2DateTime(_startTimestamp).ToString(text);
			_endTimestamp = _startTimestamp + serverData.expiration * 24 * 3600;
			_end_date = Misc.Timestamp2DateTime(_endTimestamp).ToString(text);
		}
		else
		{
			if (!string.IsNullOrEmpty(serverData.start_date))
			{
				_startTimestamp = long.Parse(serverData.start_date) / 1000;
				_start_date = Misc.Timestamp2DateTime(_startTimestamp).ToString(text);
			}
			if (!string.IsNullOrEmpty(serverData.end_date))
			{
				_endTimestamp = long.Parse(serverData.end_date) / 1000;
				_end_date = Misc.Timestamp2DateTime(_endTimestamp).ToString(text);
			}
		}
		_showMainBanner = !string.IsNullOrEmpty(csvData.route_mainbanner);
		csvData.systemopen = serverData.systemopen;
		_isExpired = false;
		_isActive = true;
		_isOpen = true;
		_completed = false;
		_close_condition = serverData.close_condition;
		_open_condition = serverData.open_condition;
		_sort = serverData.sort;
		_isRechrage = csvData.recharge == 1;
		RefreshStatus();
	}

	public void SetCompleted()
	{
		_completed = true;
	}

	public bool RefreshStatus()
	{
		if (_isExpired)
		{
			return false;
		}
		if (IsTimeCtrlClose)
		{
			long serverTime_tsSec = Misc.GetServerTime_tsSec();
			_isExpired = serverTime_tsSec > _endTimestamp;
		}
		if (_isExpired)
		{
			_isActive = false;
			_isOpen = false;
			return true;
		}
		bool flag = Singleton<PopupManager>.Get().IsActivityOpenConditionArrived(_open_condition);
		bool flag2 = Singleton<PopupManager>.Get().IsActivityCloseConditionArrived(_close_condition);
		bool flag3 = (Singleton<SystemOpenManager>.Get().IsSystemOpen((EnumSystemOpen)csvData.systemopen) && !_completed && !flag2) & flag;
		bool flag4 = flag3;
		if (flag4 && IsTimeCtrlClose)
		{
			long serverTime_tsSec2 = Misc.GetServerTime_tsSec();
			flag4 &= serverTime_tsSec2 >= _startTimestamp && serverTime_tsSec2 < _endTimestamp;
		}
		bool result = flag3 != _isActive || flag4 != _isOpen;
		_isActive = flag3;
		_isOpen = flag4;
		return result;
	}
}
