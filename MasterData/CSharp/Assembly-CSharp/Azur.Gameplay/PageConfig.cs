using System;

namespace Azur.Gameplay;

[Serializable]
public struct PageConfig
{
	public string name;

	public int order;

	public EUILayerOrder layerOrder;

	public Type csType;

	public bool isShowBlackMask;

	public bool blackMaskClosedCallBack;

	public int cutinType;

	public int cutoutType;

	public int memoryWeight;

	public EUIGroup group;

	public EUIMode mode;

	public EUITransition transition;

	public EUIDisplay displayMode;

	public EUIBackRoot backRootMode;

	public PageAudioConfig audio;

	public ResConfig resConfig;

	public PageControlConfig control;

	public bool isValid => csType != null;
}
