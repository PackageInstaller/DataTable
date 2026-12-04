using System.Collections.Generic;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class SubscribePanelController : ActivityPanelBase
{
	private MonoSubscribePanelController monoData;

	private ModelSubscribe _modelSubscribe;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelSubscribe == null)
		{
			_modelSubscribe = ModelFacade4Lobby.GetModel<ModelSubscribe>();
		}
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		RefreshUI();
	}

	protected override void __RefreshId(int id)
	{
		if (Data != null)
		{
			_actId = ((ActivityParamData)Data).actId;
		}
		RefreshUI();
	}

	private void RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			monoData.txtSubtitle.SetTBText(actTableInfo.SubTitleId);
			List<int> listByActivity = _modelSubscribe.GetListByActivity(_actId);
			monoData.listTask.IdleAll();
			for (int i = 0; i < listByActivity.Count; i++)
			{
				int data = listByActivity.get_Item(i);
				monoData.listTask.AddListItem().GetComponent<SubscribeCellItem>().SetData(data);
			}
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSubscribePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
	}
}
