using System.Text;
using CommonFrameWork;
using GF2.Data;

public class BJDIDJAJNAB : PDNDCPKAEHH
{
	public string OCFOGIPNDJP(BDMBBEEBBJP FOKCCMBPPMC)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\n");
		stringBuilder.Append("--玩家正在交互对象：" + (FOKCCMBPPMC.KGEIICEKNJL.FEIMHDHNKPF?.GNMPPAOPFLM() ?? "Null") + " ");
		stringBuilder.Append("\n");
		stringBuilder.Append("--玩家所有可交互对象：" + FOKCCMBPPMC.HJGANMAADKH.GNMPPAOPFLM() + " ");
		stringBuilder.Append("\n");
		return stringBuilder.ToString();
	}

	public string AEBHGKPJOKP(BDMBBEEBBJP FOKCCMBPPMC)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("玩家属性： ");
		stringBuilder.Append("\n");
		stringBuilder.Append("--玩家DevelopProperty： ");
		stringBuilder.Append("\n");
		int num = 1000;
		for (int i = 0; i < num; i++)
		{
			if (FOKCCMBPPMC.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().PJLPKNLMIEL(i, out var IMBDBDFDNLH))
			{
				stringBuilder.Append($"({(DevelopProperty)i},{i}):({IMBDBDFDNLH})");
				stringBuilder.Append("\n");
			}
		}
		stringBuilder.Append("--玩家DarkzoneProperty： ");
		stringBuilder.Append("\n");
		num = 1122;
		for (int j = 1001; j < num; j++)
		{
			if (FOKCCMBPPMC.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().PJLPKNLMIEL(j, out var IMBDBDFDNLH2))
			{
				stringBuilder.Append($"({(NIHDAEAFJCK)j},{j}):({IMBDBDFDNLH2})");
				stringBuilder.Append("\n");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("\n");
		stringBuilder.Append("\n");
		stringBuilder.Append("人形属性： ");
		stringBuilder.Append("\n");
		foreach (uint item in FPBFKNMHPJF.HJDOGMMOIGF.ELOEFPBIGNP)
		{
			stringBuilder.Append($"----人形({item})DevelopProperty： ");
			stringBuilder.Append("\n");
			uint num2 = 1000u;
			JFDMGCFOLLO jFDMGCFOLLO = FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ;
			for (uint num3 = 0u; num3 < num2; num3++)
			{
				if (jFDMGCFOLLO.MIEOIOPMJOM.TryGetValue(num3, out var value))
				{
					stringBuilder.Append($"({(DevelopProperty)num3},{num3}):({value})");
					stringBuilder.Append("\n");
				}
			}
			stringBuilder.Append($"----人形({item})DarkzoneProperty： ");
			stringBuilder.Append("\n");
			num2 = 1122u;
			for (uint num4 = 1001u; num4 < num2; num4++)
			{
				if (jFDMGCFOLLO.MIEOIOPMJOM.TryGetValue(num4, out var value2))
				{
					stringBuilder.Append($"({(NIHDAEAFJCK)num4},{num4}):({value2})");
					stringBuilder.Append("\n");
				}
			}
			stringBuilder.Append("\n");
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	public override void HEBIJMIPJCI(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.BINOPALHLCI)
		{
			AOMJAFBMJOE("用户ID", Singleton<AccountNetCmdHandler>.Instance.GetUID());
			AOMJAFBMJOE("服务器UID", LHNLBNABPBD.EJNJEKKMDMC);
			AOMJAFBMJOE("关卡ID", DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.IPJBPONNCHK());
			AOMJAFBMJOE("高度值", LHNLBNABPBD.COAJIAIFHLN.FINOKJAEFKI);
			AOMJAFBMJOE("状态", LHNLBNABPBD.EFNIKCHMADF.BFNMHCFDELN.DNKINNAGKKE);
			AOMJAFBMJOE("Attribute状态", FPBFKNMHPJF.HJDOGMMOIGF.JDFDIFOJBFH);
			AOMJAFBMJOE("Fun Tag", FPBFKNMHPJF.HJDOGMMOIGF.LNCIBKPCABF);
			AOMJAFBMJOE("位置", LHNLBNABPBD.COAJIAIFHLN.OPADFCOKLIM);
			AOMJAFBMJOE("地格XZ", $"{LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML.HMAFMFPMMAA}--{LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML.PDJKLHDPGMC}");
			AOMJAFBMJOE("速度", FPBFKNMHPJF.HJDOGMMOIGF.IKMHLEIEDLF);
			AOMJAFBMJOE("当前人形最佳攻击范围", $"({FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.MODAICHDFLL.x}, {FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.MODAICHDFLL.y})");
			AOMJAFBMJOE("玩家Buff信息", LHNLBNABPBD.NPNJFEFMCEN.EDKDACJIINC());
			AOMJAFBMJOE("Model 路径", Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(LHNLBNABPBD.KDNGOJBGBPC.CINJEKNFILK, 0u));
			AOMJAFBMJOE("速度缩放", LHNLBNABPBD.MNBPAODDDJG.INNDIKKINDJ);
			AOMJAFBMJOE("动画控制器 是否存在", LHNLBNABPBD.DIMLPEDMIBI.KEKHHLLMHOM != null);
			OMBGDGCFJPF oMBGDGCFJPF = LHNLBNABPBD.DIMLPEDMIBI.KEKHHLLMHOM;
			int num;
			if (oMBGDGCFJPF == null)
			{
				num = 0;
			}
			else
			{
				_ = oMBGDGCFJPF.KKPDJFFLNOA;
				num = 1;
			}
			AOMJAFBMJOE("动画控制器 是否初始化", (byte)num != 0);
			AOMJAFBMJOE("交互信息", OCFOGIPNDJP(LHNLBNABPBD));
			AOMJAFBMJOE("TimeScale", LHNLBNABPBD.MOMHFPHDGEO?.DHJPNEAFOLG);
			AOMJAFBMJOE("WorldTimeScale", DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM);
			if (LHNLBNABPBD.LJLGPNJMHOH != null)
			{
				AOMJAFBMJOE("客户端当前状态机", LHNLBNABPBD.LJLGPNJMHOH.GLEGEKDHFAO);
				AOMJAFBMJOE("是否接收操作", BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.CMHFCBLMKEL());
			}
			AOMJAFBMJOE("背包物品信息", FPBFKNMHPJF.HJDOGMMOIGF.EDOBMDCJEDJ.CMHFCBLMKEL());
			AOMJAFBMJOE("角色属性", AEBHGKPJOKP(LHNLBNABPBD));
		}
	}
}
