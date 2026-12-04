using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public struct GuideClickData
{
	public int guideGroupId;

	public int guideStepId;

	public string uiName;

	public string uiPath;

	public bool isBattleUI;

	public EInputParam isBattleUIKeyCode;

	public PlayerInputType isBattleUIIndex;

	public bool isSilent;

	public bool forcePoint;

	public bool allowOtherEvent;

	public int delayTimeMs;

	public int delayCreateMaskTimeMs;

	public eMaskShape maskShape;

	public int LanguageId;

	public float LanguagePosX;

	public float LanguagePosY;

	public int LanguagePosXReverse;

	public float LanguageMinWidth;

	public float LanguageMaxWidth;

	public float LanguageMinHeight;

	public float LanguageMaxHeight;

	public float LanguageLeftMargin;

	public float LanguageRightMargin;

	public float LanguageTopMargin;

	public float LanguageBottomMargin;

	public float LanguageCurrentFontSize;

	public bool isLeafNode;

	public float MaskAlpha;

	public bool customBtn;

	public float custiomBtnPosX;

	public float custiomBtnPosY;

	public float custiomBtnWidth;

	public float custiomBtnHeight;

	public bool IsFlowCloseHighLight;
}
