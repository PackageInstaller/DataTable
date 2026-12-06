using System;
using UnityEngine;
using UnityEngine.UI;

public class NumberScrollAnim : MonoBehaviour
{
	[Serializable]
	public class NumberData
	{
		public Text current;

		public Text after;

		public Animator animator;

		public NumberData()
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

	[SerializeField]
	private NumberData _OnesPlace;

	[SerializeField]
	private NumberData _TensPlace;

	private int OBBEHOKENIJ;

	private void CBHNBBGNINH(NumberData MKILFFHLLJP, int NPCMKEIBJGL, int EAGKODKNPDN, bool GMFHBPGCDKC = true)
	{
		if (MKILFFHLLJP == null)
		{
			return;
		}
		if (GMFHBPGCDKC && NPCMKEIBJGL != EAGKODKNPDN)
		{
			FGJKKIAINKM(MKILFFHLLJP.current, NPCMKEIBJGL);
			FGJKKIAINKM(MKILFFHLLJP.after, EAGKODKNPDN);
			if (MKILFFHLLJP.animator != null)
			{
				MKILFFHLLJP.animator.SetTrigger("NumUp");
			}
		}
		else
		{
			FGJKKIAINKM(MKILFFHLLJP.current, EAGKODKNPDN);
			FGJKKIAINKM(MKILFFHLLJP.after, EAGKODKNPDN);
		}
	}

	public void HEFNMPNECFI(int IMBDBDFDNLH, bool GMFHBPGCDKC = true)
	{
		int oBBEHOKENIJ = OBBEHOKENIJ;
		OBBEHOKENIJ = IMBDBDFDNLH;
		CBHNBBGNINH(_OnesPlace, oBBEHOKENIJ % 10, OBBEHOKENIJ % 10, GMFHBPGCDKC);
		CBHNBBGNINH(_TensPlace, oBBEHOKENIJ / 10 % 10, OBBEHOKENIJ / 10 % 10, GMFHBPGCDKC);
	}

	public NumberScrollAnim()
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

	private void CMFNAFINGAA()
	{
		HEFNMPNECFI(OBBEHOKENIJ + 1);
	}

	private void BKADHEHNIML()
	{
		HEFNMPNECFI(OBBEHOKENIJ - 1);
	}

	private void FGJKKIAINKM(Text EFAOABPGIJN, int IMBDBDFDNLH)
	{
		if (!(EFAOABPGIJN == null))
		{
			EFAOABPGIJN.text = IMBDBDFDNLH.ToString();
		}
	}
}
