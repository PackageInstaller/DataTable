using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PageNameIntroOptions : UIOptions
{
	public enum LayoutStyleForPage
	{
		Default,
		ForStoryPage,
		ForStoryReviewPage
	}

	public LayoutStyleForPage LayoutStyle = LayoutStyleForPage.ForStoryPage;

	public int introduceID;

	public int posType;

	public bool isHover;

	public Vector2 click_screenPos;

	public Vector2 linkWord_screenPos_min;

	public Vector2 linkWord_screenPos_max;

	public Vector2 linkWord_screenPos_firstWordLU;

	public Vector2 linkWord_screenPos_firstWordLD;

	public Vector2 linkWord_screenPos_lastWordRU;

	public Vector2 linkWord_screenPos_lastWordRD;

	public Action onClose;

	public LHyperText MyHyperText;
}
