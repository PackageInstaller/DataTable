using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[Serializable]
public struct ImageState
{
	public Image Img;

	public eTransition Transition;

	public Sprite NormalSpr;

	public Sprite GreySpr;

	public Color32 NormalColor;

	public Color32 GreyColor;
}
