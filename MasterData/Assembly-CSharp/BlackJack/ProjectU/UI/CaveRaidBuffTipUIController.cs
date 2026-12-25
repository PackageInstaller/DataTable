using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidBuffTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_rootRect;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/TitleText/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Root/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	private Rect m_initRect;

	private const float m_marginBottom = 30f;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_initRect = m_rootRect.rect;
	}

	public void UpdateView(int p1, RectTransform p2)
	{
		this.SetActiveSafely(p2: true);
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
		if (configDataActorBufInfo != null)
		{
			m_nameText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
			m_descText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey);
		}
		PlayShow();
		RefreshPos(p2);
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			this.SetActiveSafely(p2: false);
		});
	}

	private void OnCloseBtnClicked()
	{
		PlayClose();
	}

	private void RefreshPos(RectTransform p1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		Vector3 worldPoint = p1.parent.TransformPoint(p1.localPosition + new Vector3((0f - p1.rect.width) / 2f, p1.rect.height / 2f, 0f));
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiSceneGroup1Camera, worldPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rootRect.parent as RectTransform, screenPoint, uiSceneGroup1Camera, out var localPoint);
		Vector3 localPosition = default;
		float b = (0f - (transform as RectTransform).rect.height) / 2f + m_initRect.height / 2f + 30f;
		localPosition.y = Mathf.Max(localPoint.y - m_initRect.height / 2f, b);
		localPosition.x = localPoint.x - m_initRect.width / 2f;
		m_rootRect.localPosition = localPosition;
	}
}
