using UnityEngine;

[DefaultExecutionOrder(15199)]
[ExecuteAlways]
public class TransformConstraint : MonoBehaviour
{
	public Transform source;

	private Transform DBJOIDADKOE;

	[SerializeField]
	[JDIMOFDFJIA]
	private Vector3 translationOffset;

	[JDIMOFDFJIA]
	[SerializeField]
	private Vector3 rotationOffset;

	[JDIMOFDFJIA]
	[SerializeField]
	private bool isRectified;

	public bool PJACDPADAIJ => isRectified;

	public void MILBOIPPMKP()
	{
		if (source != null)
		{
			if (DBJOIDADKOE == null)
			{
				DBJOIDADKOE = transform;
			}
			DBJOIDADKOE.position = source.TransformPoint(translationOffset);
			DBJOIDADKOE.rotation = source.rotation * Quaternion.Euler(rotationOffset);
			DBJOIDADKOE.localScale = source.localScale;
		}
	}

	public void JEMOFFGIFJH(Vector3 NKHPCCEKLMD, Vector3 CFAMCHLGEMI)
	{
		translationOffset = NKHPCCEKLMD;
		rotationOffset = CFAMCHLGEMI;
		isRectified = true;
	}

	private void Awake()
	{
		DBJOIDADKOE = transform;
	}

	public TransformConstraint()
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

	private void LateUpdate()
	{
		MILBOIPPMKP();
	}
}
