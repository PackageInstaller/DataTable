using System;
using UnityEngine;

namespace Assets.Scripts.Gameplay.Manager.WorldScene.Retile;

[Serializable]
public class Triggers
{
	[Header("重新加载配置")]
	public bool ReloadFile;

	[Header("保存配置")]
	public bool SaveFile;

	[Header("强制触发Retile")]
	public bool Retile;
}
