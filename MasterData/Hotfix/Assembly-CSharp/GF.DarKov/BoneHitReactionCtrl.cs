using System.Collections.Generic;
using System.Text;
using GF2.Physics;
using UnityEngine;

namespace GF.DarKov;

public class BoneHitReactionCtrl : MonoBehaviour
{
	private class IHGBPPEGKLM
	{
		private struct IPBFAHLOOPO
		{
			public Transform PPJGFEAOAKE;

			public float HOLIHKAADCP;

			public float MKLGCENPBKL;

			public AnimationCurve PGOKBCDFBNF;

			public float DOKPCFIJHEH;
		}

		private float ANHNPMBJEFF;

		private Vector3 DMGPHGFGBAN;

		private IPBFAHLOOPO[] AHPGPHPJIDG;

		private int HAMGPLJAOMM;

		private bool PBANEPGKCKB;

		public bool CHBHOPHEGHL => PBANEPGKCKB;

		public void NIJCKENBIHJ()
		{
			HAMGPLJAOMM = 0;
			PBANEPGKCKB = true;
		}

		public void OKLKJLAPMGP(float PBJNMIALFIJ)
		{
			if (PBANEPGKCKB)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < HAMGPLJAOMM; i++)
			{
				ref IPBFAHLOOPO reference = ref AHPGPHPJIDG[i];
				reference.DOKPCFIJHEH += PBJNMIALFIJ;
				if (reference.DOKPCFIJHEH > reference.MKLGCENPBKL)
				{
					continue;
				}
				flag = false;
				float time = Mathf.Clamp01(reference.DOKPCFIJHEH / reference.MKLGCENPBKL);
				float num = reference.PGOKBCDFBNF.Evaluate(time);
				float num2 = 1f - Mathf.Clamp01(reference.HOLIHKAADCP);
				float num3 = num * ANHNPMBJEFF * num2;
				if (!(Mathf.Abs(num3) < 0.0001f))
				{
					Vector3 vector = DMGPHGFGBAN * num3;
					Vector3 vector2 = Vector3.up + vector;
					if (vector2.sqrMagnitude < 0.0001f)
					{
						vector2 = Vector3.up;
					}
					Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector2.normalized);
					Transform pPJGFEAOAKE = reference.PPJGFEAOAKE;
					Quaternion localRotation = pPJGFEAOAKE.localRotation;
					Quaternion quaternion2 = ((pPJGFEAOAKE.parent != null) ? pPJGFEAOAKE.parent.rotation : Quaternion.identity);
					Quaternion quaternion3 = Quaternion.Inverse(quaternion2) * quaternion * quaternion2;
					pPJGFEAOAKE.localRotation = quaternion3 * localRotation;
				}
			}
			if (flag)
			{
				PBANEPGKCKB = true;
			}
		}

		public void GGMBBFPLMHH(HitReactionConfig OHOBGIGFMNL, Vector3 MKEMAJFGGCH, Dictionary<GBNCEDLEFGF, Transform> PDLAHDADPOI)
		{
			ANHNPMBJEFF = 1f - Mathf.Clamp01(OHOBGIGFMNL.damping);
			DMGPHGFGBAN = MKEMAJFGGCH;
			PBANEPGKCKB = false;
			int count = OHOBGIGFMNL.bones.Count;
			if (AHPGPHPJIDG == null || AHPGPHPJIDG.Length < count)
			{
				AHPGPHPJIDG = new IPBFAHLOOPO[count];
			}
			HAMGPLJAOMM = 0;
			for (int i = 0; i < count; i++)
			{
				BoneShakeData boneShakeData = OHOBGIGFMNL.bones.get_Item(i);
				if (boneShakeData != null)
				{
					if (!PDLAHDADPOI.TryGetValue(boneShakeData.boneType, out var value) || value == null)
					{
						Debug.LogWarning($"[BoneHitReactionCtrl] 骨骼 {boneShakeData.boneType} 未找到映射 Transform，已跳过");
						continue;
					}
					AHPGPHPJIDG[HAMGPLJAOMM] = new IPBFAHLOOPO
					{
						PPJGFEAOAKE = value,
						HOLIHKAADCP = boneShakeData.localDamping,
						MKLGCENPBKL = boneShakeData.duration,
						PGOKBCDFBNF = boneShakeData.curve,
						DOKPCFIJHEH = 0f
					};
					HAMGPLJAOMM++;
				}
			}
			if (HAMGPLJAOMM == 0)
			{
				PBANEPGKCKB = true;
			}
		}

		public IHGBPPEGKLM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const string NLGILNFNGFD = "Assets/ConfigPrefab/DarKov/HitConfig/HitReactionConfig.asset";

	[Tooltip("当前生效的受击配置模板，可通过 Prefab 挂接或运行时动态加载")]
	public HitReactionConfig m_Config;

	[Tooltip("骨架查询引用，用于 BoneType -> Transform 映射")]
	public RagdollMonitor ragdollMonitor;

	private Transform CKFGLINEFBD;

	[JDIMOFDFJIA]
	private int BKLFLKPOCID;

	private Vector3 DMGPHGFGBAN;

	private Dictionary<GBNCEDLEFGF, Transform> MIAFFCDENDG;

	private readonly List<IHGBPPEGKLM> EEPGJFODCOE = new List<IHGBPPEGKLM>(4);

	private readonly List<IHGBPPEGKLM> CFPEENPEBFB = new List<IHGBPPEGKLM>(4);

	private readonly Stack<IHGBPPEGKLM> NINBHLJKLGJ = new Stack<IHGBPPEGKLM>(4);

	public bool CJDJKDKMNDO => m_Config != null;

	public void COPPGJFDFPJ(string AIAFJJENNMK)
	{
		HitReactionConfig hitReactionConfig = DMAIBPDOCDD.OMONKOHHOCG.EOOJPPCBNLE<HitReactionConfig>(AIAFJJENNMK);
		if (hitReactionConfig == null)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] " + gameObject.name + ": 加载配置失败 path=" + AIAFJJENNMK, this);
		}
		else
		{
			m_Config = hitReactionConfig;
		}
	}

	private void LDKGOMLOKNI()
	{
		if (MIAFFCDENDG == null || MIAFFCDENDG.Count == 0)
		{
			Debug.Log("[BoneHitReactionCtrl] 骨骼映射为空", this);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"[BoneHitReactionCtrl] {gameObject.name} 骨骼映射 ({MIAFFCDENDG.Count} 条):");
		foreach (KeyValuePair<GBNCEDLEFGF, Transform> item in MIAFFCDENDG)
		{
			stringBuilder.AppendLine($"  {item.Key} -> {item.Value.name}");
		}
		Debug.Log(stringBuilder.ToString(), this);
	}

	private void LateUpdate()
	{
		if (EEPGJFODCOE.Count == 0)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		CFPEENPEBFB.Clear();
		for (int i = 0; i < EEPGJFODCOE.Count; i++)
		{
			IHGBPPEGKLM iHGBPPEGKLM = EEPGJFODCOE.get_Item(i);
			iHGBPPEGKLM.OKLKJLAPMGP(deltaTime);
			if (iHGBPPEGKLM.CHBHOPHEGHL)
			{
				CFPEENPEBFB.Add(iHGBPPEGKLM);
			}
		}
		for (int j = 0; j < CFPEENPEBFB.Count; j++)
		{
			EEPGJFODCOE.Remove(CFPEENPEBFB.get_Item(j));
			NNIBBMFEEJC(CFPEENPEBFB.get_Item(j));
		}
		BKLFLKPOCID = EEPGJFODCOE.Count;
	}

	private void POBIHEOMFIE()
	{
		if (m_Config == null)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] config 未加载，无法调试", this);
			return;
		}
		Vector3 mAFGBGEHLBJ;
		if (CKFGLINEFBD != null)
		{
			mAFGBGEHLBJ = transform.position - CKFGLINEFBD.position;
		}
		else
		{
			mAFGBGEHLBJ = -transform.forward;
			Debug.Log("[BoneHitReactionCtrl] DebugAttacker 未设置，使用默认方向 -forward", this);
		}
		KDFOAAKEKDA(null, mAFGBGEHLBJ, 1f);
	}

	public void KDFOAAKEKDA(Transform DOLEHBJCPFJ, Vector3 MAFGBGEHLBJ, float HNELGNMLLDC, bool BELBFACBIAH = true)
	{
		if (m_Config == null)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] " + gameObject.name + ": config 未加载，跳过受击", this);
			return;
		}
		if (m_Config.bones == null || m_Config.bones.Count == 0)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] " + gameObject.name + ": config '" + m_Config.name + "' 没有配置任何骨骼", this);
			return;
		}
		if (MIAFFCDENDG == null || MIAFFCDENDG.Count == 0)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] " + gameObject.name + ": 骨骼映射为空，跳过受击", this);
			return;
		}
		MAFGBGEHLBJ.y = 0f;
		float magnitude = MAFGBGEHLBJ.magnitude;
		if (magnitude < 0.0001f)
		{
			MAFGBGEHLBJ = transform.forward;
		}
		else
		{
			MAFGBGEHLBJ /= magnitude;
		}
		Quaternion quaternion = Quaternion.AngleAxis((Random.value - 0.5f) * 2f * m_Config.randomAngle, Vector3.up);
		DMGPHGFGBAN = quaternion * MAFGBGEHLBJ * HNELGNMLLDC;
		IHGBPPEGKLM iHGBPPEGKLM = LPIDAEIJBFJ();
		iHGBPPEGKLM.GGMBBFPLMHH(m_Config, DMGPHGFGBAN, MIAFFCDENDG);
		EEPGJFODCOE.Add(iHGBPPEGKLM);
	}

	private IHGBPPEGKLM LPIDAEIJBFJ()
	{
		if (NINBHLJKLGJ.Count <= 0)
		{
			return new IHGBPPEGKLM();
		}
		return NINBHLJKLGJ.Pop();
	}

	private void OnEnable()
	{
		CLHHOKBPBPL();
		if (m_Config == null)
		{
			HHFBOKBIEJP();
		}
	}

	private void HHFBOKBIEJP()
	{
		COPPGJFDFPJ("Assets/ConfigPrefab/DarKov/HitConfig/HitReactionConfig.asset");
	}

	public void CLHHOKBPBPL()
	{
		MIAFFCDENDG = new Dictionary<GBNCEDLEFGF, Transform>(16);
		MIAFFCDENDG.Clear();
		if (ragdollMonitor == null)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] " + gameObject.name + ": ragdollMonitor 未设置，无法构建骨骼映射", this);
			return;
		}
		for (int i = 0; i < 17; i++)
		{
			GBNCEDLEFGF gBNCEDLEFGF = (GBNCEDLEFGF)i;
			Transform transform = ragdollMonitor.JMBCBDLONIN(gBNCEDLEFGF);
			if (transform != null)
			{
				MIAFFCDENDG.set_Item(gBNCEDLEFGF, transform);
			}
		}
		if (MIAFFCDENDG.Count == 0)
		{
			Debug.LogWarning("[BoneHitReactionCtrl] " + gameObject.name + ": 骨骼映射为空，请检查 RagdollMonitor 配置", this);
		}
	}

	public void LEFEMHFPPKA(HitReactionConfig OHOBGIGFMNL)
	{
		m_Config = OHOBGIGFMNL;
	}

	private void NNIBBMFEEJC(IHGBPPEGKLM GHKCAHCNLMK)
	{
		GHKCAHCNLMK.NIJCKENBIHJ();
		NINBHLJKLGJ.Push(GHKCAHCNLMK);
	}
}
