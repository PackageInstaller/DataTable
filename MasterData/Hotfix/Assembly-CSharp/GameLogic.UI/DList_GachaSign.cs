using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_GachaSign : DynamicListBase
{
	public GameObject uiObj_more;

	private GachaSignModel _model;

	private Ctrl_GachaSign _ctrl;

	private int _total = Singleton<SignRewardManager>.Get().Total;

	private int _itemId = Singleton<SignRewardManager>.Get().ItemId;

	private int _itemCount = Singleton<SignRewardManager>.Get().ItemCount;

	public override void InitList()
	{
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_GachaSign>();
		_model = Singleton<DataModelManager>.Get().GetModel<GachaSignModel>();
		InitList(_total - 1);
	}

	public void ResetDList()
	{
		ResetList();
	}

	public void RefreshRewardState(int day)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			componentPool.get_Item(i).GetComponent<UIComponent_gachaSign>().RefreshState(day, RewardGet.Got);
		}
	}

	protected override void SetMoreTip(bool start, bool end)
	{
		GLMisc.SetActive(uiObj_more, !end);
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		int gachaSignDays = Singleton<SignRewardManager>.Get().GachaSignDays;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_gachaSign uIComponent_gachaSign = gameObject.GetComponent<UIComponent_gachaSign>();
			if (uIComponent_gachaSign == null)
			{
				uIComponent_gachaSign = gameObject.AddComponent<UIComponent_gachaSign>();
			}
			SGachaSignData data = new SGachaSignData
			{
				itemId = _itemId,
				count = _itemCount,
				day = startData + i + 1
			};
			if (data.day > 0 && data.day <= _total)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				bool flag = Singleton<SignRewardManager>.Get().CheckIsGotGachaSignReward(data.day);
				if (data.day > gachaSignDays)
				{
					data.state = RewardGet.None;
				}
				else if (flag)
				{
					data.state = RewardGet.Got;
				}
				else
				{
					data.state = RewardGet.CanGet;
				}
				uIComponent_gachaSign.RefreshData(data, _ctrl.Proto_RequestSign);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
