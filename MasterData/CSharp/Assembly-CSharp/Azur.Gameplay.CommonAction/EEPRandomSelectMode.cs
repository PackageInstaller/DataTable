using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public enum EEPRandomSelectMode
{
	[Tooltip("无固定基准；混合情况概率剩余部分算权重")]
	Weight,
	[Tooltip("基准总数为1；混合情况概率剩余部分算权重")]
	Prob
}
