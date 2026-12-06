using UnityEngine;

public class JumpToFrame : MonoBehaviour
{
	public JumpData[] JumpDatas;

	public JumpToFrame()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool FPNOHLNDBLA()
	{
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			JumpData[] jumpDatas = JumpDatas;
			foreach (JumpData jumpData in jumpDatas)
			{
				AnimatorStateInfo currentAnimatorStateInfo = component.GetCurrentAnimatorStateInfo(jumpData.layer);
				if (currentAnimatorStateInfo.IsName(jumpData.stateName))
				{
					AnimationClip clip = component.GetCurrentAnimatorClipInfo(jumpData.layer)[0].clip;
					float num = (float)jumpData.frameIndex / clip.length / clip.frameRate;
					if (!(currentAnimatorStateInfo.normalizedTime < num))
					{
						break;
					}
					component.Play(jumpData.stateName, jumpData.layer, num);
					return true;
				}
			}
		}
		return false;
	}
}
