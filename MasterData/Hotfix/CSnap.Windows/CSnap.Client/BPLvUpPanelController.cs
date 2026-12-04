using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class BPLvUpPanelController : APanelController
{
	private MonoBPLvUpPanelController monoData;

	private int _actId;

	private ModelBP _modelBP;

	protected override void OnOpen()
	{
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true, ITEM_POPSHOW_REASON.BPLvShow);
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
		}
		ActivityBpInfos bPData = _modelBP.GetBPData(_actId);
		monoData.txtLv.SetText(IntToStringCache.ToStringCached(bPData.Level));
		MonoSingleton<UIViewManager>.Instance.LockUITouch();
		MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			MonoSingleton<UIViewManager>.Instance.UnLockUITouch();
		}, 1f);
	}

	protected override void OnClose()
	{
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.BPLvShow);
	}

	private void OnBtnCloseUIClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPLvUpPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnCloseUIClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnCloseUIClick);
	}
}
