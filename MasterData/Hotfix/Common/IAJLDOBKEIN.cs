using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using GF2.Data;

[AKKEFECJKHH]
internal class IAJLDOBKEIN : NBHGBMOLMBH
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EHIHFOFJMHP
	{
		public StringBuilder sb;
	}

	public IReadOnlyList<uint> ONBGLBNCEJB;

	public ulong FLNHPJFCEBN;

	public IReadOnlyList<uint> LGCKKDKNONF;

	public ulong PLJNFEKEBJB;

	public IReadOnlyList<int> BDDKCBFIKKE;

	public ulong AGJPCPGEDCH;

	public bool HKMIEGMJEGK;

	public IReadOnlyList<DevelopProperty> BBDMFAENIEC;

	public IReadOnlyList<int> ICDHDHJIAHH;

	public IReadOnlyList<(int Element, uint BuffId)> NHFFAAIHPBF;

	public IReadOnlyList<uint> CPLBMKEJCPO;

	public uint LFGFKFCCPAH;

	[AKKEFECJKHH]
	public string EOMFOOFHMMM;

	protected override void FJMPDHPGCLH()
	{
		ONBGLBNCEJB = null;
		FLNHPJFCEBN = 0uL;
		LGCKKDKNONF = null;
		PLJNFEKEBJB = 0uL;
		BDDKCBFIKKE = null;
		AGJPCPGEDCH = 0uL;
		HKMIEGMJEGK = false;
		BBDMFAENIEC = null;
		ICDHDHJIAHH = null;
		NHFFAAIHPBF = null;
		CPLBMKEJCPO = null;
		EOMFOOFHMMM = null;
		LFGFKFCCPAH = 0u;
	}

	[CompilerGenerated]
	internal static string DMDLPFABECF<T>(IReadOnlyList<T> FDPMJCFODHK, ref EHIHFOFJMHP P_1)
	{
		if (FDPMJCFODHK == null || FDPMJCFODHK.Count == 0)
		{
			return string.Empty;
		}
		P_1.sb.Clear();
		for (int i = 0; i < FDPMJCFODHK.Count; i++)
		{
			T val = FDPMJCFODHK.get_Item(i);
			P_1.sb.Append(val.ToString());
			P_1.sb.Append(" ");
		}
		return P_1.sb.ToString();
	}

	protected override PJMGLJMCBAL AAEKKHJGJPG()
	{
		return PJMGLJMCBAL.Aboard;
	}

	public override FBPDJGFLKBI MBNPAHAIFPF(CNNMCGMNMIJ ENGPOIBNOCB)
	{
		AHFAGMODHLI aHFAGMODHLI = ENGPOIBNOCB.KDNFMLGBEHE<AHFAGMODHLI>();
		aHFAGMODHLI.CICJDJBMJCH(this);
		aHFAGMODHLI.OLGAMPAGFCE = HDNOFLPMLOE;
		aHFAGMODHLI.AEBGIGLHENM = CJFMKBOELMI;
		aHFAGMODHLI.FLMIFEAJLLI = LFGFKFCCPAH;
		return aHFAGMODHLI;
	}

	public override string ToString()
	{
		return base.ToString() + " 上车单位:" + CJFMKBOELMI;
	}

	public override string JBGCBJKFMMD(JHIPCCLDIPC JGKAHBPHPFO)
	{
		EHIHFOFJMHP eHIHFOFJMHP = default;
		eHIHFOFJMHP.sb = JGKAHBPHPFO.CPMBOCBABCN.NOADEBEKHEE;
		string.Join(" ", ONBGLBNCEJB);
		return $"\n驱散BuffId:{DMDLPFABECF(ONBGLBNCEJB, ref eHIHFOFJMHP)}\n驱散BuffType:{FLNHPJFCEBN}\n禁用SkillId:{DMDLPFABECF(LGCKKDKNONF, ref eHIHFOFJMHP)}\n禁用技能Tag:{PLJNFEKEBJB}\n免疫屏蔽BuffId:{DMDLPFABECF(BDDKCBFIKKE, ref eHIHFOFJMHP)}\n免疫屏蔽BuffType:{AGJPCPGEDCH}\n继承当前属性:{HKMIEGMJEGK}\n继承属性清单:{DMDLPFABECF(BBDMFAENIEC, ref eHIHFOFJMHP)}\n继承千分比:{DMDLPFABECF(ICDHDHJIAHH, ref eHIHFOFJMHP)}\n元素Buff映射:{DMDLPFABECF(NHFFAAIHPBF, ref eHIHFOFJMHP)}\n特殊人型ID:{DMDLPFABECF(CPLBMKEJCPO, ref eHIHFOFJMHP)}\n\n真正驱散的Buff列表:{EOMFOOFHMMM}\n";
	}
}
