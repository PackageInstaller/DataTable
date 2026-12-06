using System;
using UnityEngine;

namespace RootMotion;

[Serializable]
public class BakerTransform
{
	public Transform transform;

	public AnimationCurve posX;

	public AnimationCurve posY;

	public AnimationCurve posZ;

	public AnimationCurve rotX;

	public AnimationCurve rotY;

	public AnimationCurve rotZ;

	public AnimationCurve rotW;

	private string relativePath;

	private bool recordPosition;

	private Vector3 relativePosition;

	private bool isRootNode;

	private Quaternion relativeRotation;

	public void KNDBODFEIIN(ref AnimationClip LPGLJLFKGKP)
	{
		if (recordPosition)
		{
			LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localPosition.x", posX);
			LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localPosition.y", posY);
			LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localPosition.z", posZ);
		}
		LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localRotation.x", rotX);
		LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localRotation.y", rotY);
		LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localRotation.z", rotZ);
		LPGLJLFKGKP.SetCurve(relativePath, typeof(Transform), "localRotation.w", rotW);
		if (isRootNode)
		{
			FEBFJFCOLJN(ref LPGLJLFKGKP);
		}
		LPGLJLFKGKP.EnsureQuaternionContinuity();
	}

	private void FEBFJFCOLJN(ref AnimationClip LPGLJLFKGKP)
	{
		if (recordPosition)
		{
			LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionT.x", posX);
			LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionT.y", posY);
			LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionT.z", posZ);
		}
		LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionQ.x", rotX);
		LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionQ.y", rotY);
		LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionQ.z", rotZ);
		LPGLJLFKGKP.SetCurve("", typeof(Animator), "MotionQ.w", rotW);
	}

	public void KDCOOAJANOL(float LMPKNNDBFFF)
	{
		if (recordPosition)
		{
			Vector3 vector = transform.localPosition;
			if (isRootNode)
			{
				vector = transform.position - relativePosition;
			}
			posX.AddKey(LMPKNNDBFFF, vector.x);
			posY.AddKey(LMPKNNDBFFF, vector.y);
			posZ.AddKey(LMPKNNDBFFF, vector.z);
		}
		Quaternion quaternion = transform.localRotation;
		if (isRootNode)
		{
			quaternion = Quaternion.Inverse(relativeRotation) * transform.rotation;
		}
		rotX.AddKey(LMPKNNDBFFF, quaternion.x);
		rotY.AddKey(LMPKNNDBFFF, quaternion.y);
		rotZ.AddKey(LMPKNNDBFFF, quaternion.z);
		rotW.AddKey(LMPKNNDBFFF, quaternion.w);
	}

	public void GGMBBFPLMHH()
	{
		posX = new AnimationCurve();
		posY = new AnimationCurve();
		posZ = new AnimationCurve();
		rotX = new AnimationCurve();
		rotY = new AnimationCurve();
		rotZ = new AnimationCurve();
		rotW = new AnimationCurve();
	}

	public void BAEHKJCHFBI(float LMPKNNDBFFF)
	{
		if (recordPosition && !isRootNode)
		{
			posX.AddKey(LMPKNNDBFFF, posX.keys[0].value);
			posY.AddKey(LMPKNNDBFFF, posY.keys[0].value);
			posZ.AddKey(LMPKNNDBFFF, posZ.keys[0].value);
		}
		rotX.AddKey(LMPKNNDBFFF, rotX.keys[0].value);
		rotY.AddKey(LMPKNNDBFFF, rotY.keys[0].value);
		rotZ.AddKey(LMPKNNDBFFF, rotZ.keys[0].value);
		rotW.AddKey(LMPKNNDBFFF, rotW.keys[0].value);
	}

	public BakerTransform(Transform PPJGFEAOAKE, Transform IIHMKDNGOAA, bool LDIOABHOPCB, bool NIHNACPBOGP)
	{
		transform = PPJGFEAOAKE;
		recordPosition = LDIOABHOPCB | NIHNACPBOGP;
		isRootNode = NIHNACPBOGP;
		relativePath = string.Empty;
		GGMBBFPLMHH();
	}

	public void BPHLIBFGNND(float IENKNKINHHF)
	{
		DAHLNGAMNNK.BPHLIBFGNND(rotX, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(rotY, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(rotZ, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(rotW, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(posX, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(posY, IENKNKINHHF);
		DAHLNGAMNNK.BPHLIBFGNND(posZ, IENKNKINHHF);
	}

	public void MGBNHDNAOBD(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		relativePosition = OPADFCOKLIM;
		relativeRotation = LLKOLAIIBDB;
	}
}
