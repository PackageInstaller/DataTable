using Cinemachine;
using UnityEngine;

public class DirectionalImpulseTrigger : MonoBehaviour
{
	public CinemachineImpulseSource impulseSource;

	public Vector3 velocity;

	public float amplitudeGain;

	public DirectionalImpulseTrigger()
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

	public void JPOBKAICING(float CKNOEHJLFNG, Vector3 BIMLBBMNGDF, float GMLNMKJCLGK = 343f)
	{
		if (impulseSource == null)
		{
			Debug.LogWarning("Impulse Source is missing!");
			return;
		}
		impulseSource.m_ImpulseDefinition.m_AmplitudeGain = CKNOEHJLFNG * 10f;
		impulseSource.GenerateImpulse(BIMLBBMNGDF);
		impulseSource.m_ImpulseDefinition.m_PropagationSpeed = GMLNMKJCLGK;
	}

	public void BCKDHBCBOBL()
	{
		JPOBKAICING(amplitudeGain, velocity);
	}
}
