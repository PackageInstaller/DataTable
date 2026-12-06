using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GF.DarKov.ECS;

[CreateAssetMenu(fileName = "DarKovBehaviorMatrix", menuName = "新暗区/行为状态表")]
public class DarKovBehaviorMatrixAsset : ScriptableObject
{
	public const string AssetName = "DarKovBehaviorMatrix";

	private const string TableGroup = "一、行为状态表(一行一个状态)";

	private const string CheckGroup = "二、闭合性自检";

	private const string ConfigDir = "/DarKov/BehaviorConfig";

	public List<DarKovBehaviorStateRow> States = new List<DarKovBehaviorStateRow>();

	[JDIMOFDFJIA]
	[TextArea(4, 24)]
	public string ValidationReport = "未执行";

	[NonSerialized]
	private DarKovBehaviorStateRow[] _byKind;

	[NonSerialized]
	private bool _indexed;

	private static DarKovBehaviorMatrixAsset _runtime;

	public static string AssetPath => "Assets/ConfigPrefab/DarKov/BehaviorConfig/DarKovBehaviorMatrix.asset";

	public static DarKovBehaviorMatrixAsset Runtime
	{
		get
		{
			if (_runtime == null)
			{
				_runtime = PBBDCHLHEGL.EOOJPPCBNLE<DarKovBehaviorMatrixAsset>(AssetPath);
				if (_runtime == null)
				{
					Debug.LogWarning("[行为状态表] 未找到资产,全部规则按未定义处理。请经菜单生成。");
					_runtime = ScriptableObject.CreateInstance<DarKovBehaviorMatrixAsset>();
				}
			}
			return _runtime;
		}
	}

	public bool HJGIJMDGLDE(MLOPDAPGEGH DCNCKLOKFJM)
	{
		return HNEDCOAMAEF(DCNCKLOKFJM)?.UiOverlayInterrupts ?? false;
	}

	public void JEIGMMDBPJN()
	{
		FICPDBCANIO();
		for (int i = 0; i < States.Count; i++)
		{
			DarKovBehaviorStateRow darKovBehaviorStateRow = States.get_Item(i);
			if (darKovBehaviorStateRow != null)
			{
				DILMEGFGPBI dILMEGFGPBI = LBCJEDGGEKE(darKovBehaviorStateRow.State, darKovBehaviorStateRow.Type);
				darKovBehaviorStateRow.NotInterruptibleBy = dILMEGFGPBI & ~darKovBehaviorStateRow.InterruptibleBy;
				darKovBehaviorStateRow.InputBlocked = JBCGDPHNOIO.PNGEMFGMOHB() & ~darKovBehaviorStateRow.InputAllowed;
				darKovBehaviorStateRow.ParallelWith = JBCGDPHNOIO.JLIFAFAFPEJ() & ~dILMEGFGPBI & ~JBCGDPHNOIO.BHEOKIBOMJF(darKovBehaviorStateRow.State);
			}
		}
	}

	public bool LLNPPKKPLFI(MLOPDAPGEGH DCNCKLOKFJM)
	{
		DarKovBehaviorStateRow darKovBehaviorStateRow = HNEDCOAMAEF(DCNCKLOKFJM);
		if (darKovBehaviorStateRow != null)
		{
			return JBCGDPHNOIO.AOPLGLFGGIA(darKovBehaviorStateRow.InterruptibleBy, DCNCKLOKFJM);
		}
		return false;
	}

	public bool EDIHDDEOMGA(MLOPDAPGEGH DOEKJNCOPMC, MLOPDAPGEGH IDKBMJHFLLJ)
	{
		DarKovBehaviorStateRow darKovBehaviorStateRow = HNEDCOAMAEF(DOEKJNCOPMC);
		if (darKovBehaviorStateRow == null)
		{
			return false;
		}
		return JBCGDPHNOIO.AOPLGLFGGIA(darKovBehaviorStateRow.InterruptibleBy, IDKBMJHFLLJ);
	}

	private void OnEnable()
	{
		_indexed = false;
	}

	private static bool GIDNDDMMGDP(CGNOBJICPKD ACCGGGPIHAM, CGNOBJICPKD FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == CGNOBJICPKD.None || FMDHHEJLPML == CGNOBJICPKD.None)
		{
			return false;
		}
		if (ACCGGGPIHAM == CGNOBJICPKD.Full || FMDHHEJLPML == CGNOBJICPKD.Full)
		{
			return true;
		}
		return ACCGGGPIHAM == FMDHHEJLPML;
	}

	public bool DPDOMOFBFAB()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		string text = JBCGDPHNOIO.KDNDELJGKKC();
		if (text != null)
		{
			stringBuilder.Append(text);
			num++;
		}
		bool[] array = new bool[22];
		for (int i = 0; i < States.Count; i++)
		{
			DarKovBehaviorStateRow darKovBehaviorStateRow = States.get_Item(i);
			if (darKovBehaviorStateRow == null)
			{
				stringBuilder.AppendLine("[错] 第 " + i + " 行为空");
				num++;
				continue;
			}
			darKovBehaviorStateRow.PLKPCJDJGLJ();
			if (!KKLCDLIJPOO.AFFJPPPMDLD(darKovBehaviorStateRow.State))
			{
				stringBuilder.AppendLine("[错] 第 " + i + " 行状态非法");
				num++;
				continue;
			}
			if (array[(uint)darKovBehaviorStateRow.State])
			{
				stringBuilder.AppendLine("[错] 状态重复:" + KKLCDLIJPOO.HEAKDELLBPK(darKovBehaviorStateRow.State));
				num++;
			}
			array[(uint)darKovBehaviorStateRow.State] = true;
			num += IPMCBNLPLJD(darKovBehaviorStateRow, stringBuilder);
		}
		for (int j = 1; j < 22; j++)
		{
			if (!array[j])
			{
				stringBuilder.AppendLine("[错] 缺少状态行:" + KKLCDLIJPOO.HEAKDELLBPK((MLOPDAPGEGH)j));
				num++;
			}
		}
		if (num == 0)
		{
			stringBuilder.Insert(0, "自检通过,全部 " + States.Count + " 行完整无矛盾。\n");
		}
		else
		{
			stringBuilder.Insert(0, "自检未通过,共 " + num + " 处问题。资产在修完之前不可用于接入。\n");
		}
		ValidationReport = stringBuilder.ToString();
		KLHCJCNOCMH();
		return num == 0;
	}

	public DarKovBehaviorStateRow HNEDCOAMAEF(MLOPDAPGEGH DCNCKLOKFJM)
	{
		if (!KKLCDLIJPOO.AFFJPPPMDLD(DCNCKLOKFJM))
		{
			return null;
		}
		FICPDBCANIO();
		return _byKind[(uint)DCNCKLOKFJM];
	}

	public bool PEOKGLBPDJM(MLOPDAPGEGH DCNCKLOKFJM)
	{
		return HNEDCOAMAEF(DCNCKLOKFJM)?.PhaseGated ?? false;
	}

	public bool AIOCONJCHIP(MLOPDAPGEGH DCNCKLOKFJM)
	{
		return HNEDCOAMAEF(DCNCKLOKFJM)?.CancelByX ?? false;
	}

	public DILMEGFGPBI LBCJEDGGEKE(MLOPDAPGEGH OCFPBMHKNFO, CGNOBJICPKD HGBNDGBMNOI)
	{
		uint num = 0u;
		for (int i = 1; i < 22; i++)
		{
			MLOPDAPGEGH mLOPDAPGEGH = (MLOPDAPGEGH)i;
			if (mLOPDAPGEGH != OCFPBMHKNFO)
			{
				CGNOBJICPKD fMDHHEJLPML = HNEDCOAMAEF(mLOPDAPGEGH)?.Type ?? CGNOBJICPKD.None;
				if (GIDNDDMMGDP(HGBNDGBMNOI, fMDHHEJLPML))
				{
					num |= (uint)(1 << i);
				}
			}
		}
		return (DILMEGFGPBI)num;
	}

	public bool HKLFMHMOHPG(MLOPDAPGEGH DCNCKLOKFJM)
	{
		return HNEDCOAMAEF(DCNCKLOKFJM)?.CanSwapLeader ?? false;
	}

	public bool CJNMNOBOAEM(MLOPDAPGEGH DCNCKLOKFJM)
	{
		return HNEDCOAMAEF(DCNCKLOKFJM)?.SwapInterrupts ?? false;
	}

	public void KLHCJCNOCMH()
	{
		_indexed = false;
	}

	private int IPMCBNLPLJD(DarKovBehaviorStateRow MBGNAOPMGKG, StringBuilder CKJGAJBGLDN)
	{
		int num = 0;
		string text = KKLCDLIJPOO.HEAKDELLBPK(MBGNAOPMGKG.State);
		DILMEGFGPBI dILMEGFGPBI = LBCJEDGGEKE(MBGNAOPMGKG.State, MBGNAOPMGKG.Type) & ~MBGNAOPMGKG.InterruptibleBy;
		if (MBGNAOPMGKG.NotInterruptibleBy != dILMEGFGPBI)
		{
			CKJGAJBGLDN.AppendLine("[错] " + text + " 不可被打断列与派生值不符,应为:" + JBCGDPHNOIO.LOBBEKICANH(dILMEGFGPBI) + ",请重新生成");
			num++;
		}
		GHEOJHMLIIN gHEOJHMLIIN = JBCGDPHNOIO.PNGEMFGMOHB() & ~MBGNAOPMGKG.InputAllowed;
		if (MBGNAOPMGKG.InputBlocked != gHEOJHMLIIN)
		{
			CKJGAJBGLDN.AppendLine("[错] " + text + " 输入不生效列与派生值不符,应为:" + JBCGDPHNOIO.LOBBEKICANH(gHEOJHMLIIN) + ",请重新生成");
			num++;
		}
		return num;
	}

	public bool FENLMHJFDPP(MLOPDAPGEGH DOEKJNCOPMC, NHMIALIMBEH NJLELAOLJLP)
	{
		DarKovBehaviorStateRow darKovBehaviorStateRow = HNEDCOAMAEF(DOEKJNCOPMC);
		if (darKovBehaviorStateRow == null)
		{
			return false;
		}
		return JBCGDPHNOIO.AOPLGLFGGIA(darKovBehaviorStateRow.InputAllowed, NJLELAOLJLP);
	}

	private void FICPDBCANIO()
	{
		if (_indexed && _byKind != null)
		{
			return;
		}
		_byKind = new DarKovBehaviorStateRow[22];
		for (int i = 0; i < States.Count; i++)
		{
			DarKovBehaviorStateRow darKovBehaviorStateRow = States.get_Item(i);
			if (darKovBehaviorStateRow != null && KKLCDLIJPOO.AFFJPPPMDLD(darKovBehaviorStateRow.State))
			{
				_byKind[(uint)darKovBehaviorStateRow.State] = darKovBehaviorStateRow;
			}
		}
		_indexed = true;
	}

	private void GNLOAAOOBNM()
	{
		_indexed = false;
	}

	public bool EDANDEHOMEB(MLOPDAPGEGH DCNCKLOKFJM)
	{
		return HNEDCOAMAEF(DCNCKLOKFJM)?.ResumeAfterInterrupt ?? false;
	}
}
