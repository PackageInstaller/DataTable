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

public class UINode_Collection : MonoBehaviour
{
	[Header("锁定")]
	public GameObject uiObj_lock;

	public UILabel label_lockDesc;

	[Header("领取")]
	public GameObject uiObj_got;

	[Header("解锁")]
	public UILabel label_name;

	public UI2DSprite sprite_icon;

	[Header("NEW")]
	public GameObject uiObj_new;

	public Transform trans_red;

	private GameData_ActivityCollection _collection;

	public void RefreshData(GameData_ActivityCollection collection)
	{
		_collection = collection;
		if (collection == null)
		{
			return;
		}
		GLMisc.SetText(label_name, collection.CollectionName);
		GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().PasterIcon.GetSprite(collection.Icon));
		GLMisc.SetActive(uiObj_lock, in_enable: false);
		GLMisc.SetActive(uiObj_new, in_enable: false);
		GLMisc.SetActive(uiObj_new, in_enable: false);
		GLMisc.SetActive(trans_red, in_enable: false);
		if (Singleton<ActivityManager>.Get().CheckActivityCollectionUnlock(collection.Condition))
		{
			if (Singleton<ActivityManager>.Get().IsActivityCollectionGetted(collection.ActivityId, collection.ID))
			{
				GLMisc.SetActive(uiObj_got, in_enable: true);
				return;
			}
			GLMisc.SetActive(trans_red, in_enable: true);
			if (!GLMisc.CheckTagNotValid("UINode_Collection" + collection.ID))
			{
				GLMisc.SetActive(uiObj_new, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			GLMisc.SetText(label_lockDesc, GetLockDesc(collection.Condition));
			GLMisc.SetText(label_name, "???");
		}
	}

	public void CB_ClickViewBtn()
	{
		if (_collection == null)
		{
			return;
		}
		if (!Singleton<ActivityManager>.Get().CheckActivityCollectionUnlock(_collection.Condition))
		{
			CommonUI.ShowFloatText(GetLockDesc(_collection.Condition));
			return;
		}
		if (!GLMisc.CheckTagNotValid("UINode_Collection" + _collection.ID))
		{
			GLMisc.SetTagNotValid("UINode_Collection" + _collection.ID);
			GLMisc.SetActive(uiObj_new, in_enable: false);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ActivityCollect });
		Singleton<SignalManager>.Get().Find<Signal_Flush_UIPop_ActivityCollect_RefreshPanel>()?.Invoke(_collection);
	}

	private string GetLockDesc(string lockCond)
	{
		string text = "";
		if (!lockCond.IsNullOrEmpty())
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(lockCond);
			for (int i = 0; i < list.Count; i++)
			{
				VecInt2 vecInt = list.get_Item(i);
				if (vecInt.x == 1)
				{
					text += GLMisc.StringText("UINode_Collection_LockText1", vecInt.y.ToString());
				}
				else if (vecInt.x == 2)
				{
					GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(vecInt.y);
					if (data != null)
					{
						text += GLMisc.StringText("UINode_Collection_LockText2", data.name);
					}
				}
			}
		}
		return text;
	}
}
