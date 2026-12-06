using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class UINode_ActBossSelect : MonoBehaviour
{
	public Transform uiTrans_lock;

	public Transform uiTrans_unlock;

	public Transform uiTrans_select;

	public Transform uiTrans_unselect;

	public UILabel uiLabel_select;

	public UILabel uiLabel_lock;

	public UILabel uiLabel_unlock;

	public Transform uiTrans_red;

	private GameData_DungeonGeneralActivity _data;

	private int _index;

	public void CB_Select()
	{
		if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_ActivityCharacterSup_Boss_SelectDungeon>()?.Invoke(_index);
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_BuddyPlay_NoDungeon"));
		}
	}

	public void RefreshData(GameData_DungeonGeneralActivity data, int index, bool isSelect)
	{
		_data = data;
		_index = index;
		int num = _index + 1;
		GLMisc.SetText(uiLabel_select, num.ToString("00"));
		GLMisc.SetText(uiLabel_lock, num.ToString("00"));
		GLMisc.SetText(uiLabel_unlock, num.ToString("00"));
		RefreshLock();
		RefreshSelect(isSelect);
	}

	public void RefreshLock()
	{
		bool flag = true;
		if (_data != null)
		{
			flag = Singleton<DungeonDataManager>.Get().IsDungeonPassed(_data.preDungeon);
		}
		GLMisc.SetActive(uiTrans_lock, !flag);
		GLMisc.SetActive(uiTrans_unlock, flag);
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(uiTrans_select, isSelect);
		GLMisc.SetActive(uiTrans_unselect, !isSelect);
	}

	public void RefreshNewRed(bool isNew)
	{
		GLMisc.SetNewRedPoint(uiTrans_red, isNew, 110, 95);
	}
}
