using System.Collections.Generic;
using Cinemachine;
using GF2.FixedMath;
using UnityEngine;

public abstract class OCFOJOHFIGM : DFKBMKJGBHE
{
	private Dictionary<float, float> DNECEIIEJAG;

	private float NKLJOFCCNPB;

	public sealed override void FAGHHFMMNLH(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		FFCKIDCPOGO();
	}

	protected virtual void FFCKIDCPOGO()
	{
	}

	public sealed override void GDFIIIIBNKO(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		MADNNPCIJGL(LCHDHKPOFMB);
		JDHBIAIPOHH();
	}

	private void HPGNBMIGJMP()
	{
		if (NKLJOFCCNPB != 0f)
		{
			PPAGDOHCAHF().m_CameraDistance = NKLJOFCCNPB;
			NKLJOFCCNPB = 0f;
		}
	}

	public sealed override void FAHBAIGEDHJ(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, global::LKIEDBJHDOG<LIEFDMJFIAB> PPDCFMMNJGJ)
	{
		HPGNBMIGJMP();
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		OJJAEOOHCKB();
	}

	protected virtual void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
	}

	protected virtual void OJJAEOOHCKB()
	{
	}

	protected OCFOJOHFIGM()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ < checked((nint)(uint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void BACOJANLEIE()
	{
	}

	protected virtual void IIOAPPODGNG()
	{
	}

	private void IKDDMDINNKJ()
	{
		if (DNECEIIEJAG != null)
		{
			return;
		}
		DNECEIIEJAG = new Dictionary<float, float>();
		string[] array = LKPKEOCIFAI.FNDKCHDODEH.DFMIFNMGOHL.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (float.TryParse(array2[0], out var result) && float.TryParse(array2[1], out var result2))
			{
				DNECEIIEJAG.Add(result, result2);
			}
		}
	}

	private void JDHBIAIPOHH()
	{
		if (!BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming))
		{
			return;
		}
		IKDDMDINNKJ();
		fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG(FPBFKNMHPJF.HJDOGMMOIGF.CPBCCELOMJJ.JMJGDAGECHD(1003u));
		float num = 1f;
		foreach (KeyValuePair<float, float> item in DNECEIIEJAG)
		{
			if (fix64.EADCAHOAADH(fix64.MEKONCAOKFG(item.Key), jNMGEKPDOCF))
			{
				num = item.Value;
				continue;
			}
			break;
		}
		float num2 = (float)LKPKEOCIFAI.FNDKCHDODEH.BOIHJCEANDH * Mathf.Sqrt(2f);
		CinemachineFramingTransposer cinemachineFramingTransposer = PPAGDOHCAHF();
		NKLJOFCCNPB = cinemachineFramingTransposer.m_CameraDistance;
		float num3 = (num - 1f) * cinemachineFramingTransposer.m_CameraDistance;
		num3 = ((num3 > num2) ? num2 : num3);
		cinemachineFramingTransposer.m_CameraDistance += num3;
	}

	public sealed override void LKOLLIOIEBI(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
	}

	public sealed override void OONPKLNIDAK(global::HNKLHDJFJJL<LIEFDMJFIAB> FFFGAJGEOLP)
	{
		base.OONPKLNIDAK(FFFGAJGEOLP);
		BACOJANLEIE();
	}

	protected virtual void ODAAOFKFEFA()
	{
	}
}
