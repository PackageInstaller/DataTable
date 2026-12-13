using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaGradeUpUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./DetailGroup/IconGroup/AttachRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_attachRoot;

	[AutoBind("./DetailGroup/IconGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_starStateCtrl;

	[AutoBind("./DetailGroup/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remindText;

	public Action actionOnCloseBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
	}

	public void UpdateView(int _1)
	{
		PeakArenaUtils.AttachGradeIcon(_1, m_attachRoot.transform, _1: true);
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1);
		if (configDataPeakArenaDanInfo != null)
		{
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CongratulationPeakArenaGradeUp);
			m_remindText.text = string.Format(format, configDataPeakArenaDanInfo.Name);
			m_remindText.enabled = true;
			m_starStateCtrl.SetActiveSafely(_1: true);
			m_starStateCtrl.SetToUIStateExtra(configDataPeakArenaDanInfo.BaselineStar.ToString());
		}
		else
		{
			m_starStateCtrl.SetActiveSafely(_1: false);
			m_remindText.enabled = false;
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}
}
