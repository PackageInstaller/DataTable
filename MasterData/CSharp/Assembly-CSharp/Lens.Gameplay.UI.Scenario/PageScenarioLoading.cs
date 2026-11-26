using Azur.Gameplay;
using Azur.Gameplay.Flows;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("pageScenarioLoading")]
public class PageScenarioLoading : Page
{
	protected const string IMG_FILL_AMOUNT = "img_fillAmount";

	protected const string TXT_PROGRESS = "txt_progress";

	protected const string POS_ICON = "pos_icon";

	protected LImageBinderWrapFloat m_imgFillAmount;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgress;

	protected RectTransformBinderWrapVector2 m_posIcon;

	private float sliderWidth;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgFillAmount = new LImageBinderWrapFloat("img_fillAmount", bind);
		m_txtProgress = new LTextMeshProUGUIBinderWrap<string>("txt_progress", bind);
		m_posIcon = new RectTransformBinderWrapVector2("pos_icon", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		LoadingAdapter.AddLoadingProgressEvent(name, UpdateProgress);
		RectTransform component = bind.GetComponent<RectTransform>("rectTransformSlider");
		if (component != null)
		{
			sliderWidth = component.rect.width;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		LoadingAdapter.RemoveLoadingProgressEvent(name, UpdateProgress);
	}

	private void UpdateProgress(float progress)
	{
		m_imgFillAmount.Value = progress;
		m_txtProgress.Value = (int)(progress * 100f) + "%";
		m_posIcon.Value = new Vector2(sliderWidth * progress, 0f);
	}
}
