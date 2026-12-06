using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

[KLHOELNDKEP]
[ExecuteInEditMode]
public class TestCameraFollowPlayer : MonoBehaviour
{
	[Flags]
	[KLHOELNDKEP]
	public enum GLCJLFMPFNL
	{
		None = 0,
		Forward = 2,
		Back = 4,
		Left = 8,
		Right = 0x10
	}

	[KLHOELNDKEP]
	private Vector3 DMGPHGFGBAN;

	[KLHOELNDKEP]
	private GLCJLFMPFNL DOFOKKDBLIA;

	[KLHOELNDKEP]
	public Camera camera;

	[KLHOELNDKEP]
	private double HPKKLLHIBOH;

	[CompilerGenerated]
	private float NEONKLFBDIJ__BackingField;

	[KLHOELNDKEP]
	public const float FOLLOW_SPEEd = 5f;

	[KLHOELNDKEP]
	public float HFPHHHFAABP
	{
		[CompilerGenerated]
		get
		{
			return NEONKLFBDIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEONKLFBDIJ__BackingField = value;
		}
	}

	[KLHOELNDKEP]
	private void GLGDGONNDCH()
	{
		HBNAENDIDKG dataById = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(6322L);
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(dataById.OIHEGFCFBPG, MAJCNGOOKII: true);
		gameObject.transform.SetParent(transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
	}

	[KLHOELNDKEP]
	public void MEEEPGDIAEK(GLCJLFMPFNL NFCIPBMPPDE)
	{
		DOFOKKDBLIA = NFCIPBMPPDE;
	}

	[KLHOELNDKEP]
	public void IINAKCFDMEH(float GMLNMKJCLGK)
	{
		HFPHHHFAABP = GMLNMKJCLGK;
	}

	[KLHOELNDKEP]
	public void AMFKMLAMGIG(GLCJLFMPFNL ACCPPFCJFKG)
	{
		DOFOKKDBLIA |= ACCPPFCJFKG;
	}

	[KLHOELNDKEP]
	private void Start()
	{
		GLGDGONNDCH();
	}

	public TestCameraFollowPlayer()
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
	private void FEEJPOONKEC()
	{
		Vector3 zero = Vector3.zero;
		if ((DOFOKKDBLIA & GLCJLFMPFNL.Forward) > GLCJLFMPFNL.None)
		{
			zero += new Vector3(1f, 0f, 1f);
		}
		if ((DOFOKKDBLIA & GLCJLFMPFNL.Back) > GLCJLFMPFNL.None)
		{
			zero += new Vector3(-1f, 0f, -1f);
		}
		if ((DOFOKKDBLIA & GLCJLFMPFNL.Left) > GLCJLFMPFNL.None)
		{
			zero += new Vector3(-1f, 0f, 1f);
		}
		if ((DOFOKKDBLIA & GLCJLFMPFNL.Right) > GLCJLFMPFNL.None)
		{
			zero += new Vector3(1f, 0f, -1f);
		}
	}

	[KLHOELNDKEP]
	public void NKNNCJMEECE(Camera NBKOHMKKJII)
	{
		camera = NBKOHMKKJII;
		DMGPHGFGBAN = NBKOHMKKJII.transform.position - transform.position;
	}

	[KLHOELNDKEP]
	private void Update()
	{
		FEEJPOONKEC();
	}

	[KLHOELNDKEP]
	public void BEBGGINDHNK(GLCJLFMPFNL ACCPPFCJFKG)
	{
		DOFOKKDBLIA &= ~ACCPPFCJFKG;
	}

	[KLHOELNDKEP]
	private void LateUpdate()
	{
		if ((bool)camera)
		{
			Vector3 b = transform.position + DMGPHGFGBAN;
			camera.transform.position = Vector3.Lerp(camera.transform.position, b, 5f * Time.deltaTime);
		}
	}
}
