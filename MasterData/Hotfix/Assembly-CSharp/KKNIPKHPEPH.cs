using System.Text;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;

public class KKNIPKHPEPH : PDNDCPKAEHH
{
	public string AEBHGKPJOKP(BDMBBEEBBJP IGHOKCLHMJE)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("怪物属性： ");
		stringBuilder.Append("\n");
		stringBuilder.Append("--怪物DevelopProperty： ");
		stringBuilder.Append("\n");
		int num = 1000;
		for (int i = 0; i < num; i++)
		{
			if (IGHOKCLHMJE.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().PJLPKNLMIEL(i, out var IMBDBDFDNLH))
			{
				stringBuilder.Append($"({(DevelopProperty)i},{i}):({IMBDBDFDNLH})");
				stringBuilder.Append("\n");
			}
		}
		stringBuilder.Append("--怪物DarkzoneProperty： ");
		stringBuilder.Append("\n");
		num = 1122;
		for (int j = 1001; j < num; j++)
		{
			if (IGHOKCLHMJE.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().PJLPKNLMIEL(j, out var IMBDBDFDNLH2))
			{
				stringBuilder.Append($"({(NIHDAEAFJCK)j},{j}):({IMBDBDFDNLH2})");
				stringBuilder.Append("\n");
			}
		}
		return stringBuilder.ToString();
	}

	public override void HEBIJMIPJCI(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD.EOOGFICNNAN != CCPAMCMKACC.Monster)
		{
			return;
		}
		AOMJAFBMJOE("用户ID", Singleton<AccountNetCmdHandler>.Instance.GetUID());
		AOMJAFBMJOE("关卡ID", DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.IPJBPONNCHK());
		AOMJAFBMJOE("服务器UID", LHNLBNABPBD.EJNJEKKMDMC);
		AOMJAFBMJOE("服务器TID", LHNLBNABPBD.DHBLNIGEOCI.MFAJEDINMLO);
		AOMJAFBMJOE("速度", LHNLBNABPBD.JOHAFKBDFPB.IJNKMELAMPO);
		AOMJAFBMJOE("状态", LHNLBNABPBD.EFNIKCHMADF.BFNMHCFDELN);
		AOMJAFBMJOE("地格XZ", $"{LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML.HMAFMFPMMAA}--{LHNLBNABPBD.COAJIAIFHLN.FHLDLJFHCML.PDJKLHDPGMC}");
		AOMJAFBMJOE("怪物配置", LHNLBNABPBD.BEFNDFPBKPC.EHOCJDMHENJ.ToString());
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
		AOMJAFBMJOE("怪物动画速度缩放", LHNLBNABPBD.JOHAFKBDFPB.OACGCJKMEEC);
		AOMJAFBMJOE("TimeScale", LHNLBNABPBD.MOMHFPHDGEO.DHJPNEAFOLG);
		AOMJAFBMJOE("WorldTimeScale", DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM);
		if (LHNLBNABPBD.LJLGPNJMHOH != null)
		{
			AOMJAFBMJOE("状态机 类型", LHNLBNABPBD.LJLGPNJMHOH.GLEGEKDHFAO);
		}
		if (LHNLBNABPBD.DIMLPEDMIBI.KEKHHLLMHOM != null)
		{
			Animator iOLNINABNNA = LHNLBNABPBD.DIMLPEDMIBI.KEKHHLLMHOM.IOLNINABNNA;
			if (null != iOLNINABNNA)
			{
				AOMJAFBMJOE("怪物AnimatorSpeed", iOLNINABNNA.speed);
				AnimatorControllerParameter[] parameters = iOLNINABNNA.parameters;
				foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
				{
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Int || animatorControllerParameter.type == AnimatorControllerParameterType.Float || animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
					{
						switch (animatorControllerParameter.type)
						{
						case AnimatorControllerParameterType.Bool:
							AOMJAFBMJOE("AnimatorParam_" + animatorControllerParameter.name, iOLNINABNNA.GetBool(animatorControllerParameter.name));
							break;
						case AnimatorControllerParameterType.Float:
							AOMJAFBMJOE("AnimatorParam_" + animatorControllerParameter.name, iOLNINABNNA.GetFloat(animatorControllerParameter.name));
							break;
						case AnimatorControllerParameterType.Int:
							AOMJAFBMJOE("AnimatorParam_" + animatorControllerParameter.name, iOLNINABNNA.GetInteger(animatorControllerParameter.name));
							break;
						}
					}
				}
			}
		}
		AOMJAFBMJOE("怪物Buff信息", LHNLBNABPBD.NPNJFEFMCEN.EDKDACJIINC());
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(LHNLBNABPBD.BEFNDFPBKPC.EHOCJDMHENJ.FPGEFLMBLHH, ignoreEmpty: true);
		if (dataById != null)
		{
			AOMJAFBMJOE("EnemyData", dataById.ToString());
		}
		OKHIBILIFGG dataById2 = LKPKEOCIFAI.HGEAOCHMBPM.GetDataById(LHNLBNABPBD.BEFNDFPBKPC.EHOCJDMHENJ.PMIAPCHHLIP, ignoreEmpty: true);
		if (dataById2 != null)
		{
			AOMJAFBMJOE("AiParameterData", dataById2.ToString());
		}
		AEBHGKPJOKP(LHNLBNABPBD);
		AOMJAFBMJOE("Model 路径", Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(LHNLBNABPBD.KDNGOJBGBPC.CINJEKNFILK, 0u));
		OBJMHCODOMD dataById3 = LKPKEOCIFAI.AIHMEHAGDJG.GetDataById(LHNLBNABPBD.DHBLNIGEOCI.CAPFJNDIMAF, ignoreEmpty: true);
		if (dataById3 != null)
		{
			AOMJAFBMJOE("怪物Depot配置", dataById3.ToString());
		}
	}
}
