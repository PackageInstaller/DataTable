using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;
using HttpProto;

public class UIComponent_Server : UIComponentBase
{
	public UILabel uiLabel_name;

	public UILabel uiLabel_index;

	public UILabel uiLabel_http;

	private ProtoData_ServerStatus _data;

	public override void Reset()
	{
		_data = null;
	}

	public void RefreshData(ProtoData_ServerStatus protoDataServerStatus, int index)
	{
		uiLabel_name.text = protoDataServerStatus.server_name;
		uiLabel_index.text = index.ToString();
		uiLabel_http.text = protoDataServerStatus.gs_http;
		_data = protoDataServerStatus;
	}

	public void CB_ClickSelf()
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__SelectServer>()?.Invoke(_data);
	}
}
