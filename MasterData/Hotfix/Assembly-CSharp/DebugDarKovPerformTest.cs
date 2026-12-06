using UnityEngine;

public class DebugDarKovPerformTest : DarKovMonoDebugBase<DebugDarKovPerformTest>
{
	[Tooltip("向右移动的距离（单位：米）")]
	public float rightDistance = 3f;

	public override string NFOHNMBCPAM()
	{
		return "表演件测试";
	}

	private void PADJHECFOCO()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			Debug.LogWarning("[PerformTest] 主玩家尚未创建，忽略本次触发");
			return;
		}
		if (nOIBENINIII.FEFHBDAHJNK == null)
		{
			Debug.LogWarning("[PerformTest] 主玩家没有 PerformComp");
			return;
		}
		Vector3 rhs = nOIBENINIII.KEDKDBNFCJF;
		rhs.y = 0f;
		if (rhs.sqrMagnitude < 0.0001f)
		{
			rhs = Vector3.forward;
		}
		rhs.Normalize();
		Vector3 vector = Vector3.Cross(Vector3.up, rhs);
		Vector3 vector2 = nOIBENINIII.FGFGFDDKLPC + vector * rightDistance;
		Debug.Log($"[PerformTest] 主玩家从 {nOIBENINIII.FGFGFDDKLPC} 走向右侧目标 {vector2}");
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		pJOIKHJECGH.AJFNGMFJPAG().KIPLBJAPPDH(new CKKACONIKJI(vector2));
		pJOIKHJECGH.KNGEEAGMJOE = () =>
		{
			Debug.Log("[PerformTest] 表演结束，已到达目标点");
		};
		nOIBENINIII.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
