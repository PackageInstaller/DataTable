using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;

namespace HttpProto;

[Serializable]
public class ProtoData_Item
{
	public long itemId;

	public int cItemId;

	public int itemNum;

	public int level;

	public int level_break;

	public int awake;

	public int curexp;

	public int locked;

	public int isnew;

	public int user_id;

	public int attr;

	public ProtoData_SuitEntry[] entrys;

	public ProtoData_SuitEntry[] entrys_echo;

	public int echo;

	public long _last_cItemId;

	public string ClientUse = "";

	public int rewardType;

	public int selectNum;

	private GameData_Item _csv;

	public GameData_Item Csv
	{
		get
		{
			if (_last_cItemId != cItemId)
			{
				_last_cItemId = cItemId;
				_csv = null;
			}
			if (_csv != null)
			{
				return _csv;
			}
			_csv = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
			return _csv;
		}
	}

	private ProtoData_Item()
	{
	}

	public ProtoData_Item(ProtoData_Item in_ori)
	{
		if (in_ori == null)
		{
			return;
		}
		itemId = in_ori.itemId;
		cItemId = in_ori.cItemId;
		itemNum = in_ori.itemNum;
		level = in_ori.level;
		level_break = in_ori.level_break;
		awake = in_ori.awake;
		curexp = in_ori.curexp;
		locked = in_ori.locked;
		isnew = in_ori.isnew;
		user_id = in_ori.user_id;
		attr = in_ori.attr;
		if (in_ori.entrys != null)
		{
			entrys = new ProtoData_SuitEntry[in_ori.entrys.Length];
			for (int i = 0; i < entrys.Length; i++)
			{
				entrys[i] = new ProtoData_SuitEntry(in_ori.entrys[i].id, in_ori.entrys[i].value);
			}
		}
		if (in_ori.entrys_echo != null)
		{
			entrys_echo = new ProtoData_SuitEntry[in_ori.entrys_echo.Length];
			for (int j = 0; j < entrys_echo.Length; j++)
			{
				entrys_echo[j] = new ProtoData_SuitEntry(in_ori.entrys_echo[j].id, in_ori.entrys_echo[j].value);
			}
		}
		echo = in_ori.echo;
		ClientUse = in_ori.ClientUse;
		_csv = in_ori.Csv;
		_last_cItemId = in_ori._last_cItemId;
	}

	public ProtoData_Item(int in_csvId, int in_num)
	{
		initConstructor(in_csvId, in_num, 0, 0);
	}

	public ProtoData_Item(int in_csvId, int in_num, int in_level, int in_exp)
	{
		initConstructor(in_csvId, in_num, in_level, in_exp);
	}

	private void initConstructor(int in_csvId, int in_num, int in_level, int in_exp)
	{
		cItemId = in_csvId;
		itemNum = in_num;
		level = in_level;
		curexp = in_exp;
		ClientUse = "";
		_csv = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		_last_cItemId = cItemId;
	}

	public bool Valid()
	{
		return Csv != null;
	}
}
