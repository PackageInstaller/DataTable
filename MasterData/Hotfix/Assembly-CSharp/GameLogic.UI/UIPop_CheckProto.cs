using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_CheckProto : UIBase
{
	public UIWidget uiWidget_tempAgreeContent;

	private string _url;

	private UniWebView _view;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CheckProto_SetUrl>(CallBack_SetUrl);
	}

	public override void RequestData()
	{
		base.RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CheckProto_SetUrl>(CallBack_SetUrl);
		if (_view != null)
		{
			Object.Destroy(_view.gameObject);
		}
		_view = null;
	}

	private void CallBack_SetUrl(string url)
	{
		_url = url;
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		if (!_url.IsNullOrEmpty())
		{
			OpenUrl(_url);
		}
		else
		{
			Debug.LogError("null url 1");
		}
	}

	private void OpenUrl(string in_url)
	{
		if (!in_url.IsNullOrEmpty())
		{
			if (_view != null)
			{
				Object.Destroy(_view.gameObject);
			}
			_view = new GameObject("tempAgreewWebview").AddComponent<UniWebView>();
			_view.BackgroundColor = new Color(1f, 1f, 1f, 0.2f);
			_view.SetOpenLinksInExternalBrowser(flag: true);
			_view.SetZoomEnabled(enabled: false);
			_view.SetHorizontalScrollBarEnabled(enabled: false);
			_view.SetLoadWithOverviewMode(flag: true);
			_view.SetUseWideViewPort(flag: true);
			_view.Frame = MonoSingleton<GUIRoot>.Get().GetPixelRect(uiWidget_tempAgreeContent);
			_view.Load(in_url);
			_view.Show();
		}
	}
}
