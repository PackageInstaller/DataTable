using System.Text;
using BlackJack;
using BlackJack.ProjectU;
using BlackJack.ProjectU.SDK;
using UnityEngine;

public class CommandLineModuleSDK : CommandLineModule
{
	private void Start()
	{
		commands.Add("sdkinit", SDKInit);
		commands.Add("sdklogin", SDKLogin);
		commands.Add("sdklogout", SDKLogout);
		commands.Add("sdkstate", SDKState);
		commands.Add("sdkpushtoken", SDKPushToken);
		commands.Add("sdkecid", SDKEcid);
		commands.Add("sdkoperator", SDKOperator);
		commands.Add("sdkvoice", SDKGVoice);
		commands.Add("sdklogoutcb", SDKLogoutCB);
		commands.Add("openentrygui", OpenEntryGUI);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("sdkinit\n");
		stringBuilder.Append("sdklogin\n");
		stringBuilder.Append("sdklogout\n");
		stringBuilder.Append("sdkstate\n");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void SDKInit(string[] _1)
	{
		PDSDK.Instance.Init();
	}

	private void SDKLogin(string[] _1)
	{
		PDSDK.Instance.Login("TIANDIJIE");
	}

	private void SDKLogout(string[] _1)
	{
		PDSDK.Instance.Logout("TIANDIJIE");
	}

	private void SDKState(string[] _1)
	{
		CommandLineCore.Print("SDKProxy State: " + Singleton<SDKProxy>.Instance.meState);
	}

	private void SDKPushToken(string[] _1)
	{
		string text = Singleton<SDKProxy>.Instance.SDKPushToken();
		int num = Singleton<SDKProxy>.Instance.SDKDeviceType();
		CommandLineCore.Print("SDKProxy SDKPushToken: " + text + "DeviceType: " + num);
		Debug.Log("SDK Push Token: " + text + " DeviceType: " + num);
	}

	private void SDKEcid(string[] _1)
	{
		string ecid = Singleton<SDKProxy>.Instance.GetEcid();
		CommandLineCore.Print("SDKProxy ECID: " + ecid);
	}

	private void SDKOperator(string[] _1)
	{
		string operatorData = Singleton<SDKProxy>.Instance.GetOperatorData();
		CommandLineCore.Print("SDKProxy Operator: " + operatorData);
	}

	private void SDKGVoice(string[] _1)
	{
		MonoSingleton<GVoiceProxy>.CreateInstance();
		CommandLineCore.Print("SDKProxy GVoice!");
	}

	private void SDKLogoutCB(string[] _1)
	{
		Singleton<SDKProxy>.Instance.PDSK_OnLogoutCB(_1: true);
	}

	private void OpenEntryGUI(string[] _1)
	{
		int num = int.Parse(_1[2]);
		PlayerPrefs.SetInt("openEntryGUI", (num == 1) ? 1 : 0);
		PlayerPrefs.Save();
	}
}
