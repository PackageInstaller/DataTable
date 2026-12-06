using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class CoreStrengthModel : IDataModel
{
	private static readonly int QUICK_FILTER_START_STAR = 2;

	private Buddy _currentBuddy;

	private CompWeaponData _currSelectCore;

	private CoreStrengthPage _currPage;

	private List<ProtoData_Item> _selectList = new List<ProtoData_Item>();

	private int _filterStar = QUICK_FILTER_START_STAR;

	public int OneKeyFilter
	{
		get
		{
			return _filterStar;
		}
		set
		{
			_filterStar = QUICK_FILTER_START_STAR + value;
		}
	}

	public Buddy CurrentBuddy
	{
		get
		{
			return _currentBuddy;
		}
		set
		{
			_currentBuddy = value;
		}
	}

	public CompWeaponData CurrSelectCore
	{
		get
		{
			return _currSelectCore;
		}
		set
		{
			_currSelectCore = value;
		}
	}

	public CoreStrengthPage CurrSelectPage
	{
		get
		{
			return _currPage;
		}
		set
		{
			_currPage = value;
		}
	}

	public List<ProtoData_Item> SelectItemList
	{
		get
		{
			return _selectList;
		}
		set
		{
			_selectList = value;
		}
	}

	public void Dispose()
	{
		_currentBuddy = null;
		_currSelectCore.Dispose();
		_currPage = CoreStrengthPage.Upgrade;
		_selectList.Clear();
	}

	public void Reset()
	{
		GrowupModel model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		if (model != null)
		{
			_currentBuddy = model.CurrentBuddy;
		}
		_currPage = CoreStrengthPage.Upgrade;
		_currSelectCore = new CompWeaponData(null);
		_selectList.Clear();
	}

	public void UpdateCurrentCore(CompWeaponData coreData)
	{
		_currSelectCore = coreData;
	}

	public void ClearSelectList()
	{
		for (int i = 0; i < _selectList.Count; i++)
		{
			_selectList.get_Item(i).selectNum = 0;
		}
		_selectList.Clear();
	}
}
