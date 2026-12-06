using System;
using UnityEngine;

namespace RootMotion;

[Serializable]
public class BakerHumanoidQT
{
	private Transform transform;

	private string Qx;

	private string Qy;

	private string Qz;

	private string Qw;

	private string Tx;

	private string Ty;

	private string Tz;

	public AnimationCurve rotX;

	public AnimationCurve rotY;

	public AnimationCurve rotZ;

	public AnimationCurve rotW;

	public AnimationCurve posX;

	public AnimationCurve posY;

	public AnimationCurve posZ;

	private AvatarIKGoal goal;

	private Quaternion lastQ;

	private bool lastQSet;

	public void KNDBODFEIIN(ref AnimationClip LPGLJLFKGKP, float IENKNKINHHF, float NEPPKHINCCJ)
	{
		CPDHEJHBJCN(rotX, NEPPKHINCCJ);
		CPDHEJHBJCN(rotY, NEPPKHINCCJ);
		CPDHEJHBJCN(rotZ, NEPPKHINCCJ);
		CPDHEJHBJCN(rotW, NEPPKHINCCJ);
		CPDHEJHBJCN(posX, NEPPKHINCCJ);
		CPDHEJHBJCN(posY, NEPPKHINCCJ);
		CPDHEJHBJCN(posZ, NEPPKHINCCJ);
		DAHLNGAMNNK.BPHLIBFGNND(rotX, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(rotY, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(rotZ, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(rotW, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(posX, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(posY, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(posZ, IENKNKINHHF);
		DAHLNGAMNNK.FNKEFJCPPBO(rotX);
		DAHLNGAMNNK.FNKEFJCPPBO(rotY);
		DAHLNGAMNNK.FNKEFJCPPBO(rotZ);
		DAHLNGAMNNK.FNKEFJCPPBO(rotW);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Qx, rotX);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Qy, rotY);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Qz, rotZ);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Qw, rotW);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Tx, posX);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Ty, posY);
		LPGLJLFKGKP.SetCurve(string.Empty, typeof(Animator), Tz, posZ);
	}

	public void PAIJAFEJEHD(float LMPKNNDBFFF)
	{
		JGBPIHIHGBM(LMPKNNDBFFF, rotX);
		JGBPIHIHGBM(LMPKNNDBFFF, rotY);
		JGBPIHIHGBM(LMPKNNDBFFF, rotZ);
		JGBPIHIHGBM(LMPKNNDBFFF, rotW);
		JGBPIHIHGBM(LMPKNNDBFFF, posX);
		JGBPIHIHGBM(LMPKNNDBFFF, posY);
		JGBPIHIHGBM(LMPKNNDBFFF, posZ);
	}

	public BakerHumanoidQT(Transform PPJGFEAOAKE, AvatarIKGoal JAHKKHCNIIK, string LOFOELMBDBM)
	{
		transform = PPJGFEAOAKE;
		goal = JAHKKHCNIIK;
		Qx = LOFOELMBDBM + "Q.x";
		Qy = LOFOELMBDBM + "Q.y";
		Qz = LOFOELMBDBM + "Q.z";
		Qw = LOFOELMBDBM + "Q.w";
		Tx = LOFOELMBDBM + "T.x";
		Ty = LOFOELMBDBM + "T.y";
		Tz = LOFOELMBDBM + "T.z";
		GGMBBFPLMHH();
	}

	private void JGBPIHIHGBM(float LMPKNNDBFFF, AnimationCurve PGOKBCDFBNF)
	{
		Keyframe[] keys = PGOKBCDFBNF.keys;
		keys[keys.Length - 1].time = LMPKNNDBFFF;
		PGOKBCDFBNF.keys = keys;
	}

	public void NHGNJOCJHBF(float LMPKNNDBFFF)
	{
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, rotX);
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, rotY);
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, rotZ);
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, rotW);
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, posX);
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, posY);
		DAHLNGAMNNK.NHGNJOCJHBF(LMPKNNDBFFF, posZ);
	}

	public void CPDHEJHBJCN(AnimationCurve PGOKBCDFBNF, float PPNMKJMCFHC)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid calli metadata token*/;
	}

	public void GGMBBFPLMHH()
	{
		rotX = new AnimationCurve();
		rotY = new AnimationCurve();
		rotZ = new AnimationCurve();
		rotW = new AnimationCurve();
		posX = new AnimationCurve();
		posY = new AnimationCurve();
		posZ = new AnimationCurve();
		lastQ = Quaternion.identity;
		lastQSet = false;
	}

	public void KDCOOAJANOL(float LMPKNNDBFFF, Vector3 HIBJHKBGELE, Quaternion IEJOGHOKIIB)
	{
		rotX.AddKey(LMPKNNDBFFF, IEJOGHOKIIB.x);
		rotY.AddKey(LMPKNNDBFFF, IEJOGHOKIIB.y);
		rotZ.AddKey(LMPKNNDBFFF, IEJOGHOKIIB.z);
		rotW.AddKey(LMPKNNDBFFF, IEJOGHOKIIB.w);
		posX.AddKey(LMPKNNDBFFF, HIBJHKBGELE.x);
		posY.AddKey(LMPKNNDBFFF, HIBJHKBGELE.y);
		posZ.AddKey(LMPKNNDBFFF, HIBJHKBGELE.z);
	}

	public void EHLEBEBLNFN(float LMPKNNDBFFF, Avatar AFMGAJCPLGL, Transform IIHMKDNGOAA, float JKGHMEHMEOG, Vector3 EJMPIDKKGIL, Quaternion LOPKDHDPALE)
	{
		Vector3 vector = transform.position;
		Quaternion quaternion = transform.rotation;
		if (IIHMKDNGOAA.parent != null)
		{
			vector = IIHMKDNGOAA.parent.InverseTransformPoint(vector);
			quaternion = Quaternion.Inverse(IIHMKDNGOAA.parent.rotation) * quaternion;
		}
		JDHPHCEGJEB jDHPHCEGJEB = ABAFGIKHOGL.KPKCAKJGFLE(AFMGAJCPLGL, JKGHMEHMEOG, goal, new JDHPHCEGJEB(EJMPIDKKGIL, LOPKDHDPALE), new JDHPHCEGJEB(vector, quaternion));
		Quaternion quaternion2 = jDHPHCEGJEB.HFPNIAIPPMH;
		if (lastQSet)
		{
			quaternion2 = DAHLNGAMNNK.KCLNODEGNPH(lastQ, jDHPHCEGJEB.HFPNIAIPPMH);
		}
		lastQ = quaternion2;
		lastQSet = true;
		rotX.AddKey(LMPKNNDBFFF, quaternion2.x);
		rotY.AddKey(LMPKNNDBFFF, quaternion2.y);
		rotZ.AddKey(LMPKNNDBFFF, quaternion2.z);
		rotW.AddKey(LMPKNNDBFFF, quaternion2.w);
		Vector3 gIANBBJADPH = jDHPHCEGJEB.GIANBBJADPH;
		posX.AddKey(LMPKNNDBFFF, gIANBBJADPH.x);
		posY.AddKey(LMPKNNDBFFF, gIANBBJADPH.y);
		posZ.AddKey(LMPKNNDBFFF, gIANBBJADPH.z);
	}

	public BakerHumanoidQT(string LOFOELMBDBM)
	{
		Qx = LOFOELMBDBM + "Q.x";
		Qy = LOFOELMBDBM + "Q.y";
		Qz = LOFOELMBDBM + "Q.z";
		Qw = LOFOELMBDBM + "Q.w";
		Tx = LOFOELMBDBM + "T.x";
		Ty = LOFOELMBDBM + "T.y";
		Tz = LOFOELMBDBM + "T.z";
		GGMBBFPLMHH();
	}
}
