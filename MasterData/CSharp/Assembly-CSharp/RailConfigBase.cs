using System;
using Gameplay.Tools.RailEditor;
using UnityEngine;

[Serializable]
public abstract class RailConfigBase
{
	[HideInInspector]
	public string Prefix;

	[HideInInspector]
	public int No;

	[HideInInspector]
	public ERailConfigType Type;

	public string DisplayName => $"{Prefix}{No:00}";
}
