#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityW2000SignPanelController : ActivityPanelBase
{
	private MonoActivityW2000SignPanelController monoData;

	private ModelActivitySign _modelActivitySign;

	private ActivityW2000SignPreviewItem _previewItem;

	private List<int> _signList = new List<int>();

	private uint _timerId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_previewItem == null)
		{
			_previewItem = monoData.transActivityW2000SignPreviewItem.GetComponent<ActivityW2000SignPreviewItem>();
		}
		monoData.scrollItem.InitScrollView();
		RefreshUI();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		RefreshUI();
	}

	private void RefreshUI()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		if (actTableInfo != null)
		{
			monoData.txtTitle.SetTBText(actTableInfo.TitleId);
			monoData.txtHint.SetTBText(actTableInfo.SubTitleId);
		}
		if (_modelActivitySign.TryGetSignTBInfo(_actId, out _signList))
		{
			foreach (int sign in _signList)
			{
				SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(sign);
				if (signIn == null)
				{
					CSnapLogInstance.Error("配置错误");
					return;
				}
				if (signIn.Type != 3)
				{
					continue;
				}
				using Dictionary<int, int>.Enumerator enumerator2 = signIn.Rewards.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					KeyValuePair<int, int> current2 = enumerator2.Current;
					ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(current2.Key);
					monoData.txtIce.SetTBText(itemsBase.Name);
				}
			}
			_previewItem.SetData(_signList.get_Item(_signList.Count - 1));
			monoData.scrollItem.UpdateScrollView(_signList.GetRange(0, _signList.Count - 1));
			monoData.scrollItem.ScrollToBegin();
		}
		else
		{
			monoData.scrollItem.Clear();
		}
	}

	private void OnTimer()
	{
		monoData.txtTime.SetText(_modelActivity.GetActRemainingTimeStr(_actId));
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityW2000SignPanelController>();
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
