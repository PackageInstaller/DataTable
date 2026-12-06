using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using GF2.Message;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class ShowerEffectTriggerZone : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NPNEMGFDLGA
	{
		public WetEffectSetting wet;

		public NPNEMGFDLGA()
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

		internal void NIHFAFANHBN()
		{
			wet.isRain = false;
			wet.m_Moisture = 0f;
			wet.APNGOKOPEDD();
		}
	}

	[CompilerGenerated]
	private sealed class JDFBNOMEBFN
	{
		public WetEffectSetting wet;

		internal void DFIAHBJDAPF()
		{
			wet.isRain = false;
			wet.m_Moisture = 0f;
			wet.APNGOKOPEDD();
		}

		public JDFBNOMEBFN()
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

	[Tooltip(" Layer to trigger dither, should be Friend")]
	public LayerMask layerMask = 8192;

	[Header("水花预制体")]
	public GameObject prefab;

	[Header("流水特效根节点[进出时开关该节点下的粒子特效和音频]")]
	public GameObject EffectNode;

	[Header("湿润度")]
	[Tooltip("最大湿润度")]
	[Range(0f, 1f)]
	public float moisture = 0.7f;

	[Tooltip("湿润缓动时间")]
	public float moistureInTime = 2f;

	[Tooltip("干燥缓动时间")]
	public float moistureOutTime = 5f;

	[Tooltip("最大粒子数")]
	[Header("发射规则")]
	public int maxParticles = 50;

	[Tooltip("每帧发射个数")]
	public int emitPerFrame = 5;

	[Tooltip("发射时间间隔")]
	public float emitInterval = 0.1f;

	[Tooltip("更新网格间隔时间")]
	public float bakeIntervalTime = 0.5f;

	[Tooltip("回收时间")]
	public float recycleTime = 1f;

	[Tooltip("按三角面积均匀分布")]
	public bool useTriangleWeight = true;

	private Rigidbody IJKLGNLBCML;

	private BoxCollider KHHLOFLIGBK;

	private bool CHPPPLMMDAE = true;

	private bool AKFKOFJBJAB = true;

	private bool BJGCENOKCNC;

	private HashSet<SkinnedSurfaceEmitter> NDAAHCNKMGM = new HashSet<SkinnedSurfaceEmitter>();

	private HashSet<WetEffectSetting> GPHDCDPCBFC = new HashSet<WetEffectSetting>();

	private bool LBMEKECEONA;

	private const uint JEAMBOBMCIG = 10790401u;

	public bool AGBNLMEEIGH
	{
		get
		{
			return CHPPPLMMDAE;
		}
		set
		{
			CHPPPLMMDAE = value;
		}
	}

	public BoxCollider HJOOGFPJGEP => KHHLOFLIGBK;

	public Rigidbody FAPNIPODGDB => IJKLGNLBCML;

	private void ONAFIJFFHAB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DStart, LAOPJGCHLMF);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, GBMJDKNGHEI);
	}

	private void CFNLBGIJJMC(GameObject PKPBGIGGAOF)
	{
		NPNEMGFDLGA CS_0024_003C_003E8__locals6 = new NPNEMGFDLGA();
		if (PKPBGIGGAOF.TryGetComponent<SkinnedSurfaceEmitter>(out var component) && component.enabled)
		{
			component.enabled = false;
		}
		if (PKPBGIGGAOF.TryGetComponent<WetEffectSetting>(out CS_0024_003C_003E8__locals6.wet) && CS_0024_003C_003E8__locals6.wet.isRain)
		{
			CS_0024_003C_003E8__locals6.wet.MANFADCBLOA(0f, moistureOutTime, MKHDLMMIPJG: false, () =>
			{
				CS_0024_003C_003E8__locals6.wet.isRain = false;
				CS_0024_003C_003E8__locals6.wet.m_Moisture = 0f;
				CS_0024_003C_003E8__locals6.wet.APNGOKOPEDD();
			});
		}
	}

	private void MHAOHIHBCBI()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DStart, LAOPJGCHLMF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, GBMJDKNGHEI);
	}

	private void OnEnable()
	{
		DPEMHEJDAIB(ECACABAAFDJ: false);
		ONAFIJFFHAB();
	}

	private unsafe GameObject IOFHFLDKNMD(GameObject BPNAMLNEDMJ)
	{
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ <= (/*Error near IL_0004: Stack underflow*/ ^ 8))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ == /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0016: Stack underflow*/ >= 6)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001b: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ > /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001d: Unknown opcode: 0xEB*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ <= /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0029: Stack underflow*/ <= /*Error near IL_0029: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_002c: Stack underflow*/ < 4)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_002d: Stack underflow*/ = /*Error near IL_002d: Stack underflow*/;
		_ = ((IntPtr[])/*Error near IL_002e: Stack underflow*/)[/*Error near IL_002e: Stack underflow*/];
		/*Error near IL_002e: Invalid branch target*/;
	}

	private void PCJFECMBOEH()
	{
		foreach (SkinnedSurfaceEmitter item in NDAAHCNKMGM)
		{
			if (item != null)
			{
				item.enabled = false;
			}
		}
		using (HashSet<WetEffectSetting>.Enumerator enumerator2 = GPHDCDPCBFC.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				JDFBNOMEBFN CS_0024_003C_003E8__locals7 = new JDFBNOMEBFN();
				CS_0024_003C_003E8__locals7.wet = enumerator2.Current;
				if (CS_0024_003C_003E8__locals7.wet != null && CS_0024_003C_003E8__locals7.wet.isRain)
				{
					CS_0024_003C_003E8__locals7.wet.MANFADCBLOA(0f, moistureOutTime, MKHDLMMIPJG: false, () =>
					{
						CS_0024_003C_003E8__locals7.wet.isRain = false;
						CS_0024_003C_003E8__locals7.wet.m_Moisture = 0f;
						CS_0024_003C_003E8__locals7.wet.APNGOKOPEDD();
					});
				}
			}
		}
		DPEMHEJDAIB(ECACABAAFDJ: false);
	}

	private void GBMJDKNGHEI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (LBMEKECEONA)
		{
			LBMEKECEONA = false;
		}
	}

	private void Awake()
	{
		KHHLOFLIGBK = gameObject.GGIKAPJFCNL<BoxCollider>();
		IJKLGNLBCML = gameObject.GGIKAPJFCNL<Rigidbody>();
		ENFFAIFMBJH();
		CHPPPLMMDAE = true;
	}

	private bool MECAODEHBJB(int PACKOCKKHJL)
	{
		return ((1 << PACKOCKKHJL) & layerMask.value) != 0;
	}

	private void OnTriggerExit(Collider FAGMGGJEEDO)
	{
		GameObject gameObject = FAGMGGJEEDO.gameObject;
		if (CHPPPLMMDAE && MECAODEHBJB(gameObject.layer))
		{
			GameObject gameObject2 = IOFHFLDKNMD(gameObject);
			if (!(gameObject2 == null))
			{
				CFNLBGIJJMC(gameObject2);
			}
		}
	}

	private void OnTriggerEnter(Collider FAGMGGJEEDO)
	{
		GameObject gameObject = FAGMGGJEEDO.gameObject;
		if (CHPPPLMMDAE && MECAODEHBJB(gameObject.layer))
		{
			GameObject gameObject2 = IOFHFLDKNMD(gameObject);
			if (!(gameObject2 == null) && !(prefab == null))
			{
				HGNOBOICIGD(gameObject2);
			}
		}
	}

	private void LAOPJGCHLMF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is CJABGJDPIJP { BJHIGAPDGBP: 10790401u })
		{
			LBMEKECEONA = true;
		}
	}

	private void Update()
	{
		bool flag = false;
		foreach (SkinnedSurfaceEmitter item in NDAAHCNKMGM)
		{
			if (!(item == null) && !(item.gameObject == null))
			{
				flag |= item.gameObject.activeInHierarchy && item.enabled;
			}
		}
		DPEMHEJDAIB(flag);
		if (LBMEKECEONA != BJGCENOKCNC)
		{
			BJGCENOKCNC = LBMEKECEONA;
			if (LBMEKECEONA)
			{
				PCJFECMBOEH();
				EffectNode.KJKHOEOBEPE(JLDANEKNAAH: false);
				CHPPPLMMDAE = false;
			}
			else
			{
				EffectNode.KJKHOEOBEPE(JLDANEKNAAH: true);
				CHPPPLMMDAE = true;
			}
		}
	}

	private void DPEMHEJDAIB(bool ECACABAAFDJ)
	{
		if (!(EffectNode != null) || ECACABAAFDJ == AKFKOFJBJAB)
		{
			return;
		}
		AKFKOFJBJAB = ECACABAAFDJ;
		ParticleSystem[] componentsInChildren = EffectNode.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (ECACABAAFDJ)
			{
				particleSystem.Play();
			}
			else
			{
				particleSystem.Stop();
			}
		}
		CommonAudioComponent[] componentsInChildren2 = EffectNode.GetComponentsInChildren<CommonAudioComponent>();
		foreach (CommonAudioComponent commonAudioComponent in componentsInChildren2)
		{
			if (ECACABAAFDJ)
			{
				commonAudioComponent.enabled = true;
				commonAudioComponent.PADJHECFOCO();
			}
			else
			{
				commonAudioComponent.OFCHJEBIIKP();
				commonAudioComponent.enabled = false;
			}
		}
	}

	private void ENFFAIFMBJH()
	{
		if (KHHLOFLIGBK != null)
		{
			KHHLOFLIGBK.isTrigger = true;
		}
		if (IJKLGNLBCML != null)
		{
			IJKLGNLBCML.mass = 0.0001f;
			IJKLGNLBCML.drag = 0f;
			IJKLGNLBCML.angularDrag = 0f;
			IJKLGNLBCML.useGravity = false;
			IJKLGNLBCML.isKinematic = false;
			IJKLGNLBCML.interpolation = RigidbodyInterpolation.None;
			IJKLGNLBCML.collisionDetectionMode = CollisionDetectionMode.Discrete;
		}
	}

	private void HGNOBOICIGD(GameObject PKPBGIGGAOF)
	{
		DPEMHEJDAIB(ECACABAAFDJ: true);
		SkinnedSurfaceEmitter skinnedSurfaceEmitter = PKPBGIGGAOF.GGIKAPJFCNL<SkinnedSurfaceEmitter>();
		if (skinnedSurfaceEmitter != null)
		{
			skinnedSurfaceEmitter.prefab = prefab;
			skinnedSurfaceEmitter.maxParticles = maxParticles;
			skinnedSurfaceEmitter.emitPerFrame = emitPerFrame;
			skinnedSurfaceEmitter.emitInterval = emitInterval;
			skinnedSurfaceEmitter.bakeIntervalTime = bakeIntervalTime;
			skinnedSurfaceEmitter.useTriangleWeight = useTriangleWeight;
			skinnedSurfaceEmitter.recycleTime = recycleTime;
			skinnedSurfaceEmitter.enabled = true;
			NDAAHCNKMGM.Add(skinnedSurfaceEmitter);
		}
		WetEffectSetting wetEffectSetting = PKPBGIGGAOF.GGIKAPJFCNL<WetEffectSetting>();
		if (wetEffectSetting != null)
		{
			wetEffectSetting.enabled = true;
			wetEffectSetting.isRain = true;
			wetEffectSetting.m_WetFlowStrength = 0f;
			wetEffectSetting.m_WetTraceStrength = 0f;
			wetEffectSetting.APNGOKOPEDD();
			wetEffectSetting.MANFADCBLOA(moisture, moistureInTime);
			GPHDCDPCBFC.Add(wetEffectSetting);
		}
	}

	private void OnDisable()
	{
		PCJFECMBOEH();
		GPHDCDPCBFC.Clear();
		NDAAHCNKMGM.Clear();
		MHAOHIHBCBI();
	}
}
