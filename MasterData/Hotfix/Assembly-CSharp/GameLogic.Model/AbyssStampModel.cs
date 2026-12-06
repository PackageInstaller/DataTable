using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class AbyssStampModel : IDataModel
{
	private List<CompStampData> _listCompStamp = new List<CompStampData>();

	public List<CompStampData> ListCompStamp => _listCompStamp;

	public void Init()
	{
		_listCompStamp.Clear();
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(701);
		for (int i = 0; i < itemOfType.Count; i++)
		{
			_listCompStamp.Add(new CompStampData(itemOfType.get_Item(i)));
		}
	}

	public void Reset()
	{
		for (int i = 0; i < _listCompStamp.Count; i++)
		{
			_listCompStamp.get_Item(i).Dispose();
		}
		_listCompStamp.Clear();
	}

	public void Dispose()
	{
		for (int i = 0; i < _listCompStamp.Count; i++)
		{
			_listCompStamp.get_Item(i).Dispose();
		}
		_listCompStamp.Clear();
		_listCompStamp = null;
	}
}
