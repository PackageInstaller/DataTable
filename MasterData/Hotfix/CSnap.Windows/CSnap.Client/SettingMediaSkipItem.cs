using CSnap.UIFramework;

namespace CSnap.Client;

public class SettingMediaSkipItem : AUIItemView
{
	private MonoSettingMediaSkipItem _monodata;

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override void OnShow()
	{
		base.OnShow();
		if (_monodata == null)
		{
			_monodata = GetComponent<MonoSettingMediaSkipItem>();
		}
		_monodata.btnButtonDC.onClick.AddListener(OnClickDC);
		_monodata.btnButtonFB.onClick.AddListener(OnClickFB);
		_monodata.btnButtonX.onClick.AddListener(OnClickX);
		_monodata.btnButtonYT.onClick.AddListener(OnClickYT);
	}

	protected override void OnClose()
	{
		base.OnClose();
		_monodata.btnButtonDC.onClick.RemoveListener(OnClickDC);
		_monodata.btnButtonFB.onClick.RemoveListener(OnClickFB);
		_monodata.btnButtonX.onClick.RemoveListener(OnClickX);
		_monodata.btnButtonYT.onClick.RemoveListener(OnClickYT);
	}

	private void OnClickDC()
	{
		SocialMediaUtils.JumpToSocialMedia(1);
	}

	private void OnClickFB()
	{
		SocialMediaUtils.JumpToSocialMedia(5);
	}

	private void OnClickX()
	{
		SocialMediaUtils.JumpToSocialMedia(2);
	}

	private void OnClickYT()
	{
		SocialMediaUtils.JumpToSocialMedia(3);
	}
}
