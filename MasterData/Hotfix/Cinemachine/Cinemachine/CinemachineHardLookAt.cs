using UnityEngine;

namespace Cinemachine;

[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[AddComponentMenu("")]
[SaveDuringPlay]
public class CinemachineHardLookAt : CinemachineComponentBase
{
	public override bool IsValid
	{
		get
		{
			//IL_000b: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000d: Stack underflow*/ <= (int)((uint[])/*Error near IL_000b: Stack underflow*/)[/*Error near IL_000b: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0017: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ != /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: Stack underflow*/;
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override CinemachineCore.Stage Stage
	{
		get
		{
			/*Error: Unknown opcode: 0x24*/;
		}
	}

	public override void MutateCameraState(ref CameraState curState, float deltaTime)
	{
		if (!IsValid || !curState.HasLookAt)
		{
			return;
		}
		Vector3 vector = curState.ReferenceLookAt - curState.CorrectedPosition;
		if (vector.magnitude > 0.0001f)
		{
			if (Vector3.Cross(vector.normalized, curState.ReferenceUp).magnitude < 0.0001f)
			{
				curState.RawOrientation = Quaternion.FromToRotation(Vector3.forward, vector);
			}
			else
			{
				curState.RawOrientation = Quaternion.LookRotation(vector, curState.ReferenceUp);
			}
		}
	}

	public CinemachineHardLookAt()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
