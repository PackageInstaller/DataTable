using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Biped IK")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page4.html")]
public class BipedIK : SolverManager
{
	public BipedReferences references = new BipedReferences();

	public BipedIKSolvers solvers = new BipedIKSolvers();

	public void PBGEBBFGPIN()
	{
		IKSolverLimb[] limbs = solvers.limbs;
		foreach (IKSolverLimb obj in limbs)
		{
			obj.AFDNJLJFNAG(0f);
			obj.LAAMDGCMMBG(0f);
			obj.bendModifier = IKSolverLimb.BendModifier.Animation;
			obj.bendModifierWeight = 1f;
		}
		solvers.leftHand.maintainRotationWeight = 0f;
		solvers.rightHand.maintainRotationWeight = 0f;
		solvers.spine.AFDNJLJFNAG(0f);
		solvers.spine.tolerance = 0f;
		solvers.spine.maxIterations = 2;
		solvers.spine.useRotationLimits = false;
		solvers.aim.AFDNJLJFNAG(0f);
		solvers.aim.tolerance = 0f;
		solvers.aim.maxIterations = 2;
		BLIACACOCKE(0f, 0.5f, 1f, 1f, 0.5f, 0.7f, 0.5f);
	}

	public float ADGDCAIFLNP(AvatarIKGoal JAHKKHCNIIK)
	{
		return PBLCDLKNOPP(JAHKKHCNIIK).ADGDCAIFLNP();
	}

	public void LDNONKMECCI(float HKBKMKOIBMD)
	{
		solvers.spine.AFDNJLJFNAG(HKBKMKOIBMD);
	}

	public IKSolverLimb PBLCDLKNOPP(AvatarIKGoal JAHKKHCNIIK)
	{
		return JAHKKHCNIIK switch
		{
			AvatarIKGoal.LeftFoot => solvers.leftFoot, 
			AvatarIKGoal.RightFoot => solvers.rightFoot, 
			AvatarIKGoal.LeftHand => solvers.leftHand, 
			AvatarIKGoal.RightHand => solvers.rightHand, 
			_ => null, 
		};
	}

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	protected override void KGADBPEOJDC()
	{
		solvers.lookAt.KGADBPEOJDC();
		for (int i = 0; i < solvers.limbs.Length; i++)
		{
			solvers.limbs[i].KGADBPEOJDC();
		}
	}

	public void KEGMAOFMCHM(Vector3 DIPBNHADMFJ)
	{
		solvers.spine.KJFMAGFJALF(DIPBNHADMFJ);
	}

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void KJFMAGFJALF(AvatarIKGoal JAHKKHCNIIK, Vector3 PICDOLGCDAO)
	{
		PBLCDLKNOPP(JAHKKHCNIIK).KJFMAGFJALF(PICDOLGCDAO);
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_biped_i_k.html");
	}

	public void BLIACACOCKE(float HKBKMKOIBMD, float DOKPCPNAOMK, float ECCNIFIJJOA, float NKPIIHJIHNN, float FNDDFPIMMFK, float JOALCPAPJHE, float JHALLGFKGPA)
	{
		solvers.lookAt.BLIACACOCKE(HKBKMKOIBMD, DOKPCPNAOMK, ECCNIFIJJOA, NKPIIHJIHNN, FNDDFPIMMFK, JOALCPAPJHE, JHALLGFKGPA);
	}

	public void HKMBGIILKMM(AvatarIKGoal JAHKKHCNIIK, Quaternion BGOICAEFMEL)
	{
		PBLCDLKNOPP(JAHKKHCNIIK).HKMBGIILKMM(BGOICAEFMEL);
	}

	public void DOCEDHJOLKI(Vector3 KJOBLKDPNDN)
	{
		solvers.lookAt.KJFMAGFJALF(KJOBLKDPNDN);
	}

	protected override void MDOINGLALGO()
	{
		string MMIMCGDGAMJ = "";
		if (BipedReferences.CLHMKFEJPID(references, ref MMIMCGDGAMJ))
		{
			FBGGNGGLJNB.CMHFCBLMKEL(MMIMCGDGAMJ, references.root);
			return;
		}
		solvers.BOCHKGLJFBF(references);
		if (solvers.spine.bones.Length > 1)
		{
			solvers.spine.DIJEBFFMCGA(transform);
		}
		solvers.lookAt.DIJEBFFMCGA(transform);
		solvers.aim.DIJEBFFMCGA(transform);
		IKSolverLimb[] limbs = solvers.limbs;
		for (int i = 0; i < limbs.Length; i++)
		{
			limbs[i].DIJEBFFMCGA(transform);
		}
		solvers.pelvis.DIJEBFFMCGA(references.pelvis);
	}

	public void NEIHCLPMFFJ()
	{
		MDOINGLALGO();
	}

	private void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page4.html");
	}

	public void PLECBNKKDCN()
	{
		PEDJIJHHONO();
	}

	public Vector3 JEIECADFLNO(AvatarIKGoal JAHKKHCNIIK)
	{
		return PBLCDLKNOPP(JAHKKHCNIIK).JEIECADFLNO();
	}

	public void HAJCHPBDPMN(string DKMPBDOFJNA)
	{
		FBGGNGGLJNB.CMHFCBLMKEL(DKMPBDOFJNA, transform);
	}

	protected override void PEDJIJHHONO()
	{
		for (int i = 0; i < solvers.limbs.Length; i++)
		{
			solvers.limbs[i].BHBLDPOGJHG();
			solvers.limbs[i].NDABDGELDBF();
		}
		solvers.pelvis.Update();
		if (solvers.spine.bones.Length > 1)
		{
			solvers.spine.Update();
		}
		solvers.aim.Update();
		solvers.lookAt.Update();
		for (int j = 0; j < solvers.limbs.Length; j++)
		{
			solvers.limbs[j].Update();
		}
	}

	public Quaternion IJPBOIEAGOG(AvatarIKGoal JAHKKHCNIIK)
	{
		return PBLCDLKNOPP(JAHKKHCNIIK).IJPBOIEAGOG();
	}

	public void LAAMDGCMMBG(AvatarIKGoal JAHKKHCNIIK, float HKBKMKOIBMD)
	{
		PBLCDLKNOPP(JAHKKHCNIIK).LAAMDGCMMBG(HKBKMKOIBMD);
	}

	public float APNIIKPPKDN(AvatarIKGoal JAHKKHCNIIK)
	{
		return PBLCDLKNOPP(JAHKKHCNIIK).APNIIKPPKDN();
	}

	public void AFDNJLJFNAG(AvatarIKGoal JAHKKHCNIIK, float HKBKMKOIBMD)
	{
		PBLCDLKNOPP(JAHKKHCNIIK).AFDNJLJFNAG(HKBKMKOIBMD);
	}
}
