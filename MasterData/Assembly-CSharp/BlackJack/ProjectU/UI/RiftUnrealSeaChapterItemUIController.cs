using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftUnrealSeaChapterItemUIController : UIControllerBase
{
	private int m_chapterId;

	private int m_activityId;

	private bool m_unlock;

	private bool m_isPass;

	private bool m_isPrefectPass;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiShowState;

	[AutoBind("./ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./ChapterButton/LightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lightImage;

	[AutoBind("./ChapterButton/GreyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_greyImage;

	[AutoBind("./ChapterButton/GreyImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./ChapterButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_group;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public LayoutElement m_layoutElement;

	private bool IsPrefectPass => m_isPrefectPass;

	private bool IsPass => m_isPass;

	private bool IsUnlock => m_unlock;

	public int ChapterId => m_chapterId;

	public float Width => m_layoutElement.preferredWidth;

	public event Action<int> EventOnChapterClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.RemoveListener(OnCatalogueItemClick);
		m_button.onClick.AddListener(OnCatalogueItemClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_chapterId = _1;
		m_activityId = _1;
		m_unlock = RiftUnrealSeaUtil.IsChapterUnlock(_1, _1);
		m_isPass = RiftUnrealSeaUtil.IsChapterPass(_1);
		m_isPrefectPass = RiftUnrealSeaUtil.IsChapterPrefectPass(_1);
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(_1);
		m_numText.text = ConfigDataUtils._0024MGb(configDataRiftUnrealSeaChapterInfo.NameStrKey);
		m_greyImage.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(configDataRiftUnrealSeaChapterInfo.ImageBefore));
		m_lightImage.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(configDataRiftUnrealSeaChapterInfo.Image));
		RefreshItem();
	}

	public void RefreshItem()
	{
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (IsUnlock)
		{
			text = (IsPrefectPass ? "Normal" : "Alpha");
		}
		else
		{
			text = "Grey";
		}
		stateCtrl.SetToUIStateExtra(text);
	}

	public void UpdateRedPoint(bool _1)
	{
		m_redPoint.SetActiveSafely(IsUnlock && !IsPass);
	}

	public void PlayShowState(float _1)
	{
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(_1));
	}

	public void HideItem()
	{
		m_group.alpha = 0f;
	}

	private IEnumerator DelayPlayState(float _1)
	{
		if (_1 > 0f)
		{
			yield return new WaitForSecondsRealtime(_1);
		}
		gameObject.SetActiveSafely(_1: true);
		m_uiShowState.SetToUIStateExtra("Show");
	}

	private void OnCatalogueItemClick()
	{
		if (EventOnChapterClick != null)
		{
			EventOnChapterClick(m_chapterId);
		}
	}
}
