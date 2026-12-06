using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class UserControlInteractions : UserControlThirdPerson
{
	public CharacterThirdPerson character;

	public InteractionSystem interactionSystem;

	public bool disableInputInInteraction = true;

	public float enableInputAtProgress = 0.8f;

	protected override void Update()
	{
		if (disableInputInInteraction && interactionSystem != null && (interactionSystem.BMJMCCJLAJP || interactionSystem.GABIINNFGKN()))
		{
			float num = interactionSystem.LEKCMEPFDOM();
			if (num > 0f && num < enableInputAtProgress)
			{
				state.ONJABLODIBF = Vector3.zero;
				state.HJKPCMBFLKK = false;
				return;
			}
		}
		base.Update();
	}

	private void OnGUI()
	{
		if (!character.ALMLMODJEIC)
		{
			return;
		}
		if (interactionSystem.GABIINNFGKN() && interactionSystem.BDDNBFDINKE())
		{
			GUILayout.Label("Press E to resume interaction");
			if (Input.GetKey(KeyCode.E))
			{
				interactionSystem.PFKIDBMGDED();
			}
			return;
		}
		int num = interactionSystem.MNDIIJHEODH();
		if (num != -1 && interactionSystem.DAFGPGLHBPE(num))
		{
			GUILayout.Label("Press E to start interaction");
			if (Input.GetKey(KeyCode.E))
			{
				interactionSystem.CLDMDHCNGBP(num, HLJOCLGBCMH: false);
			}
		}
	}
}
