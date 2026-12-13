using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulGroupDescUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_rootRect;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Root/SoulDescInfoLeftPanel/TopGorup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Root/SoulDescInfoLeftPanel/InfoListScrollView/Viewport/Content/DescGroup/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText1;

	[AutoBind("./Root/SoulDescInfoLeftPanel/InfoListScrollView/Viewport/Content/DescGroup/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText2;

	[AutoBind("./Root/SoulDescInfoLeftPanel/SoulItemUIPrefab/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	public Action actionOnCloseBtnClicked;

	private Rect m_initRect;

	private const float m_marginTop = 30f;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_initRect = m_rootRect.rect;
	}

	public void UpdateView(int _1, RectTransform _1)
	{
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(_1);
		m_nameText.text = configDataSoulSuitInfo.Name;
		m_descText1.text = configDataSoulSuitInfo.TwoDes;
		m_descText2.text = configDataSoulSuitInfo.ThreeDes;
		m_iconImage.sprite = AssetUtility.GetSprite(configDataSoulSuitInfo.Icon);
		RefreshPos(_1);
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void RefreshPos(RectTransform _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		Vector3 worldPoint = _1.parent.TransformPoint(_1.localPosition + new Vector3(_1.rect.width / 2f, (0f - _1.rect.height) / 2f, 0f));
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiSceneGroup1Camera, worldPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rootRect.parent as RectTransform, screenPoint, uiSceneGroup1Camera, out var localPoint);
		Vector3 localPosition = default;
		float b = (transform as RectTransform).rect.height / 2f - m_initRect.height / 2f - 30f;
		localPosition.y = Mathf.Min(localPoint.y + m_initRect.height / 2f, b);
		localPosition.x = localPoint.x + m_initRect.width / 2f;
		m_rootRect.localPosition = localPosition;
	}
}
