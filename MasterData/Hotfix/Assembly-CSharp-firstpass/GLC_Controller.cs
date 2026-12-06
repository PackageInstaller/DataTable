using UnityEngine;

[ExecuteAlways]
public class GLC_Controller : MonoBehaviour
{
	public GLC_Data Data;

	public bool ApplyOnEnable = true;

	public bool ApplyOnValidate = true;

	private void OnEnable()
	{
		if (ApplyOnEnable)
		{
			AHHGINJEBIL();
		}
	}

	private void OnDisable()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (6u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public void NLAFNMGNEOF()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (6u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	private void OnValidate()
	{
		if (ApplyOnValidate && isActiveAndEnabled)
		{
			AHHGINJEBIL();
		}
	}

	public void AHHGINJEBIL()
	{
		IPKJLDKOENJ.KHHAIAPMDAF(Data);
	}

	private void Update()
	{
		if (Data != null)
		{
			IPKJLDKOENJ.KHHAIAPMDAF(Data);
		}
	}
}
