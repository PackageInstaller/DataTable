using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class FPSAiming : MonoBehaviour
{
	[Range(0f, 1f)]
	public float aimWeight = 1f;

	[Range(0f, 1f)]
	public float sightWeight = 1f;

	[Range(0f, 180f)]
	public float maxAngle = 80f;

	public Vector3 aimOffset;

	public bool animatePhysics;

	public Transform gun;

	public Transform gunTarget;

	public FullBodyBipedIK ik;

	public AimIK gunAim;

	public AimIK headAim;

	public CameraControllerFPS cam;

	public Recoil recoil;

	[Range(0f, 1f)]
	public float cameraRecoilWeight = 0.5f;

	private Vector3 NJCJFJAOPJJ;

	private Vector3 EIEBPJNJIBL;

	private Vector3 NJHJEGEMLAN;

	private Vector3 NGJMPMJJNKO;

	private bool LAEKKIKOALB;

	private void DLCKCBPDKBJ()
	{
		if (maxAngle >= 180f)
		{
			return;
		}
		if (maxAngle <= 0f)
		{
			transform.rotation = Quaternion.LookRotation(new Vector3(cam.transform.forward.x, 0f, cam.transform.forward.z));
			return;
		}
		Vector3 vector = transform.InverseTransformDirection(cam.transform.forward);
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		if (Mathf.Abs(num) > Mathf.Abs(maxAngle))
		{
			float angle = num - maxAngle;
			if (num < 0f)
			{
				angle = num + maxAngle;
			}
			transform.rotation = Quaternion.AngleAxis(angle, transform.up) * transform.rotation;
		}
	}

	private void AMPGGIBLLPM()
	{
		float t = aimWeight * sightWeight;
		gunTarget.position = Vector3.Lerp(gun.position, gunTarget.parent.TransformPoint(NJCJFJAOPJJ), t);
		gunTarget.rotation = Quaternion.Lerp(gun.rotation, gunTarget.parent.rotation * Quaternion.Euler(EIEBPJNJIBL), t);
		Vector3 position = gun.InverseTransformPoint(ik.solver.leftHandEffector.bone.position);
		Vector3 position2 = gun.InverseTransformPoint(ik.solver.rightHandEffector.bone.position);
		Quaternion quaternion = Quaternion.Inverse(gun.rotation) * ik.solver.leftHandEffector.bone.rotation;
		Quaternion quaternion2 = Quaternion.Inverse(gun.rotation) * ik.solver.rightHandEffector.bone.rotation;
		float num = 1f;
		ik.solver.leftHandEffector.positionOffset += (gunTarget.TransformPoint(position) - (ik.solver.leftHandEffector.bone.position + ik.solver.leftHandEffector.positionOffset)) * num;
		ik.solver.rightHandEffector.positionOffset += (gunTarget.TransformPoint(position2) - (ik.solver.rightHandEffector.bone.position + ik.solver.rightHandEffector.positionOffset)) * num;
		ik.solver.headMapping.maintainRotationWeight = 1f;
		if (recoil != null)
		{
			recoil.PPMJOBNJHAC(gunTarget.rotation * quaternion, gunTarget.rotation * quaternion2);
		}
		ik.solver.Update();
		if (recoil != null)
		{
			ik.references.leftHand.rotation = recoil.rotationOffset * (gunTarget.rotation * quaternion);
			ik.references.rightHand.rotation = recoil.rotationOffset * (gunTarget.rotation * quaternion2);
		}
		else
		{
			ik.references.leftHand.rotation = gunTarget.rotation * quaternion;
			ik.references.rightHand.rotation = gunTarget.rotation * quaternion2;
		}
		cam.transform.position = Vector3.Lerp(cam.transform.position, Vector3.Lerp(gunTarget.TransformPoint(NGJMPMJJNKO), gun.transform.TransformPoint(NGJMPMJJNKO), cameraRecoilWeight), t);
	}

	private void Start()
	{
		NJCJFJAOPJJ = gunTarget.localPosition;
		EIEBPJNJIBL = gunTarget.localEulerAngles;
		NJHJEGEMLAN = cam.transform.localPosition;
		cam.enabled = false;
		gunAim.enabled = false;
		if (headAim != null)
		{
			headAim.enabled = false;
		}
		ik.enabled = false;
		if (recoil != null && ik.solver.iterations == 0)
		{
			Debug.LogWarning("FPSAiming with Recoil needs FBBIK solver iteration count to be at least 1 to maintain accuracy.");
		}
	}

	private void FixedUpdate()
	{
		LAEKKIKOALB = true;
	}

	private void NFAHPLHCFFC()
	{
		if (!(headAim == null) || !(aimWeight <= 0f))
		{
			Quaternion rotation = cam.transform.rotation;
			headAim.solver.IKPosition = cam.transform.position + cam.transform.forward * 10f;
			headAim.solver.IKPositionWeight = 1f - aimWeight;
			headAim.solver.Update();
			gunAim.solver.IKPosition = cam.transform.position + cam.transform.forward * 10f + cam.transform.rotation * aimOffset;
			gunAim.solver.IKPositionWeight = aimWeight;
			gunAim.solver.Update();
			cam.transform.rotation = rotation;
		}
	}

	private void LateUpdate()
	{
		if (!animatePhysics)
		{
			LAEKKIKOALB = true;
		}
		if (LAEKKIKOALB)
		{
			LAEKKIKOALB = false;
			cam.transform.localPosition = NJHJEGEMLAN;
			NGJMPMJJNKO = gunTarget.InverseTransformPoint(cam.transform.position);
			cam.LateUpdate();
			DLCKCBPDKBJ();
			NFAHPLHCFFC();
			AMPGGIBLLPM();
		}
	}
}
