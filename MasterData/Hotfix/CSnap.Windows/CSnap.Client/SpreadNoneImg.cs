using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class SpreadNoneImg
{
	[Header("散发未到最小值时显示的部分")]
	public CanvasGroup normalImg;

	[Header("散发到最小值时显示的部分")]
	public CanvasGroup ActiveImg;
}
