using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CharacterAwakenResult : UIBase
{
	[Header("获得天赋")]
	public Transform trans_talentPanel;

	public UILabel uilabel_talent;

	[Header("获得属性")]
	public Transform trans_attrPanel;

	public Transform trans_lu_AttrList;

	public Transform trans_attrItem;

	public Transform trans_leftstage;

	public Transform trans_leftstageItem;

	public Transform trans_rightstage;

	public Transform trans_rightstageItem;

	private GameData_CharacterAwaken _curAwakenData;

	private Buddy _currBuddy;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_CharacterAwakenResult_RefreshPanel>(RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_CharacterAwakenResult_RefreshPanel>(RefreshPanel);
	}

	public void Btn_close()
	{
		closeMe();
	}

	public void RefreshPanel(Buddy _buddy)
	{
		_currBuddy = _buddy;
		if (_currBuddy == null)
		{
			closeMe();
			return;
		}
		for (int i = 0; i < trans_leftstage.childCount; i++)
		{
			Transform child = trans_leftstage.GetChild(trans_leftstage.childCount - i - 1);
			if (i < _currBuddy.AwakenStageLv - 1)
			{
				GLMisc.SetActive(child, "active", in_enable: true);
			}
			else
			{
				GLMisc.SetActive(child, "active", in_enable: false);
			}
		}
		for (int j = 0; j < trans_rightstage.childCount; j++)
		{
			Transform child2 = trans_rightstage.GetChild(j);
			if (j < _currBuddy.AwakenStageLv)
			{
				GLMisc.SetActive(child2, "active", in_enable: true);
			}
			else
			{
				GLMisc.SetActive(child2, "active", in_enable: false);
			}
		}
	}
}
