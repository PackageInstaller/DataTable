using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GF.DarKov;

[CreateAssetMenu(fileName = "DarKovKnockBackConfig", menuName = "新暗区/生成击飞配置模板")]
public class DarKovKnockBackConfig : ScriptableObject
{
	public const string ConstTagName = "HitFly";

	private const string ParamGroup = "击飞参数(调试编辑区)";

	private const string LibGroup = "条目库(按 tag 取)";

	private const string TestGroup = "触发测试(play 模式)";

	private const string PreviewGroup = "预览(按参数实时估算)";

	private static DarKovKnockBackConfig _runtime;

	[Range(0f, 30f)]
	public float KnockDistance = 6f;

	[Range(0.5f, 30f)]
	public float Radius = 6f;

	[Range(0f, 20f)]
	public float ApexHeight = 2f;

	[Range(1f, 6f)]
	public float FallGravityScale = 2f;

	[Range(1f, 5f)]
	public float ReentryApexScale = 1.5f;

	public List<KnockBackEntry> Entries = new List<KnockBackEntry>();

	public int EditingTag;

	public bool DebugOverride;

	public uint TargetInstanceId;

	[Range(0f, 1f)]
	public float TestWeightRate = 1f;

	public Vector2 TestOffsetXZ = new Vector2(2f, 0f);

	[JDIMOFDFJIA]
	public string LastStatus = "未执行";

	public static DarKovKnockBackConfig Runtime
	{
		get
		{
			if (_runtime == null)
			{
				_runtime = PBBDCHLHEGL.EOOJPPCBNLE<DarKovKnockBackConfig>(FFHMEDHDOCG.GEEAPPAJGEB("DarKovKnockBackConfig"));
				if (_runtime == null)
				{
					Debug.LogWarning("[击飞配置] 未找到 DarKovKnockBackConfig 资产,使用默认值。请经菜单创建并放到 Config/Darkov/Combat/。");
					_runtime = ScriptableObject.CreateInstance<DarKovKnockBackConfig>();
				}
			}
			return _runtime;
		}
	}

	private string CurrentTag => CMPPPBFJCOJ(EditingTag);

	private float PreviewGravity
	{
		get
		{
			if (!Application.isPlaying)
			{
				return 9.8f;
			}
			return NOPECNBKLGJ.IMEHFOJFKKB.IKPKONPILKN;
		}
	}

	private Vector3 PreviewV0Live => BPAJMFIAKAN.LPIDMICMOHP(TestOffsetXZ, KnockDistance, Radius, TestWeightRate, ApexHeight, PreviewGravity, FallGravityScale);

	private Vector3 PreviewV0 => PreviewV0Live;

	private float PreviewHorizontalSpeed
	{
		get
		{
			Vector3 previewV0Live = PreviewV0Live;
			return new Vector2(previewV0Live.x, previewV0Live.z).magnitude;
		}
	}

	private float PreviewVerticalSpeed => PreviewV0Live.y;

	private float PreviewAirtime
	{
		get
		{
			float y = PreviewV0Live.y;
			if (!(y > 0f))
			{
				return 0f;
			}
			return y / PreviewGravity + y / (PreviewGravity * Mathf.Sqrt(Mathf.Max(1f, FallGravityScale)));
		}
	}

	private float PreviewDistance => PreviewHorizontalSpeed * PreviewAirtime;

	private float PreviewPeakHeight
	{
		get
		{
			float y = PreviewV0Live.y;
			if (!(y > 0f))
			{
				return 0f;
			}
			return y * y / (2f * PreviewGravity);
		}
	}

	[CompilerGenerated]
	private bool ELGHBKCBJMF(KnockBackEntry MDLJCPCEJCM)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*// checked((uint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		return HEODGCFIIHL.IGKDFJBJCOP(GAOIAFMJJNA.EnemyEntity, GAOIAFMJJNA.UnitCharacter);
	}

	private void JGFOODAMDJF()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ, out var PGJKIKKCAPJ))
		{
			LastStatus = "失败:" + PGJKIKKCAPJ;
			Debug.LogError("[击飞调试] " + PGJKIKKCAPJ);
			return;
		}
		CNKLDCAFJMN fEEFMPNHIOM = CNKLDCAFJMN.CPHAJOBJLKL(TestOffsetXZ);
		DKCCIKDMMLJ.EDOGJFBNOGG.AAOCAHJEGFH(fEEFMPNHIOM);
		LastStatus = $"成功:Inst={TargetInstanceId} D={KnockDistance} radius={Radius} apexH={ApexHeight} fallScale={FallGravityScale} offset={TestOffsetXZ}";
		Debug.Log("<color=orange>[击飞调试] " + LastStatus + "</color>");
	}

	private void DFPJPABCEDL()
	{
		KnockBackEntry knockBackEntry = Entries.Find((KnockBackEntry MDLJCPCEJCM) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*// checked((uint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		});
		if (knockBackEntry == null)
		{
			Debug.LogWarning("[击飞配置] 未找到条目 tag=" + CurrentTag);
			return;
		}
		KnockDistance = knockBackEntry.KnockDistance;
		Radius = knockBackEntry.Radius;
		ApexHeight = knockBackEntry.ApexHeight;
		FallGravityScale = knockBackEntry.FallGravityScale;
	}

	[CompilerGenerated]
	private bool FHOBCLACNNH(KnockBackEntry MDLJCPCEJCM)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*// checked((uint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private void NPAANGPGIGJ()
	{
		if (string.IsNullOrEmpty(CurrentTag))
		{
			Debug.LogError("[击飞配置] 当前编辑标签为空,无法保存。");
			return;
		}
		KnockBackEntry knockBackEntry = Entries.Find((KnockBackEntry MDLJCPCEJCM) =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*// checked((uint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		});
		if (knockBackEntry == null)
		{
			knockBackEntry = new KnockBackEntry
			{
				Tag = CurrentTag
			};
			Entries.Add(knockBackEntry);
		}
		knockBackEntry.KnockDistance = KnockDistance;
		knockBackEntry.Radius = Radius;
		knockBackEntry.ApexHeight = ApexHeight;
		knockBackEntry.FallGravityScale = FallGravityScale;
		Debug.Log($"<color=lime>[击飞配置] 已保存条目 tag={CurrentTag}(D={KnockDistance} r={Radius} H={ApexHeight} fall={FallGravityScale})</color>");
	}

	public KnockBackEntry DAJJEPPNPBD(string LCHEENAAGGA)
	{
		if (string.IsNullOrEmpty(LCHEENAAGGA))
		{
			return null;
		}
		for (int i = 0; i < Entries.Count; i++)
		{
			if (Entries.get_Item(i).Tag == LCHEENAAGGA)
			{
				return Entries.get_Item(i);
			}
		}
		return null;
	}

	private string CMPPPBFJCOJ(int DLLNHEHNJLO)
	{
		return "HitFly" + DLLNHEHNJLO;
	}
}
