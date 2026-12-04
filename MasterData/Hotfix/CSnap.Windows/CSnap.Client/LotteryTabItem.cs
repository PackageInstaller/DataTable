using System.Collections;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryTabItem : AUISelectLoopCell
{
	private MonoLotteryTabItem _monoData;

	private ModelLottery _modelLottery;

	private TbLotteryTable _lotteryTB;

	private GameObject selectObj;

	private int curLottery;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryTabItem>();
		}
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		if (_lotteryTB == null)
		{
			_lotteryTB = PbConfigManager.GetTables().TbLotteryTable;
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		int num = (int)dataList.get_Item(index);
		LotteryTable lotteryTable = _lotteryTB.Get(num);
		if (lotteryTable != null)
		{
			_monoData.txtTitle.SetTBText(lotteryTable.Tittle);
			UIUtils.SetImage(lotteryTable.TitleIcon, _monoData.imgBg);
		}
		LotteryMould lotteryMould = PbConfigManager.GetTables().TbLotteryMould.Get(num);
		if (lotteryMould != null)
		{
			if (!string.IsNullOrEmpty(lotteryMould.TabSelectPrefab))
			{
				if (selectObj != null)
				{
					if (selectObj.name != lotteryMould.TabSelectPrefab + "(Clone)")
					{
						AssetFacade4Lobby.DestroyGameObject(selectObj);
						selectObj = null;
						selectObj = AssetFacade4Lobby.InstantiateGameObject(lotteryMould.TabSelectPrefab, _monoData.goSelect.transform);
					}
				}
				else
				{
					selectObj = AssetFacade4Lobby.InstantiateGameObject(lotteryMould.TabSelectPrefab, _monoData.goSelect.transform);
				}
			}
			else if (selectObj != null)
			{
				AssetFacade4Lobby.DestroyGameObject(selectObj);
				selectObj = null;
			}
		}
		curLottery = num;
		UIUtils.SetActive(_monoData.goNew, _modelLottery.GetRedDot(num) > 0);
		OnSelected(IsSelect);
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		GetComponent<UIButton>().interactable = !isSelect;
		if (isSelect)
		{
			UIUtils.SetActive(_monoData.goNew, flag: false);
			_modelLottery.SetNewDot(curLottery);
		}
		if (selectObj == null)
		{
			_monoData.goNormal.SetActive(value: true);
			return;
		}
		_monoData.goNormal.SetActive(!isSelect);
		_monoData.goSelect.SetActive(isSelect);
	}
}
