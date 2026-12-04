using CSnap.Client;
using UnityEngine;

namespace BDDebugTools;

public class TestAddBD : MonoBehaviour
{
	[Header("如果你显示不了按钮, 请到 Tools -> Odin -> Inspector -> Preferences")]
	[Header("选择 Editor Types, 搜索 BDDebugTools, 勾上, 然后点击 Update Editors 按钮")]
	public TPSBasePawnEntityActor actor;

	public int BDid = 1;
}
