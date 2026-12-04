using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public struct GuideClickTipPanelParameterData(int languageId, Transform parentTrans, Vector3 pos, float x, float y, int XR = 1, float _minWidth = 100f, float _maxWidth = 300f, float _minHeight = 50f, float _maxHeight = 200f, float _leftMargin = 10f, float _rightMargin = 10f, float _topMargin = 5f, float _bottomMargin = 5f, float _currentFontSize = 24f) : IParameterData
{
	public int LanguageId = languageId;

	public Transform ParentTrans = parentTrans;

	public Vector3 Pos = pos;

	public float X = x;

	public float Y = y;

	public int XReverse = XR;

	public float MinWidth = _minWidth;

	public float MaxWidth = _maxWidth;

	public float MinHeight = _minHeight;

	public float MaxHeight = _maxHeight;

	public float LeftMargin = _leftMargin;

	public float RightMargin = _rightMargin;

	public float TopMargin = _topMargin;

	public float BottomMargin = _bottomMargin;

	public float CurrentFontSize = _currentFontSize;
}
