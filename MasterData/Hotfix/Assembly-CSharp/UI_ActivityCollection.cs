using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_ActivityCollection : UIBase
{
	public UITexture texture_logo;

	public NewCommonLoopScrollList loopScrollList;

	public GameObject uiObj_actCoin;

	public Component_Coin compCoin;

	private List<GameData_ActivityCollection> _activityCollections = new List<GameData_ActivityCollection>();

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = RefreshCollectItem;
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCollection_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCollect_RewardGet>(CallBack_RewardGet);
		(bool drop, int actId) tuple = Singleton<ActivityCharacterManager>.Get().IsExtraDrop();
		bool item = tuple.drop;
		int item2 = tuple.actId;
		GameData_Item actCoin = Singleton<ActivityCharacterManager>.Get().GetActCoin(item2);
		if ((actCoin != null) & item)
		{
			compCoin.SetItemId(actCoin.ID);
			GLMisc.SetActive(uiObj_actCoin, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_actCoin, in_enable: false);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCollection_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCollect_RewardGet>(CallBack_RewardGet);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_ActivityCollectionTitle", PrefabName);
	}

	private void CallBack_RewardGet()
	{
		loopScrollList.RefreshList(_activityCollections.Count);
	}

	private void RefreshPanel(int activity_id)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ActivityCollection> dataList);
		_activityCollections.Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ActivityId == activity_id)
			{
				_activityCollections.Add(dataList.get_Item(i));
			}
		}
		loopScrollList.RefreshList(_activityCollections.Count);
		GLMisc.SetUITexture(texture_logo, GLMisc.LoadUITexture(activity_id.ToString(), "ActivityCollection"));
	}

	private void RefreshCollectItem(int dataIndex, Transform transform)
	{
		if (dataIndex >= 0 && dataIndex < _activityCollections.Count)
		{
			GameData_ActivityCollection collection = _activityCollections.get_Item(dataIndex);
			UINode_Collection component = transform.GetComponent<UINode_Collection>();
			if (component != null)
			{
				component.RefreshData(collection);
			}
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
