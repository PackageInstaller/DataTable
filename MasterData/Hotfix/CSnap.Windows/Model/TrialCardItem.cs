using System;
using System.Collections.Generic;
using CSnap.Client;
using cfg.common;

namespace Model;

public class TrialCardItem
{
	private int _itemId;

	private long _expiredTime;

	private long _addedTime;

	public bool IsAvailable()
	{
		if (!IsOwned())
		{
			return IsInTrial();
		}
		return true;
	}

	public bool IsOwned()
	{
		return _expiredTime == 0;
	}

	public bool IsInTrial()
	{
		if (_expiredTime > 0)
		{
			return _expiredTime > Util.GetServerTimeStampMs();
		}
		return false;
	}

	public long GetAddTime()
	{
		return _addedTime;
	}

	public int GetItemId()
	{
		return _itemId;
	}

	public string GetAddTimeString()
	{
		return UIUtils.TimeSpan2String(TimeSpan.FromSeconds(_addedTime));
	}

	public void SetTrialData(int itemId, long expiredTime, long addedTime)
	{
		_itemId = itemId;
		_expiredTime = expiredTime;
		_addedTime = addedTime;
	}

	public string GetTrialTime()
	{
		long num = _expiredTime - Util.GetServerTimeStampMs();
		if (num > 0)
		{
			return UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num));
		}
		return UIUtils.GetLanguageText(558);
	}

	public string GetAddedTimeTips()
	{
		ModelFacade4All.GetModel<ModelItem>();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			return null;
		}
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Param1);
		if (itemsBase2 == null)
		{
			return null;
		}
		string languageText = UIUtils.GetLanguageText(itemsBase2.Name);
		string text = UIUtils.TimeSpan2String(TimeSpan.FromSeconds(_addedTime));
		List<string> list = new List<string>();
		list.Add(languageText);
		list.Add("<color=#FFF65E>" + text + "</color>");
		return string.Join(UIUtils.GetLanguageText(552), list);
	}

	public string GetObtainTips()
	{
		ModelFacade4All.GetModel<ModelItem>();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (itemsBase == null)
		{
			return null;
		}
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Param1);
		if (itemsBase2 == null)
		{
			return null;
		}
		string languageText = UIUtils.GetLanguageText(itemsBase2.Name);
		string arg = UIUtils.TimeSpan2String(TimeSpan.FromSeconds(_addedTime));
		return string.Format(UIUtils.GetLanguageText(560), languageText, arg);
	}

	public void SetTrialExpired(bool notify = true)
	{
		_expiredTime = 0L;
		_addedTime = 0L;
		if ((_itemId != 0) & notify)
		{
			CommandTrialCardExpired command = CommandPool.Instance.GetCommand<CommandTrialCardExpired>();
			RewardData expiredItem = new RewardData((uint)_itemId, 0L);
			command.AddExpiredItem(expiredItem);
			ModelCommand.AddEasyCommand(command, CommandConst.CommandPriority.TrialCardExpired);
		}
	}
}
