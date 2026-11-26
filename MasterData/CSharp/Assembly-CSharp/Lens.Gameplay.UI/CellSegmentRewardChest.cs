using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSegmentRewardChest : UIModule
{
	protected const string GO_CHEST_OPEN = "go_chest_open";

	protected const string GO_CHEST_CLOSED = "go_chest_closed";

	protected const string TXT_COUNT_OPEN = "txt_count_open";

	protected const string TXT_COUNT_CLOSED = "txt_count_closed";

	protected const string IMG_QUALITY_OPEN = "img_quality_open";

	protected const string IMG_QUALITY_CLOSED = "img_quality_closed";

	protected GameObjectBinderWrapBool m_goChestOpen;

	protected GameObjectBinderWrapBool m_goChestClosed;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCountOpen;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCountClosed;

	protected LImageBinderWrap<string> m_imgQualityOpen;

	protected LImageBinderWrap<string> m_imgQualityClosed;

	private const string QUALITY_ICON_FORMAT = "UI/Atlas/DieDieLe/tex_totemjenga_icon_0{0}";

	private RectTransform m_rectTransform;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goChestOpen = new GameObjectBinderWrapBool("go_chest_open", bind);
		m_goChestClosed = new GameObjectBinderWrapBool("go_chest_closed", bind);
		m_txtCountOpen = new LTextMeshProUGUIBinderWrap<string>("txt_count_open", bind);
		m_txtCountClosed = new LTextMeshProUGUIBinderWrap<string>("txt_count_closed", bind);
		m_imgQualityOpen = new LImageBinderWrap<string>("img_quality_open", bind);
		m_imgQualityClosed = new LImageBinderWrap<string>("img_quality_closed", bind);
	}

	public override void Created()
	{
		m_rectTransform = gameObject.GetComponent<RectTransform>();
		m_goChestOpen.Value = false;
		m_goChestClosed.Value = true;
	}

	public void SetData(float ratio, bool isOpened, int stageValue, int qualityStage)
	{
		if ((bool)m_rectTransform)
		{
			RectTransform rectTransform = m_rectTransform.parent as RectTransform;
			float num = (rectTransform ? rectTransform.rect.width : 0f);
			m_rectTransform.anchoredPosition = new Vector2((0f - num) * ratio, m_rectTransform.anchoredPosition.y);
		}
		m_goChestOpen.Value = isOpened;
		m_goChestClosed.Value = !isOpened;
		RefreshCountText(stageValue);
		RefreshQualityIcon(qualityStage);
	}

	private void RefreshCountText(int stageValue)
	{
		string value = stageValue.ToString();
		m_txtCountOpen.Value = value;
		m_txtCountClosed.Value = value;
	}

	private void RefreshQualityIcon(int qualityStage)
	{
		string value = $"UI/Atlas/DieDieLe/tex_totemjenga_icon_0{qualityStage}";
		m_imgQualityOpen.Value = value;
		m_imgQualityClosed.Value = value;
	}
}
