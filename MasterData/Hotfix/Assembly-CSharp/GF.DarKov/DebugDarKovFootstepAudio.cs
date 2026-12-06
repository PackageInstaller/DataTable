using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DebugDarKovFootstepAudio : DarKovMonoDebugBase<DebugDarKovFootstepAudio>
{
	[Serializable]
	private struct DebugSnapshot
	{
		public bool hasActiveSbg;

		public bool usesLegacyWalkingData;

		public string sceneName;

		public string resourcePath;

		public Vector3 origin;

		public float voxelSize;

		public int leafSize;

		public string positionSource;

		public Vector3 referencePosition;

		public int groundId;

		public string audioType;

		public string selector;

		public string track;
	}

	private const string NGHHBEKGBID = "当前状态";

	private const string BCJANLCPDJL = "SBG 可视化";

	private const string JNPDBLPHFID = "Game 视图";

	private const float IMDFMBCJDAK = 0.2f;

	private const float EEMNOBPDPJP = 560f;

	private const float HOMNHFMNCGJ = 30f;

	private const float KICAHEDPLFF = 23f;

	private const float KIOCLDIGAGC = 16f;

	private const int KOKKECIHMMO = 10;

	public bool enableVisualization;

	public Transform reference;

	[Range(1f, 32f)]
	public int halfExtent = 8;

	[Range(16f, 2048f)]
	public int maxVoxelCount = 512;

	public bool showGameViewHud;

	private readonly List<AMCMIILEIBG> KGNLDDNOGIA = new List<AMCMIILEIBG>(512);

	private readonly List<DFNLHMLANPI.MDIGICMJLCP.INNAIPOHIIK> IHFJDBBJPDI = new List<DFNLHMLANPI.MDIGICMJLCP.INNAIPOHIIK>(4);

	[NonSerialized]
	private IAPHMJIBMJK OHCFLCOAPGE;

	[NonSerialized]
	private Vector3Int AGPFNLKMALO = new Vector3Int(int.MinValue, 0, int.MinValue);

	[NonSerialized]
	private string OCCMFGDFKLN = string.Empty;

	[NonSerialized]
	private string LGBNLBBNIAB = string.Empty;

	[NonSerialized]
	private int LKEPFECNGCC = -1;

	[NonSerialized]
	private int NFDLOENGJBJ = -1;

	private DebugSnapshot MJCKAFAFJCH;

	private float CPEAEKIKPOL;

	[NonSerialized]
	private GUIStyle JBAJJMOMFMK;

	[NonSerialized]
	private GUIStyle CLLNLCAMFLM;

	[NonSerialized]
	private GUIStyle ONACJCHNHOG;

	private bool MHHCHPIDKCO => MJCKAFAFJCH.hasActiveSbg;

	private string DMMMCJNEBOB => MJCKAFAFJCH.sceneName;

	private string FFHMEDHDOCG => MJCKAFAFJCH.resourcePath;

	private float IBLGOKEDGAF => MJCKAFAFJCH.voxelSize;

	private int GLKMHGICKOE => MJCKAFAFJCH.leafSize;

	private string ONGKLNKGLND => MJCKAFAFJCH.positionSource;

	private Vector3 PKAEJPEAELI => MJCKAFAFJCH.referencePosition;

	private int MNDAKFEJPBK => MJCKAFAFJCH.groundId;

	private string NLDHJCNFKCF => MJCKAFAFJCH.audioType;

	private string GIDHLPBLHCL
	{
		get
		{
			if (MJCKAFAFJCH.groundId > 0)
			{
				if (!string.IsNullOrEmpty(MJCKAFAFJCH.selector) || !string.IsNullOrEmpty(MJCKAFAFJCH.track))
				{
					return MJCKAFAFJCH.selector + " / " + MJCKAFAFJCH.track;
				}
				return "Ground ID 未在 listDarkovEnvConfigDatas 中配置";
			}
			return "无脚步音效";
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private void DAEPOLJLFFG()
	{
		if (OHCFLCOAPGE != null)
		{
			OHCFLCOAPGE.Dispose();
			OHCFLCOAPGE = null;
		}
		GBHLMFBKMNF();
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	private static string CLHAIBDCNPB(JBNBLBIFJKK DCMKMAKLBDF)
	{
		if (DCMKMAKLBDF.GHAONLKPBGJ <= 0)
		{
			return "无脚步音效";
		}
		if (!DCMKMAKLBDF.INMJHAMDKBH)
		{
			return "[" + DCMKMAKLBDF.GHAONLKPBGJ + "] 未配置";
		}
		return "[" + DCMKMAKLBDF.GHAONLKPBGJ + "] " + DCMKMAKLBDF.ELNHEKLHDIE;
	}

	private void BPMFGKODOJC(string NKBLLIDEIHL, string IMBDBDFDNLH)
	{
		GUILayout.Label(NKBLLIDEIHL + "：" + IMBDBDFDNLH, ONACJCHNHOG, GUILayout.Height(23f));
	}

	private void OnDrawGizmos()
	{
		if (!enabled || !enableVisualization)
		{
			DAEPOLJLFFG();
			return;
		}
		OIICFLFPHDO();
		if (OHCFLCOAPGE != null)
		{
			OHCFLCOAPGE.GGNNEMEMGOE();
		}
	}

	private void OnEnable()
	{
		CPEAEKIKPOL = 0f;
		GBHLMFBKMNF();
		EMDJMNFGBPC();
	}

	private Vector3 FJMOBFHLMFA(out string PFEIJEEBMAH)
	{
		if (reference != null)
		{
			PFEIJEEBMAH = "指定参考点";
			return reference.position;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			PFEIJEEBMAH = "主玩家";
			return nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		}
		PFEIJEEBMAH = "调试对象（主玩家未就绪）";
		return transform.position;
	}

	private void GBHLMFBKMNF()
	{
		AGPFNLKMALO = new Vector3Int(int.MinValue, 0, int.MinValue);
		OCCMFGDFKLN = string.Empty;
		LGBNLBBNIAB = string.Empty;
		LKEPFECNGCC = -1;
		NFDLOENGJBJ = -1;
	}

	private static string CPDPKAEFMON(string IMBDBDFDNLH)
	{
		if (!string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return IMBDBDFDNLH;
		}
		return "-";
	}

	private void OIICFLFPHDO()
	{
		NANDOHEDNKC nANDOHEDNKC = JDBOEGLHBBG.IMEHFOJFKKB.MDLFMMDFCOC();
		if (!nANDOHEDNKC.OBDBPBILDII || nANDOHEDNKC.HDBCABHPAEI <= 0f)
		{
			DAEPOLJLFFG();
			return;
		}
		Vector3 vector = FJMOBFHLMFA(out var _);
		Vector3 vector2 = vector - nANDOHEDNKC.FPCBBCBABEO;
		Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(vector2.x / nANDOHEDNKC.HDBCABHPAEI), 0, Mathf.FloorToInt(vector2.z / nANDOHEDNKC.HDBCABHPAEI));
		int num = Mathf.Max(0, halfExtent);
		int num2 = Mathf.Max(1, maxVoxelCount);
		if (OHCFLCOAPGE == null || !(AGPFNLKMALO == vector3Int) || LKEPFECNGCC != num || NFDLOENGJBJ != num2 || !string.Equals(OCCMFGDFKLN, nANDOHEDNKC.IGCJFEMAFAG, StringComparison.Ordinal) || !string.Equals(LGBNLBBNIAB, nANDOHEDNKC.CNKOAEJPMDJ, StringComparison.Ordinal))
		{
			JDBOEGLHBBG.IMEHFOJFKKB.IFJEICONHDB(vector, num, num2, KGNLDDNOGIA, IHFJDBBJPDI);
			if (OHCFLCOAPGE == null)
			{
				OHCFLCOAPGE = new IAPHMJIBMJK();
			}
			OHCFLCOAPGE.LCDPGLOIAGK(KGNLDDNOGIA, "DarKov Runtime Footstep SBG");
			AGPFNLKMALO = vector3Int;
			LKEPFECNGCC = num;
			NFDLOENGJBJ = num2;
			OCCMFGDFKLN = nANDOHEDNKC.IGCJFEMAFAG ?? string.Empty;
			LGBNLBBNIAB = nANDOHEDNKC.CNKOAEJPMDJ ?? string.Empty;
		}
	}

	private void EMDJMNFGBPC()
	{
		NANDOHEDNKC nANDOHEDNKC = JDBOEGLHBBG.IMEHFOJFKKB.MDLFMMDFCOC();
		Vector3 vector = FJMOBFHLMFA(out var PFEIJEEBMAH);
		JDBOEGLHBBG.IMEHFOJFKKB.HIEIIECAMLP(vector, out var DCMKMAKLBDF);
		MJCKAFAFJCH.hasActiveSbg = nANDOHEDNKC.OBDBPBILDII;
		MJCKAFAFJCH.usesLegacyWalkingData = nANDOHEDNKC.MAGLGNLDEJJ;
		MJCKAFAFJCH.sceneName = nANDOHEDNKC.IGCJFEMAFAG ?? string.Empty;
		MJCKAFAFJCH.resourcePath = nANDOHEDNKC.CNKOAEJPMDJ ?? string.Empty;
		MJCKAFAFJCH.origin = nANDOHEDNKC.FPCBBCBABEO;
		MJCKAFAFJCH.voxelSize = nANDOHEDNKC.HDBCABHPAEI;
		MJCKAFAFJCH.leafSize = nANDOHEDNKC.FBJPOBCMIHH;
		MJCKAFAFJCH.positionSource = PFEIJEEBMAH;
		MJCKAFAFJCH.referencePosition = vector;
		MJCKAFAFJCH.groundId = DCMKMAKLBDF.GHAONLKPBGJ;
		MJCKAFAFJCH.audioType = CLHAIBDCNPB(DCMKMAKLBDF);
		MJCKAFAFJCH.selector = DCMKMAKLBDF.JKHGACPNEMP ?? string.Empty;
		MJCKAFAFJCH.track = DCMKMAKLBDF.ELNHEKLHDIE ?? string.Empty;
	}

	private string ALCDNLBEJFD()
	{
		if (MJCKAFAFJCH.hasActiveSbg)
		{
			return "已加载";
		}
		if (!MJCKAFAFJCH.usesLegacyWalkingData)
		{
			return "未加载";
		}
		return "当前使用旧脚步数据";
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	private void HPJHGOLAMBO()
	{
		if (JBAJJMOMFMK == null)
		{
			JBAJJMOMFMK = new GUIStyle(GUI.skin.box)
			{
				padding = new RectOffset(16, 16, 16, 16),
				alignment = TextAnchor.UpperLeft
			};
			CLLNLCAMFLM = new GUIStyle(GUI.skin.label)
			{
				fontSize = 18,
				fontStyle = FontStyle.Bold,
				alignment = TextAnchor.MiddleLeft,
				normal = 
				{
					textColor = Color.white
				}
			};
			ONACJCHNHOG = new GUIStyle(GUI.skin.label)
			{
				fontSize = 15,
				alignment = TextAnchor.MiddleLeft,
				normal = 
				{
					textColor = Color.white
				}
			};
		}
	}

	private void OnGUI()
	{
		if (enabled && showGameViewHud)
		{
			HPJHGOLAMBO();
			float height = 292f;
			GUILayout.BeginArea(new Rect(12f, 12f, 560f, height), GUIContent.none, JBAJJMOMFMK);
			GUILayout.Label("脚步地表音效", CLLNLCAMFLM, GUILayout.Height(30f));
			BPMFGKODOJC("SBG 状态", ALCDNLBEJFD());
			BPMFGKODOJC("场景", CPDPKAEFMON(MJCKAFAFJCH.sceneName));
			BPMFGKODOJC("体素大小", MJCKAFAFJCH.hasActiveSbg ? MJCKAFAFJCH.voxelSize.ToString() : "-");
			BPMFGKODOJC("叶节点尺寸", MJCKAFAFJCH.hasActiveSbg ? MJCKAFAFJCH.leafSize.ToString() : "-");
			BPMFGKODOJC("位置来源", CPDPKAEFMON(MJCKAFAFJCH.positionSource));
			BPMFGKODOJC("观察坐标", MJCKAFAFJCH.referencePosition.ToString("F2"));
			BPMFGKODOJC("地表音效 ID", MJCKAFAFJCH.groundId.ToString());
			BPMFGKODOJC("脚步音效类型", CPDPKAEFMON(MJCKAFAFJCH.audioType));
			BPMFGKODOJC("Selector", CPDPKAEFMON(MJCKAFAFJCH.selector));
			BPMFGKODOJC("Track", CPDPKAEFMON(MJCKAFAFJCH.track));
			GUILayout.EndArea();
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "脚步地表音效";
	}

	private void Update()
	{
		float unscaledTime = Time.unscaledTime;
		if (!(unscaledTime < CPEAEKIKPOL))
		{
			CPEAEKIKPOL = unscaledTime + 0.2f;
			EMDJMNFGBPC();
		}
	}
}
