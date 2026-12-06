using System.Text;
using CommonFrameWork;
using GF2.Data;

public class PNCOJONBKAH : PDNDCPKAEHH
{
	public override void HEBIJMIPJCI(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.EOOGFICNNAN == CCPAMCMKACC.Car)
		{
			AOMJAFBMJOE("客户端唯一ID", LHNLBNABPBD.JIKEGFMPGMP);
			AOMJAFBMJOE("服务器UID", LHNLBNABPBD.EJNJEKKMDMC);
			AOMJAFBMJOE("高度值", LHNLBNABPBD.COAJIAIFHLN.FINOKJAEFKI);
			AOMJAFBMJOE("状态", LHNLBNABPBD.EFNIKCHMADF.BFNMHCFDELN);
			AOMJAFBMJOE("采集护送Event状态", LHNLBNABPBD.JJBHJHOIKJJ.JLEPJJLANJG);
			AOMJAFBMJOE("位置", LHNLBNABPBD.COAJIAIFHLN.OPADFCOKLIM);
			AOMJAFBMJOE("地格XZ", $"{LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML.HMAFMFPMMAA}--{LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML.PDJKLHDPGMC}");
			AOMJAFBMJOE("速度", LHNLBNABPBD.JOHAFKBDFPB.IJNKMELAMPO);
			AOMJAFBMJOE("推车Buff信息", LHNLBNABPBD.NPNJFEFMCEN.EDKDACJIINC());
			AOMJAFBMJOE("Model 路径", Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(LHNLBNABPBD.KDNGOJBGBPC.CINJEKNFILK, 0u));
			AOMJAFBMJOE("角色属性", AEBHGKPJOKP(LHNLBNABPBD));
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
			AOMJAFBMJOE("TimeScale", LHNLBNABPBD.MOMHFPHDGEO?.DHJPNEAFOLG);
			AOMJAFBMJOE("WorldTimeScale", DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM);
		}
	}

	public string AEBHGKPJOKP(BDMBBEEBBJP BDCDDLKOJBD)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("推车属性： ");
		stringBuilder.Append("\n");
		stringBuilder.Append("--推车DevelopProperty： ");
		stringBuilder.Append("\n");
		int num = 1000;
		for (int i = 0; i < num; i++)
		{
			if (BDCDDLKOJBD.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().PJLPKNLMIEL(i, out var IMBDBDFDNLH))
			{
				stringBuilder.Append($"({(DevelopProperty)i},{i}):({IMBDBDFDNLH})");
				stringBuilder.Append("\n");
			}
		}
		stringBuilder.Append("--推车DarkzoneProperty： ");
		stringBuilder.Append("\n");
		num = 1122;
		for (int j = 1001; j < num; j++)
		{
			if (BDCDDLKOJBD.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().PJLPKNLMIEL(j, out var IMBDBDFDNLH2))
			{
				stringBuilder.Append($"({(NIHDAEAFJCK)j},{j}):({IMBDBDFDNLH2})");
				stringBuilder.Append("\n");
			}
		}
		return stringBuilder.ToString();
	}
}
