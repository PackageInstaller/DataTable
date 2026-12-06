using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.UI;

[Serializable]
public class ComicFrameAddOnImage
{
	[SerializeField]
	public RawImage uImage;

	public float ShowDelay;

	public bool UseMask;
}
