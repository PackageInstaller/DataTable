using UnityEngine;

namespace RootMotion.FinalIK;

[HelpURL("https://www.youtube.com/watch?v=7__IafZGwvI&index=1&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/IK/Full Body Biped IK")]
public class FullBodyBipedIK : IK
{
	public BipedReferences references = new BipedReferences();

	public IKSolverFullBodyBiped solver = new IKSolverFullBodyBiped();

	private void PDMMMLJMMAI()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=tgRMsTphjJo");
	}

	protected override void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_full_body_biped_i_k.html");
	}

	protected override void IAJOOEPBCPK()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page8.html");
	}

	public bool EIOBBPJDLBL(ref string MMIMCGDGAMJ)
	{
		if (BipedReferences.CLHMKFEJPID(references, ref MMIMCGDGAMJ))
		{
			return true;
		}
		if (references.spine.Length == 0)
		{
			MMIMCGDGAMJ = "References has no spine bones assigned, can not initiate the solver.";
			return true;
		}
		if (solver.rootNode == null)
		{
			MMIMCGDGAMJ = "Root Node bone is null, can not initiate the solver.";
			return true;
		}
		if (solver.rootNode != references.pelvis)
		{
			bool flag = false;
			for (int i = 0; i < references.spine.Length; i++)
			{
				if (solver.rootNode == references.spine[i])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				MMIMCGDGAMJ = "The Root Node has to be one of the bones in the Spine or the Pelvis, can not initiate the solver.";
				return true;
			}
		}
		return false;
	}

	public bool ECCBFNMMPFO(ref string HKNMKFBHNHA)
	{
		if (BipedReferences.OHPBJIFBCNK(references, ref HKNMKFBHNHA))
		{
			return true;
		}
		Vector3 vector = references.rightUpperArm.position - references.leftUpperArm.position;
		Vector3 vector2 = solver.rootNode.position - references.leftUpperArm.position;
		if (Vector3.Dot(vector.normalized, vector2.normalized) > 0.95f)
		{
			HKNMKFBHNHA = "The root node, the left upper arm and the right upper arm bones should ideally form a triangle that is as close to equilateral as possible. Currently the root node bone seems to be very close to the line between the left upper arm and the right upper arm bones. This might cause unwanted behaviour like the spine turning upside down when pulled by a hand effector.Please set the root node bone to be one of the lower bones in the spine.";
			return true;
		}
		Vector3 vector3 = references.rightThigh.position - references.leftThigh.position;
		Vector3 vector4 = solver.rootNode.position - references.leftThigh.position;
		if (Vector3.Dot(vector3.normalized, vector4.normalized) > 0.95f)
		{
			HKNMKFBHNHA = "The root node, the left thigh and the right thigh bones should ideally form a triangle that is as close to equilateral as possible. Currently the root node bone seems to be very close to the line between the left thigh and the right thigh bones. This might cause unwanted behaviour like the hip turning upside down when pulled by an effector.Please set the root node bone to be one of the higher bones in the spine.";
			return true;
		}
		return false;
	}

	private void EEHMIOOPAGD()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=7__IafZGwvI");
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

	private void KCGLHOOMLKH()
	{
		AMBEIAKNKBC(references, solver.rootNode);
	}

	public override IKSolver DHGJKKAFHDN()
	{
		return solver;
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

	private void DEOJMKMEELI()
	{
		references = new BipedReferences();
		BipedReferences.DEOJMKMEELI(ref references, transform, new BipedReferences.GJNIBMONFNG(GLMKFGJLFGP: true, MBAOIOJEAHE: false));
		solver.rootNode = IKSolverFullBodyBiped.OGAEJHLJEKD(references);
		solver.BFKEAAKHPGA(references, solver.rootNode);
	}

	public void AMBEIAKNKBC(BipedReferences OMAPICLAIFM, Transform GCAAMNGALLL)
	{
		references = OMAPICLAIFM;
		solver.BFKEAAKHPGA(references, GCAAMNGALLL);
	}
}
