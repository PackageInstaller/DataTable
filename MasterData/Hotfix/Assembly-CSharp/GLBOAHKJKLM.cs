using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class GLBOAHKJKLM : IPIFBFAEOOO
{
	[CompilerGenerated]
	private sealed class OLPILDPJEOG
	{
		public JMKLFMHKNJN receiver;

		internal void CAALKEELCLD()
		{
			(receiver as GBKHJPLILON).POADHODGPFC(ALOICNOIAHL.Result_Repel, JADBCDLKNMM: false);
		}

		public OLPILDPJEOG()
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

	private string LIBECINIJIF;

	private float KKIFKHEDLCK;

	public override void DBLNKDNPLBF(NIGLDFLIHPB JOFKDJEAKKC)
	{
		LIBECINIJIF = JOFKDJEAKKC.CIEHMLIOPDK;
	}

	public override void PEGOFJHGEBN(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN GEEIOAEFEIG)
	{
		OLPILDPJEOG CS_0024_003C_003E8__locals10 = new OLPILDPJEOG();
		CS_0024_003C_003E8__locals10.receiver = GEEIOAEFEIG;
		base.PEGOFJHGEBN(EBMBKEMFICN, CS_0024_003C_003E8__locals10.receiver);
		KKIFKHEDLCK = HLOFELBABKB.LFJCBBNFKIB(LIBECINIJIF, BFGKEMILACB, CS_0024_003C_003E8__locals10.receiver);
		float num = CS_0024_003C_003E8__locals10.receiver.OPODKNHGLMD(LKLMENKHLFH.Repel_Resist);
		KKIFKHEDLCK -= num;
		if (!(KKIFKHEDLCK > 0f))
		{
			return;
		}
		Vector3 position = CS_0024_003C_003E8__locals10.receiver.NPOBPNMFFBB.position;
		Vector3 position2 = EBMBKEMFICN.NPOBPNMFFBB.position;
		Vector2 normalized = (position.NBCILBLDADC() - position2.NBCILBLDADC()).normalized;
		Vector3 vector = new Vector3(position.x + normalized.x * KKIFKHEDLCK, position.y + normalized.y * KKIFKHEDLCK, 0f);
		if (CS_0024_003C_003E8__locals10.receiver is GBKHJPLILON)
		{
			(CS_0024_003C_003E8__locals10.receiver as GBKHJPLILON).POADHODGPFC(ALOICNOIAHL.Result_Repel, JADBCDLKNMM: true);
			CS_0024_003C_003E8__locals10.receiver.NPOBPNMFFBB.DOMove(vector, 0.2f).OnComplete(() =>
			{
				(CS_0024_003C_003E8__locals10.receiver as GBKHJPLILON).POADHODGPFC(ALOICNOIAHL.Result_Repel, JADBCDLKNMM: false);
			});
		}
		else
		{
			CS_0024_003C_003E8__locals10.receiver.NPOBPNMFFBB.position = vector;
		}
	}
}
