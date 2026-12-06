using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class MallModel : IDataModel
{
	private int _currShopId;

	private int _currPage;

	public int CurrShopId
	{
		get
		{
			return _currShopId;
		}
		set
		{
			_currShopId = value;
		}
	}

	public int CurrSelectPage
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

	public int PendingAutoBuyShopId { get; set; }

	public void Dispose()
	{
		_currPage = 0;
		_currShopId = 0;
		PendingAutoBuyShopId = 0;
	}

	public void Reset()
	{
		_currPage = 0;
		_currShopId = 0;
	}
}
