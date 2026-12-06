using System.Runtime.CompilerServices;
using UnityEngine;

[KLHOELNDKEP]
public class EditorDarkZoneLeanPoint : MonoBehaviour
{
	[KLHOELNDKEP]
	[HideInInspector]
	public EEIOMPJKINP LeanDirection;

	[KLHOELNDKEP]
	[HideInInspector]
	private EEIOMPJKINP ACKNDMKLBAE;

	[KLHOELNDKEP]
	private bool HCFNOINAJAB;

	[CompilerGenerated]
	private bool KFPMDKKIJFF__BackingField;

	[CompilerGenerated]
	private Vector3Int OLJGMLBHEDB__BackingField;

	[CompilerGenerated]
	private string GBKFMOIHKFJ__BackingField;

	[SerializeField]
	[KLHOELNDKEP]
	private bool m_Foward;

	[KLHOELNDKEP]
	[SerializeField]
	private bool m_Right;

	[SerializeField]
	[KLHOELNDKEP]
	private bool m_Back;

	[SerializeField]
	[KLHOELNDKEP]
	private bool m_Left;

	[KLHOELNDKEP]
	public bool EHFEDFLLJCF
	{
		[CompilerGenerated]
		get
		{
			return KFPMDKKIJFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFPMDKKIJFF__BackingField = value;
		}
	}

	[KLHOELNDKEP]
	public Vector3Int IPOMMNGHBKE
	{
		[CompilerGenerated]
		get
		{
			return OLJGMLBHEDB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OLJGMLBHEDB__BackingField = value;
		}
	}

	[KLHOELNDKEP]
	public string EBKDPENNBPB
	{
		[CompilerGenerated]
		get
		{
			return GBKFMOIHKFJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GBKFMOIHKFJ__BackingField = value;
		}
	}

	[KLHOELNDKEP]
	private void OKOGJGNCEMH()
	{
		int layerMask = (AOOKDGCJOAJ() ? (1 << KBEBLHEANKM.KPDAGMPMJAM) : KBEBLHEANKM.AJNBOICKLOG());
		for (int i = 0; i < 4; i++)
		{
			int num = 90 * i;
			Vector3 position = transform.position;
			float num2 = 0.7f;
			Vector3 vector = position + Quaternion.AngleAxis(num, transform.up) * Vector3.forward * num2;
			if (Physics.BoxCast(position, new Vector3(0.1f, 0.4f, 0.1f), vector - position, out var _, Quaternion.identity, 1.8f, layerMask))
			{
				int num3 = 1 << i;
				ACKNDMKLBAE |= (EEIOMPJKINP)num3;
			}
		}
	}

	[KLHOELNDKEP]
	private void KHDPIFBJOHF(EEIOMPJKINP ACCPPFCJFKG)
	{
		m_Foward = (ACCPPFCJFKG & EEIOMPJKINP.Forward) > EEIOMPJKINP.None;
		m_Right = (ACCPPFCJFKG & EEIOMPJKINP.Right) > EEIOMPJKINP.None;
		m_Back = (ACCPPFCJFKG & EEIOMPJKINP.Back) > EEIOMPJKINP.None;
		m_Left = (ACCPPFCJFKG & EEIOMPJKINP.Left) > EEIOMPJKINP.None;
	}

	[KLHOELNDKEP]
	private bool GDNKDDBJDDF()
	{
		return (ACKNDMKLBAE & EEIOMPJKINP.Forward) > EEIOMPJKINP.None;
	}

	[KLHOELNDKEP]
	private bool CHOIBIMFKFI()
	{
		return (ACKNDMKLBAE & EEIOMPJKINP.Back) > EEIOMPJKINP.None;
	}

	[KLHOELNDKEP]
	private void FFJAMBIFKAK()
	{
		MeshRenderer component = GetComponent<MeshRenderer>();
		component.sharedMaterial = new Material(component.sharedMaterial)
		{
			color = (EHFEDFLLJCF ? Color.green : Color.red)
		};
	}

	[KLHOELNDKEP]
	public void DKOEBJEOMHO(EEIOMPJKINP ACCPPFCJFKG)
	{
		EHFEDFLLJCF = true;
		LeanDirection = ACCPPFCJFKG;
		FFJAMBIFKAK();
		KHDPIFBJOHF(LeanDirection);
	}

	public EditorDarkZoneLeanPoint()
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

	[KLHOELNDKEP]
	public bool AOOKDGCJOAJ()
	{
		return !string.IsNullOrEmpty(EBKDPENNBPB);
	}

	[KLHOELNDKEP]
	private void NNOOAIPJDMF()
	{
		if (m_Foward)
		{
			LeanDirection |= EEIOMPJKINP.Forward;
		}
		else
		{
			LeanDirection &= ~EEIOMPJKINP.Forward;
		}
		if (m_Right)
		{
			LeanDirection |= EEIOMPJKINP.Right;
		}
		else
		{
			LeanDirection &= ~EEIOMPJKINP.Right;
		}
		if (m_Back)
		{
			LeanDirection |= EEIOMPJKINP.Back;
		}
		else
		{
			LeanDirection &= ~EEIOMPJKINP.Back;
		}
		if (m_Left)
		{
			LeanDirection |= EEIOMPJKINP.Left;
		}
		else
		{
			LeanDirection &= ~EEIOMPJKINP.Left;
		}
	}

	[KLHOELNDKEP]
	public void LPGHBBNLIFA()
	{
		FFJAMBIFKAK();
		OKOGJGNCEMH();
	}

	[KLHOELNDKEP]
	private bool HGPNNFFPLHN()
	{
		return (ACKNDMKLBAE & EEIOMPJKINP.Left) > EEIOMPJKINP.None;
	}

	[KLHOELNDKEP]
	private bool EMPCJLGKNBG()
	{
		return (ACKNDMKLBAE & EEIOMPJKINP.Right) > EEIOMPJKINP.None;
	}

	[KLHOELNDKEP]
	public void IMPPMNKEDJK()
	{
		EHFEDFLLJCF = !EHFEDFLLJCF;
		FFJAMBIFKAK();
		if (EHFEDFLLJCF)
		{
			KHDPIFBJOHF(ACKNDMKLBAE);
			LeanDirection = ACKNDMKLBAE;
		}
	}

	[KLHOELNDKEP]
	private void PLDHIEANCLH(int DHGMFPJDFNG)
	{
		Vector3 position = transform.position;
		float num = 0.7f;
		Vector3 center = position + Quaternion.AngleAxis(DHGMFPJDFNG, transform.up) * Vector3.forward * num;
		Color color = Gizmos.color;
		Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
		Gizmos.DrawCube(center, new Vector3(0.4f, 0.1f, 0.4f));
		Gizmos.color = color;
	}

	[KLHOELNDKEP]
	private void OnDrawGizmos()
	{
		if (!EHFEDFLLJCF)
		{
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			int num = 1 << i;
			if ((int)((uint)LeanDirection & (uint)num) > 0)
			{
				PLDHIEANCLH(90 * i);
			}
		}
	}
}
