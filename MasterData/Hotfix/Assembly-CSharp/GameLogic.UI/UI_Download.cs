using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Download : UIBase
{
	[Header("Node")]
	public GameObject uiObj_ready;

	public GameObject uiObj_comic;

	public GameObject uiObj_download;

	[Header("Download")]
	public UITexture uiTexture_prog;

	public UILabel uiLabel_oprationTitle;

	public UILabel uiLabel_oprationContext;

	[Header("Tween Object")]
	public UITexture uiTexture_comic;

	public UITexture uiTexture_comicBak;

	private TweenAlpha _tween;

	private StringBuilder _sb;

	private int _index;

	private string _currentBundle = string.Empty;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownloadStart>(CallBack_DownloadStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownload>(CallBack_DownloadUpdate);
		Singleton<SignalManager>.Get().Subscribe<Signal_AssetBundleDownloadComplete>(CallBack_DownloadComplete);
		GLMisc.SetActive(uiObj_ready, in_enable: true);
		GLMisc.SetActive(uiObj_comic, in_enable: false);
		GLMisc.SetActive(uiObj_download, in_enable: false);
		_sb = new StringBuilder();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownloadStart>(CallBack_DownloadStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownload>(CallBack_DownloadUpdate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AssetBundleDownloadComplete>(CallBack_DownloadComplete);
		_sb?.Clear();
		_sb = null;
		_tween = null;
	}

	public void CB_SkipVideo()
	{
		GLMisc.SetActive(uiObj_ready, in_enable: false);
		GLMisc.SetActive(uiObj_comic, in_enable: true);
		GLMisc.SetActive(uiObj_download, in_enable: true);
		Tween_ComicBoard_Play();
	}

	private void CallBack_DownloadStart()
	{
		GLMisc.SetActive(uiObj_ready, in_enable: false);
		GLMisc.SetActive(uiObj_comic, in_enable: false);
		GLMisc.SetActive(uiObj_download, in_enable: true);
		uiTexture_prog.fillAmount = 0f;
		uiTexture_prog.color = CommonColor.C_DownLoad;
		uiLabel_oprationTitle.text = Localization.Get("Code_System_Tips__Content09");
		uiLabel_oprationContext.text = "--";
		_currentBundle = string.Empty;
		CB_SkipVideo();
	}

	private void CallBack_DownloadUpdate(string bundleName, long processed, long total)
	{
		if (string.IsNullOrEmpty(_currentBundle) || !(_currentBundle == bundleName) || !(uiTexture_prog.fillAmount >= (float)processed / (float)total))
		{
			_currentBundle = bundleName;
			uiTexture_prog.fillAmount = (float)processed / (float)total;
			string value = ((double)processed / 1048576.0).ToString("f2");
			string value2 = ((double)total / 1048576.0).ToString("f2");
			_sb.Clear();
			_sb.Append(value);
			_sb.Append('/');
			_sb.Append(value2);
			_sb.Append("MB");
			uiLabel_oprationContext.text = _sb.ToString();
		}
	}

	private void CallBack_DownloadComplete()
	{
		_currentBundle = string.Empty;
		uiTexture_prog.fillAmount = 1f;
	}

	private void Tween_ComicBoard_Play()
	{
		if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Download))
		{
			return;
		}
		if (_tween != null)
		{
			_tween.Finish();
			return;
		}
		uiTexture_comic.alpha = 1f;
		uiTexture_comicBak.alpha = 1f;
		UITexture uITexture = null;
		if (_index % 2 == 0)
		{
			uiTexture_comic.depth = 2;
			uiTexture_comicBak.depth = 1;
			uITexture = uiTexture_comic;
		}
		else
		{
			uiTexture_comic.depth = 1;
			uiTexture_comicBak.depth = 2;
			uITexture = uiTexture_comicBak;
		}
		_tween = TweenAlpha.Begin(uITexture.gameObject, 8f, 0f);
		_tween.method = UITweener.Method.EaseInOut;
		_tween.ignoreTimeScale = false;
		_tween.SetOnFinished(() =>
		{
			_index++;
			_tween = null;
			Tween_ComicBoard_Play();
		});
	}
}
