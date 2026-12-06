using UnityEngine;

namespace MiniGames.Motorcycle;

public class CharacterRole : MonoBehaviour
{
	private Character KNKKOKLLMCC;

	public Animator animator;

	private Collider[] HCPEGCJLEOB;

	private void Awake()
	{
		animator = gameObject.GetComponent<Animator>();
		HCPEGCJLEOB = gameObject.GetComponentsInChildren<Collider>();
		Collider[] hCPEGCJLEOB = HCPEGCJLEOB;
		for (int i = 0; i < hCPEGCJLEOB.Length; i++)
		{
			Object.Destroy(hCPEGCJLEOB[i]);
		}
	}

	public void MKFPEGIHGJM()
	{
		animator.SetTrigger("Attack_Right");
	}

	public void GIJMHGINMMN()
	{
		animator.SetTrigger("Slow");
	}

	public void IPLBFCDMBAE()
	{
		animator.SetTrigger("DashStart");
	}

	public CharacterRole()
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

	public void KDAENHOMGIP()
	{
		animator.SetTrigger("DashEnd");
	}

	public void JIAGOAIIOPK(string HKFEJFNDNHB)
	{
		animator.SetTrigger(HKFEJFNDNHB);
	}

	public void FOJDJFJAJGA(float DHGMFPJDFNG)
	{
		animator.SetFloat("TurnAngle", DHGMFPJDFNG);
	}

	public void KJPCIGHKFBA()
	{
		animator.SetTrigger("Attack_Left");
	}

	public void LPGHBBNLIFA(Character HGDKOCEEPPP)
	{
		KNKKOKLLMCC = HGDKOCEEPPP;
	}

	public void BDFHBKOGIGD()
	{
		animator.SetTrigger("Die");
	}
}
