using UnityEngine;

namespace IQIGame.Onigao.Framework;

public enum EM_OneKeyBindType
{
	[Tooltip("不绑定")]
	None,
	[Tooltip("绑定 - 自身脚本")]
	SelfCSharp,
	[Tooltip("绑定 - UnityEngine.GameObject")]
	GameObject,
	[Tooltip("绑定 - UnityEngine.Transform")]
	Transform
}
