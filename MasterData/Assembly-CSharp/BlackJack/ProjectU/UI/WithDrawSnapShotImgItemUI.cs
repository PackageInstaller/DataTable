using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WithDrawSnapShotImgItemUI : UIControllerBase
{
	public float m_defaultImageWidth;

	[AutoBind("./Mask/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_screenShotImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./SelectImage/TitleImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage;

	[AutoBind("./Mask", AutoBindAttribute.InitState.NotInit, false)]
	public RectMask2D m_mask;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultImageWidth = m_screenShotImage.GetComponent<RectTransform>().sizeDelta.x;
	}

	public void RefreshUI(WithDrawSnapShot _1)
	{
		m_screenShotImage.sprite = Sprite.Create(_1.GetScreenShotTexture(), new Rect(0f, 0f, _1.ScreenShotWidth, _1.ScreenShotHeight), new Vector2(0.5f, 0.5f));
		m_titleText.text = string.Format(StringTableId.StringTableId_BattleTurn.GetString(), _1.TurnData.TurnIndex);
		SetImageSize(_1);
	}

	public void SetSelectUI(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	private void SetImageSize(WithDrawSnapShot _1)
	{
		float num = (float)_1.ScreenShotHeight * 1f / (float)_1.ScreenShotWidth;
		Vector2 sizeDelta = m_screenShotImage.GetComponent<RectTransform>().sizeDelta;
		sizeDelta.y = sizeDelta.x * num;
		m_screenShotImage.GetComponent<RectTransform>().sizeDelta = sizeDelta;
		sizeDelta = m_selectImage.GetComponent<RectTransform>().sizeDelta;
		sizeDelta.y = sizeDelta.x * num;
		m_selectImage.GetComponent<RectTransform>().sizeDelta = sizeDelta;
		sizeDelta = m_frameImage.GetComponent<RectTransform>().sizeDelta;
		sizeDelta.y = sizeDelta.x * num;
		m_frameImage.GetComponent<RectTransform>().sizeDelta = sizeDelta;
		sizeDelta = m_mask.GetComponent<RectTransform>().sizeDelta;
		sizeDelta.y = sizeDelta.x * num;
		m_mask.GetComponent<RectTransform>().sizeDelta = sizeDelta;
	}
}
