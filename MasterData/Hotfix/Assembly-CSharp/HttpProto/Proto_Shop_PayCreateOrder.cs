using System;
using UnityEngine;
using UnityEngine.Device;

namespace HttpProto;

[Serializable]
public class Proto_Shop_PayCreateOrder : Proto_Base
{
	private delegate void delegateCreateForm(string in_extParams);

	public SDKBridge.Proto_Shop_PayCreateOrderData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/currency/transaction" + SessionVarify.Get() + "/{0}/{1}/" + UnityEngine.Device.SystemInfo.deviceUniqueIdentifier, in_strArgs);
	}

	public Proto_Shop_PayCreateOrder()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_extParams)
	{
		_form = new WWWForm();
		AddValue("extParams", in_extParams);
	}
}
