using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;

public class CarFlashHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GCGJCOJGEGG
	{
		public CarFlashHelper _003C_003E4__this;

		public Transform car;

		internal void FEHKHEHEMHH(PlayableDirector playableDirector)
		{
			_003C_003E4__this.PBANEPGKCKB = true;
			car.gameObject.SetActive(value: true);
		}

		public GCGJCOJGEGG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public Transform startNode;

	public Transform stopNode;

	public PlayableDirector director;

	public CarDriftingPathEffect effect;

	private bool PBANEPGKCKB;

	public bool HGOLLIJAOMA => PBANEPGKCKB;

	public void PADJHECFOCO(Transform IGJNMPLCOJJ, Vector3 LLMIPOFIFOC, IReadOnlyList<NCNLJOAEJGK> FNMKOGOHBDM, Vector3 JFAGHLNODKJ)
	{
		GCGJCOJGEGG CS_0024_003C_003E8__locals11 = new GCGJCOJGEGG();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.car = IGJNMPLCOJJ;
		startNode.position = CS_0024_003C_003E8__locals11.car.position;
		startNode.forward = CS_0024_003C_003E8__locals11.car.forward;
		stopNode.position = LLMIPOFIFOC;
		stopNode.forward = JFAGHLNODKJ;
		if (!effect.JAJBPKJDKGG(CS_0024_003C_003E8__locals11.car, FNMKOGOHBDM, JFAGHLNODKJ))
		{
			CS_0024_003C_003E8__locals11.car.position = LLMIPOFIFOC;
			CS_0024_003C_003E8__locals11.car.forward = JFAGHLNODKJ;
		}
		Animator component = CS_0024_003C_003E8__locals11.car.GetComponent<Animator>();
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (output.streamName == "CarTrack")
			{
				director.SetGenericBinding(output.sourceObject, CS_0024_003C_003E8__locals11.car.gameObject);
			}
			else if (output.outputTargetType == typeof(Animator))
			{
				director.SetGenericBinding(output.sourceObject, component);
			}
		}
		director.Play();
		PBANEPGKCKB = false;
		director.stopped += (PlayableDirector playableDirector) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.PBANEPGKCKB = true;
			CS_0024_003C_003E8__locals11.car.gameObject.SetActive(value: true);
		};
	}

	public CarFlashHelper()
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
}
