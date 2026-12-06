using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_EclipseDepthMarker : MonoBehaviour
{
	public Transform uiTrans_normalRoot;

	public Transform uiTrans_tierRoot;

	public UI2DSprite _uiSprite_normalBg;

	public UILabel uiLabel_normalFloor;

	public UILabel uiLabel_tierName;

	public UILabel uiLabel_tierFloor;

	public void Refresh(EnumEclipseDepthMarkerState state, Sprite bgSprite, Sprite dividerSprite, string floorTitle, string meterText, Color textColor)
	{
		bool flag = state == EnumEclipseDepthMarkerState.TierPassed || state == EnumEclipseDepthMarkerState.TierUnpassed;
		GLMisc.SetActive(uiTrans_normalRoot, !flag);
		GLMisc.SetActive(uiTrans_tierRoot, flag);
		if (!flag)
		{
			if (_uiSprite_normalBg != null)
			{
				GLMisc.SetUI2DSprite(_uiSprite_normalBg, bgSprite);
			}
			if (uiLabel_normalFloor != null)
			{
				GLMisc.SetText(uiLabel_normalFloor, meterText);
				uiLabel_normalFloor.color = textColor;
			}
			return;
		}
		if (uiLabel_tierName != null)
		{
			GLMisc.SetText(uiLabel_tierName, floorTitle);
			uiLabel_tierName.color = textColor;
		}
		if (uiLabel_tierFloor != null)
		{
			GLMisc.SetText(uiLabel_tierFloor, meterText);
			uiLabel_tierFloor.color = textColor;
		}
	}
}
