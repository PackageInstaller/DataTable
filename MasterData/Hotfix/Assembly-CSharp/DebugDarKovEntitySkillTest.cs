using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovEntitySkillTest : DarKovMonoDebugBase<DebugDarKovEntitySkillTest>
{
	[Serializable]
	public class SkillStatus
	{
		public uint SkillId;

		public DPKLNJOEOHC ChooseType;

		public uint EnergyCost;

		public bool IsCoolDown;

		public float CooldownRemain;

		public float CooldownTotal;

		public SkillStatus()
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

	[CompilerGenerated]
	private sealed class EHPGPHMGJFN
	{
		public KHMCKKAAMOF result;

		internal void DMGDBKHCNLH(KHMCKKAAMOF r)
		{
			result = r;
		}

		public EHPGPHMGJFN()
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

		internal void EPMMKJJANNE(KHMCKKAAMOF r)
		{
			result = r;
		}

		internal void NLIMBBPHKDI(KHMCKKAAMOF r)
		{
			result = r;
		}
	}

	private const string NNOABMEPPBB = "目标";

	private const string PLAOHFKOBNC = "技能";

	private const string HJGDKDMAOOG = "AI";

	private const string FEJOKMFBEIM = "DebugSkillTargetPoint_Entity";

	private const string PGGIPMNNIKI = "开启";

	private const string ENGADFKMDHK = "关闭";

	public uint targetInstanceId;

	[JDIMOFDFJIA]
	public string targetSummary;

	private NOIBENINIII GDLEOKDBOJD;

	public List<SkillStatus> skillStatuses = new List<SkillStatus>();

	public uint selectedSkillId;

	private bool ILFFHIMJDKN;

	private bool PFGPPBCDEHI;

	private bool EMKABMLFBHN;

	public Vector3 skillTargetPoint;

	[JDIMOFDFJIA]
	public GameObject skillPointMarker;

	public uint skillTargetInstanceId;

	[JDIMOFDFJIA]
	public string lastSkillResult;

	public bool drawSelectedSkillHitRangeGizmos = true;

	public bool drawSelectedSkillHitRangeOnlyWhenObjectSelected;

	private const int GKAIMPFMOCI = 36;

	private Mesh LKIILBHPPJJ;

	private bool NAMDFPEHBIO = true;

	private uint FOAMBKAIFOJ;

	private JJHIGFGHGMP DAKNLFBGIAC;

	private readonly List<float> FMNOMGGHMNP = new List<float>(4);

	private Vector3 PHLGAFOCOKK;

	[JDIMOFDFJIA]
	public string aiState;

	private void PNLJMEKMODP()
	{
		skillStatuses.Clear();
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null)
		{
			selectedSkillId = 0u;
			return;
		}
		foreach (KKNLEHECDDI item in GDLEOKDBOJD.GPOLBJDHLIF.MAGMCNKMKJF)
		{
			skillStatuses.Add(new SkillStatus
			{
				SkillId = item.BOEJKPDMCBH,
				ChooseType = item.OHPDLAHCJOC,
				EnergyCost = item.FBBDFIPODGI,
				IsCoolDown = item.IFDBIBKJBHM,
				CooldownRemain = item.HGAEJCKCOMH,
				CooldownTotal = item.LIIHMMNNPPK
			});
		}
		OJFJOLGCEHB();
		AHPKGEAFNGM();
		if (PFGPPBCDEHI)
		{
			if (skillTargetPoint == Vector3.zero)
			{
				skillTargetPoint = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI + GDLEOKDBOJD.COAJIAIFHLN.KJHBGFCCFCE;
			}
			if (skillPointMarker != null)
			{
				skillTargetPoint = skillPointMarker.transform.position;
			}
		}
	}

	private unsafe void OnDestroy()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private bool HFHBKIKDNIF(out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB)
	{
		OPADFCOKLIM = Vector3.zero;
		LLKOLAIIBDB = Quaternion.identity;
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null)
		{
			return false;
		}
		LLKOLAIIBDB = GDLEOKDBOJD.COAJIAIFHLN.GKNDENADGJN;
		KKNLEHECDDI kKNLEHECDDI = GDLEOKDBOJD.GPOLBJDHLIF.KOOOJJNOIMJ(selectedSkillId);
		if (kKNLEHECDDI == null)
		{
			return false;
		}
		switch (kKNLEHECDDI.OHPDLAHCJOC)
		{
		case DPKLNJOEOHC.Self:
			OPADFCOKLIM = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI;
			break;
		case DPKLNJOEOHC.Point:
		{
			OPADFCOKLIM = EAMAOPLGCJE();
			Vector3 vector = OPADFCOKLIM - GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.0001f)
			{
				LLKOLAIIBDB = Quaternion.LookRotation(vector.normalized, Vector3.up);
			}
			break;
		}
		case DPKLNJOEOHC.Enemy:
		{
			if (HEODGCFIIHL.JLJOLABANJN(skillTargetInstanceId, out var DKCCIKDMMLJ, out var _))
			{
				OPADFCOKLIM = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
			}
			else
			{
				OPADFCOKLIM = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI;
			}
			break;
		}
		default:
			OPADFCOKLIM = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI;
			break;
		}
		OPADFCOKLIM += LLKOLAIIBDB * PHLGAFOCOKK;
		return true;
	}

	private void JNILJFIODFE()
	{
		if (GDLEOKDBOJD != null && GDLEOKDBOJD.KAKEPIIOPDL != null)
		{
			GDLEOKDBOJD.BLLNJPPEOKF.ABDJHMBFMBN(DOPNDNCHIAB: true);
			aiState = "开启";
		}
	}

	private void JHCINBFFDBH()
	{
		LKGDDHINHMN();
		if (skillPointMarker == null)
		{
			JNDLMDJLHHB("创建目标点球失败", BDNEIAJJCCF: true);
			return;
		}
		skillPointMarker.transform.position = skillTargetPoint;
		JNDLMDJLHHB($"目标点球已定位到 {skillTargetPoint}", BDNEIAJJCCF: false);
	}

	private void LOGHILNMPGM()
	{
		EHPGPHMGJFN CS_0024_003C_003E8__locals8 = new EHPGPHMGJFN();
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null || selectedSkillId == 0)
		{
			JNDLMDJLHHB(KHMCKKAAMOF.Error.ToString(), BDNEIAJJCCF: true);
			return;
		}
		KKNLEHECDDI kKNLEHECDDI = GDLEOKDBOJD.GPOLBJDHLIF.KOOOJJNOIMJ(selectedSkillId);
		if (kKNLEHECDDI == null)
		{
			JNDLMDJLHHB(KHMCKKAAMOF.Unacquired.ToString(), BDNEIAJJCCF: true);
			return;
		}
		CS_0024_003C_003E8__locals8.result = KHMCKKAAMOF.Error;
		if (kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Self)
		{
			GDLEOKDBOJD.JCOLNIOJDID.LMLJCKHHONP(new PKFHFKAJLGN(Vector3.zero));
			GDLEOKDBOJD.JCOLNIOJDID.LMLJCKHHONP(new DBDPMMOBAGN(kKNLEHECDDI.BOEJKPDMCBH, (KHMCKKAAMOF r) =>
			{
				CS_0024_003C_003E8__locals8.result = r;
			}));
		}
		else if (kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Point)
		{
			GDLEOKDBOJD.JCOLNIOJDID.LMLJCKHHONP(new PKFHFKAJLGN(EAMAOPLGCJE()));
			GDLEOKDBOJD.JCOLNIOJDID.LMLJCKHHONP(new DBDPMMOBAGN(kKNLEHECDDI.BOEJKPDMCBH, (KHMCKKAAMOF r) =>
			{
				CS_0024_003C_003E8__locals8.result = r;
			}));
		}
		else if (kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Enemy || kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Ally)
		{
			if (KDJHBFHBIAD(out var HEJGHNNBMEN))
			{
				GDLEOKDBOJD.JCOLNIOJDID.LMLJCKHHONP(new PKFHFKAJLGN(HEJGHNNBMEN.DECAHODEMEC));
				GDLEOKDBOJD.JCOLNIOJDID.LMLJCKHHONP(new DBDPMMOBAGN(kKNLEHECDDI.BOEJKPDMCBH, (KHMCKKAAMOF r) =>
				{
					CS_0024_003C_003E8__locals8.result = r;
				}));
			}
			else
			{
				CS_0024_003C_003E8__locals8.result = KHMCKKAAMOF.Error;
			}
		}
		else
		{
			CS_0024_003C_003E8__locals8.result = KHMCKKAAMOF.Error;
		}
		JNDLMDJLHHB($"{CS_0024_003C_003E8__locals8.result} (ChooseType={kKNLEHECDDI.OHPDLAHCJOC})", CS_0024_003C_003E8__locals8.result != KHMCKKAAMOF.Success);
		PNLJMEKMODP();
	}

	private bool DFLPBDKMPKB()
	{
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null || selectedSkillId == 0)
		{
			return false;
		}
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(selectedSkillId);
		if (dataById == null || dataById.CAKKDCGAPOG == null || dataById.CAKKDCGAPOG.Count == 0)
		{
			return false;
		}
		JJHIGFGHGMP jJHIGFGHGMP = (JJHIGFGHGMP)dataById.PMKMILMMOMK;
		if (jJHIGFGHGMP == JJHIGFGHGMP.Capsule || jJHIGFGHGMP == JJHIGFGHGMP.Line || jJHIGFGHGMP == JJHIGFGHGMP.Mesh)
		{
			return false;
		}
		bool flag = LKIILBHPPJJ == null || NAMDFPEHBIO || FOAMBKAIFOJ != selectedSkillId || DAKNLFBGIAC != jJHIGFGHGMP;
		int count = dataById.CAKKDCGAPOG.Count;
		if (FMNOMGGHMNP.Count != count)
		{
			flag = true;
		}
		float[] array = new float[count];
		for (int i = 0; i < count; i++)
		{
			float num = (array[i] = (float)dataById.CAKKDCGAPOG[i] / 100f);
			if (!flag && Mathf.Abs(FMNOMGGHMNP.get_Item(i) - num) > Mathf.Epsilon)
			{
				flag = true;
			}
		}
		if (jJHIGFGHGMP == JJHIGFGHGMP.Sector)
		{
			array[2] *= 100f;
		}
		Vector3 vector = dataById.EHDADJBOCCK.DABFGEAIMIC();
		if (!flag && (PHLGAFOCOKK - vector).sqrMagnitude > Mathf.Epsilon)
		{
			flag = true;
		}
		if (!flag)
		{
			return LKIILBHPPJJ != null;
		}
		LAPNMCKOFOK.LOHCPJMDIFG(jJHIGFGHGMP, Vector3.zero, array, ref LKIILBHPPJJ);
		if (LKIILBHPPJJ == null)
		{
			return false;
		}
		FOAMBKAIFOJ = selectedSkillId;
		DAKNLFBGIAC = jJHIGFGHGMP;
		PHLGAFOCOKK = vector;
		FMNOMGGHMNP.Clear();
		FMNOMGGHMNP.AddRange(array);
		NAMDFPEHBIO = false;
		return true;
	}

	private void GJPJFAKLCNK()
	{
		if (GDLEOKDBOJD != null && GDLEOKDBOJD.KAKEPIIOPDL != null)
		{
			GDLEOKDBOJD.BLLNJPPEOKF.ABDJHMBFMBN(DOPNDNCHIAB: false);
			aiState = "关闭";
		}
	}

	private void BOBIMDHEJLN()
	{
		if (skillPointMarker == null)
		{
			JNDLMDJLHHB("目标点球不存在", BDNEIAJJCCF: true);
			return;
		}
		skillTargetPoint = skillPointMarker.transform.position;
		JNDLMDJLHHB($"已读取目标点 {skillTargetPoint}", BDNEIAJJCCF: false);
	}

	private void OnDrawGizmos()
	{
		if (drawSelectedSkillHitRangeGizmos && DFLPBDKMPKB() && HFHBKIKDNIF(out var OPADFCOKLIM, out var LLKOLAIIBDB))
		{
			Color color = Gizmos.color;
			Gizmos.color = Color.red;
			Gizmos.DrawWireMesh(LKIILBHPPJJ, OPADFCOKLIM, LLKOLAIIBDB);
			Gizmos.color = color;
		}
	}

	private void LKGDDHINHMN()
	{
		if (!(skillPointMarker != null))
		{
			GameObject gameObject = GameObject.Find("DebugSkillTargetPoint_Entity");
			if (gameObject == null)
			{
				gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				gameObject.name = "DebugSkillTargetPoint_Entity";
				gameObject.transform.localScale = Vector3.one * 0.4f;
			}
			if (skillTargetPoint == Vector3.zero && GDLEOKDBOJD != null)
			{
				skillTargetPoint = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI + GDLEOKDBOJD.COAJIAIFHLN.KJHBGFCCFCE;
			}
			gameObject.transform.position = skillTargetPoint;
			skillPointMarker = gameObject;
		}
	}

	private GAOIAFMJJNA ILEOPLNKPJC()
	{
		if (GDLEOKDBOJD == null)
		{
			return GAOIAFMJJNA.UnitCharacter;
		}
		if (GDLEOKDBOJD.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter)
		{
			return GAOIAFMJJNA.EnemyEntity;
		}
		return GAOIAFMJJNA.UnitCharacter;
	}

	private void AHPKGEAFNGM()
	{
		ILFFHIMJDKN = false;
		PFGPPBCDEHI = false;
		EMKABMLFBHN = false;
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null)
		{
			return;
		}
		KKNLEHECDDI kKNLEHECDDI = GDLEOKDBOJD.GPOLBJDHLIF.KOOOJJNOIMJ(selectedSkillId);
		if (kKNLEHECDDI != null)
		{
			ILFFHIMJDKN = kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Self;
			PFGPPBCDEHI = kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Point;
			EMKABMLFBHN = kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Enemy || kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Enemies || kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Ally || kKNLEHECDDI.OHPDLAHCJOC == DPKLNJOEOHC.Allies;
			if (PFGPPBCDEHI)
			{
				LKGDDHINHMN();
			}
			NAMDFPEHBIO = FOAMBKAIFOJ != selectedSkillId;
		}
	}

	private Vector3 EAMAOPLGCJE()
	{
		if (skillPointMarker != null)
		{
			skillTargetPoint = skillPointMarker.transform.position;
		}
		return skillTargetPoint;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private bool KDJHBFHBIAD(out NOIBENINIII HEJGHNNBMEN)
	{
		if (!HEODGCFIIHL.JLJOLABANJN(skillTargetInstanceId, out HEJGHNNBMEN, out var PGJKIKKCAPJ))
		{
			JNDLMDJLHHB(PGJKIKKCAPJ, BDNEIAJJCCF: true);
			return false;
		}
		return true;
	}

	private void JNDLMDJLHHB(string DKMPBDOFJNA, bool BDNEIAJJCCF)
	{
		lastSkillResult = DKMPBDOFJNA;
		if (BDNEIAJJCCF)
		{
			Debug.LogError("[DebugDarKovEntitySkillTest] " + DKMPBDOFJNA);
		}
		else
		{
			Debug.Log("[DebugDarKovEntitySkillTest] " + DKMPBDOFJNA);
		}
	}

	private ValueDropdownList<uint> ECHICAGDCOO()
	{
		DPKLNJOEOHC dPKLNJOEOHC = DPKLNJOEOHC.Enemy;
		if (GDLEOKDBOJD != null && GDLEOKDBOJD.GPOLBJDHLIF != null)
		{
			KKNLEHECDDI kKNLEHECDDI = GDLEOKDBOJD.GPOLBJDHLIF.KOOOJJNOIMJ(selectedSkillId);
			if (kKNLEHECDDI != null)
			{
				dPKLNJOEOHC = kKNLEHECDDI.OHPDLAHCJOC;
			}
		}
		switch (dPKLNJOEOHC)
		{
		case DPKLNJOEOHC.Ally:
		case DPKLNJOEOHC.Allies:
			return HEODGCFIIHL.IGKDFJBJCOP(ILEOPLNKPJC());
		case DPKLNJOEOHC.Any:
			return HEODGCFIIHL.IGKDFJBJCOP(LLPKCCFPMFE(), ILEOPLNKPJC());
		default:
			return HEODGCFIIHL.IGKDFJBJCOP(LLPKCCFPMFE());
		}
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void ALFHCOIFIKJ()
	{
		if (!(skillPointMarker == null) && GDLEOKDBOJD != null)
		{
			skillTargetPoint = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI + GDLEOKDBOJD.COAJIAIFHLN.KJHBGFCCFCE;
			skillPointMarker.transform.position = skillTargetPoint;
		}
	}

	private void OBGAGKHNFAN()
	{
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null || selectedSkillId == 0)
		{
			JNDLMDJLHHB(KHMCKKAAMOF.Error.ToString(), BDNEIAJJCCF: true);
			return;
		}
		KKNLEHECDDI kKNLEHECDDI = GDLEOKDBOJD.GPOLBJDHLIF.KOOOJJNOIMJ(selectedSkillId);
		if (kKNLEHECDDI == null)
		{
			JNDLMDJLHHB(KHMCKKAAMOF.Unacquired.ToString(), BDNEIAJJCCF: true);
			return;
		}
		kKNLEHECDDI.GONMDIAFIKN();
		JNDLMDJLHHB($"技能 {selectedSkillId} 状态已重置", BDNEIAJJCCF: false);
		PNLJMEKMODP();
	}

	private ValueDropdownList<uint> HHNNDAGALPB()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null)
		{
			return valueDropdownList;
		}
		foreach (KKNLEHECDDI item in GDLEOKDBOJD.GPOLBJDHLIF.MAGMCNKMKJF)
		{
			valueDropdownList.Add($"{item.BOEJKPDMCBH} ({item.OHPDLAHCJOC})", item.BOEJKPDMCBH);
		}
		return valueDropdownList;
	}

	private void KKADGONCIKG()
	{
		if (!(LKIILBHPPJJ == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(LKIILBHPPJJ);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(LKIILBHPPJJ);
			}
			LKIILBHPPJJ = null;
			FMNOMGGHMNP.Clear();
			NAMDFPEHBIO = true;
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "单位技能测试";
	}

	private unsafe void OnDisable()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OJFJOLGCEHB()
	{
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.GPOLBJDHLIF == null || GDLEOKDBOJD.GPOLBJDHLIF.MAGMCNKMKJF.Count == 0)
		{
			selectedSkillId = 0u;
			return;
		}
		foreach (KKNLEHECDDI item in GDLEOKDBOJD.GPOLBJDHLIF.MAGMCNKMKJF)
		{
			if (item.BOEJKPDMCBH == selectedSkillId)
			{
				return;
			}
		}
		selectedSkillId = GDLEOKDBOJD.GPOLBJDHLIF.MAGMCNKMKJF.get_Item(0).BOEJKPDMCBH;
	}

	private GAOIAFMJJNA LLPKCCFPMFE()
	{
		if (GDLEOKDBOJD == null)
		{
			return GAOIAFMJJNA.EnemyEntity;
		}
		if (GDLEOKDBOJD.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter)
		{
			return GAOIAFMJJNA.UnitCharacter;
		}
		return GAOIAFMJJNA.EnemyEntity;
	}

	private void FLLMONOIHHD()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(targetInstanceId, out GDLEOKDBOJD, out var PGJKIKKCAPJ))
		{
			targetSummary = "未选择";
			JNDLMDJLHHB(PGJKIKKCAPJ, BDNEIAJJCCF: true);
			return;
		}
		targetSummary = HEODGCFIIHL.LCIMILLLHCL(GDLEOKDBOJD);
		if (skillTargetPoint == Vector3.zero)
		{
			skillTargetPoint = GDLEOKDBOJD.COAJIAIFHLN.NNIKPDKALCI + GDLEOKDBOJD.COAJIAIFHLN.KJHBGFCCFCE;
		}
		PNLJMEKMODP();
		AHPKGEAFNGM();
		aiState = ((GDLEOKDBOJD.BLLNJPPEOKF != null && GDLEOKDBOJD.BLLNJPPEOKF.JHPBPHNNDNB) ? "开启" : "关闭");
	}

	private void Update()
	{
		if (GDLEOKDBOJD != null)
		{
			PNLJMEKMODP();
		}
	}
}
