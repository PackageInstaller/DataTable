using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Playables;

[AddComponentMenu("副官动画预览/AAP")]
public class AdjutantAnimationPreviewer : MonoBehaviour
{
	[JDIMOFDFJIA]
	public int AdjutantId;

	[JDIMOFDFJIA]
	public int GunId;

	[JDIMOFDFJIA]
	public string GunName;

	public CLGELBDAINI hallScene;

	private int[] EFDEHNENONO;

	public int AdjutantConversationId;

	public PlayableAsset testPlayableAsset;

	public string AudioSheet = "VO_Groza_CN";

	public string AudioDir = "Voice/CN/";

	public string AudioName = "VO_Groza/VO_Groza_Single_Friendliness_006";

	public void HIOPALCNKDL(RepeatedField<uint> APMAGEHJLJE)
	{
		EFDEHNENONO = new int[APMAGEHJLJE.Count];
		for (int i = 0; i < APMAGEHJLJE.Count; i++)
		{
			EFDEHNENONO[i] = (int)APMAGEHJLJE[i];
		}
		AdjutantConversationId = EFDEHNENONO[0];
	}

	private void EHCPDOAKDJP(int IHCHOJFOAAJ)
	{
	}

	private void HOEPIKDFKFO(PlayableAsset OKNBAOEBDKL)
	{
	}
}
