using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryTabItemCell : UISelectLoopCell
{
	private MonoLotteryTabItem _monoData;

	private UIButton _btn;

	private ModelLottery _modelLottery;

	private int _configID;

	private bool isPop;

	private bool needPop;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryTabItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		_configID = (int)dataList.get_Item(index);
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_configID);
		_monoData.txtTitle.SetTBText(lotteryTable.Tittle);
		UIUtils.SetActive(_monoData.goNew, _modelLottery.GetRedDot(_configID) > 0);
		RefreshSelect();
	}

	public void SetNeedPop(bool Pop)
	{
		needPop = Pop;
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		if (isSelect && needPop)
		{
			isPop = !isPop;
		}
		RefreshSelect();
	}

	private void RefreshSelect()
	{
		UIUtils.SetActive(_monoData.goNew, flag: false);
	}
}
