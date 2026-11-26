using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueInsidePlotNode : UIModule
{
	private const string IMG_PLOT = "img_plot";

	private const string MODULE_PIXEL_IMG = "ModulePixelImg";

	private LImage m_imgPlot;

	private ModulePixelImg m_modulePixelImg;

	public override void Created()
	{
		m_imgPlot = bind.GetComponent<LImage>("img_plot");
		m_modulePixelImg = AddModule<ModulePixelImg, GameObject>(this, bind.GetComponent<UIBinding>("ModulePixelImg").gameObject);
	}

	public override void OnClose()
	{
		m_modulePixelImg?.Stop();
		m_modulePixelImg = null;
		base.OnClose();
	}

	public void SetPixelAndFlip(string pixel, bool setFlip = false, bool flipHorizontal = false)
	{
		if (m_modulePixelImg != null)
		{
			m_modulePixelImg.SetEndImg(pixel);
			m_modulePixelImg.Play();
			if (setFlip && (bool)m_modulePixelImg.m_img_icon)
			{
				m_modulePixelImg.m_img_icon.flipHorizontal = flipHorizontal;
			}
		}
	}

	public void SetImgIconVisible(bool visible)
	{
		if (m_modulePixelImg != null && (bool)m_modulePixelImg.m_img_icon)
		{
			m_modulePixelImg.m_img_icon.gameObject.SetActive(visible);
		}
	}

	public void SetImgIconPosition(Vector2 offset)
	{
		if (m_modulePixelImg != null && (bool)m_modulePixelImg.m_img_icon)
		{
			Vector2 anchoredPosition = (m_modulePixelImg.m_img_icon.transform as RectTransform).anchoredPosition;
			(m_modulePixelImg.m_img_icon.transform as RectTransform).anchoredPosition = anchoredPosition + offset;
		}
	}

	public void SetPlatStatus(PageRogueMap.CellMapRoad.EMapRoadState status)
	{
		switch (status)
		{
		case PageRogueMap.CellMapRoad.EMapRoadState.Reachable:
			m_modulePixelImg.m_img_icon.color = Color.white;
			m_imgPlot.color = Color.white;
			break;
		case PageRogueMap.CellMapRoad.EMapRoadState.Unreachable:
			m_modulePixelImg.m_img_icon.color = PageRogueMap.unreachableColor;
			m_imgPlot.color = PageRogueMap.unreachableColor;
			break;
		}
	}
}
