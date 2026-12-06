using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class JPGOBIKPHML : PIIDLAJBIBO
{
	private CinemachineVirtualCamera FFCODIKNGOF;

	private uint OJJKGHNKMJA;

	private float DEFLMMOGHLJ = 0.4f;

	private bool OONLLPECBIM;

	private Vector2 BBDHFPHKIME = Vector2.zero;

	private float OFMMEMAMPGO;

	private float EEINDCGDJGF;

	private float EBKHFOEKNPA = 10f;

	private float BAOEJCCLBFP = 20f;

	private float CFCKCFOFMMN;

	private float MKHAKFEMIOC;

	private bool PHMPAFCIINF;

	private bool AMCPGMLCHMJ;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		if (OJJKGHNKMJA == 0)
		{
			FFCODIKNGOF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.lockFirstVCam;
		}
		else
		{
			FFCODIKNGOF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.lockSecondVCam;
		}
		if (FFCODIKNGOF != null)
		{
			AMCPGMLCHMJ = false;
			if (LCHDHKPOFMB is MEILPKNECHC mEILPKNECHC)
			{
				FFCODIKNGOF.transform.position = mEILPKNECHC.OPADFCOKLIM;
				FFCODIKNGOF.transform.eulerAngles = mEILPKNECHC.NHOLIFGCJGI;
				FFCODIKNGOF.m_Lens.FieldOfView = mEILPKNECHC.LNCKHOIOCCK;
				OONLLPECBIM = mEILPKNECHC.FNKJOCINKBI;
				AMCPGMLCHMJ = mEILPKNECHC.AMCPGMLCHMJ;
			}
			else if (LCHDHKPOFMB is Transform transform)
			{
				FFCODIKNGOF.transform.position = transform.position;
				FFCODIKNGOF.transform.eulerAngles = transform.eulerAngles;
			}
			else
			{
				FFCODIKNGOF.transform.position = Vector3.one;
				FFCODIKNGOF.transform.eulerAngles = Vector3.one;
			}
			FFCODIKNGOF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GEKHIFHGFFC(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LHCPFPLEDLO(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.FJLPHMPDMDG(AMCPGMLCHMJ, DEFLMMOGHLJ);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: false);
		if (OONLLPECBIM)
		{
			CFCKCFOFMMN = FFCODIKNGOF.transform.localEulerAngles.x;
			if (CFCKCFOFMMN > 90f)
			{
				CFCKCFOFMMN -= 360f;
			}
			else if (CFCKCFOFMMN < -90f)
			{
				CFCKCFOFMMN += 360f;
			}
			MKHAKFEMIOC = FFCODIKNGOF.transform.localEulerAngles.y;
		}
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (OONLLPECBIM)
		{
			BBDHFPHKIME = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL() * 0.2f;
			OFMMEMAMPGO += BBDHFPHKIME.x;
			OFMMEMAMPGO = Mathf.Clamp(OFMMEMAMPGO, 0f - BAOEJCCLBFP, BAOEJCCLBFP);
			EEINDCGDJGF -= BBDHFPHKIME.y;
			EEINDCGDJGF = Mathf.Clamp(EEINDCGDJGF, 0f - EBKHFOEKNPA, EBKHFOEKNPA);
			float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
			float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
			FFCODIKNGOF.transform.rotation = Quaternion.Euler(x, y, 0f);
			if (!PHMPAFCIINF && BBDHFPHKIME != Vector2.zero)
			{
				PHMPAFCIINF = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLockCameraStartMove, null, null);
			}
			else if (PHMPAFCIINF && BBDHFPHKIME == Vector2.zero)
			{
				PHMPAFCIINF = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLockCameraEndMove, null, null);
			}
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ECKPAKHGOAI> FFFGAJGEOLP, global::LKIEDBJHDOG<ECKPAKHGOAI> PPDCFMMNJGJ)
	{
		if (!(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			if (PPDCFMMNJGJ == null || PPDCFMMNJGJ.GetType() != typeof(JPGOBIKPHML))
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.EEFBJHAAJAM();
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: true);
			OFMMEMAMPGO = 0f;
			EEINDCGDJGF = 0f;
			if (FFCODIKNGOF != null)
			{
				FFCODIKNGOF.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			OJJKGHNKMJA ^= 1u;
		}
	}

	private static float GBAEPEIHKLE(float CJDNMLAPIEA, float EOKNKDBBDNG, float GLJJAEEDIEG)
	{
		if (CJDNMLAPIEA < -360f)
		{
			CJDNMLAPIEA += 360f;
		}
		if (CJDNMLAPIEA > 360f)
		{
			CJDNMLAPIEA -= 360f;
		}
		return Mathf.Clamp(CJDNMLAPIEA, EOKNKDBBDNG, GLJJAEEDIEG);
	}
}
