using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

public class UIPop_diaochawenjuan : UIBase
{
	private static readonly string _URL = "https://wj.qq.com/s2/12213056/561d?openid=";

	public UIWidget uiWidget_webContent;

	private UniWebView _view;

	public override void Init()
	{
		base.Init();
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master == null)
		{
			closeMe();
			return;
		}
		string in_url = _URL + master.UserID;
		openUrl(in_url);
	}

	public override void Term()
	{
		base.Term();
		if (_view != null)
		{
			Object.Destroy(_view.gameObject);
		}
		_view = null;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public void CB_close()
	{
		closeMe();
	}

	private void openUrl(string in_url)
	{
		if (!in_url.IsNullOrEmpty())
		{
			if (_view != null)
			{
				Object.Destroy(_view.gameObject);
			}
			_view = new GameObject("UIPop_diaochawenjuan").AddComponent<UniWebView>();
			_view.BackgroundColor = new Color(1f, 1f, 1f, 0.2f);
			_view.SetOpenLinksInExternalBrowser(flag: true);
			_view.SetZoomEnabled(enabled: false);
			_view.SetHorizontalScrollBarEnabled(enabled: false);
			_view.SetLoadWithOverviewMode(flag: true);
			_view.SetUseWideViewPort(flag: true);
			_view.OnShouldClose += (UniWebView view) =>
			{
				closeMe();
				return false;
			};
			_view.Frame = MonoSingleton<GUIRoot>.Get().GetPixelRect(uiWidget_webContent);
			_view.Load(in_url);
			_view.Show();
		}
	}
}
