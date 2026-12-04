using System.Collections.Generic;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class StoreLotteryRulePanelController : APanelController
{
	private enum TABTYPE
	{
		Probability = 1,
		Play
	}

	private enum LanguageID
	{
		Probability = 8225,
		Play,
		ProbabilityDesc,
		PlayDesc
	}

	private MonoStoreLotteryRulePanelController monoData;

	private List<CommonTabData> _tabList = new List<CommonTabData>();

	private int _curId;

	protected override void OnOpen()
	{
		if (_tabList.Count == 0)
		{
			_tabList.Add(new CommonTabData(2, Util.EnumValue(LanguageID.Play)));
		}
		if (Data != null)
		{
			StoreLotteryParamData storeLotteryParamData = Data as StoreLotteryParamData;
			_curId = storeLotteryParamData.id;
		}
		int num = 0;
		monoData.scrollTopTab.UpdateScrollView(_tabList, num);
		monoData.scrollTopTab.SetSelectChangeCallback(SelectChangeCallback);
		SelectChangeCallback(-1, num);
		monoData.txtDescribe.SetText(Util.EnumValue(LanguageID.PlayDesc));
		if (_curId > 0)
		{
			GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(_curId);
			monoData.txtProbability.SetTBText(gachaBox.Content);
		}
		else
		{
			monoData.txtProbability.SetText(string.Empty);
		}
	}

	protected override void OnClose()
	{
	}

	private void SelectChangeCallback(int oldIdx, int newIdx)
	{
		if (newIdx >= 0)
		{
			int index = _tabList.get_Item(newIdx).index;
			UIUtils.SetActive(monoData.goProbability, index == 1);
			UIUtils.SetActive(monoData.goDescribe, index == 2);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreLotteryRulePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
