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

public class UIPop_ActivityCollect : UIBase
{
	public UILabel label_name;

	public UILabel label_desc1;

	public UILabel label_desc2;

	public UI2DSprite sprite_icon;

	public Transform trans_rewardItem;

	public Transform trans_reward;

	public GameObject uiObj_canGet;

	public GameObject uiObj_got;

	public GameObject uiObj_unreach;

	private GameData_ActivityCollection _collection;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_UIPop_ActivityCollect_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCollect_RewardGet>(CallBack_RewardGet);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_UIPop_ActivityCollect_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCollect_RewardGet>(CallBack_RewardGet);
	}

	private void RefreshPanel(GameData_ActivityCollection collection)
	{
		_collection = collection;
		if (collection != null)
		{
			GLMisc.SetText(label_name, collection.CollectionName);
			GLMisc.SetText(label_desc1, collection.CollectionDescribe1);
			GLMisc.SetText(label_desc2, collection.CollectionDescribe2);
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().PasterIcon.GetSprite(collection.Icon));
			RefreshReward();
		}
	}

	private void CallBack_RewardGet()
	{
		if (_collection != null)
		{
			RefreshPanel(_collection);
		}
	}

	private void RefreshReward()
	{
		if (_collection == null)
		{
			return;
		}
		GLMisc.HideAllChild(trans_reward.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(_collection.Items);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_reward.transform);
			if (uIComponent != null)
			{
				uIComponent.RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.transform.localPosition = Vector3.zero;
			}
		}
		GLMisc.SetActive(uiObj_unreach, in_enable: false);
		GLMisc.SetActive(uiObj_canGet, in_enable: false);
		GLMisc.SetActive(uiObj_got, in_enable: false);
		if (Singleton<ActivityManager>.Get().CheckActivityCollectionUnlock(_collection.Condition))
		{
			if (Singleton<ActivityManager>.Get().IsActivityCollectionGetted(_collection.ActivityId, _collection.ID))
			{
				GLMisc.SetActive(uiObj_got, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_canGet, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_unreach, in_enable: true);
		}
	}

	public void CB_ClickRewardBtn()
	{
		if (_collection != null)
		{
			Singleton<ActivityManager>.Get().proto_Activity_Collection_Reward(_collection.ActivityId, _collection.ID);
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
