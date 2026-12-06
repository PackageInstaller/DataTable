using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Mail : UIBase
{
	public NewCommonLoopScrollList loopScrollList;

	public UILabel uiobjLabe_AllMailCout;

	public UILabel uiobjLabe_AllMailCountMax;

	public GameObject uiobj_Mail;

	public GameObject uiobj_Nothing;

	private UIComponent_mail _openMail;

	private Vector3 _lastPos = Vector3.zero;

	private Ctrl_Mail _ctrlMail;

	private List<ProtoData_Mail_BaseInfo> allMailList = new List<ProtoData_Mail_BaseInfo>();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}

	private void Start()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_Mail_RefreshList>(Callback_RefreshList);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_Mail_RefreshList>(Callback_RefreshList);
		_ctrlMail.dispose();
	}

	public override void Init()
	{
		base.Init();
		GLMisc.SetActive(uiobj_Nothing, in_enable: false);
		GLMisc.SetActive(uiobj_Mail, in_enable: false);
		loopScrollList.refreshFunc = RefreshMailItem;
		_ctrlMail = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Mail>();
		Singleton<MailManager>.Get().Refresh(RefreshData);
	}

	public void RefreshData()
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAIL_LIMIT_COUNT);
		uiobjLabe_AllMailCountMax.text = "/" + num;
		RefreshMailList();
	}

	public void RefreshMailList()
	{
		allMailList = Singleton<MailManager>.Get().GetData;
		if (allMailList != null)
		{
			allMailList.Sort(comparision);
			loopScrollList.RefreshList(allMailList.Count);
			RefreshBG(allMailList.Count);
		}
	}

	public void RefreshMailItem(int dataIndex, Transform itemTrans)
	{
		if (dataIndex < allMailList.Count)
		{
			ProtoData_Mail_BaseInfo mailbase = allMailList.get_Item(dataIndex);
			UIComponent_mail component = itemTrans.GetComponent<UIComponent_mail>();
			if (!(component == null))
			{
				component.Init(mailbase);
			}
		}
	}

	public void RefreshBG(int mailCount)
	{
		if (mailCount < 1)
		{
			GLMisc.SetActive(uiobj_Nothing, in_enable: true);
			GLMisc.SetActive(uiobj_Mail, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiobj_Nothing, in_enable: false);
			GLMisc.SetActive(uiobj_Mail, in_enable: true);
			GLMisc.SetText(uiobjLabe_AllMailCout, mailCount.ToString());
		}
	}

	public void CloseUI()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Mail });
	}

	public void CB_Receive()
	{
		if (_openMail != null)
		{
			_openMail.CB_Receive();
		}
	}

	public void CB_ReceiveALL()
	{
		Singleton<MailManager>.Get().ReceiveALL(RefreshMailList);
	}

	public void openConfirmPop()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_MailText1"), Localization.Get("CS_AutoExportText154"), delYesAll);
	}

	public void closeConfirmPop()
	{
	}

	public void CB_DelMail()
	{
	}

	public void CB_DelMailAll()
	{
		delYesAll();
	}

	public void CB_Close()
	{
		closeMe();
	}

	private void delNo()
	{
	}

	private void delYes()
	{
		Singleton<MailManager>.Get().DelMail(_openMail.MailID, _openMail._baseinfo.type);
	}

	private void delYesAll()
	{
		Singleton<MailManager>.Get().DelMailAll(RefreshMailList);
	}

	public void Callback_RefreshList(ProtoData_Mail_BaseInfo mailbase)
	{
		RefreshMailList();
	}

	private int comparision(ProtoData_Mail_BaseInfo a, ProtoData_Mail_BaseInfo b)
	{
		if (a.status < b.status)
		{
			return -1;
		}
		if (a.status == b.status)
		{
			if (a.created_at > b.created_at)
			{
				return -1;
			}
			if (a.created_at < b.created_at)
			{
				return 1;
			}
			return 0;
		}
		return 1;
	}
}
