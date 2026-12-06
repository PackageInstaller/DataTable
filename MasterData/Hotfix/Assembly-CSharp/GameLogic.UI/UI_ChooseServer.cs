using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ChooseServer : UIBase
{
	[Header("Debugger")]
	public UILabel uiLabel_server;

	public UIInput uiInput;

	public UIInput uiInput_Ip;

	public UICtrl_ServerList UICtrlServerList;

	public GameObject uiObj_serverList;

	public UILabel uiLabel_version;

	public UILabel uiLabel_res;

	private bool isShowServerList;

	private ProtoData_ServerStatus _select;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__SetCurrentServer>(CallBack_SetCurrenServer);
		Singleton<SignalManager>.Get().Subscribe<Signal_Login__SelectServer>(CallBack_SelectServer);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__SetCurrentServer>(CallBack_SetCurrenServer);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__SelectServer>(CallBack_SelectServer);
		_select = null;
	}

	public void CB_Login()
	{
		PackageExtension packageExtension = MonoSingleton<PackageExtension>.Get();
		if (packageExtension != null)
		{
			packageExtension.Launch();
		}
		MonoSingleton<VGMain>.Get().UIDOverride = uiInput.value;
		Singleton<SignalManager>.Get().Find<Signal_Login__LoginGame>()?.Invoke(_select);
	}

	public void CB_ShowServerList()
	{
	}

	private void CallBack_SetCurrenServer(List<ProtoData_ServerStatus> listSS, ProtoData_ServerStatus current)
	{
		uiLabel_server.text = ((current != null) ? current.server_name : string.Empty);
		_select = current;
		UICtrlServerList.RefreshData(listSS.Count);
		UICtrlServerList.SetDatas(listSS);
		GLMisc.SetActive(uiObj_serverList, isShowServerList);
	}

	private void CallBack_SelectServer(ProtoData_ServerStatus select)
	{
		uiLabel_server.text = ((select != null) ? select.server_name : string.Empty);
		_select = select;
	}
}
