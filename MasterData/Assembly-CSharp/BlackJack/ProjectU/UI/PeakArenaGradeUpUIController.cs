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

	public void UpdateView(int p1)
	{
		PeakArenaUtils.AttachGradeIcon(p1, m_attachRoot.transform, p3: true);
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1);
		if (configDataPeakArenaDanInfo != null)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_CongratulationPeakArenaGradeUp);
			m_remindText.text = string.Format(format, configDataPeakArenaDanInfo.Name);
			m_remindText.enabled = true;
			m_starStateCtrl.SetActiveSafely(p2: true);
			m_starStateCtrl.SetToUIStateExtra(configDataPeakArenaDanInfo.BaselineStar.ToString());
		}
		else
		{
			m_starStateCtrl.SetActiveSafely(p2: false);
			m_remindText.enabled = false;
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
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
