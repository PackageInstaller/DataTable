using System.Runtime.CompilerServices;
using CommonFrameWork;

public class MIBBCAJGEHA : ECBEDNOMCAB
{
	[CompilerGenerated]
	private sealed class MKIABOCOCPM
	{
		public global::HNKLHDJFJJL<JPEAOPCAEDK> fsm;

		public MKIABOCOCPM()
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

		internal void BNLEHKCAMLL(int ret)
		{
			if (ret == -1000001)
			{
				fsm.OBOONDNMPED<NLEGHAAOCMC>();
			}
			else
			{
				JPEAOPCAEDK.MLMGJKIELBH("发送结算协议CS_RichManSettleGame失败!");
			}
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<JPEAOPCAEDK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		MKIABOCOCPM CS_0024_003C_003E8__locals3 = new MKIABOCOCPM();
		CS_0024_003C_003E8__locals3.fsm = FFFGAJGEOLP;
		base.GDFIIIIBNKO(CS_0024_003C_003E8__locals3.fsm, LCHDHKPOFMB);
		Singleton<JPEAOPCAEDK>.Instance.OFKAKPDFFAI();
		Singleton<HNODGCDADKL>.Instance.GDPPBAEEPGB((int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals3.fsm.OBOONDNMPED<NLEGHAAOCMC>();
			}
			else
			{
				JPEAOPCAEDK.MLMGJKIELBH("发送结算协议CS_RichManSettleGame失败!");
			}
		});
	}
}
