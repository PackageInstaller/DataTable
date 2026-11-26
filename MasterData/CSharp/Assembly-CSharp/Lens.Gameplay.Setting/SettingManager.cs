using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PreDownload;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Setting;

public class SettingManager : BasePlay<ESettingEvent>
{
	private bool bRedDotsInit;

	protected override void OnCreate()
	{
		base.OnCreate();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, SystemChatUnlockedWrapper);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, SystemChatUnlockedWrapper);
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		InitAllRedDotNodes();
	}

	private void SystemChatUnlockedWrapper(ESystemUnlockEvent id, VarList args)
	{
		if (args.GetInt(0) == 32 && !bRedDotsInit)
		{
			InitAllRedDotNodes();
		}
	}

	private void InitAllRedDotNodes()
	{
		if (AzurWorld.RedDotMgr != null && !bRedDotsInit && StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(32))
		{
			bRedDotsInit = true;
			TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData(131);
			if (data != null)
			{
				string key = $"Setting_Tab{data.optionclassification1}_Content{131}";
				AzurWorld.RedDotMgr.RegistRedDotWithPrefix(key, CheckPreDownload, isRefresh: true);
			}
		}
	}

	private bool CheckPreDownload(RedDotNode node)
	{
		if (!Singleton<PreDownloadManager>.Instance.GetHasPreDownloadRed())
		{
			AzurWorld.RedDotMgr.MarkNew(node.name);
			return false;
		}
		if (!Singleton<PreDownloadManager>.Instance.GetHasPreDownload())
		{
			return false;
		}
		if (AzurWorld.RedDotMgr.HaveNew(node.name))
		{
			AzurWorld.RedDotMgr.ClearNew(node.name);
		}
		return true;
	}
}
