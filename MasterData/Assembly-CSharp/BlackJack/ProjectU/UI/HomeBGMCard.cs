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

	public void Inflate(int _1, ConfigDataBgmSongInfo _1, int _1, int _1)
	{
		DataIndex = _1;
		m_txtName.SetTextSafely(_1.GetLocName());
		if (!HomeBGMHelper.IsBGMUnlock(_1))
		{
			SetStyle(eState.Lock);
		}
		else if (_1.ID == _1)
		{
			SetStyle((DataIndex == _1) ? eState.PlayWhileSelect : eState.Play);
		}
		else
		{
			SetStyle((DataIndex == _1) ? eState.Selected : eState.Normal);
		}
	}

	public void Reset()
	{
		DataIndex = -1;
		SetCardClickListener(null);
	}

	public void SetStyle(eState _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1.ToString());
	}

	public void SetCardClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnCard", _1);
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (!_1)
		{
			Reset();
		}
	}
}
