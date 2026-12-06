using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public class KeyAimIK : MonoBehaviour
{
	[Serializable]
	public class GFAimIKKeyConfig
	{
		public string Key;

		public GFAimIK AimIK;

		public GFAimIKKeyConfig()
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

	[Serializable]
	public class TransformLookAtKeyConfig
	{
		public string Key;

		public Vector3 Forward = Vector3.forward;

		public Transform[] Transforms;
	}

	[Tooltip("Each key can reference one manually updated GFAimIK.")]
	public GFAimIKKeyConfig[] GFAimIKConfigs;

	[Tooltip("Each key can reference a group of transforms directly aimed at the target.")]
	public TransformLookAtKeyConfig[] TransformLookAtConfigs;

	private readonly Dictionary<string, GFAimIK> CAJLJFDCHIO = new Dictionary<string, GFAimIK>();

	private readonly Dictionary<string, TransformLookAtKeyConfig> ILBEINGLIAG = new Dictionary<string, TransformLookAtKeyConfig>();

	private readonly HashSet<string> HDKJAHJHEJP = new HashSet<string>();

	private readonly List<string> JFGACKCNAGM = new List<string>();

	private readonly HashSet<string> KMDNIKOBGFK = new HashSet<string>();

	private readonly HashSet<GFAimIK> DDPBEHBCIHL = new HashSet<GFAimIK>();

	private bool JPLMEPBBNHM;

	private Transform JKLMLNPNGKI;

	[CompilerGenerated]
	private Func<float> LGNBBIOIIMN__BackingField;

	public Func<float> OOPPPJEPJID
	{
		[CompilerGenerated]
		get
		{
			return LGNBBIOIIMN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LGNBBIOIIMN__BackingField = value;
		}
	}

	public bool AFFJPPPMDLD
	{
		get
		{
			MGIDDDMAKHK();
			if (CAJLJFDCHIO.Count <= 0)
			{
				return ILBEINGLIAG.Count > 0;
			}
			return true;
		}
	}

	public bool JMPMDLNJKKJ => JFGACKCNAGM.Count > 0;

	public Transform KKGEHCPMFDC
	{
		get
		{
			return JKLMLNPNGKI;
		}
		set
		{
			JKLMLNPNGKI = value;
		}
	}

	private void LateUpdate()
	{
		AAOMNENONNM();
	}

	private void CKCILEGJKFO()
	{
		if (GFAimIKConfigs == null)
		{
			return;
		}
		GFAimIKKeyConfig[] gFAimIKConfigs = GFAimIKConfigs;
		foreach (GFAimIKKeyConfig gFAimIKKeyConfig in gFAimIKConfigs)
		{
			if (gFAimIKKeyConfig != null && OPGNLFIDOCG(gFAimIKKeyConfig.Key))
			{
				if (gFAimIKKeyConfig.AimIK == null)
				{
					Debug.LogError(name + " 的 KeyAimIK 配置 " + gFAimIKKeyConfig.Key + " 未设置 GFAimIK。", this);
				}
				else
				{
					CAJLJFDCHIO.Add(gFAimIKKeyConfig.Key, gFAimIKKeyConfig.AimIK);
				}
			}
		}
	}

	private void BMKOCBOPIED(GFAimIK MGODGAMNDIG, float HKBKMKOIBMD)
	{
		if (MGODGAMNDIG == null)
		{
			return;
		}
		if (!(MGODGAMNDIG.DHGJKKAFHDN() is IKSolverHeuristic iKSolverHeuristic))
		{
			if (DDPBEHBCIHL.Add(MGODGAMNDIG))
			{
				Debug.LogError(name + " 的 KeyAimIK 配置了无效的 GFAimIK: " + MGODGAMNDIG.name + "。", MGODGAMNDIG);
			}
			return;
		}
		iKSolverHeuristic.target = JKLMLNPNGKI;
		float iKPositionWeight = iKSolverHeuristic.IKPositionWeight;
		try
		{
			iKSolverHeuristic.IKPositionWeight = iKPositionWeight * HKBKMKOIBMD;
			MGODGAMNDIG.EJPDJBONGBO();
		}
		finally
		{
			iKSolverHeuristic.IKPositionWeight = iKPositionWeight;
		}
	}

	private void MGIDDDMAKHK()
	{
		if (!JPLMEPBBNHM)
		{
			JPLMEPBBNHM = true;
			CKCILEGJKFO();
			LAOBCEDEGMB();
		}
	}

	public void GPIJEPMACPH(IEnumerable<string> LJPPCHPGGJF)
	{
		MGIDDDMAKHK();
		JFGACKCNAGM.Clear();
		KMDNIKOBGFK.Clear();
		if (LJPPCHPGGJF == null)
		{
			return;
		}
		foreach (string item in LJPPCHPGGJF)
		{
			if (!string.IsNullOrWhiteSpace(item) && KMDNIKOBGFK.Add(item))
			{
				if (!CAJLJFDCHIO.ContainsKey(item) && !ILBEINGLIAG.ContainsKey(item))
				{
					Debug.LogWarning(name + " 的 KeyAimIK 未找到 Key: " + item, this);
					KMDNIKOBGFK.Remove(item);
				}
				else
				{
					JFGACKCNAGM.Add(item);
				}
			}
		}
	}

	public void ABJMOLEAPHG()
	{
		JFGACKCNAGM.Clear();
		KMDNIKOBGFK.Clear();
		OOPPPJEPJID = null;
	}

	private bool OPGNLFIDOCG(string JJHIEGJDPCP)
	{
		if (string.IsNullOrWhiteSpace(JJHIEGJDPCP))
		{
			Debug.LogError(name + " 的 KeyAimIK 存在空 Key 配置。", this);
			return false;
		}
		if (!HDKJAHJHEJP.Add(JJHIEGJDPCP))
		{
			Debug.LogError(name + " 的 KeyAimIK Key 重复: " + JJHIEGJDPCP + "。", this);
			return false;
		}
		return true;
	}

	private void Start()
	{
		if (GFAimIKConfigs == null)
		{
			return;
		}
		GFAimIKKeyConfig[] gFAimIKConfigs = GFAimIKConfigs;
		foreach (GFAimIKKeyConfig gFAimIKKeyConfig in gFAimIKConfigs)
		{
			if (gFAimIKKeyConfig?.AimIK != null)
			{
				gFAimIKKeyConfig.AimIK.enabled = false;
			}
		}
	}

	public void AAOMNENONNM()
	{
		if (!JMPMDLNJKKJ || JKLMLNPNGKI == null)
		{
			return;
		}
		float num = Mathf.Clamp01(OOPPPJEPJID?.Invoke() ?? 1f);
		if (num <= 0f)
		{
			return;
		}
		foreach (string item in JFGACKCNAGM)
		{
			if (CAJLJFDCHIO.TryGetValue(item, out var value))
			{
				BMKOCBOPIED(value, num);
			}
			if (ILBEINGLIAG.TryGetValue(item, out var value2))
			{
				KBBOEAKAACE(value2, num);
			}
		}
	}

	private void KBBOEAKAACE(TransformLookAtKeyConfig OHOBGIGFMNL, float HKBKMKOIBMD)
	{
		Transform[] transforms = OHOBGIGFMNL.Transforms;
		foreach (Transform transform in transforms)
		{
			if (!(transform == null))
			{
				Vector3 vector = JKLMLNPNGKI.position - transform.position;
				if (!(vector.sqrMagnitude < Mathf.Epsilon))
				{
					Vector3 fromDirection = transform.TransformDirection(OHOBGIGFMNL.Forward);
					Quaternion rotation = transform.rotation;
					Quaternion b = Quaternion.FromToRotation(fromDirection, vector.normalized) * rotation;
					transform.rotation = Quaternion.Slerp(rotation, b, HKBKMKOIBMD);
				}
			}
		}
	}

	private void LAOBCEDEGMB()
	{
		if (TransformLookAtConfigs == null)
		{
			return;
		}
		TransformLookAtKeyConfig[] transformLookAtConfigs = TransformLookAtConfigs;
		foreach (TransformLookAtKeyConfig transformLookAtKeyConfig in transformLookAtConfigs)
		{
			if (transformLookAtKeyConfig != null && OPGNLFIDOCG(transformLookAtKeyConfig.Key))
			{
				if (transformLookAtKeyConfig.Transforms == null || transformLookAtKeyConfig.Transforms.Length == 0)
				{
					Debug.LogError(name + " 的 KeyAimIK 配置 " + transformLookAtKeyConfig.Key + " 未设置 Transform。", this);
				}
				else
				{
					ILBEINGLIAG.Add(transformLookAtKeyConfig.Key, transformLookAtKeyConfig);
				}
			}
		}
	}

	private void Awake()
	{
		MGIDDDMAKHK();
	}
}
