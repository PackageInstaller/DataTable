using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[Serializable]
public class UIStateColorDesc
{
	public Color TargetColor = Color.white;

	public GameObject ChangeColorGo;

	[HideInInspector]
	public List<Image> ChangeColorImageList = new List<Image>();

	[HideInInspector]
	public List<Text> ChangeColorTextList = new List<Text>();
}
