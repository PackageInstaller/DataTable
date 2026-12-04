using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class LotteryDescPanelController : APanelController
{
	public enum TABTYPE
	{
		Desc,
		Probability
	}

	private enum LanguageID
	{
		Desc = 12011,
		Probability = 8244
	}

	private MonoLotteryDescPanelController monoData;

	private int _Id;

	private TABTYPE _tabType;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			LotteryMainParameterData lotteryMainParameterData = (LotteryMainParameterData)Data;
			_Id = lotteryMainParameterData.id;
			_tabType = (TABTYPE)lotteryMainParameterData.Param;
		}
		RefreshTop();
	}

	protected override void OnClose()
	{
	}

	private void RefreshTop()
	{
		List<CommonTabData> list = new List<CommonTabData>();
		list.Add(new CommonTabData(0, Util.EnumValue(LanguageID.Desc)));
		list.Add(new CommonTabData(1, Util.EnumValue(LanguageID.Probability)));
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (_tabType == (TABTYPE)list.get_Item(i).index)
			{
				num = i;
				break;
			}
		}
		monoData.scrollTopTab.UpdateScrollView(list, num);
		monoData.scrollTopTab.SetSelectChangeCallback(SelectChangeCallback);
		SelectChangeCallback(-1, num);
	}

	private void SelectChangeCallback(int oldIdx, int newIdx)
	{
		switch (newIdx)
		{
		case 0:
			UIUtils.SetActive(monoData.goScrollDesc, flag: true);
			UIUtils.SetActive(monoData.scrollProbability.gameObject, flag: false);
			RefreshDesc();
			break;
		case 1:
			UIUtils.SetActive(monoData.goScrollDesc, flag: false);
			UIUtils.SetActive(monoData.scrollProbability.gameObject, flag: true);
			RefreshProbability();
			break;
		}
	}

	private void RefreshDesc()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_Id);
		monoData.txtContent.SetTBText(lotteryTable.Content);
	}

	private void RefreshProbability()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_Id);
		List<LotteryProbabilityCellData> list = new List<LotteryProbabilityCellData>();
		for (int i = 0; i < lotteryTable.RewardPool.Length; i++)
		{
			list.Add(new LotteryProbabilityCellData
			{
				id = _Id,
				Index = i
			});
		}
		monoData.scrollProbability.UpdateScrollView(list);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryDescPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
