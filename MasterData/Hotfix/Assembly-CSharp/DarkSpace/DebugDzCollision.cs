using UnityEngine;

namespace DarkSpace;

public class DebugDzCollision : DzMonoDebugBase<DebugDzCollision>
{
	public static bool ShowColliderGizmos = false;

	private static string NPKGGGHLCMF = "";

	private const string DLBFMFIHFIM = "隐藏消隐碰撞盒";

	private const string HKDOLPBODNA = "显示消隐碰撞盒";

	public bool showHighCheckLineGizmos;

	public Color lineColor = Color.red;

	public bool showNormalCheckSphereGizmos;

	public Color sphereColor = Color.red;

	public override string NFOHNMBCPAM()
	{
		return "暗区碰撞信息";
	}

	private void OnDrawGizmos()
	{
		if (DMAIBPDOCDD.EDGCHHKFJBD != null)
		{
			DMAIBPDOCDD.EDGCHHKFJBD.NGLMGGFMBEL(showHighCheckLineGizmos, lineColor, showNormalCheckSphereGizmos, sphereColor);
		}
	}

	private void BDFJEGAAMMB()
	{
		ShowColliderGizmos = !ShowColliderGizmos;
		NPKGGGHLCMF = (ShowColliderGizmos ? "隐藏消隐碰撞盒" : "显示消隐碰撞盒");
	}

	private void Awake()
	{
		NPKGGGHLCMF = (ShowColliderGizmos ? "隐藏消隐碰撞盒" : "显示消隐碰撞盒");
	}
}
