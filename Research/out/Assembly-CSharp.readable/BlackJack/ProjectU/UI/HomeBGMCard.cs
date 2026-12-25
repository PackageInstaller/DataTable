using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBGMCard : UIControllerBase
{
	public enum eState
	{
		Normal,
		Selected,
		Play,
		PlayWhileSelect,
		Lock
	}

	[AutoBind("./Song1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Song1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCard;

	[AutoBind("./Song1/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./Song1/LockGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgLock;

	[AutoBind("./Song1/PlayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgCurrentSetting;

	[AutoBind("./Song1/SelectedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_imgSelected;

	public int DataIndex { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Inflate(int p1, ConfigDataBgmSongInfo p2, int p3, int p4)
	{
		DataIndex = p1;
		m_txtName.SetTextSafely(p2.GetLocName());
		if (!HomeBGMHelper.IsBGMUnlock(p2))
		{
			SetStyle(eState.Lock);
		}
		else if (p2.ID == p3)
		{
			SetStyle((DataIndex == p4) ? eState.PlayWhileSelect : eState.Play);
		}
		else
		{
			SetStyle((DataIndex == p4) ? eState.Selected : eState.Normal);
		}
	}

	public void Reset()
	{
		DataIndex = -1;
		SetCardClickListener(null);
	}

	public void SetStyle(eState p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1.ToString());
	}

	public void SetCardClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnCard", p1);
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			Reset();
		}
	}
}
