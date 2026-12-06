using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class InteractionDemo : MonoBehaviour
{
	public InteractionSystem interactionSystem;

	public bool interrupt;

	public InteractionObject ball;

	public InteractionObject benchMain;

	public InteractionObject benchHands;

	public InteractionObject button;

	public InteractionObject cigarette;

	public InteractionObject door;

	private bool FCGNEDKNCNC;

	private void OnGUI()
	{
		interrupt = GUILayout.Toggle(interrupt, "Interrupt");
		if (FCGNEDKNCNC)
		{
			if (!interactionSystem.BMJMCCJLAJP && GUILayout.Button("Stand Up"))
			{
				interactionSystem.PFKIDBMGDED();
				FCGNEDKNCNC = false;
			}
			return;
		}
		if (GUILayout.Button("Pick Up Ball"))
		{
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.RightHand, ball, interrupt);
		}
		if (GUILayout.Button("Button Left Hand"))
		{
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.LeftHand, button, interrupt);
		}
		if (GUILayout.Button("Button Right Hand"))
		{
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.RightHand, button, interrupt);
		}
		if (GUILayout.Button("Put Out Cigarette"))
		{
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.RightFoot, cigarette, interrupt);
		}
		if (GUILayout.Button("Open Door"))
		{
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.LeftHand, door, interrupt);
		}
		if (!interactionSystem.BMJMCCJLAJP && GUILayout.Button("Sit Down"))
		{
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.Body, benchMain, interrupt);
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.LeftThigh, benchMain, interrupt);
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.RightThigh, benchMain, interrupt);
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.LeftFoot, benchMain, interrupt);
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.LeftHand, benchHands, interrupt);
			interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.RightHand, benchHands, interrupt);
			FCGNEDKNCNC = true;
		}
	}
}
