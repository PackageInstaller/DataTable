using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
[CreateAssetMenu(menuName = "OutLineConfig")]
public class OutLineConfig : ScriptableObject
{
	public bool EnableOutLine;

	public Color FriendOutLineColor;

	public LayerMask FriendOutLineMask;

	public Color DetectedEnemyOutLineColor;

	public LayerMask DetectedEnemyOutLineMask;

	public Color PayloadCarOutLineColor;

	public LayerMask PayloadCarOutLineMask;
}
