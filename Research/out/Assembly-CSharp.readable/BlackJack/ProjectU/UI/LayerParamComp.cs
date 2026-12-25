using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LayerParamComp : MonoBehaviour
{
	public AnimationCurve functionCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	public float Time = 1f;
}
