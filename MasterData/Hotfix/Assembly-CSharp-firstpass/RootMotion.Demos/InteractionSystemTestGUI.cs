using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class InteractionSystemTestGUI : MonoBehaviour
{
	[Tooltip("The object to interact to")]
	public InteractionObject interactionObject;

	[Tooltip("The effectors to interact with")]
	public FullBodyBipedEffector[] effectors;

	private InteractionSystem JKPDMCKIHCL;

	private void Awake()
	{
		JKPDMCKIHCL = GetComponent<InteractionSystem>();
	}

	private void OnGUI()
	{
		if (JKPDMCKIHCL == null)
		{
			return;
		}
		if (GUILayout.Button("Start Interaction With " + interactionObject.name))
		{
			if (effectors.Length == 0)
			{
				Debug.Log("Please select the effectors to interact with.");
			}
			FullBodyBipedEffector[] array = effectors;
			foreach (FullBodyBipedEffector hPPGPPIBCAA in array)
			{
				JKPDMCKIHCL.ELEADFNHLHE(hPPGPPIBCAA, interactionObject, HLJOCLGBCMH: true);
			}
		}
		if (effectors.Length != 0 && JKPDMCKIHCL.GABIINNFGKN(effectors[0]) && GUILayout.Button("Resume Interaction With " + interactionObject.name))
		{
			JKPDMCKIHCL.PFKIDBMGDED();
		}
	}
}
